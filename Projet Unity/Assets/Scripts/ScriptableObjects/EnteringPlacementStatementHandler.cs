using UnityEngine;
using UnityEngine.Rendering;

[CreateAssetMenu(fileName = "EnteringPlacementStatementHandler", menuName = "Scriptable Objects/EnteringPlacementStatementHandler")]
public class EnteringPlacementStatementHandler : ScriptableObject
{
    public bool IsInPlacementState {get;private set;} = false;

    public ETower SwitchSelectedTowerTo(ETower selectedTower)
    {
        switch (selectedTower)
        {
            case ETower.NONE:
                break;
            case ETower.TOTEM:
                break;
            case ETower.BALISTA:
                break;
            case ETower.AXE:
                break;
            case ETower.TREBUCHET:
                break;
            default:
                break;
        }
        return ETower.NONE;
    }

    public void EnteringPlacementState()
    {
        Debug.Log("Entering placement statement");
        IsInPlacementState = true;
    }
    public void ExitingPlacementState()
    {
        Debug.Log("Entering placement statement");
        IsInPlacementState = false;
    }

}
