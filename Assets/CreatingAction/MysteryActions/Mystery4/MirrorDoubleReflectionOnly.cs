using UnityEngine;

//このオブジェクト（子を含む）を、2回反射した映像（合わせ鏡の奥）にだけ映す
//Mystery4の頭の紙にアタッチする。鏡1枚の反射では映らないため、ドアを閉じて鏡を向かい合わせにしたときだけ見える
public class MirrorDoubleReflectionOnly : MonoBehaviour
{
    Renderer[] renderers;

    void OnEnable()
    {
        renderers = GetComponentsInChildren<Renderer>(true);
        foreach (Renderer r in renderers)
        {
            r.forceRenderingOff = true;
            if (!MirrorReflection.DoubleReflectionOnlyRenderers.Contains(r))
            {
                MirrorReflection.DoubleReflectionOnlyRenderers.Add(r);
            }
        }
    }

    void OnDisable()
    {
        foreach (Renderer r in renderers)
        {
            MirrorReflection.DoubleReflectionOnlyRenderers.Remove(r);
        }
    }
}
