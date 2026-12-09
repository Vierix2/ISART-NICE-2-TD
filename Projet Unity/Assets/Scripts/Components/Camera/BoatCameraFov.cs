using UnityEngine;

public class BoatCameraFov : MonoBehaviour
{
    [SerializeField] BoatMovement movement;
    [SerializeField] Camera cameraToZoom;
    [SerializeField] float normalFov = 55f;
    [SerializeField] float extraFovAtMaxSpeed;
    [SerializeField] float fovSmoothing;

    void LateUpdate()
    {
        float fov = normalFov + extraFovAtMaxSpeed * movement.SpeedRatio;
        cameraToZoom.fieldOfView = Smooth.Toward(cameraToZoom.fieldOfView, fov, fovSmoothing, Time.deltaTime);
    }
}
