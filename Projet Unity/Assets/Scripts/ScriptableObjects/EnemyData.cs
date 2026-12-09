using System;
using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(fileName = "EnemyData", menuName = "Scriptable Objects/EnemyData")]
public class EnemyData : ScriptableObject
{
    public enum EEnemyType
    {
        Spirit,
        Golem,
        Crow
    }
    public SerializableDictionary<EEnemyType,EnemyStat> EnemyStats;
}


[Serializable]
public class EnemyStat
{
    [field:SerializeField] public float Health {get; private set;}
    [field:SerializeField] public float Speed {get; private set;}
    [field:SerializeField] public float DMG {get; private set;}
    [field:SerializeField] public GameObject Prefab {get; private set;}

}

