using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

public class Mystery2DisplayZoomButton : MonoBehaviour
{
    [SerializeField] GameObject zoomButton;
    [SerializeField] CabinetDoorOpen[] requiredOpenDoors; //指定した場合、すべての扉が開いているときだけボタンを表示する（未指定なら常に表示）

    void OnTriggerStay(Collider other)
    {
        //プレイヤーが接近したときにボタンを表示する（拡大中は表示しない）
        if (other.CompareTag("Player") && !ZoomState.IsZooming)
        {
            zoomButton.SetActive(IsRequiredDoorOpen());
        }
    }

    bool IsRequiredDoorOpen()
    {
        if (requiredOpenDoors == null)
        {
            return true;
        }

        //片方の扉が閉じていると、拡大したときに中の物が扉に隠れてクリックできないため、すべて開いているときだけ表示する
        foreach (CabinetDoorOpen door in requiredOpenDoors)
        {
            if (door != null && !door.IsOpen)
            {
                return false;
            }
        }
        return true;
    }
    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            zoomButton.SetActive(false);
        }
    }
}