using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class TowerRangeSystem : MonoBehaviour
{
    [SerializeField] private Canvas towerRangeObject;
    private ITower tower;
    private TowerData towerData;
    private CapsuleCollider capsuleCollider;
    private bool isOnGhostTurret = true;
    public List<ITargetable> targetableList;
    public void Initialisation(TowerData initTowerData)
    {
        //Get Component
        capsuleCollider = GetComponent<CapsuleCollider>();

        towerData = initTowerData;
        isOnGhostTurret = false;
        UpdateRangePreview();

        towerData.OnTowerUpgradeAction += UpdateRangePreview;
    }
    
    public void UpdateRangePreview()
    {
        towerRangeObject.transform.localScale *= 0.5f;
        capsuleCollider.radius *= 0.5f;
    }

    public void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<ITargetable>(out ITargetable component) && !isOnGhostTurret) Debug.Log("[TowerRangeSystem] something in : " + other.name);        
    }
    public void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent<ITargetable>(out ITargetable component) && !isOnGhostTurret) Debug.Log("[TowerRangeSystem] something out : " + other.name);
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