using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

public class Mystery2DisplayZoomButton : MonoBehaviour
{
    [SerializeField] GameObject zoomButton;

    void OnTriggerStay(Collider other)
    {
        //プレイヤーが接近したときにボタンを表示する（拡大中は表示しない）
        if (other.CompareTag("Player") && !ZoomState.IsZooming)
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