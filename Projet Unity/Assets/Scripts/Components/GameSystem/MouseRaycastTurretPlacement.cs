using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using Unity.VisualScripting;
using UnityEditor.Build.Content;
using UnityEngine;
using UnityEngine.InputSystem;

public class MouseRaycastTurretPlacement : MonoBehaviour
{
    [SerializeField] private GameObject turretPrefab;
    [SerializeField] private GameObject trashGameOject;
    [SerializeField] private GameObject ghostturretPrefab;
    [SerializeField] private Camera playerCamera;
    [SerializeField] private EnteringPlacementStatementHandler enteringPlacementStatementHandler;

    private InputAction inputAction;

    private bool IsGhostCreated = false;
    private GameObject turretPreview;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (enteringPlacementStatementHandler.IsInPlacementState)
        {
            inputAction = GetComponent<PlayerInput>().actions.FindAction("MousePosition");
            Mouse playerMouse = Mouse.current;
            Ray mouseRay = playerCamera.ScreenPointToRay(inputAction.ReadValue<Vector2>());

            //TO DO : Layer mask
            if (Physics.Raycast(playerCamera.transform.position, mouseRay.direction, out RaycastHit hitInfo, Mathf.Infinity, LayerMask.GetMask("Av_Ground")))
            {
                if (!IsGhostCreated)
                {
                    turretPreview = Instantiate(ghostturretPrefab, hitInfo.transform.position, Quaternion.identity, trashGameOject.transform);
                    turretPreview.transform.position = hitInfo.transform.position;
                    IsGhostCreated = true;
                }
                else
                {   
                    turretPreview.transform.position = hitInfo.point;
                }
            }
            else
            {
                if (IsGhostCreated) Destroy(turretPreview.gameObject); IsGhostCreated=false;
            }
        }
    }
}