using System;
using UnityEngine;

[CreateAssetMenu(fileName = "WaveHandlerRes", menuName = "Scriptable Objects/WaveHandlerRes")]
public class WaveHandlerRes : ScriptableObject
{
    public int CurrentWave{get; private set;}
    public event Action<int> SetWaveNumberEvent;
    public void SetWaveNumber(int nWave)
    {
        SetWaveNumberEvent.Invoke(nWave);
    }
    public event Action<int> AddEnemyCountEvent;
    public void AddEnemyCount(int nEnemy)
    {
        AddEnemyCountEvent.Invoke(nEnemy);
    }
    public event Action SubstractEnemyCountEvent;
    public void SubstractEnemyCount()
    {
        SubstractEnemyCountEvent.Invoke();
    }
    public event Action StartNextWave;
    public void SetNextWave()
    {
        CurrentWave++;
        StartNextWave.Invoke();
    }
}
