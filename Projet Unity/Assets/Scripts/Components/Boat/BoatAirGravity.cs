using UnityEngine;

public class BoatAirGravity : MonoBehaviour
{
    [SerializeField] Rigidbody body;
    [SerializeField] BoatMovement movement;

    [SerializeField] float jumpGravity;
    [SerializeField] float maxVerticalSpeed = 10f;
    [Tooltip("x  -1 falling  0 top  1 rising")]
    [SerializeField] AnimationCurve gravityOverJump;

    void FixedUpdate()
    {
        if (movement.IsGrounded)
            return;

        float jumpProgress = Mathf.Clamp(body.linearVelocity.y / maxVerticalSpeed, -1f, 1f);
        float gravity = jumpGravity * gravityOverJump.Evaluate(jumpProgress);

        body.AddForce(Vector3.down * (gravity - Physics.gravity.magnitude), ForceMode.Acceleration);
    }
}
