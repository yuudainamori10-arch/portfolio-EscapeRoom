using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

//Mystery4の鏡の拡大表示（洗面台の鏡・ドアの鏡で共通）
//拡大ボタンのCanvas（ZoomButtonUI）にアタッチする。拡大ボタン自体は非表示になるため、
//拡大中のクリック処理が止まらないよう常に表示されているCanvas側で処理する
//プレイヤー接近時のボタン表示はMystery2DisplayZoomButtonを流用する
//
//合わせ鏡の中の後ろ姿が自分の体に隠れないよう、拡大中はプレイヤーを決まった位置に鏡の方を向けて立たせ、
//少し斜めの位置のカメラから鏡を映す。拡大を終了すると元の位置・向きに戻す
//トイレのドアが閉じているときだけ後ろ姿が映るため、「頭の紙をはがす」ボタンはドアが閉じているときだけ表示する
public class Mystery4ZoomCamera : MonoBehaviour, IResetInterface
{
    //シーン上のすべての拡大ポイント（Awakeで登録）
    static readonly List<Mystery4ZoomCamera> zoomPoints = new List<Mystery4ZoomCamera>();

    //拡大を終了したフレーム。終了するとプレイヤーは元の向き（「拡大する」ボタンを見ていた向き）に戻るため、
    //同じクリックでメインカメラ側のクリック処理が「拡大する」ボタンを押し、すぐに再び拡大してしまうのを防ぐ
    static int zoomEndFrame = -1;

    [SerializeField] private Camera mainCamera;
    [SerializeField] private Camera zoomCamera;
    [SerializeField] private GameObject centerPoint;
    [SerializeField] GameObject zoomButton;
    [SerializeField] GameObject zoomEndButton;
    [SerializeField] GameObject peelButton;           //「頭の紙をはがす」ボタン
    [SerializeField] MemoObject backPaper;            //プレイヤーの後頭部に貼られた紙
    [SerializeField] RestRoomDoorOpen restRoomDoor;

    [SerializeField] Transform doorClosedView;        //ドアが閉じているときのカメラ位置
    [SerializeField] Transform doorClosedStand;       //ドアが閉じているときにプレイヤーを立たせる位置・向き
    [SerializeField] Transform doorOpenView;          //ドアが開いているときのカメラ位置（未指定ならドアが開いているときは拡大しない）
    [SerializeField] Transform doorOpenStand;         //ドアが開いているときにプレイヤーを立たせる位置・向き（未指定なら動かさない）
    [SerializeField] float doorClosedFieldOfView = 30f; //ドアが閉じているときのカメラの視野角
    [SerializeField] float doorOpenFieldOfView = 30f;   //ドアが開いているときのカメラの視野角

    //「拡大を終了する」ボタンなどはカメラの子にあり、他の謎の拡大カメラ（視野角60度）と同じ画面位置・大きさに置いてある
    //視野角を変えても画面上の位置・大きさが変わらないよう、視野角に合わせてカメラからの距離を変える
    const float ButtonLayoutFieldOfView = 60f;
    Transform[] buttonCanvases;
    Vector3[] buttonBasePositions;

    Transform player;
    Rigidbody playerBody;
    bool isPlayerMoved;
    RigidbodyConstraints savedConstraints;
    Vector3 savedPlayerPosition;
    Quaternion savedPlayerRotation;

    private void Awake()
    {
        if (!zoomPoints.Contains(this))
        {
            zoomPoints.Add(this);
        }

        buttonCanvases = new Transform[] { zoomEndButton.transform.parent, peelButton.transform.parent };
        buttonBasePositions = new Vector3[buttonCanvases.Length];
        for (int i = 0; i < buttonCanvases.Length; i++)
        {
            buttonBasePositions[i] = buttonCanvases[i].localPosition;
        }
    }

    private void OnDestroy()
    {
        zoomPoints.Remove(this);
    }

    //すべての拡大ポイントを初期化する
    public static void InitializeAllZoomPoints()
    {
        if (zoomPoints.Count == 0)
        {
            throw new System.InvalidOperationException("Mystery4ZoomCameraがシーンに見つかりません");
        }

        foreach (Mystery4ZoomCamera zoomPoint in zoomPoints)
        {
            zoomPoint.InitialzedObject();
        }
    }

    void Update()
    {
        //拡大ボタンのビルボード設定
        if (zoomButton.activeInHierarchy)
        {
            Vector3 p = mainCamera.transform.position;
            p.y = zoomButton.transform.position.y;
            zoomButton.transform.LookAt(p);
            zoomButton.transform.Rotate(0, 180, 0);
        }

        //拡大中はマウスでクリックした位置のボタン（頭の紙をはがす・拡大終了ボタン）を押す
        if (zoomCamera.gameObject.activeInHierarchy && Input.GetMouseButtonDown(0) && !ZoomState.ChangedThisFrame)
        {
            ClickAction();
        }
    }

    public void ChangeZoomCamera()
    {
        if (mainCamera == null || zoomCamera == null || ZoomState.IsZooming || Time.frameCount == zoomEndFrame)
        {
            return;
        }

        bool doorOpen = restRoomDoor.IsOpen;
        Transform view = doorOpen ? doorOpenView : doorClosedView;
        Transform stand = doorOpen ? doorOpenStand : doorClosedStand;
        if (view == null)
        {
            return;
        }

        //もう一方の鏡の「拡大する」ボタンも隠す
        foreach (Mystery4ZoomCamera zoomPoint in zoomPoints)
        {
            zoomPoint.zoomButton.SetActive(false);
        }

        MovePlayer(stand);
        zoomCamera.transform.SetPositionAndRotation(view.position, view.rotation);
        SetFieldOfView(doorOpen ? doorOpenFieldOfView : doorClosedFieldOfView);

        mainCamera.gameObject.SetActive(false);
        zoomCamera.gameObject.SetActive(true);
        centerPoint.SetActive(false);
        zoomEndButton.SetActive(true);
        peelButton.SetActive(!doorOpen && backPaper.gameObject.activeSelf);
        ZoomState.IsZooming = true;
        CursorManager.cursorManagerInstance.UnlockCursor();
    }

    //拡大を終了する（「拡大を終了する」ボタンから呼ぶ）
    public void ChangeMainCamera()
    {
        if (!zoomCamera.gameObject.activeSelf)
        {
            return;
        }

        RestorePlayer();
        zoomEndFrame = Time.frameCount;

        zoomCamera.gameObject.SetActive(false);
        mainCamera.gameObject.SetActive(true);
        centerPoint.SetActive(true);
        zoomButton.SetActive(true);
        zoomEndButton.SetActive(false);
        peelButton.SetActive(false);
        ZoomState.IsZooming = false;
        CursorManager.cursorManagerInstance.HideCursor();
    }

    //頭の紙をはがしてアイテムスロットに入れる（「頭の紙をはがす」ボタンから呼ぶ）
    public void PeelBackPaper()
    {
        if (!backPaper.gameObject.activeSelf || restRoomDoor.IsOpen)
        {
            return;
        }

        backPaper.PickUp();
        peelButton.SetActive(false);
    }

    //拡大カメラの視野角を変え、ボタンの画面上の位置・大きさを保つ
    void SetFieldOfView(float fieldOfView)
    {
        zoomCamera.fieldOfView = fieldOfView;

        //画面上の位置・大きさは「大きさ÷（距離×tan(視野角/2)）」で決まるため、距離だけを変えれば両方保てる
        float k = Mathf.Tan(ButtonLayoutFieldOfView * 0.5f * Mathf.Deg2Rad) / Mathf.Tan(fieldOfView * 0.5f * Mathf.Deg2Rad);
        for (int i = 0; i < buttonCanvases.Length; i++)
        {
            Vector3 p = buttonBasePositions[i];
            buttonCanvases[i].localPosition = new Vector3(p.x, p.y, p.z * k);
        }
    }

    //プレイヤーを指定した位置・向きに立たせる（元の位置・向きは拡大終了時に戻す）
    void MovePlayer(Transform stand)
    {
        if (stand == null)
        {
            return;
        }

        player = PlayerController.playerControllerInstance.transform;
        playerBody = player.GetComponent<Rigidbody>();

        savedPlayerPosition = player.position;
        savedPlayerRotation = player.rotation;
        savedConstraints = playerBody.constraints;

        //拡大中は物理で押されて動いたり回ったりしないよう、位置と回転をすべて固定する
        playerBody.constraints = RigidbodyConstraints.FreezeAll;
        SetPlayerPose(stand.position, stand.rotation);
        isPlayerMoved = true;
    }

    void RestorePlayer()
    {
        if (!isPlayerMoved)
        {
            return;
        }

        SetPlayerPose(savedPlayerPosition, savedPlayerRotation);
        playerBody.constraints = savedConstraints;
        isPlayerMoved = false;
    }

    void SetPlayerPose(Vector3 position, Quaternion rotation)
    {
        playerBody.linearVelocity = Vector3.zero;
        playerBody.angularVelocity = Vector3.zero;
        player.SetPositionAndRotation(position, rotation);
        playerBody.position = position;
        playerBody.rotation = rotation;
    }

    private void ClickAction()
    {
        Ray ray = zoomCamera.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            ExecuteEvents.ExecuteHierarchy(
                hit.collider.gameObject,
                new PointerEventData(EventSystem.current),
                ExecuteEvents.pointerDownHandler
            );
        }
    }

    public void InitialzedObject()
    {
        //プレイヤーの位置はPlayerControllerが初期位置に戻すため、ここでは戻さない（固定だけ元に戻す）
        if (isPlayerMoved)
        {
            playerBody.constraints = savedConstraints;
        }
        isPlayerMoved = false;

        zoomCamera.gameObject.SetActive(false);
        mainCamera.gameObject.SetActive(true);
        centerPoint.SetActive(true);
        zoomButton.SetActive(false);
        zoomEndButton.SetActive(false);
        peelButton.SetActive(false);
        ZoomState.IsZooming = false;
    }
}
