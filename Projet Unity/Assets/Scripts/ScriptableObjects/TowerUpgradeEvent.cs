using System;
using UnityEngine;

[CreateAssetMenu(fileName = "TowerUpgradeEvent", menuName = "Scriptable Objects/TowerUpgradeEvent")]
public class TowerUpgradeEvent : ScriptableObject
{
    public Action<ITower> ActionOpenTowerUpgradePannel;
    public Action ActionCloseTowerUpgradePannel;

    public bool IsPannelOpen {get;private set;} = false;

    public void OpenUpgradeTowerPannel(ITower tower)
    {
        ActionOpenTowerUpgradePannel?.Invoke(tower);
    }
    public void CloseUpgradeTowerPannel()
    {
        ActionCloseTowerUpgradePannel?.Invoke();
    }
}
