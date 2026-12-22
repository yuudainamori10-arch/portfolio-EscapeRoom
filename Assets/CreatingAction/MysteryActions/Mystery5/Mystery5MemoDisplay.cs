using TMPro;
using UnityEngine;

//Mystery5のお題のメモ。4×4のマスと、上下左右の方角を表示する
//ゲーム開始ごとにお題を0°・90°・180°・270°回転させて表示する（方角も一緒に回転する）
public class Mystery5MemoDisplay : MonoBehaviour, IResetInterface
{
    public static Mystery5MemoDisplay memoDisplayInstance;

    //メモのマス（要素番号 = 行 × 4 + 列。見た目の上が行0、左が列0）
    [SerializeField] Renderer[] cells = new Renderer[Mystery5Manager.Size * Mystery5Manager.Size];
    [SerializeField] TextMeshPro topLabel;
    [SerializeField] TextMeshPro rightLabel;
    [SerializeField] TextMeshPro bottomLabel;
    [SerializeField] TextMeshPro leftLabel;

    [SerializeField] Color litColor = new Color(0.95f, 0.75f, 0.2f);  //点灯させるマス（箱のマスの点灯色に合わせた黄色）
    [SerializeField] Color offColor = Color.white;                    //消灯のままのマス

    private void Awake()
    {
        if (memoDisplayInstance is null)
        {
            memoDisplayInstance = this;
        }
    }

    //Mystery5Manager.InitialzedObject()の後に呼ぶこと
    public void InitialzedObject()
    {
        Mystery5Manager manager = Mystery5Manager.passwordInstance;
        for (int i = 0; i < cells.Length; i++)
        {
            bool lit = manager.IsMemoCellLit(i / Mystery5Manager.Size, i % Mystery5Manager.Size);
            cells[i].material.color = lit ? litColor : offColor;
        }

        topLabel.text = manager.GetMemoTopLabel();
        rightLabel.text = manager.GetMemoRightLabel();
        bottomLabel.text = manager.GetMemoBottomLabel();
        leftLabel.text = manager.GetMemoLeftLabel();
    }
}
