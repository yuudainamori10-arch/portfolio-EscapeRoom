using UnityEngine;

public class ItemSlotSetting : MonoBehaviour, IResetInterface
{
    public static ItemSlotSetting itemSlotInstance;
    [SerializeField] SlotDisplaySettings[] slots;
    [SerializeField] SlotDisplaySettings selectedSlot = null;

    private void Awake()
    {
        if (itemSlotInstance is null)
        {
            itemSlotInstance = this;

            slots = GetComponentsInChildren<SlotDisplaySettings>();
        }
    }

    //アイテムスロットの左側から空いていていた場合にアイテムをセット
    //空きがなくセットできなかった場合はfalseを返す
    public bool SetItem(ItemData item)
    {
        foreach(var slot in slots)
        {
            if (slot.IsEmpty())
            {
                slot.SetItem(item);
                return true;
            }
        }
        return false;
    }

    //プレイヤーが選択しているアイテムスロットを画面表示する
    public void OnSelectSlot(int position)
    {
        Debug.Log("スロットの場所:" + position);
        SlotDisplaySettings previousSlot = selectedSlot;
        selectedSlot = null;

        foreach (var slot in slots)
        {
            slot.HideBgPanel();
        }

        if (slots[position].OnSelected())
        {
            selectedSlot = slots[position];
            CombineItems(previousSlot, selectedSlot);
        }
    }

    //続けて選択した2つのアイテムが電池とリモコンなら、合成して電池入りリモコンにする
    private void CombineItems(SlotDisplaySettings first, SlotDisplaySettings second)
    {
        //拡大中は、謎の回答の数字入力で意図せず合成されないようにする
        if (first == null || first == second || ZoomState.IsZooming)
        {
            return;
        }

        ItemData.Type? firstType = first.GetItemData()?.type;
        ItemData.Type? secondType = second.GetItemData()?.type;
        bool canCombine =
            (firstType == ItemData.Type.Battery && secondType == ItemData.Type.LightRemote) ||
            (firstType == ItemData.Type.LightRemote && secondType == ItemData.Type.Battery);

        if (!canCombine)
        {
            return;
        }

        //後から選んだスロットに入れる（選択中のままになるので、すぐに使える）
        first.EraseItem();
        second.SetItem(ItemGenerator.generatorInstance.SpawnItem(ItemData.Type.LightRemoteWithBattery));
    }

    //プレイヤーが現在選択しているスロットのアイテムを返す
    public ItemData GetSelectedSlot()
    {
        if (selectedSlot != null)
        {
            return selectedSlot.GetItemData();
        }
        return null;
    }

    public void InitialzedObject()
    {
        selectedSlot = null;
        foreach (var slot in slots)
        {
            slot.HideBgPanel();
            slot.EraseItem();
        }
    }
}
