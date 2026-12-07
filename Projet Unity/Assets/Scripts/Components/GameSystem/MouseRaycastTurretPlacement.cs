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
            GameObject turretPreview = default;
            //TO DO : Layer mask
            if (Physics.Raycast(playerCamera.transform.position, mouseRay.direction, out RaycastHit hitInfo, Mathf.Infinity, LayerMask.GetMask("Av_Avaible")))
            {
                Debug.Log("Ground found");
                turretPreview = Instantiate(ghostturretPrefab, hitInfo.transform.position, Quaternion.identity, trashGameOject.transform);
                turretPreview.transform.position = hitInfo.transform.position;
            }
            else
            {
                Destroy(turretPreview.gameObject);
                Debug.Log("Ground not found");
            }
        }
    }
}
