using UnityEngine;
using UnityEngine.Events;

public class BoatTurnLoad : MonoBehaviour
{
    [SerializeField] Rigidbody body;
    [SerializeField] BoatMovement movement;
    [SerializeField] BoatInput input;

    [SerializeField] float loadForFullLean;
    [SerializeField] float slideInfluence;

    [Header("Sharp turn")]
    [Tooltip("keyboard jumps by 1 or 2  above 1 = only quick left right flips")]
    [SerializeField] float sharpSteerChange;
    [SerializeField] float sharpTurnCooldown = 0.35f;
    [Range(0f, 1f)][SerializeField] float sharpTurnMinSpeed;

    public UnityEvent<float> OnSharpTurn;

    public float LateralLoad { get; private set; }

    float lastSteer;
    float timeSinceSharpTurn;

    void FixedUpdate()
    {
        if (movement.IsGrounded)
        {
            float turnSpeed = Vector3.Dot(body.angularVelocity, transform.up);
            float sideSpeed = Vector3.Dot(body.linearVelocity, transform.right);
            float load = turnSpeed * movement.ForwardSpeed - sideSpeed * slideInfluence;
            LateralLoad = Mathf.Clamp(load / loadForFullLean, -1f, 1f);
        }
        else
        {
            LateralLoad = 0f;
        }

        CheckSharpTurn();
    }

    void CheckSharpTurn()
    {
        timeSinceSharpTurn += Time.fixedDeltaTime;

        float steer = input.RawSteer;
        float steerChange = steer - lastSteer;
        lastSteer = steer;

        bool steeringIntoTurn = (steer > 0.1f && steerChange > 0f) || (steer < -0.1f && steerChange < 0f);

        if (movement.IsGrounded && steeringIntoTurn
            && Mathf.Abs(steerChange) >= sharpSteerChange
            && timeSinceSharpTurn >= sharpTurnCooldown
            && movement.SpeedRatio >= sharpTurnMinSpeed)
        {
            timeSinceSharpTurn = 0f;
            OnSharpTurn.Invoke(steerChange * movement.SpeedRatio);
        }
    }
}
