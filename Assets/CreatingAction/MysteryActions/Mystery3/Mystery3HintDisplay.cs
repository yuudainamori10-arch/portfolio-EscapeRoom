using System.Collections.Generic;
using TMPro;
using UnityEngine;

//Mystery3のヒントの紙に文字を表示する（ヒント1・ヒント2それぞれにアタッチ）
public class Mystery3HintDisplay : MonoBehaviour, IResetInterface
{
    //シーン上のすべてのヒント（Awakeで登録）
    static readonly List<Mystery3HintDisplay> hints = new List<Mystery3HintDisplay>();

    public enum HintType
    {
        First,  //座標 → 平仮名（固定）
        Second  //平仮名 → ずらした後の英数字（起動ごとに変化）
    }

    [SerializeField] HintType hintType;
    [SerializeField] TextMeshPro hintText;

    private void Awake()
    {
        if (!hints.Contains(this))
        {
            hints.Add(this);
        }
    }

    private void OnDestroy()
    {
        hints.Remove(this);
    }

    //すべてのヒントを初期化する（Mystery3Manager.InitialzedObject()の後に呼ぶこと）
    public static void InitializeAllHints()
    {
        if (hints.Count == 0)
        {
            throw new System.InvalidOperationException("Mystery3HintDisplayがシーンに見つかりません");
        }

        foreach (Mystery3HintDisplay hint in hints)
        {
            hint.InitialzedObject();
        }
    }

    public void InitialzedObject()
    {
        hintText.text = hintType == HintType.First
            ? Mystery3Manager.passwordInstance.GetFirstHintText()
            : Mystery3Manager.passwordInstance.GetSecondHintText();
    }
}
