using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;

[CreateAssetMenu(fileName = "EnteringPlacementStatementHandler", menuName = "Scriptable Objects/EnteringPlacementStatementHandler")]
public class TowerPlacementStatementHandler : ScriptableObject
{
    [field:Header("Turrets prefab")]
    [field:SerializeField] public GameObject TotemPrefab {get; private set;}
    [field:SerializeField] public GameObject AxePrefeb {get; private set;}
    [field:SerializeField] public GameObject BalistaPrefab {get; private set;}
    [field:SerializeField] public GameObject TrebuchetPrefab {get; private set;}

    [field:Header("Ghost Turrets prefab")]
    [field:SerializeField] public GameObject GhostTotemPrefab {get; private set;}
    [field:SerializeField] public GameObject GhostAxePrefeb {get; private set;}
    [field:SerializeField] public GameObject GhostBalistaPrefab {get; private set;}
    [field:SerializeField] public GameObject GhostTrebuchetPrefab {get; private set;}

    public bool IsInPlacementState {get;private set;} = false;
    public ETower CurrentSelectedTower{get; private set;} = ETower.NONE;
    public ETower SwitchSelectedTowerTo(ETower selectedTower)
    {
        switch (selectedTower)
        {
            case ETower.NONE:
                CurrentSelectedTower = ETower.NONE;
                break;
            case ETower.TOTEM:
                CurrentSelectedTower = ETower.TOTEM;
                break;
            case ETower.BALISTA:
                CurrentSelectedTower = ETower.BALISTA;
                break;
            case ETower.AXE:
                CurrentSelectedTower = ETower.AXE;
                break;
            case ETower.TREBUCHET:
                CurrentSelectedTower = ETower.TREBUCHET;
                break;
            default:
                Debug.LogError("[PlacementStatementHandler] Switched select tower wrong name");
                break;
        }

        Debug.Log("[TowerPlacementStatementHandler] " + CurrentSelectedTower + " selected");
        return ETower.NONE;
    }

    public void EnteringPlacementState()
    {
        IsInPlacementState = true;
    }
    public void ExitingPlacementState()
    {
        IsInPlacementState = false;
    }

    public GameObject GetPrefab(ETower towerType)
    {
        switch (CurrentSelectedTower)
        {
            case ETower.NONE:
                Debug.LogError("[TowerPlacementStatement] Tower type \"NONE\" selected");
                return null;
            case ETower.TOTEM:
                return TotemPrefab;
            case ETower.BALISTA:
                return BalistaPrefab;
            case ETower.AXE:
                return AxePrefeb;
            case ETower.TREBUCHET:
                return TrebuchetPrefab;
        }

        return null;
    }

    public GameObject GetGhost(ETower towerType)
    {
        switch (CurrentSelectedTower)
        {
            case ETower.NONE:
                Debug.LogError("[TowerPlacementStatement] Tower type \"NONE\" selected");
                return null;
            case ETower.TOTEM:
                return GhostTotemPrefab;
            case ETower.BALISTA:
                return GhostBalistaPrefab;
            case ETower.AXE:
                return GhostAxePrefeb;
            case ETower.TREBUCHET:
                return GhostTrebuchetPrefab;
        }
        
        return null;
    }
}