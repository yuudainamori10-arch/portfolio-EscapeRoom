using System.Collections.Generic;
using UnityEngine;

//鏡の反射を描画する（鏡の表面のRendererにアタッチし、マテリアルはEscapeRoom/MirrorReflectionを使う）
//鏡に映った別の鏡の中まで描画する（2段の反射）ため、向かい合わせの鏡（合わせ鏡）で自分の後ろ姿が見える
//メインカメラはプレイヤー（Playerレイヤー）を描画しないが、反射にはプレイヤーを映す
[ExecuteAlways]
public class MirrorReflection : MonoBehaviour
{
    //シーン上のすべての鏡（OnEnableで登録）
    static readonly List<MirrorReflection> mirrors = new List<MirrorReflection>();
    static Camera reflectionCamera;
    static bool isRendering;
    static readonly Plane[] frustumPlanes = new Plane[6];
    static readonly int ReflectionTexId = Shader.PropertyToID("_ReflectionTex");
    static readonly int UseReflectionId = Shader.PropertyToID("_UseReflection");

    //2回反射した映像（合わせ鏡の奥）にだけ映すRenderer（MirrorDoubleReflectionOnlyが登録する）
    //Mystery4の頭の紙は、ドアを閉じて鏡を向かい合わせにしたときだけ見えるようにする
    public static readonly List<Renderer> DoubleReflectionOnlyRenderers = new List<Renderer>();

    [SerializeField] LayerMask reflectLayers = ~(1 << 5); //反射に映すレイヤー（ボタンなどのUIレイヤーは映さない）
    [SerializeField] float clipPlaneOffset = 0.01f;       //鏡の面より奥の物を映さないための余白

    Renderer mirrorRenderer;
    MaterialPropertyBlock block;
    RenderTexture texture; //見ているカメラから見た、この鏡の反射
    //別の鏡（キー）の中に映ったこの鏡の反射（合わせ鏡の奥）
    readonly Dictionary<MirrorReflection, RenderTexture> innerTextures = new Dictionary<MirrorReflection, RenderTexture>();
    Texture pendingInnerTexture;
    bool visibleFromCamera;

    void OnEnable()
    {
        mirrorRenderer = GetComponent<Renderer>();
        block = new MaterialPropertyBlock();

        if (mirrors.Count == 0)
        {
            Camera.onPreCull += OnCameraPreCull;
        }
        if (!mirrors.Contains(this))
        {
            mirrors.Add(this);
        }
    }

    void OnDisable()
    {
        mirrors.Remove(this);
        if (mirrors.Count == 0)
        {
            Camera.onPreCull -= OnCameraPreCull;
            if (reflectionCamera != null)
            {
                DestroyImmediate(reflectionCamera.gameObject);
                reflectionCamera = null;
            }
        }

        ReleaseTexture(ref texture);
        foreach (RenderTexture inner in innerTextures.Values)
        {
            RenderTexture rt = inner;
            ReleaseTexture(ref rt);
        }
        innerTextures.Clear();
    }

    //カメラが描画する直前に、すべての鏡の反射を描画しておく
    static void OnCameraPreCull(Camera cam)
    {
        if (isRendering || cam == reflectionCamera || cam.cameraType != CameraType.Game)
        {
            return;
        }

        int width = cam.pixelWidth;
        int height = cam.pixelHeight;
        if (width <= 0 || height <= 0)
        {
            return;
        }

        isRendering = true;
        SetDoubleReflectionOnlyVisible(false);
        try
        {
            Matrix4x4 view = cam.worldToCameraMatrix;
            Matrix4x4 proj = cam.projectionMatrix;

            foreach (MirrorReflection mirror in mirrors)
            {
                mirror.visibleFromCamera = mirror.IsVisibleFrom(cam.transform.position, proj * view);
            }

            foreach (MirrorReflection mirror in mirrors)
            {
                if (!mirror.visibleFromCamera)
                {
                    continue;
                }

                //この鏡で反射させたカメラ
                Matrix4x4 viewM = view * mirror.ReflectionMatrix();
                Matrix4x4 projM = MakeOblique(proj, mirror.CameraSpacePlane(viewM));
                Vector3 eyeM = viewM.inverse.MultiplyPoint(Vector3.zero);
                if (!IsValidProjection(projM))
                {
                    //このフレームは描画せず、前のフレームの反射を表示し続ける
                    continue;
                }

                //反射したカメラから見える別の鏡の中（合わせ鏡の奥）を先に描画する。さらに奥の鏡は単色にする
                foreach (MirrorReflection other in mirrors)
                {
                    other.Show(null);
                }
                foreach (MirrorReflection other in mirrors)
                {
                    other.pendingInnerTexture = null;
                    if (other == mirror || !other.IsVisibleFrom(eyeM, proj * viewM))
                    {
                        continue;
                    }

                    //斜め射影は元の射影行列から作る（斜め射影を2回重ねると奥のクリップ面が壊れ、
                    //「Screen position out of view frustum」エラーになるため）
                    Matrix4x4 viewMN = viewM * other.ReflectionMatrix();
                    Matrix4x4 projMN = MakeOblique(proj, other.CameraSpacePlane(viewMN));
                    if (!IsValidProjection(projMN))
                    {
                        //このフレームは描画せず、前のフレームの反射を表示し続ける
                        other.innerTextures.TryGetValue(mirror, out RenderTexture previous);
                        other.pendingInnerTexture = previous;
                        continue;
                    }
                    RenderTexture inner = other.GetInnerTexture(mirror, width, height);
                    SetDoubleReflectionOnlyVisible(true);
                    try
                    {
                        other.RenderView(cam, viewMN, projMN, proj, false, inner);
                    }
                    finally
                    {
                        SetDoubleReflectionOnlyVisible(false);
                    }
                    other.pendingInnerTexture = inner;
                }
                foreach (MirrorReflection other in mirrors)
                {
                    other.Show(other.pendingInnerTexture);
                }

                //反射は左右が反転するため、面の表裏を入れ替えて描画する
                mirror.RenderView(cam, viewM, projM, proj, true, mirror.GetTexture(width, height));
            }

            foreach (MirrorReflection mirror in mirrors)
            {
                mirror.Show(mirror.visibleFromCamera ? mirror.texture : null);
            }
        }
        finally
        {
            isRendering = false;
        }
    }

    //鏡の面の中心（ワールド座標）
    Vector3 Center => mirrorRenderer.bounds.center;

    //鏡の面の向き（メッシュのローカル+x方向）。ドアと一緒に回る親の拡大率が不均一でも正しく求められるよう外積で計算する
    Vector3 Normal => Vector3.Cross(transform.TransformVector(Vector3.up), transform.TransformVector(Vector3.forward)).normalized;

    //指定した位置から鏡の表側が見えていて、視錐台の中に鏡があるか
    bool IsVisibleFrom(Vector3 eye, Matrix4x4 viewProjection)
    {
        if (mirrorRenderer == null || !mirrorRenderer.enabled || Vector3.Dot(eye - Center, Normal) <= 0.01f)
        {
            return false;
        }

        GeometryUtility.CalculateFrustumPlanes(viewProjection, frustumPlanes);
        return GeometryUtility.TestPlanesAABB(frustumPlanes, mirrorRenderer.bounds);
    }

    //鏡の面で反転させる行列
    Matrix4x4 ReflectionMatrix()
    {
        Vector3 n = Normal;
        float d = -Vector3.Dot(n, Center);
        Matrix4x4 m = Matrix4x4.identity;
        m.m00 = 1f - 2f * n.x * n.x;
        m.m01 = -2f * n.x * n.y;
        m.m02 = -2f * n.x * n.z;
        m.m03 = -2f * d * n.x;
        m.m10 = -2f * n.y * n.x;
        m.m11 = 1f - 2f * n.y * n.y;
        m.m12 = -2f * n.y * n.z;
        m.m13 = -2f * d * n.y;
        m.m20 = -2f * n.z * n.x;
        m.m21 = -2f * n.z * n.y;
        m.m22 = 1f - 2f * n.z * n.z;
        m.m23 = -2f * d * n.z;
        return m;
    }

    //鏡の面をカメラ空間の平面にする（この面より奥を描画しないためのクリップ面）
    Vector4 CameraSpacePlane(Matrix4x4 view)
    {
        Vector3 n = Normal;
        Vector3 cameraPos = view.MultiplyPoint(Center + n * clipPlaneOffset);
        Vector3 cameraNormal = view.MultiplyVector(n).normalized;
        return new Vector4(cameraNormal.x, cameraNormal.y, cameraNormal.z, -Vector3.Dot(cameraPos, cameraNormal));
    }

    //ニアクリップ面を指定した平面にした射影行列を作る（Eric Lengyelの斜め射影）
    static Matrix4x4 MakeOblique(Matrix4x4 projection, Vector4 clipPlane)
    {
        Vector4 q = projection.inverse * new Vector4(Sign(clipPlane.x), Sign(clipPlane.y), 1f, 1f);
        Vector4 c = clipPlane * (2f / Vector4.Dot(clipPlane, q));
        projection[2] = c.x - projection[3];
        projection[6] = c.y - projection[7];
        projection[10] = c.z - projection[11];
        projection[14] = c.w - projection[15];
        return projection;
    }

    //Unityが描画中に画面の四隅を逆変換できる射影行列か
    //Unityは画面の四隅を奥行き0.95（正規化座標）の点に逆変換して視線の向きを求めるが、
    //斜め射影ではまれにその点の同次座標wがほぼ0になり、「Screen position out of view frustum」エラーになる
    //（斜め射影ではfar面の角がカメラの後ろ側に回ることがあるが、それ自体は正常なので判定しない）
    static bool IsValidProjection(Matrix4x4 projection)
    {
        Matrix4x4 inverse = projection.inverse;
        for (int i = 0; i < 4; i++)
        {
            Vector4 corner = new Vector4(i % 2 == 0 ? -1f : 1f, i < 2 ? -1f : 1f, 0.95f, 1f);
            Vector4 v = inverse * corner;
            if (float.IsNaN(v.w) || float.IsInfinity(v.w) || Mathf.Abs(v.w) < 1e-5f)
            {
                return false;
            }
            float depth = v.z / v.w;
            if (float.IsNaN(depth) || float.IsInfinity(depth) || Mathf.Abs(depth) < 1e-4f)
            {
                return false;
            }
        }
        return true;
    }

    static float Sign(float value)
    {
        if (value > 0f) return 1f;
        if (value < 0f) return -1f;
        return 0f;
    }

    //反射したカメラで描画する（鏡自身は描画しない）
    void RenderView(Camera source, Matrix4x4 view, Matrix4x4 projection, Matrix4x4 cullingProjection, bool invertCulling, RenderTexture target)
    {
        Camera rc = GetReflectionCamera();
        rc.CopyFrom(source);
        rc.enabled = false;
        rc.cullingMask = reflectLayers;
        rc.targetTexture = target;
        rc.worldToCameraMatrix = view;
        rc.projectionMatrix = projection;
        rc.cullingMatrix = cullingProjection * view;
        rc.transform.position = view.inverse.MultiplyPoint(Vector3.zero);

        bool oldInvertCulling = GL.invertCulling;
        mirrorRenderer.enabled = false;
        GL.invertCulling = invertCulling;
        try
        {
            rc.Render();
        }
        finally
        {
            GL.invertCulling = oldInvertCulling;
            mirrorRenderer.enabled = true;
            rc.targetTexture = null;
        }
    }

    //鏡の表面に反射の映像を貼る（nullなら単色）
    void Show(Texture reflection)
    {
        block.Clear();
        if (reflection != null)
        {
            block.SetTexture(ReflectionTexId, reflection);
            block.SetFloat(UseReflectionId, 1f);
        }
        else
        {
            block.SetFloat(UseReflectionId, 0f);
        }
        mirrorRenderer.SetPropertyBlock(block);
    }

    static void SetDoubleReflectionOnlyVisible(bool visible)
    {
        foreach (Renderer r in DoubleReflectionOnlyRenderers)
        {
            if (r != null)
            {
                r.forceRenderingOff = !visible;
            }
        }
    }

    static Camera GetReflectionCamera()
    {
        if (reflectionCamera == null)
        {
            var go = new GameObject("MirrorReflectionCamera");
            go.hideFlags = HideFlags.HideAndDontSave;
            reflectionCamera = go.AddComponent<Camera>();
            reflectionCamera.enabled = false;
        }
        return reflectionCamera;
    }

    RenderTexture GetTexture(int width, int height)
    {
        PrepareTexture(ref texture, width, height);
        return texture;
    }

    RenderTexture GetInnerTexture(MirrorReflection viewer, int width, int height)
    {
        innerTextures.TryGetValue(viewer, out RenderTexture inner);
        PrepareTexture(ref inner, width, height);
        innerTextures[viewer] = inner;
        return inner;
    }

    void PrepareTexture(ref RenderTexture rt, int width, int height)
    {
        if (rt != null && rt.width == width && rt.height == height)
        {
            return;
        }

        ReleaseTexture(ref rt);
        rt = new RenderTexture(width, height, 24)
        {
            name = "MirrorReflection_" + GetInstanceID(),
            hideFlags = HideFlags.DontSave
        };
    }

    static void ReleaseTexture(ref RenderTexture rt)
    {
        if (rt == null)
        {
            return;
        }

        rt.Release();
        DestroyImmediate(rt);
        rt = null;
    }
}
