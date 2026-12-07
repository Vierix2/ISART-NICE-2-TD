using Unity.VisualScripting;
using UnityEngine;

public class TotemButton : MonoBehaviour
{
    [SerializeField] private EnteringPlacementStatementHandler enteringPlacementStatementHandler;


    private void TotemButtonClicked()
    {
        enteringPlacementStatementHandler.EnteringPlacementState();
        enteringPlacementStatementHandler.SwitchSelectedTowerTo(ETower.TOTEM);
    }
}
