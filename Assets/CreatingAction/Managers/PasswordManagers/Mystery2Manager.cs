using UnityEngine;

public class Mystery2Manager : MonoBehaviour, IResetInterface
{
    string correctPassword = string.Empty;
    public static Mystery2Manager passwordInstance;

    const float HourHandDegreesPerMinute = 0.5f; //短針は1分で0.5度進む
    const float MinuteHandDegreesPerMinute = 6f; //長針は1分で6度進む

    //短針をパスワードに使う時計の「分」の上限
    //短針は分に合わせて進むため、分が大きいと次の数字に近づき、どの数字を指しているか分かりにくくなる
    const int MaxMinuteForHourReading = 20;

    //パスワードに使う針（＝色を付ける針）。ゲームを始めるたびに時計ごとにランダムで決める
    //（短針＋短針、短針＋長針、長針＋短針、長針＋長針の4通り）
    //色を付ける針とパスワードに使う針は、必ずこの値から決める（食い違わないようにするため）
    Hand yellowPasswordHand;
    Hand greenPasswordHand;

    //壁掛け時計の配置（左右）
    public enum ClockSide
    {
        Left,
        Right
    }

    //針の色
    public enum HandColor
    {
        Yellow,
        Green
    }

    //時計の針
    public enum Hand
    {
        Hour,  //短針
        Minute //長針
    }

    //時計1つ分の表示情報（針の角度は12時の位置を0度とした時計回りの角度）
    public struct ClockTime
    {
        public float HourHandAngle;
        public float MinuteHandAngle;
        public HandColor Color;  //色の付いた針の色
        public Hand ColoredHand; //色を付ける針（この針が指す数字がパスワードになる）
    }

    ClockTime yellowClock;
    ClockTime greenClock;

    //trueなら黄色の針の時計が左、緑の針の時計が右
    public bool IsYellowLeft { get; private set; }

    private void Awake()
    {
        if (passwordInstance is null)
        {
            passwordInstance = this;
        }
    }

    //ゲームを開始するたびに2つの時計の時刻と左右の配置をランダムに決め、パスワードを作る
    //パスワード＝黄色の針が指す数字2桁 ＋ 緑の針が指す数字2桁
    //（短針なら「時」、長針なら「分」。色の付いた針の数字がそのままパスワードになる）
    public void InitialzedObject()
    {
        int yellowHour;
        int yellowMinute;
        int greenHour;
        int greenMinute;

        yellowPasswordHand = RandomHand();
        greenPasswordHand = RandomHand();

        yellowClock = CreateRandomClock(HandColor.Yellow, yellowPasswordHand, out yellowHour, out yellowMinute);
        greenClock = CreateRandomClock(HandColor.Green, greenPasswordHand, out greenHour, out greenMinute);

        IsYellowLeft = Random.Range(0, 2) == 0;

        correctPassword = ReadHand(yellowPasswordHand, yellowHour, yellowMinute)
            + ReadHand(greenPasswordHand, greenHour, greenMinute);
        Debug.Log("Mystery2 黄色の時計 " + yellowHour.ToString("00") + ":" + yellowMinute.ToString("00")
            + " / 緑の時計 " + greenHour.ToString("00") + ":" + greenMinute.ToString("00")
            + " / 黄色は" + (IsYellowLeft ? "左" : "右")
            + " / 色の付いた針：黄=" + HandName(yellowPasswordHand) + "、緑=" + HandName(greenPasswordHand));
        Debug.Log("Mystery2メモボックスのパスワード：" + correctPassword);
    }

    //時刻をランダムに決める。時は文字盤の数字と同じ1～12（0時は文字盤では12を指すため12とする）
    //coloredHandが短針なら、短針が次の数字に近づきすぎないよう分を0～MaxMinuteForHourReadingにする
    private ClockTime CreateRandomClock(HandColor color, Hand coloredHand, out int hour, out int minute)
    {
        hour = Random.Range(1, 13); //1～12
        int maxMinute = coloredHand == Hand.Hour ? MaxMinuteForHourReading : 59;
        minute = Random.Range(0, maxMinute + 1);

        //12時を0として、12時0分からの経過分
        int totalMinutes = (hour % 12) * 60 + minute;

        ClockTime clock = new ClockTime();
        //短針は分に合わせて少しずつ進める（例：5:30なら5と6の中間を指す）
        clock.HourHandAngle = totalMinutes * HourHandDegreesPerMinute;
        clock.MinuteHandAngle = minute * MinuteHandDegreesPerMinute;
        clock.Color = color;
        clock.ColoredHand = coloredHand;
        return clock;
    }

    private static Hand RandomHand()
    {
        return Random.Range(0, 2) == 0 ? Hand.Hour : Hand.Minute;
    }

    private static string HandName(Hand hand)
    {
        return hand == Hand.Hour ? "短針" : "長針";
    }

    //指定した針が指す数字を2桁の文字列にする（短針なら時の01～12、長針なら分の00～59）
    private static string ReadHand(Hand hand, int hour, int minute)
    {
        return (hand == Hand.Hour ? hour : minute).ToString("00");
    }

    //指定した位置（左右）の時計に表示する時刻と、色を付ける針・色を返す
    public ClockTime GetClockTime(ClockSide side)
    {
        bool yellowSide = (side == ClockSide.Left) == IsYellowLeft;
        return yellowSide ? yellowClock : greenClock;
    }

    //パスワードを比較する
    public bool Mystery2PasswordCompatison(string userInputPassword)
    {
        return correctPassword == userInputPassword;
    }
}
