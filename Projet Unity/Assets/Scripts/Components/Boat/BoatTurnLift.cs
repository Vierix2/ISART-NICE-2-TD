using UnityEngine;

public class BoatTurnLift : MonoBehaviour
{
    [SerializeField] Rigidbody body;
    [SerializeField] BoatMovement movement;
    [SerializeField] BoatTurnLoad turnLoad;

    [SerializeField] float outerSideRaise;
    [SerializeField] float innerSideDrop = 0.2f;
    [SerializeField] float noseRaise;
    [Tooltip("speed ratio where the nose starts going up")]
    [Range(0f, 1f)][SerializeField] float noseRaiseStartSpeed;

    [SerializeField] float leanInSpeed;
    [SerializeField] float leanOutSpeed;
    [SerializeField] float sharpTurnShake;

    float currentLean;

    void FixedUpdate()
    {
        float targetLean = turnLoad.LateralLoad;

        float speed = leanOutSpeed;
        if (Mathf.Abs(targetLean) > Mathf.Abs(currentLean))
            speed = leanInSpeed;

        currentLean = Smooth.Toward(currentLean, targetLean, speed, Time.fixedDeltaTime);
    }

    public float GetHeightOffset(Vector3 localPoint)
    {
        float lean = Mathf.Abs(currentLean);
        float offset = 0f;

        if (Mathf.Abs(localPoint.x) >= 0.01f)
        {
            bool turningRight = currentLean > 0f;
            bool onLeft = localPoint.x < 0f;

            if ((turningRight && onLeft) || (!turningRight && !onLeft))
                offset = lean * outerSideRaise;
            else
                offset = -lean * innerSideDrop;
        }

        if (localPoint.z > 0f)
            offset += lean * noseRaise * Mathf.InverseLerp(noseRaiseStartSpeed, 1f, movement.SpeedRatio);

        return offset;
    }

    public void KickRoll(float sharpTurnStrength)
    {
        body.AddTorque(transform.forward * -sharpTurnStrength * sharpTurnShake, ForceMode.VelocityChange);
    }
}
