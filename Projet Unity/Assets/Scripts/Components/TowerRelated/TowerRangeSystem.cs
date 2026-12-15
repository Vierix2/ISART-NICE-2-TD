using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class TowerRangeSystem : MonoBehaviour
{
    [SerializeField] private Canvas towerRangeObject;
    private ITower tower;
    private TowerData towerData;
    public List<ITargetable> targetableList;
    public void Initialisation(TowerData initTowerData)
    {
        towerData = initTowerData;
        UpdateRangePreview();

        towerData.OnTowerUpgradeAction += UpdateRangePreview;
    }
    public void UpdateRangePreview()
    {
        towerRangeObject.transform.localScale *= 0.5f;
    }

    public void OnCollisionEnter(Collision collision)
    {
        Debug.Log("[TowerRangeSystem] something in");
    }
    public void OnCollisionExit(Collision collision)
    {
        Debug.Log("[TowerRangeSystem] something out");
    }

    //Add a Targetable in the list of targetable in list
    public ITargetable AddTargetInList()
    {
        return null;
    }
    void Update()
    {
        transform.rotation *= new Quaternion(0,1,0,0);
    }
}