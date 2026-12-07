using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

//クリックで開け閉めできる戸棚の扉（扉のオブジェクトにアタッチする。ピボットが蝶番側にあること）
//FPSControllerの画面中央クリック（pointerDown）で開閉する。クリック判定用のColliderを同じオブジェクトに付ける
public class CabinetDoorOpen : MonoBehaviour, IPointerDownHandler, IResetInterface
{
    //シーン上のすべての扉（Awakeで登録）
    static readonly List<CabinetDoorOpen> doors = new List<CabinetDoorOpen>();

    [SerializeField] float openAngle = 100f; //開いたときのY軸の回転量（扉ごとに開く向きに合わせて符号を指定）
    [SerializeField] float duration = 0.4f;  //開閉にかかる秒数

    Quaternion closedRotation;
    bool isOpen;
    Coroutine moving;

    public bool IsOpen => isOpen;

    private void Awake()
    {
        if (!doors.Contains(this))
        {
            doors.Add(this);
        }
        closedRotation = transform.localRotation;
    }

    private void OnDestroy()
    {
        doors.Remove(this);
    }

    //すべての扉を閉じた状態に戻す
    public static void InitializeAllDoors()
    {
        if (doors.Count == 0)
        {
            throw new System.InvalidOperationException("CabinetDoorOpenがシーンに見つかりません");
        }

        foreach (CabinetDoorOpen door in doors)
        {
            door.InitialzedObject();
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        isOpen = !isOpen;

        if (moving != null)
        {
            StopCoroutine(moving);
        }
        moving = StartCoroutine(RotateDoor(isOpen ? closedRotation * Quaternion.Euler(0f, openAngle, 0f) : closedRotation));
    }

    private IEnumerator RotateDoor(Quaternion target)
    {
        Quaternion start = transform.localRotation;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            transform.localRotation = Quaternion.Slerp(start, target, Mathf.Clamp01(elapsed / duration));
            yield return null;
        }

        transform.localRotation = target;
        moving = null;
    }

    public void InitialzedObject()
    {
        if (moving != null)
        {
            StopCoroutine(moving);
            moving = null;
        }
        isOpen = false;
        transform.localRotation = closedRotation;
    }
}
