using UnityEngine;
using UnityEngine.Events;

public class BoatLandingDetector : MonoBehaviour
{
    public UnityEvent<float> OnLanded;

    [SerializeField] Rigidbody body;
    [SerializeField] BoatMovement movement;
    [SerializeField] float minAirTime;
    [SerializeField] float minLandingSpeed;

    bool wasOnWater = true;
    float airTime;
    float fallSpeed;

    void FixedUpdate()
    {
        if (!movement.IsGrounded)
        {
            airTime += Time.fixedDeltaTime;
            fallSpeed = -body.linearVelocity.y;
        }
        else if (!wasOnWater)
        {
            if (airTime >= minAirTime && fallSpeed >= minLandingSpeed)
                OnLanded.Invoke(fallSpeed);

            airTime = 0f;
        }

        wasOnWater = movement.IsGrounded;
    }
}
