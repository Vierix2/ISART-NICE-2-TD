using UnityEngine;

public class TowerGenerator
{
    private ETower towerSelected;
    public void CreateTower(GameObject turretPrefab, Vector3 position, Transform parent)
    {
        Object.Instantiate(turretPrefab,position,Quaternion.identity,parent);
    }
}
