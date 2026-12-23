using UnityEngine;
using System;

[CreateAssetMenu(fileName = "IntGameEvent", menuName = "Scriptable Objects/IntGameEvent")]
public class IntGameEvent : ScriptableObject
{
    public event Action<int> gameEvent;

    public void CallEvent(int pInt)
    {
        gameEvent?.Invoke(pInt);
    }
}
