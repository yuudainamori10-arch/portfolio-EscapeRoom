using System;
using UnityEngine;

public class InitializationAll : MonoBehaviour
{
    public static InitializationAll initializeInstance;

    private void Awake()
    {
        if (initializeInstance is null)
        {
            initializeInstance = this;
        }
    }

    //ゲームを初期化する
    public bool InitializeGame()
    {
        Debug.Log("Initialized game settings");
        try
        {
            //プレイヤーの位置を初期位置にリスポーン
            PlayerController.playerControllerInstance.InitialzedObject();

            //ゲーム内のアイテムをすべて表示する
            ClickObj.InitializeAllItems();

            //部屋の電気をつける
            RoomLightController.roomLightInstance.InitialzedObject();

            //アイテムスロットの初期化
            ItemSlotSetting.itemSlotInstance.InitialzedObject();

            //トイレのドアを閉じる
            RestRoomDoorOpen.openInstance.InitialzedObject();

            //脱出口を閉じる
            DoorOpen.doorOpenInstance.InitialzedObject();

            //鍵穴をロック状態に戻す
            UnlockObj.unlockInstance.InitialzedObject();

            //タイマーの初期化
            TimerAction.timerInstance.InitialzedObject();

            //脱出用のカギをしまった箱の暗証番号作成
            Mystery1Manager.passwordInstance.InitialzedObject();

            //メモと入力欄の色・メモの割り当てを決め、メモを配置する（パスワード作成後に呼ぶ）
            MemoManager.memoInstance.InitialzedObject();

            //引き出しの初期化
            DrawerOpen.drawerOpenInstance.InitialzedObject();

            //鍵の入った箱のふたを閉める
            Mystery2BoxLidStateManagement.boxLidStateManagementInstance.InitialzedObject();
            
            //Mystery1の設定を初期化
            Mystery1ZoomCamera.zoomCameraInstance.InitialzedObject();

            //Mystery2の設定を初期化
            Mystery2ZoomCamera.zoomCameraInstance.InitialzedObject();

            //脱出用のカギをしまった箱のダイヤルを初期化
            EscapeKeyBoxDisplay.keyBoxDisplayInstance.InitialzedObject();

            //Mystery2：2つの時計の時刻・左右配置とメモボックスの暗証番号を作成（針の設定より先に呼ぶ）
            Mystery2Manager.passwordInstance.InitialzedObject();

            //Mystery2：左右の壁掛け時計の針を時刻・色に合わせる
            WallClockSettings.InitializeAllClocks();

            //Mystery2：メモボックスのダイヤルを初期化
            Mystery2MemoBoxDisplay.keyBoxDisplayInstance.InitialzedObject();

            //Mystery2：壁掛け時計の拡大表示を初期化
            WallClockStateManagement.wallClockZoomInstance.InitialzedObject();

            //Mystery3：ずらす方向・量と問題（座標）・パスワードを作成（ヒントと回答の箱より先に呼ぶ）
            Mystery3Manager.passwordInstance.InitialzedObject();

            //Mystery3：ヒント1・ヒント2の文字を表示する
            Mystery3HintDisplay.InitializeAllHints();

            //Mystery3：回答の箱の入力欄・問題文を初期化する
            Mystery3AnswerBoxDisplay.answerBoxDisplayInstance.InitialzedObject();

            //Mystery3：回答の箱のふたを閉める
            Mystery3BoxLidStateManagement.boxLidStateManagementInstance.InitialzedObject();

            //Mystery3：ヒント・回答の箱の拡大表示を初期化する
            Mystery3ZoomCamera.InitializeAllZoomPoints();

            //Mystery3：回答の箱をしまった戸棚（流し台の下）の扉を閉める
            CabinetDoorOpen.InitializeAllDoors();

            //Mystery4：洗面台の鏡・ドアの鏡の拡大表示を初期化する（背中の紙はMemoManagerが貼り直す）
            Mystery4ZoomCamera.InitializeAllZoomPoints();

            //Mystery5：光のパズルのお題とメモの回転を作成（メモと入力マスより先に呼ぶ）
            Mystery5Manager.passwordInstance.InitialzedObject();

            //Mystery5：お題のメモにマスと方角を表示する
            Mystery5MemoDisplay.memoDisplayInstance.InitialzedObject();

            //Mystery5：箱の上の入力マスをすべて消灯に戻す
            Mystery5LightGrid.lightGridInstance.InitialzedObject();

            //Mystery5：箱のふたを閉める（中のメモはMemoManagerが配置し直す）
            Mystery5BoxLidStateManagement.boxLidStateManagementInstance.InitialzedObject();

            return true;
        }
        catch(Exception ex)
        {
            Debug.Log("Failed to Initialize game settings");
            Debug.LogException(ex);

            return false;
        }
    }

    
}
