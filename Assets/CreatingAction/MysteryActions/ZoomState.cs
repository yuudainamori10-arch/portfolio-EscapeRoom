//拡大表示中かどうかを全謎で共有する
//拡大中はプレイヤーが感知範囲内にいても「拡大する」ボタンを表示しない（Mystery1/2DisplayZoomButtonで参照）
public static class ZoomState
{
    public static bool IsZooming { get; set; }
}
