using UnityEngine;
using UnityEngine.InputSystem;

public class MouseRaycastTurretPlacement : MonoBehaviour
{
    [SerializeField] private GameObject turretContainerGameOject;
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

    void Start()
    {
        if (playerCamera == null) Debug.LogError("[MouseRaycastTurretPlacement.Start] Camera not set in inspector");
        if (turretContainerGameOject == null) Debug.LogError("[MouseRaycastTurretPlacement.Start] Container not set in inspector");
    }

    // Update is called once per frame
    void Update()
    {
        if (towerPlacementStatementHandler.IsInPlacementState)
        {
            mousePosition = GetComponent<PlayerInput>().actions.FindAction("MousePosition");
            mouseClick = GetComponent<PlayerInput>().actions.FindAction("MouseClick");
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
                        towerGenerator.CreateTower(towerPlacementStatementHandler.GetPrefab(towerPlacementStatementHandler.CurrentSelectedTower), mouseHitGroundPosition, turretContainerGameOject.transform);
                        numTowerPlaced++;
                    }
                }
                else
                {
                    turretPreview = Instantiate(towerPlacementStatementHandler.GetGhost(towerPlacementStatementHandler.CurrentSelectedTower), mouseHitGroundPosition, Quaternion.identity, turretContainerGameOject.transform);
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