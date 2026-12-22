using System.Collections.Generic;
using UnityEngine;

//クリックするとアイテムスロットに入るアイテム（鍵・電池・リモコン）
public class ClickObj : MonoBehaviour, IResetInterface
{
    //シーンにあるすべてのアイテム（ゲームの初期化時にまとめて元に戻す）
    static readonly List<ClickObj> clickObjs = new List<ClickObj>();
    [SerializeField] ItemData.Type itemType;
    ItemData item;

    public void Start()
    {
        //itemTypeに応じてitemを作成する
        item = ItemGenerator.generatorInstance.SpawnItem(itemType);
    }

    private void Awake()
    {
        clickObjs.Add(this);
    }

    private void OnDestroy()
    {
        clickObjs.Remove(this);
    }

    public void OnClickObj()
    {
        //アイテムスロットがいっぱいのときは拾わない（拾うとアイテムが消えてしまうため）
        if (!gameObject.activeSelf || !ItemSlotSetting.itemSlotInstance.SetItem(item))
        {
            return;
        }
        gameObject.SetActive(false);
    }

    //すべてのアイテムを元の場所に表示する
    public static void InitializeAllItems()
    {
        foreach (ClickObj clickObj in clickObjs)
        {
            clickObj.InitialzedObject();
        }
    }

    public void InitialzedObject()
    {
        gameObject.SetActive(true);

        // アイテムを生成
        item = ItemGenerator.generatorInstance.SpawnItem(itemType);
    }
}
