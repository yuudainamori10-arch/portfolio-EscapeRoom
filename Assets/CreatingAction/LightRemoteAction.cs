using UnityEngine;

//電池入りリモコンを選択しているときにキーを押すと、部屋の電気をON/OFFする
public class LightRemoteAction : MonoBehaviour
{
    [SerializeField] KeyCode useKey = KeyCode.F;

    void Update()
    {
        //拡大中は謎の回答の文字入力と重なるため、使えないようにする
        if (ZoomState.IsZooming || !Input.GetKeyDown(useKey))
        {
            return;
        }

        ItemData item = ItemSlotSetting.itemSlotInstance.GetSelectedSlot();
        if (item?.type == ItemData.Type.LightRemoteWithBattery)
        {
            RoomLightController.roomLightInstance.Toggle();
        }
    }
}
