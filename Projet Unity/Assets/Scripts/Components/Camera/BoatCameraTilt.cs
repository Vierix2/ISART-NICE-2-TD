using UnityEngine;

public class BoatCameraTilt : MonoBehaviour
{
    [SerializeField] BoatVisualLean boatLean;
    [Range(0f, 1f)][SerializeField] float tiltAmount;
    [SerializeField] float tiltSmoothing;

    float currentTilt;

    void LateUpdate()
    {
        currentTilt = Smooth.Toward(currentTilt, boatLean.Roll * tiltAmount, tiltSmoothing, Time.deltaTime);
        transform.localRotation = Quaternion.Euler(0f, 0f, currentTilt);
    }
}
