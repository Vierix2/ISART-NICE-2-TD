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
        if (playerCamera == null) Debug.LogError("[MouseRaycastTurretUpgrade.Start] Camera not set in inspector");
        mouseClick = GetComponent<PlayerInput>().actions.FindAction("MouseClick");
        mousePosition = GetComponent<PlayerInput>().actions.FindAction("MousePosition");
    }

    void Update()
    {
        if (!towerPlacementStatementHandler.IsInPlacementState)
        {
            Ray mouseRay = playerCamera.ScreenPointToRay(mousePosition.ReadValue<Vector2>());

            if (Physics.Raycast(playerCamera.transform.position, mouseRay.direction, out RaycastHit hitInfo, Mathf.Infinity, LayerMask.GetMask("Tower")))
            {
                if (mouseClick.WasPressedThisFrame() && hitInfo.transform.gameObject.TryGetComponent<TowerUpgradeSystem>(out TowerUpgradeSystem towerUpgradeSystem))
                {
                    towerUpgradeSystem.OpenUpgradePannel();
                }
            }
        }
    }
}
