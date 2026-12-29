using System;
using UnityEngine;

[CreateAssetMenu(fileName = "WaveHandlerRes", menuName = "Scriptable Objects/WaveHandlerRes")]
public class WaveHandlerRes : ScriptableObject
{
    
    public event Action SubstractEnemyCountEvent;
    public void SubstractEnemyCount()
    {
        SubstractEnemyCountEvent.Invoke();
    }
    
}
