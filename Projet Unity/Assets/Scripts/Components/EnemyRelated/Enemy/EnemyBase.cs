using UnityEngine;
using System;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
public class EnemyBase : MonoBehaviour
{
    [SerializeField] private WaveHandlerRes waveHandlerRes;
    [SerializeField] private EnemyDeathRes enemyDeathRes;
    [SerializeField] private WaveData.EEnemyType type;
    
    void OnDestroy()
    {
        enemyDeathRes.EnemyDeath(this);
        waveHandlerRes.SubstractEnemyCount();
    }
    public WaveData.EEnemyType GetEnemyType()
    {
        return type;
    }
}
