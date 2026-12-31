using UnityEngine;
using UnityEngine.Rendering;

public class UpgradePanel : MonoBehaviour
{
    [SerializeField] private TowerUpgradeEvent towerUpgradeEvent;
    public bool IsOpen {get; private set;} = false;
    private TowerData towerDataToLoad;
    private CanvasGroup canvasGroup;

    void Start()
    {
        towerUpgradeEvent.ActionOpenTowerUpgradePannel += LoadTurretData;
        towerUpgradeEvent.ActionCloseTowerUpgradePannel += CloseUpgradePanel;

        //Set CanvasGroup
        canvasGroup = GetComponent<CanvasGroup>();
        CloseUpgradePanel();
    }

    public void LoadTurretData(ITower TurretData)
    {
        OpenUpgradePanel();
    }


    private void OpenUpgradePanel()
    {
        canvasGroup.alpha = 1;
        canvasGroup.interactable = true;
        canvasGroup.blocksRaycasts = true;
    }
    private void CloseUpgradePanel()
    {
        canvasGroup.alpha = 0;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
    }
}