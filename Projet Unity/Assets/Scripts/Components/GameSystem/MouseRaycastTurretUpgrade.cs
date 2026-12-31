using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class MouseRaycastTurretUpgrade : MonoBehaviour
{
    [SerializeField] private TowerPlacementStatementHandler towerPlacementStatementHandler;
    [SerializeField] private Camera playerCamera;

    private InputAction mousePosition;
    private InputAction mouseClick;


    void Start()
    {
        if (playerCamera == null) Debug.LogError("[MouseRaycastTurretPlacement.Start] Camera not set in inspector");
    }

    void Update()
    {
        if (!towerPlacementStatementHandler.IsInPlacementState)
        {
            mousePosition = GetComponent<PlayerInput>().actions.FindAction("MousePosition");
            mouseClick = GetComponent<PlayerInput>().actions.FindAction("MouseClick");

            Ray mouseRay = playerCamera.ScreenPointToRay(mousePosition.ReadValue<Vector2>());

            if (Physics.Raycast(playerCamera.transform.position, mouseRay.direction, out RaycastHit hitInfo, Mathf.Infinity, LayerMask.GetMask("Tower")))
            {
                if (hitInfo.transform.gameObject.TryGetComponent<CoreTurret>(out CoreTurret components))
                {
                    Debug.Log("[MouseRaycastTurretPlacement.Update] Turret hover");
                }
            }
        }
    }
}
