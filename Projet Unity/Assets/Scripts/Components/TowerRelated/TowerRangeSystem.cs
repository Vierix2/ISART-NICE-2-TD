using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class TowerRangeSystem : MonoBehaviour
{
    [SerializeField] private Canvas towerRangeCanvas;
    private ITower tower;
    private TowerData towerData;
    public List<ITargetable> targetableList;
    public void Initialisation(TowerData initTowerData, ITower tower)
    {
        towerData = initTowerData;
        UpdateRangePreview();

        towerData.OnTowerUpgradeAction += UpdateRangePreview;
    }
    public void UpdateRangePreview()
    {
        Debug.Log("[TowerRangeViewer] Tower range Upgrade");
        towerRangeCanvas.transform.localScale *= 2f;
    }

    public void OnCollisionEnter(Collision collision)
    {
        Debug.Log("[TowerRangeSystem] something in");
    }

    //Add a Targetable in the list of targetable in list
    public ITargetable AddTargetInList()
    {
        return null;
    }
}