using System;
using UnityEngine;

public enum ITargetType
{
    FIRST_TARGET = 0,
    LAST_TARGET = 1,
    HIGHEST_LIFE = 2,
    LOWEST_LIFE = 3,
    NEAREST = 4,
    FARTHEST = 5
}

[CreateAssetMenu(fileName = "TowerData", menuName = "Scriptable Objects/TowerData")]
public class TowerData : ScriptableObject
{
    [field:SerializeField] public ETower TowerType {get;private set;} = ETower.NONE;
    [field:SerializeField] public float Damage {get;private set;} = 5;
    [field:SerializeField] public float Range {get;private set;} = 10;
    [field:SerializeField] public float AttackSpeed {get;private set;} = 1;

    public Action OnTowerUpgradeAction;

    public void TowerUpgraded()
    {
        OnTowerUpgradeAction?.Invoke();
    }
}
