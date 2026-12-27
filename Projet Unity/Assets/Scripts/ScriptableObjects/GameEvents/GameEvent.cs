using UnityEngine;
using System;

[CreateAssetMenu(fileName = "GameEvent", menuName = "Scriptable Objects/GameEvent")]
public class GameEvent : ScriptableObject
{
    public event Action gameEvent;

    public void CallEvent()
    {
        gameEvent?.Invoke();
    }

}
