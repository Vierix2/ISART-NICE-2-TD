using System;
using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(fileName = "EnemyData", menuName = "Scriptable Objects/EnemyData")]
public class EnemyData : ScriptableObject
{
    public SerializableDictionary<WaveData.EEnemyType,EnemyStat> EnemyStats;
}


[Serializable]
public class EnemyStat
{
    [field:SerializeField] public float Health {get; private set;}
    [field:SerializeField] public float Speed {get; private set;}
    [field:SerializeField] public float DMG {get; private set;}

}