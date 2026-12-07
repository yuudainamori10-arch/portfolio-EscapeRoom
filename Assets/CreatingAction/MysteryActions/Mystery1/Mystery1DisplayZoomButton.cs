using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

public class Mystery1DisplayZoomButton : MonoBehaviour
{
    [SerializeField] GameObject zoomButton;

    void OnTriggerStay(Collider other)
    {
        //プレイヤーが接近したときかつ、引き出しが開いているときにボタンを表示する（拡大中は表示しない）
        if (other.CompareTag("Player") && !ZoomState.IsZooming && DrawerOpen.drawerOpenInstance.GetDrawerOpenFlag())
        {
            zoomButton.SetActive(true);
        }
    }
    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            zoomButton.SetActive(false);
        }
    }
}