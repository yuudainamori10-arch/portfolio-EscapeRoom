using UnityEngine;

//Mystery4の鏡の「拡大する」ボタンを、プレイヤーが近づいたときに表示する（鏡の前のPlayerSensorにアタッチする）
//ドアの鏡はドアを開くと壁側を向いて見えなくなるため、ドアが閉じているときだけ表示する
public class Mystery4DisplayZoomButton : MonoBehaviour
{
    [SerializeField] GameObject zoomButton;
    [SerializeField] RestRoomDoorOpen restRoomDoor;
    [SerializeField] bool onlyWhenDoorClosed; //trueならトイレのドアが閉じているときだけ表示する

    void OnTriggerStay(Collider other)
    {
        //プレイヤーが接近したときにボタンを表示する（拡大中は表示しない）
        if (other.CompareTag("Player") && !ZoomState.IsZooming)
        {
            zoomButton.SetActive(CanShow());
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            zoomButton.SetActive(false);
        }
    }

    void Update()
    {
        //プレイヤーが止まっているとOnTriggerStayが呼ばれないことがあるため、ドアを開いたらここでも隠す
        if (zoomButton.activeSelf && !CanShow())
        {
            zoomButton.SetActive(false);
        }
    }

    bool CanShow()
    {
        return !onlyWhenDoorClosed || !restRoomDoor.IsOpen;
    }
}
