using System;
using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(fileName = "EnemyDeathRes", menuName = "Scriptable Objects/EnemyDeathRes")]
public class EnemyDeathRes : ScriptableObject
{
    public event Action<EnemyBase> Death;
    public void EnemyDeath(EnemyBase death)
    {
        Death?.Invoke(death);
    }

}


