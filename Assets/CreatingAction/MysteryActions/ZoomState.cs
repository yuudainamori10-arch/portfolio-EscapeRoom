using UnityEngine;

//拡大表示中かどうかを全謎で共有する
//拡大中はプレイヤーが感知範囲内にいても「拡大する」ボタンを表示しない（Mystery1/2DisplayZoomButtonで参照）
public static class ZoomState
{
    static bool isZooming;
    static int changedFrame = -1;

    public static bool IsZooming
    {
        get { return isZooming; }
        set
        {
            if (isZooming != value)
            {
                changedFrame = Time.frameCount;
            }
            isZooming = value;
        }
    }

    //このフレームで拡大の開始・終了が起きたか
    //拡大を終了したクリックで、同じフレームにFPSControllerが画面中央の「拡大する」ボタンを押し直して
    //また拡大してしまう（逆に、拡大したクリックで拡大画面の中央を押してしまう）ため、
    //クリック処理ではこれがtrueのときクリックを無視する
    public static bool ChangedThisFrame
    {
        get { return changedFrame == Time.frameCount; }
    }
}
