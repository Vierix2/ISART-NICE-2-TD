using System;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using Unity.VisualScripting;
using UnityEditor.Build.Content;
using UnityEngine;
using UnityEngine.InputSystem;

public class MouseRaycastTurretPlacement : MonoBehaviour
{
    [SerializeField] private GameObject trashGameOject;
    [SerializeField] private Camera playerCamera;
    [SerializeField] private TowerPlacementStatementHandler towerPlacementStatementHandler;

    private TowerGenerator towerGenerator = new TowerGenerator();

    private Vector3 TURRET_PLACEMENT_OFFSET = new Vector3(0,0.5f,0);
    private InputAction mousePosition;
    private InputAction mouseClick;
    private bool IsGhostCreated = false;
    private GameObject turretPreview;

    private int maxTower = 1;
    private int numTowerPlaced = 0;

    // Update is called once per frame
    void Update()
    {
        if (towerPlacementStatementHandler.IsInPlacementState)
        {
            mousePosition = GetComponent<PlayerInput>().actions.FindAction("MousePosition");
            mouseClick = GetComponent<PlayerInput>().actions.FindAction("MouseClick");
            Mouse playerMouse = Mouse.current;
            Ray mouseRay = playerCamera.ScreenPointToRay(mousePosition.ReadValue<Vector2>());


            //TO DO : Layer mask
            if (Physics.Raycast(playerCamera.transform.position, mouseRay.direction, out RaycastHit hitInfo, Mathf.Infinity, LayerMask.GetMask("Av_Ground")))
            {
                Vector3 mouseHitGroundPosition = hitInfo.point + TURRET_PLACEMENT_OFFSET;
                if (IsGhostCreated)
                {
                    turretPreview.transform.position = mouseHitGroundPosition;
                    
                    if (mouseClick.ReadValue<float>() == 1 && numTowerPlaced < maxTower)
                    {
                        // Debug.Log(towerPlacementStatementHandler.GetPrefab(towerPlacementStatementHandler.CurrentSelectedTower));
                        // Debug.Log(mouseHitGroundPosition);
                        // Debug.Log(trashGameOject.transform);
                        towerGenerator.CreateTower(towerPlacementStatementHandler.GetPrefab(towerPlacementStatementHandler.CurrentSelectedTower), mouseHitGroundPosition, trashGameOject.transform);
                        numTowerPlaced++;
                    }
                }
                else
                {
                    turretPreview = Instantiate(towerPlacementStatementHandler.GetGhost(towerPlacementStatementHandler.CurrentSelectedTower), mouseHitGroundPosition, Quaternion.identity, trashGameOject.transform);
                    turretPreview.transform.position = mouseHitGroundPosition;
                    IsGhostCreated = true;
                }
            }
            else
            {
                if (IsGhostCreated) Destroy(turretPreview.gameObject); IsGhostCreated=false;
            }
        }
    }
}