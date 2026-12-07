using System.Text;
using UnityEngine;

//Mystery3：座標 → 平仮名 → アルファベット（大文字）・数字 の暗号を管理する
//変換ルール
//  1. 座標「XY」は X段目（1～4）のY番目（0始まり）のキーを表す
//  2. キーボードのかな入力でそのキーに割り当てられた平仮名に変換する
//  3. 平仮名をキー（英数字）に戻し、同じ段の中で左右にずらす（端まで行ったら反対側へ戻る）
public class Mystery3Manager : MonoBehaviour, IResetInterface
{
    public static Mystery3Manager passwordInstance;

    public const int AnswerLength = 4;
    const int MaxGenerateAttempts = 200;

    //キーボードの各段（左端→右端）
    //1段目：座標10～19 / 2段目：20～29 / 3段目：30～38 / 4段目：40～46
    static readonly string[] KeyRows =
    {
        "1234567890",
        "QWERTYUIOP",
        "ASDFGHJKL",
        "ZXCVBNM"
    };

    //かな入力で各キーに割り当てられている平仮名（KeyRowsと同じ並び）
    static readonly string[] KanaRows =
    {
        "ぬふあうえおやゆよわ",
        "たていすかんなにらせ",
        "ちとしはきくけのり",
        "つさそひこみも"
    };

    //ヒントに使う座標（ヒント1は固定、ヒント2はこの平仮名をずらした結果を表示）
    static readonly int[] HintCoordinates = { 10, 46 };

    //すべての乱数でNGワードに当たった場合に使う問題（各段を1回ずつ使う）
    static readonly int[][] FallbackQuestions =
    {
        new[] { 22, 41, 15, 33 },
        new[] { 34, 12, 43, 27 },
        new[] { 18, 36, 24, 42 }
    };

    public enum ShiftDirection
    {
        Left,
        Right
    }

    //不適切な単語のリスト（Inspectorで編集できる）
    [SerializeField] Mystery3NgWordList ngWordList;

    public ShiftDirection Direction { get; private set; }
    public int ShiftAmount { get; private set; }

    int[] questionCoordinates = new int[AnswerLength];
    string correctPassword = string.Empty;

    private void Awake()
    {
        if (passwordInstance is null)
        {
            passwordInstance = this;
        }
    }

    //ゲームを開始するたびに、ずらす方向・量と問題（座標4つ）を作り直す
    public void InitialzedObject()
    {
        Direction = Random.Range(0, 2) == 0 ? ShiftDirection.Left : ShiftDirection.Right;
        ShiftAmount = Random.Range(1, 4); //1～3

        bool created = false;
        for (int i = 0; i < MaxGenerateAttempts; i++)
        {
            if (TrySetQuestion(CreateRandomQuestion()))
            {
                created = true;
                break;
            }
        }

        if (!created)
        {
            created = TrySetFallbackQuestion();
        }

        Debug.Log("Mystery3 問題：" + GetQuestionText()
            + " / かな：" + ToKanaString(questionCoordinates)
            + " / " + (Direction == ShiftDirection.Right ? "右" : "左") + "に" + ShiftAmount + "つずらす"
            + " / パスワード：" + correctPassword);
    }

    //4段すべてを1回ずつ使い、何文字目にどの段を使うかと段の中の位置をランダムに決める
    private int[] CreateRandomQuestion()
    {
        int[] rows = { 0, 1, 2, 3 };
        for (int i = rows.Length - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (rows[i], rows[j]) = (rows[j], rows[i]);
        }

        int[] coordinates = new int[AnswerLength];
        for (int i = 0; i < AnswerLength; i++)
        {
            int row = rows[i];
            int column = Random.Range(0, KeyRows[row].Length);
            coordinates[i] = ToCoordinate(row, column);
        }
        return coordinates;
    }

    //NGワードを含まなければ問題として採用する
    private bool TrySetQuestion(int[] coordinates)
    {
        if (ContainsNgWord(coordinates))
        {
            return false;
        }

        questionCoordinates = coordinates;
        correctPassword = ToShiftedKeyString(coordinates);
        return true;
    }

    private bool TrySetFallbackQuestion()
    {
        foreach (int[] question in FallbackQuestions)
        {
            if (TrySetQuestion(question))
            {
                return true;
            }
        }

        //ここに来るのはNGワードリストに予備の問題まで含まれている場合のみ
        Debug.LogWarning("Mystery3：NGワードを含まない問題を作れなかったため、予備の問題をそのまま使います");
        questionCoordinates = FallbackQuestions[0];
        correctPassword = ToShiftedKeyString(questionCoordinates);
        return false;
    }

    //プレイヤーが途中で書き出す文字列（平仮名・ずらす前のキー・ずらした後のキー）をすべて確認する
    private bool ContainsNgWord(int[] coordinates)
    {
        if (ngWordList == null)
        {
            return false;
        }

        return ngWordList.ContainsHiraganaNgWord(ToKanaString(coordinates))
            || ngWordList.ContainsAlphabetNgWord(ToKeyString(coordinates))
            || ngWordList.ContainsAlphabetNgWord(ToShiftedKeyString(coordinates));
    }

    //パスワードを比較する
    public bool Mystery3PasswordComparison(string userInputPassword)
    {
        return correctPassword == userInputPassword;
    }

    //回答の箱に表示する問題文（例：「23 41 15 30」）
    public string GetQuestionText()
    {
        StringBuilder sb = new StringBuilder();
        for (int i = 0; i < questionCoordinates.Length; i++)
        {
            if (i > 0)
            {
                sb.Append(' ');
            }
            sb.Append(questionCoordinates[i]);
        }
        return sb.ToString();
    }

    //ヒント1（固定）：座標 → 平仮名
    public string GetFirstHintText()
    {
        StringBuilder sb = new StringBuilder();
        foreach (int coordinate in HintCoordinates)
        {
            sb.Append(coordinate).Append(" = ").Append(ToKana(coordinate)).Append('\n');
        }
        return sb.ToString().TrimEnd();
    }

    //ヒント2：ずらす方向の矢印と、平仮名 → ずらした後の英数字
    public string GetSecondHintText()
    {
        StringBuilder sb = new StringBuilder();
        sb.Append(Direction == ShiftDirection.Right ? "→" : "←").Append('\n');
        foreach (int coordinate in HintCoordinates)
        {
            sb.Append(ToKana(coordinate)).Append(" = ").Append(ToShiftedKey(coordinate)).Append('\n');
        }
        return sb.ToString().TrimEnd();
    }

    private static int ToCoordinate(int row, int column)
    {
        return (row + 1) * 10 + column;
    }

    private static void SplitCoordinate(int coordinate, out int row, out int column)
    {
        row = coordinate / 10 - 1;
        column = coordinate % 10;
    }

    private static char ToKana(int coordinate)
    {
        SplitCoordinate(coordinate, out int row, out int column);
        return KanaRows[row][column];
    }

    private static char ToKey(int coordinate)
    {
        SplitCoordinate(coordinate, out int row, out int column);
        return KeyRows[row][column];
    }

    //同じ段の中でずらす。端を越えたら反対側へ戻る
    private char ToShiftedKey(int coordinate)
    {
        SplitCoordinate(coordinate, out int row, out int column);
        int length = KeyRows[row].Length;
        int offset = Direction == ShiftDirection.Right ? ShiftAmount : -ShiftAmount;
        int shiftedColumn = ((column + offset) % length + length) % length;
        return KeyRows[row][shiftedColumn];
    }

    private static string ToKanaString(int[] coordinates)
    {
        StringBuilder sb = new StringBuilder();
        foreach (int coordinate in coordinates)
        {
            sb.Append(ToKana(coordinate));
        }
        return sb.ToString();
    }

    private static string ToKeyString(int[] coordinates)
    {
        StringBuilder sb = new StringBuilder();
        foreach (int coordinate in coordinates)
        {
            sb.Append(ToKey(coordinate));
        }
        return sb.ToString();
    }

    private string ToShiftedKeyString(int[] coordinates)
    {
        StringBuilder sb = new StringBuilder();
        foreach (int coordinate in coordinates)
        {
            sb.Append(ToShiftedKey(coordinate));
        }
        return sb.ToString();
    }
}
