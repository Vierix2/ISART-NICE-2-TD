using UnityEngine;
using System;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
public class EnemyBase : MonoBehaviour
{
    [SerializeField] private WaveHandlerRes waveHandlerRes;
    
    void OnDestroy()
    {
        waveHandlerRes.SubstractEnemyCount();
    }
}
