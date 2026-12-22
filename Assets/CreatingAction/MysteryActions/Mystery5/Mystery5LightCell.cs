using UnityEngine;
using UnityEngine.EventSystems;

//Mystery5の入力マス1つ分（クリック判定用のColliderを同じオブジェクトに付ける）
//拡大中にMystery3ZoomCameraのクリック処理（pointerDown）から押される
public class Mystery5LightCell : MonoBehaviour, IPointerDownHandler
{
    [SerializeField] Renderer cellRenderer;
    [SerializeField] Color litColor = new Color(1f, 0.85f, 0.4f);
    [SerializeField] Color litEmissionColor = new Color(1f, 0.75f, 0.3f);
    [SerializeField] Color offColor = new Color(0.15f, 0.15f, 0.15f);

    Mystery5LightGrid grid;
    int index;

    public void Setup(Mystery5LightGrid owner, int cellIndex)
    {
        grid = owner;
        index = cellIndex;
    }

    public void SetLit(bool lit)
    {
        Material material = cellRenderer.material;
        material.color = lit ? litColor : offColor;
        material.EnableKeyword("_EMISSION");
        material.SetColor("_EmissionColor", lit ? litEmissionColor : Color.black);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (grid != null)
        {
            grid.Press(index);
        }
    }
}
