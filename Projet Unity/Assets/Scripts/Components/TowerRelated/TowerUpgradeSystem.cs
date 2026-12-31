using UnityEngine;

public class TowerUpgradeSystem : MonoBehaviour
{
    [SerializeField] private TowerUpgradeEvent towerUpgradeEvent;

    public void OpenUpgradePannel()
    {
        if (!towerUpgradeEvent.IsPannelOpen) towerUpgradeEvent.OpenUpgradeTowerPannel(gameObject.GetComponent<CoreTurret>());
        else towerUpgradeEvent.CloseUpgradeTowerPannel();
    }
}