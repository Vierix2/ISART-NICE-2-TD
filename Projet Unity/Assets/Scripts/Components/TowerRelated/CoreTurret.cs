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
    private GameObject towerRangeGameObject;
    public TowerRangeSystem TowerRangeSystemProp {get; private set;}
    public TowerTargetSystem TowerTargetSystemProp {get;private set;}
    public TowerUpgradeSystem TowerUpgradeSystemProp {get;private set;}
    public List<ITargetable> TargetInRange {get;private set;} = new List<ITargetable>();
 
    void Start()
    {
        if (TowerRangeGameObjectPrefab == null) Debug.LogError("[CoreTurret] Tower Range GameObject not set in inspector");
        EntryPoint();
    }

    void Reset()
    {
    }

    public void EntryPoint()
    {
        //Add all components systems
        TowerTargetSystemProp = this.AddComponent<TowerTargetSystem>();

        towerRangeGameObject = CreateRange();

        //Get All components script system
        TowerRangeSystemProp = towerRangeGameObject.GetComponent<TowerRangeSystem>();
        TowerUpgradeSystemProp = GetComponent<TowerUpgradeSystem>();

        //Initialise all component
        TowerRangeSystemProp.Initialisation(TowerData);
        TowerTargetSystemProp.Initialisation(this);
    }

    private GameObject CreateRange()
    {
        GameObject rangeInstance = Instantiate(TowerRangeGameObjectPrefab, transform.position - new Vector3(0,0.4f,0), Quaternion.identity,this.transform); 
        return rangeInstance;
    }
    
}
