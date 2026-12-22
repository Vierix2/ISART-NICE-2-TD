using UnityEngine;
using System;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
public class EnemyBase : MonoBehaviour
{
    [SerializeField] private WaveHandlerRes waveHandlerRes;
    [SerializeField] private EnemyDeathRes enemyDeathRes;
    [SerializeField] private WaveData.EEnemyType type;
    private List<IEffect> effects=new List<IEffect>();
    void OnDestroy()
    {
        enemyDeathRes.EnemyDeath(this);
        waveHandlerRes.SubstractEnemyCount();
    }
    public void EndCondition(IEffect effect)
    {
        effects.Remove(effect);
        DB.Log("removed"+effect.GetType());
    }
    public void AddCondition(IEffect effect)
    {
        effects.Add(effect);
        effect.Init(this);
    }
    void Update()
    {
        foreach(IEffect effect in effects)
        {
            effect.Update();
        }
    }
    public WaveData.EEnemyType GetEnemyType()
    {
        return type;
    }
}
