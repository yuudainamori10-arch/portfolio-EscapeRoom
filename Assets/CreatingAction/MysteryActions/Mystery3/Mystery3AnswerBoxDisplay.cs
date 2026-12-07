using TMPro;
using UnityEngine;

//Mystery3の回答の箱。拡大中だけキーボードで英大文字・数字を入力できる
//左の欄から順に入力し、BackSpaceで1文字消す。Enterまたは確認ボタンで答え合わせをする
public class Mystery3AnswerBoxDisplay : MonoBehaviour, IResetInterface
{
    public static Mystery3AnswerBoxDisplay answerBoxDisplayInstance;

    const string EmptyChar = "_";

    [SerializeField] TextMeshPro[] answerTexts = new TextMeshPro[Mystery3Manager.AnswerLength]; //左から順の入力欄
    [SerializeField] TextMeshPro questionText; //問題（座標）
    [SerializeField] Camera zoomCamera;        //回答の箱の拡大カメラ
    [SerializeField] GameObject inputGuide;    //入力中だけ表示する操作説明（BackSpaceで消せる など）

    [SerializeField] Color inputColor = Color.black;
    [SerializeField] Color emptyColor = new Color(0.5f, 0.5f, 0.5f, 1f);

    readonly char[] inputChars = new char[Mystery3Manager.AnswerLength];
    int inputCount;
    bool isSolved;
    bool isInputting;

    private void Awake()
    {
        if (answerBoxDisplayInstance is null)
        {
            answerBoxDisplayInstance = this;
        }
    }

    void Update()
    {
        bool canInput = zoomCamera.gameObject.activeInHierarchy && !isSolved;
        if (canInput != isInputting)
        {
            SetInputting(canInput);
        }

        if (!canInput)
        {
            return;
        }

        foreach (char c in Input.inputString)
        {
            if (c == '\b')
            {
                DeleteChar();
            }
            else if (c == '\n' || c == '\r')
            {
                Verify();
            }
            else
            {
                AddChar(char.ToUpperInvariant(c));
            }
        }
    }

    //入力中は操作説明を表示し、IMEを切って半角英数字を直接受け取る
    private void SetInputting(bool inputting)
    {
        isInputting = inputting;
        inputGuide.SetActive(inputting);
        Input.imeCompositionMode = inputting ? IMECompositionMode.Off : IMECompositionMode.Auto;
    }

    //英大文字・数字だけを左の欄から順に入れる
    private void AddChar(char c)
    {
        bool isValid = (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9');
        if (!isValid || inputCount >= Mystery3Manager.AnswerLength)
        {
            return;
        }

        inputChars[inputCount] = c;
        inputCount++;
        RefreshDisplay();
    }

    //最後に入力した1文字を消す
    private void DeleteChar()
    {
        if (inputCount == 0)
        {
            return;
        }

        inputCount--;
        RefreshDisplay();
    }

    //答え合わせ（正解なら箱のふたを開けて、それ以降は入力できなくする）
    public void Verify()
    {
        if (isSolved || inputCount < Mystery3Manager.AnswerLength)
        {
            return;
        }

        string userInput = new string(inputChars, 0, inputCount);
        if (Mystery3Manager.passwordInstance.Mystery3PasswordComparison(userInput))
        {
            Debug.Log("Mystery3のパスワードを解除しました");
            isSolved = true;
            Mystery3BoxLidStateManagement.boxLidStateManagementInstance.OpenLid();
        }
    }

    private void RefreshDisplay()
    {
        for (int i = 0; i < answerTexts.Length; i++)
        {
            bool filled = i < inputCount;
            answerTexts[i].text = filled ? inputChars[i].ToString() : EmptyChar;
            answerTexts[i].color = filled ? inputColor : emptyColor;
        }
    }

    public void InitialzedObject()
    {
        inputCount = 0;
        isSolved = false;
        SetInputting(false);
        RefreshDisplay();
        questionText.text = Mystery3Manager.passwordInstance.GetQuestionText();
    }
}
