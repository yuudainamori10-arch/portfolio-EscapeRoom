using UnityEngine;
using UnityEngine.EventSystems;

//Mystery3の回答の箱の確認ボタン
public class Mystery3ButtonAction : MonoBehaviour
{
    public void OnVerificationButton(BaseEventData data)
    {
        Mystery3AnswerBoxDisplay.answerBoxDisplayInstance.Verify();
    }
}
