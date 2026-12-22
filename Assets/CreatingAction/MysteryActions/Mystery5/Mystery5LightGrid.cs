using UnityEngine;

//Mystery5の箱の上部にある4×4の入力マス（北が上・東が右・南が下・西が左）
//マスを押すと、そのマスと上下左右のマスの点灯・消灯が入れ替わる
//お題と一致したら箱のふたを開け、それ以降はマスを変更できないようにする
public class Mystery5LightGrid : MonoBehaviour, IResetInterface
{
    public static Mystery5LightGrid lightGridInstance;

    //入力マス（要素番号 = 行 × 4 + 列。行0が北側、列0が西側）
    [SerializeField] Mystery5LightCell[] cells = new Mystery5LightCell[Mystery5Manager.Size * Mystery5Manager.Size];

    readonly bool[,] state = new bool[Mystery5Manager.Size, Mystery5Manager.Size];
    bool isSolved;

    private void Awake()
    {
        if (lightGridInstance is null)
        {
            lightGridInstance = this;
        }
    }

    //マスが押されたときに呼ばれる（拡大中のみ）
    public void Press(int index)
    {
        if (isSolved || !ZoomState.IsZooming)
        {
            return;
        }

        Mystery5Manager.Press(state, index / Mystery5Manager.Size, index % Mystery5Manager.Size);
        RefreshDisplay();

        if (Mystery5Manager.passwordInstance.IsMatch(state))
        {
            Debug.Log("Mystery5の光のパズルを解除しました");
            isSolved = true;
            Mystery5BoxLidStateManagement.boxLidStateManagementInstance.OpenLid();
        }
    }

    private void RefreshDisplay()
    {
        for (int i = 0; i < cells.Length; i++)
        {
            cells[i].SetLit(state[i / Mystery5Manager.Size, i % Mystery5Manager.Size]);
        }
    }

    //箱の拡大を終了したときに呼ばれる（箱の拡大の「拡大を終了する」ボタンのEventTriggerに登録）
    //解いている途中なら、次に拡大したときに最初からやり直せるよう、すべて消灯に戻す
    //ふたが開いた後（解いた後）は何もしない（消灯もせず、ふたも閉じない）
    public void ResetIfUnsolved()
    {
        if (isSolved)
        {
            return;
        }

        Mystery5Manager.Clear(state);
        RefreshDisplay();
    }

    //すべて消灯に戻す
    public void InitialzedObject()
    {
        isSolved = false;
        Mystery5Manager.Clear(state);
        for (int i = 0; i < cells.Length; i++)
        {
            cells[i].Setup(this, i);
        }
        RefreshDisplay();
    }
}
