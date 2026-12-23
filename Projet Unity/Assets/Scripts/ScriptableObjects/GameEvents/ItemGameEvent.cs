using UnityEngine;
using System;

[CreateAssetMenu(fileName = "ItemGameEvent", menuName = "Scriptable Objects/ItemGameEvent")]
public class ItemGameEvent : ScriptableObject
{
    public event Action<IItem> gameEvent;

    public void CallEvent(IItem pItem)
    {
        gameEvent?.Invoke(pItem);
    }
}
