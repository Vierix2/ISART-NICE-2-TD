using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public enum ETower
{
    NONE = 0,
    TOTEM = 1,
    BALISTA = 2,
    AXE = 3,
    TREBUCHET = 4
}
public class CoreTurret : MonoBehaviour, ITower
{
    [field:SerializeField] public TowerData TowerData{get;private set;}
    [field:SerializeField] public GameObject TowerRangeGameObjectPrefab {get;private set;}
    private ITargetType targetType;
    private GameObject towerRangeGameObject;
    public TowerRangeSystem TowerRangeSystem {get; private set;}
    public TowerTargetSystem TowerTargetSystem {get;private set;}
    public TowerUpgradeSystem TowerUpgradeSystem {get;private set;}
    public List<ITargetable> TargetInRange {get;private set;} = new List<ITargetable>();
 
    void Start()
    {
        if (TowerRangeGameObjectPrefab == null) Debug.LogError("[CoreTurret] Tower Range GameObject not set in inspector");
        EntryPoint();
        Debug.Log("[Core Turret] Turret placed");
    }

    void Reset()
    {
    }

    public void EntryPoint()
    {
        //Add all components systems
        TowerTargetSystem = this.AddComponent<TowerTargetSystem>();
        TowerUpgradeSystem = this.AddComponent<TowerUpgradeSystem>();

        towerRangeGameObject = CreateRange();

        //Get All components script system
        TowerRangeSystem = towerRangeGameObject.GetComponent<TowerRangeSystem>();

        //Initialise all component
        TowerRangeSystem.Initialisation(TowerData);
        TowerTargetSystem.Initialisation(this);
    }

    private GameObject CreateRange()
    {
        GameObject rangeInstance = Instantiate(TowerRangeGameObjectPrefab, transform.position, Quaternion.identity,this.transform); 
        return rangeInstance;
    }
    public ITargetType ChangeTowerTargeting(ITargetType newTargetType)
    {
        targetType = newTargetType;
        return targetType;
    }
}
