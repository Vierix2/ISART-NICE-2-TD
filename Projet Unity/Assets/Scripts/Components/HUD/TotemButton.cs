using Unity.VisualScripting;
using UnityEngine;

public class TotemButton : MonoBehaviour
{
    [SerializeField] private EnteringPlacementStatementHandler enteringPlacementStatementHandler;
    public void TotemButtonClicked()
    {
        if (enteringPlacementStatementHandler.IsInPlacementState)
        {
            enteringPlacementStatementHandler.ExitingPlacementState();
            enteringPlacementStatementHandler.SwitchSelectedTowerTo(ETower.NONE);
        }
        else
        {
            enteringPlacementStatementHandler.EnteringPlacementState();
            enteringPlacementStatementHandler.SwitchSelectedTowerTo(ETower.TOTEM);
        }
        
    }
}