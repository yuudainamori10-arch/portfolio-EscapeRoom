using UnityEngine;

//Mystery3の問題を作るときに避ける単語のリスト（下ネタ・差別用語・暴言など）
//問題の文字列に部分一致で含まれていたら、その問題は使わずに作り直す
//単語の追加・削除はInspectorから行う
[CreateAssetMenu(fileName = "Mystery3NgWordList", menuName = "EscapeRoom/Mystery3 NG Word List")]
public class Mystery3NgWordList : ScriptableObject
{
    //平仮名で判定する単語（座標 → 平仮名に変換したとき）
    [SerializeField]
    string[] hiraganaWords =
    {
        "しね", "しに", "ころす", "ころせ", "きえろ",
        "くそ", "うんこ", "うんち", "けつ", "しり",
        "ちんこ", "ちんちん", "ちんぽ", "まんこ", "おなに", "せくす", "えろ", "やりまん", "やりちん", "ちかん", "れいぷ",
        "きもい", "きも", "かす", "くず", "あほ", "ばか", "ぶす", "でぶ", "はげ", "ちび",
        "えた", "ひにん", "しな", "ちょん", "めくら", "つんぼ", "おし", "かたわ", "きちがい"
    };

    //英数字で判定する単語（平仮名 → キーに変換したとき・ずらした後の回答）
    [SerializeField]
    string[] alphabetWords =
    {
        "SEX", "SEXY", "ASS", "ANAL", "ANUS", "BOOB", "BUTT", "TIT", "CUM", "COCK", "DICK", "PORN", "XXX", "SLUT", "HOE", "RAPE",
        "FUCK", "FUK", "FCK", "SHIT", "CRAP", "PISS", "POO", "POOP", "FART", "SUCK", "SUX", "WTF", "STFU",
        "DIE", "DEAD", "KILL", "KYS", "HATE", "DUMB",
        "NAZI", "KKK", "NIG", "FAG", "JAP", "CHINK", "GOOK", "SPIC"
    };

    public bool ContainsHiraganaNgWord(string text)
    {
        return ContainsAny(text, hiraganaWords);
    }

    public bool ContainsAlphabetNgWord(string text)
    {
        return ContainsAny(text.ToUpperInvariant(), alphabetWords);
    }

    private static bool ContainsAny(string text, string[] words)
    {
        if (words == null)
        {
            return false;
        }

        foreach (string word in words)
        {
            if (!string.IsNullOrEmpty(word) && text.Contains(word))
            {
                return true;
            }
        }
        return false;
    }
}
