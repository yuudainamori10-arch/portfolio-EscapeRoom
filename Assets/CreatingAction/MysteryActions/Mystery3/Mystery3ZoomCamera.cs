using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

//Mystery3の拡大表示（ヒント1・ヒント2・回答の箱の3か所で共通）
//拡大ボタンのCanvas（ZoomButtonUI）にアタッチする。拡大ボタン自体は非表示になるため、
//拡大中のクリック処理が止まらないよう常に表示されているCanvas側で処理する
//プレイヤー接近時のボタン表示はMystery2DisplayZoomButton、拡大終了はMystery2ZoomEndCameraを流用する
public class Mystery3ZoomCamera : MonoBehaviour, IResetInterface
{
    //シーン上のすべての拡大ポイント（Awakeで登録）
    static readonly List<Mystery3ZoomCamera> zoomPoints = new List<Mystery3ZoomCamera>();

    [SerializeField] private Camera mainCamera;
    [SerializeField] private Camera zoomCamera;
    [SerializeField] private GameObject centerPoint;
    [SerializeField] GameObject zoomButton;
    [SerializeField] GameObject zoomEndButton;

    private void Awake()
    {
        if (!zoomPoints.Contains(this))
        {
            zoomPoints.Add(this);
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
            throw new System.InvalidOperationException("Mystery3ZoomCameraがシーンに見つかりません");
        }

        foreach (Mystery3ZoomCamera zoomPoint in zoomPoints)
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

        //拡大中はマウスでクリックした位置のボタン（確認ボタン・拡大終了ボタン）を押す
        if (zoomCamera.gameObject.activeInHierarchy && Input.GetMouseButtonDown(0) && !ZoomState.ChangedThisFrame)
        {
            ClickAction();
        }
    }

    public void ChangeZoomCamera()
    {
        if (mainCamera != null && zoomCamera != null)
        {
            mainCamera.gameObject.SetActive(false);
            zoomCamera.gameObject.SetActive(true);
            centerPoint.SetActive(false);
            zoomButton.SetActive(false);
            zoomEndButton.SetActive(true);
            ZoomState.IsZooming = true;
            CursorManager.cursorManagerInstance.UnlockCursor();
        }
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
        zoomCamera.gameObject.SetActive(false);
        mainCamera.gameObject.SetActive(true);
        centerPoint.SetActive(true);
        zoomButton.SetActive(false);
        zoomEndButton.SetActive(false);
        ZoomState.IsZooming = false;
    }
}
