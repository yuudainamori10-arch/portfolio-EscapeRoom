using UnityEngine;
using UnityEngine.EventSystems;

public class Mystery2ZoomEndCamera : MonoBehaviour
{
    [SerializeField] private Camera mainCamera;
    [SerializeField] private Camera zoomCamera;
    [SerializeField] private GameObject centerPoint;
    [SerializeField] GameObject zoomButton;
    [SerializeField] GameObject zoomEndButton;

    public void ChangeMainCamera()
    {
        Debug.Log("ƒNƒŠƒbƒN‚Å‚«‚Ä‚é");
        if (mainCamera != null && zoomCamera != null)
        {
            zoomCamera.gameObject.SetActive(false);
            mainCamera.gameObject.SetActive(true);
            centerPoint.SetActive(true);
            zoomButton.SetActive(true);
            zoomEndButton.SetActive(false);
            ZoomState.IsZooming = false;
            CursorManager.cursorManagerInstance.HideCursor();
        }
    }
}
