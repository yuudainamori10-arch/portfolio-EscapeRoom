using System.Collections.Generic;
using UnityEngine;

//Mystery5：4×4マスの光の謎（押したマスと上下左右のマスの点灯・消灯が入れ替わる）のお題を管理する
//お題はすべて消灯の状態から2～3マスを押して作るため、必ず解ける
//押すマス同士は離して選び、十字（押したマスと上下左右）が重なったり接したりしないようにする
//（重なると点灯が打ち消され、お題からどこを押したか読み取れず難しくなりすぎるため）
//お題のメモはゲーム開始ごとに0°・90°・180°・270°のいずれかに回転して表示する（東西南北も一緒に回る）
public class Mystery5Manager : MonoBehaviour, IResetInterface
{
    public static Mystery5Manager passwordInstance;

    public const int Size = 4;
    const int MinPressCount = 2;
    const int MaxPressCount = 3;

    //押すマス同士の最小距離（縦と横のマス数の合計）
    //2以下だと十字が重なり、3だと十字同士が接して形が読み取りにくいため、4以上離す
    const int MinPressDistance = 4;
    const int MaxCreateAttempts = 100;

    //時計回りの順（北・東・南・西）
    static readonly string[] Directions = { "北", "東", "南", "西" };

    //お題（北を上にしたときの並び。[行, 列]、行0が北側、列0が西側）
    readonly bool[,] target = new bool[Size, Size];

    //お題のメモを時計回りに何回90°回転させるか（0～3）
    public int RotationQuarterTurns { get; private set; }

    private void Awake()
    {
        if (passwordInstance is null)
        {
            passwordInstance = this;
        }
    }

    //ゲームを開始するたびに、お題とメモの回転を作り直す
    public void InitialzedObject()
    {
        do
        {
            CreateTarget();
        } while (CountLit(target) == 0);

        RotationQuarterTurns = Random.Range(0, 4);

        Debug.Log("Mystery5 お題（北が上）：\n" + ToDebugString(target)
            + "\nメモの回転：" + RotationQuarterTurns * 90 + "°");
    }

    //すべて消灯の状態から、互いに離れた2～3マスを押してお題を作る
    private void CreateTarget()
    {
        Clear(target);

        int pressCount = Random.Range(MinPressCount, MaxPressCount + 1);
        List<int> pressCells = PickSeparatedCells(pressCount);
        foreach (int cell in pressCells)
        {
            Press(target, cell / Size, cell % Size);
        }
    }

    //互いにMinPressDistance以上離れたマスをcount個選ぶ
    //マスをランダムな順に並べ、離れているものから順に選ぶ。足りなければ並べ直してやり直す
    //（4×4では3個まで必ず選べる並びがあるが、念のため最後に選べた分だけで作る）
    private static List<int> PickSeparatedCells(int count)
    {
        List<int> best = new List<int>();
        for (int attempt = 0; attempt < MaxCreateAttempts; attempt++)
        {
            List<int> cells = new List<int>();
            for (int i = 0; i < Size * Size; i++)
            {
                cells.Add(i);
            }

            //シャッフル
            for (int i = cells.Count - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);
                int tmp = cells[i];
                cells[i] = cells[j];
                cells[j] = tmp;
            }

            List<int> picked = new List<int>();
            foreach (int cell in cells)
            {
                if (IsFarFromAll(cell, picked))
                {
                    picked.Add(cell);
                    if (picked.Count == count)
                    {
                        return picked;
                    }
                }
            }

            if (picked.Count > best.Count)
            {
                best = picked;
            }
        }
        return best;
    }

    private static bool IsFarFromAll(int cell, List<int> picked)
    {
        foreach (int other in picked)
        {
            int distance = Mathf.Abs(cell / Size - other / Size) + Mathf.Abs(cell % Size - other % Size);
            if (distance < MinPressDistance)
            {
                return false;
            }
        }
        return true;
    }

    //押したマスとその上下左右のマスの状態を反転する
    public static void Press(bool[,] cells, int row, int column)
    {
        Toggle(cells, row, column);
        Toggle(cells, row - 1, column);
        Toggle(cells, row + 1, column);
        Toggle(cells, row, column - 1);
        Toggle(cells, row, column + 1);
    }

    private static void Toggle(bool[,] cells, int row, int column)
    {
        if (row < 0 || row >= Size || column < 0 || column >= Size)
        {
            return;
        }
        cells[row, column] = !cells[row, column];
    }

    public static void Clear(bool[,] cells)
    {
        for (int r = 0; r < Size; r++)
        {
            for (int c = 0; c < Size; c++)
            {
                cells[r, c] = false;
            }
        }
    }

    private static int CountLit(bool[,] cells)
    {
        int count = 0;
        foreach (bool lit in cells)
        {
            if (lit)
            {
                count++;
            }
        }
        return count;
    }

    //入力マス（北が上）の状態がお題と一致しているか
    public bool IsMatch(bool[,] cells)
    {
        for (int r = 0; r < Size; r++)
        {
            for (int c = 0; c < Size; c++)
            {
                if (cells[r, c] != target[r, c])
                {
                    return false;
                }
            }
        }
        return true;
    }

    //メモの見た目の位置（行0が上、列0が左）に表示するマスの状態
    //メモはお題を時計回りにRotationQuarterTurns回、90°回転させたもの
    public bool IsMemoCellLit(int row, int column)
    {
        int r = row;
        int c = column;
        //時計回りに90°回転した図の(r, c)は、元の図の(Size-1-c, r)
        for (int i = 0; i < RotationQuarterTurns; i++)
        {
            int originalRow = Size - 1 - c;
            int originalColumn = r;
            r = originalRow;
            c = originalColumn;
        }
        return target[r, c];
    }

    //メモの上・右・下・左に書く方角（北の反対は南、北の右は東になるよう、図と一緒に回転させる）
    public string GetMemoTopLabel()    { return GetMemoLabel(0); }
    public string GetMemoRightLabel()  { return GetMemoLabel(1); }
    public string GetMemoBottomLabel() { return GetMemoLabel(2); }
    public string GetMemoLeftLabel()   { return GetMemoLabel(3); }

    //side：0=上、1=右、2=下、3=左（時計回り）
    private string GetMemoLabel(int side)
    {
        int index = ((side - RotationQuarterTurns) % 4 + 4) % 4;
        return Directions[index];
    }

    private static string ToDebugString(bool[,] cells)
    {
        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        for (int r = 0; r < Size; r++)
        {
            for (int c = 0; c < Size; c++)
            {
                sb.Append(cells[r, c] ? '■' : '□');
            }
            if (r < Size - 1)
            {
                sb.Append('\n');
            }
        }
        return sb.ToString();
    }
}
