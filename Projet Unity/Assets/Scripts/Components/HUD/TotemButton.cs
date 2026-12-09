using Unity.VisualScripting;
using UnityEngine;

public class TotemButton : MonoBehaviour
{
    [SerializeField] private TowerPlacementStatementHandler towerPlacementStatementHandler;
    public void TotemButtonClicked()
    {
        if (towerPlacementStatementHandler.IsInPlacementState)
        {
            towerPlacementStatementHandler.ExitingPlacementState();
            towerPlacementStatementHandler.SwitchSelectedTowerTo(ETower.NONE);
        }
        else
        {
            towerPlacementStatementHandler.EnteringPlacementState();
            towerPlacementStatementHandler.SwitchSelectedTowerTo(ETower.TOTEM);
        }
    }
}