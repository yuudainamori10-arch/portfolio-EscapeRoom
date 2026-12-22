using UnityEngine;
using UnityEngine.EventSystems;

public class FPSController : MonoBehaviour
{
    [SerializeField] private Camera mainCamera;
    Rigidbody rb;
    Quaternion cameraRot, characterRot;
    Quaternion startCameraRot;
    float Xsensityvity = 1f, Ysensityvity = 1f;
    float minX = -90f, maxX = 90f;

    //ResetLookがほかのスクリプトのStartより先に呼ばれても使えるよう、Awakeで最初の向きを覚える
    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        //マウスで素早く振り向けるよう、回転の速さの上限（初期値7rad/s）を上げる
        rb.maxAngularVelocity = 100f;
        cameraRot = mainCamera.transform.localRotation;
        startCameraRot = cameraRot;
        characterRot = transform.localRotation;
    }

    void Update()
    {
        //拡大中はマウスで視点・プレイヤーの向きを変えない
        //（ボタンを押すためにマウスを動かすとプレイヤーが回り、Mystery4の鏡に映るプレイヤーの向きも変わってしまうため）
        if (ZoomState.IsZooming)
        {
            return;
        }

        float xRot = Input.GetAxis("Mouse X") * Ysensityvity;
        float yRot = Input.GetAxis("Mouse Y") * Xsensityvity;

        cameraRot *= Quaternion.Euler(-yRot, 0, 0);
        characterRot *= Quaternion.Euler(0, xRot, 0);

        //Updateの中で作成した関数を呼ぶ
        cameraRot = ClampRotation(cameraRot);

        //体（Rigidbody）の向きはFixedUpdateで物理演算として変える
        //（補間を有効にしたRigidbodyのtransformを直接書き換えると補間が崩れ、移動がカクつくため）

        //Escapeボタンでカーソルを表示する
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            CursorManager.cursorManagerInstance.UnlockCursor();
        }
        

        if (mainCamera.gameObject.activeInHierarchy && Input.GetMouseButtonDown(0) && !ZoomState.ChangedThisFrame)
        {
            ClickAction();
        }
    }

    //カメラの向きを毎フレーム反映する（Rigidbodyの補間で体の向きが決まった後に行う）
    //体の向きは物理演算の間隔でしか変わらないため、その差をカメラ側で埋めて、マウスの動きにすぐ追従させる
    void LateUpdate()
    {
        if (ZoomState.IsZooming)
        {
            return;
        }

        mainCamera.transform.localRotation = Quaternion.Inverse(transform.rotation) * characterRot * cameraRot;
    }

    //物理演算の間隔で、次の物理演算までに目標の向きになる角速度を与えて体を回す
    //（MoveRotationだと向きが補間されず、振り向くときにカメラの位置がカクつくため、角速度で回して補間させる）
    void FixedUpdate()
    {
        //拡大中は体の向きを変えない（Mystery4ではプレイヤーを鏡の前の立ち位置に固定するため）
        if (ZoomState.IsZooming)
        {
            rb.angularVelocity = Vector3.zero;
            return;
        }

        float yawDelta = Mathf.DeltaAngle(rb.rotation.eulerAngles.y, characterRot.eulerAngles.y);
        rb.angularVelocity = new Vector3(0f, yawDelta * Mathf.Deg2Rad / Time.fixedDeltaTime, 0f);
    }

    //ゲームの初期化時に、体の向きとカメラの上下の向きを最初の状態に戻す（PlayerControllerから呼ぶ）
    public void ResetLook(Quaternion bodyRotation)
    {
        characterRot = bodyRotation;
        cameraRot = startCameraRot;
        mainCamera.transform.localRotation = cameraRot;
    }

    public void ClickAction()
    {
        Ray ray = mainCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));

        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            ExecuteEvents.ExecuteHierarchy(
                hit.collider.gameObject,
                new PointerEventData(EventSystem.current),
                ExecuteEvents.pointerDownHandler
            );
        }
    }

    //角度制限関数の作成
    public Quaternion ClampRotation(Quaternion q)
    {
        //q = x,y,z,w (x,y,zはベクトル（量と向き）：wはスカラー（座標とは無関係の量）)

        q.x /= q.w;
        q.y /= q.w;
        q.z /= q.w;
        q.w = 1f;

        float angleX = Mathf.Atan(q.x) * Mathf.Rad2Deg * 2f;

        angleX = Mathf.Clamp(angleX, minX, maxX);

        q.x = Mathf.Tan(angleX * Mathf.Deg2Rad * 0.5f);

        return q;
    }
}
