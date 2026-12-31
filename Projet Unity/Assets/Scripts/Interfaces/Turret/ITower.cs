using UnityEngine;

public interface ITower
{
    public TowerData TowerData{get;}
    public GameObject TowerRangeGameObjectPrefab{get;}
    public TowerRangeSystem TowerRangeSystemProp{get;}
    public TowerTargetSystem TowerTargetSystemProp{get;}
    public TowerUpgradeSystem TowerUpgradeSystemProp{get;}
    public void EntryPoint();
}