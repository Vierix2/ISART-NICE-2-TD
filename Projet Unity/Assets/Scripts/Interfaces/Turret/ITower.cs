using UnityEngine;

public interface ITower
{
    public TowerData TowerData{get;}
    public GameObject TowerRangeGameObjectPrefab{get;}
    public TowerRangeSystem TowerRangeSystem{get;}
    public TowerTargetSystem TowerTargetSystem{get;}
    public TowerUpgradeSystem TowerUpgradeSystem{get;}
    public void EntryPoint();
}