using UnityEditor.Build.Content;
using UnityEngine;
using UnityEngine.InputSystem;

public class MouseRaycastTurretPlacement : MonoBehaviour
{
    [SerializeField] private GameObject turretPrefab;
    [SerializeField] private Camera playerCamera;
    [SerializeField] private EnteringPlacementStatementHandler enteringPlacementStatementHandler;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        if (enteringPlacementStatementHandler.IsInPlacementState)
        {
            Mouse playerMouse = Mouse.current;
            Ray mouseRay = playerCamera.ScreenPointToRay(Input.mousePosition);

            //TO DO : Layer mask
            if (Physics.Raycast(playerCamera.transform.position, mouseRay.direction, out RaycastHit hitInfo, Mathf.Infinity))
            {
                
            }
            else
            {
                
            }
        }
    }
}
