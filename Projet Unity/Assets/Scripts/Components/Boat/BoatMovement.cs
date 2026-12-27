using UnityEngine;

public class BoatMovement : MonoBehaviour
{
    [SerializeField] Rigidbody body;
    [SerializeField] BoatInput input;
    [SerializeField] BoatTurnLift turnLift;

    [Header("Floating")]
    [SerializeField] Transform[] floatPoints;
    [SerializeField] float floatHeight;
    [SerializeField] float floatStrength = 12f;
    [SerializeField] float floatAntiBounce;
    [SerializeField] float waterCheckDistance;
    [SerializeField] LayerMask waterLayers;

    [Header("Staying upright")]
    [SerializeField] float uprightPull;
    [SerializeField] float uprightAntiBounce;
    [SerializeField] float airUprightPull;
    [SerializeField] float airUprightAntiBounce;

    [Header("Driving")]
    [SerializeField] float maxSpeed;
    [SerializeField] float maxReverseSpeed = 8f;
    [SerializeField] float acceleration;
    [SerializeField] float idleSlowdown;
    [SerializeField] float brakeStrength;
    [Tooltip("low = drifty  high = on rails")]
    [Range(0f, 15f)][SerializeField] float sideGrip;

    [Header("Steering")]
    [SerializeField] float turnSpeed;
    [SerializeField] float turnReactivity = 4f;
    [Tooltip("x = speed ratio  y = turn amount")]
    [SerializeField] AnimationCurve turnAmountBySpeed;
    [Range(0f, 1f)][SerializeField] float airSteerAmount;

    public bool IsGrounded { get; private set; }
    public float ForwardSpeed { get; private set; }

    public float SpeedRatio
    {
        get { return Mathf.Clamp01(Mathf.Abs(ForwardSpeed) / maxSpeed); }
    }

    Vector3 waterNormal = Vector3.up;

    void FixedUpdate()
    {
        FloatOnWater();
        Drive();
        Steer();
    }

    void FloatOnWater()
    {
        Vector3 up = transform.up;
        float massPerPoint = body.mass / floatPoints.Length;
        Vector3 normalSum = Vector3.zero;
        int pointsOnWater = 0;

        foreach (Transform floatPoint in floatPoints)
        {
            Vector3 point = floatPoint.position;
            if (!Physics.Raycast(point, -up, out RaycastHit hit, waterCheckDistance, waterLayers, QueryTriggerInteraction.Ignore))
                continue;

            pointsOnWater++;
            normalSum += hit.normal;

            float targetHeight = floatHeight + turnLift.GetHeightOffset(transform.InverseTransformPoint(point));
            float upSpeed = Vector3.Dot(body.GetPointVelocity(point), up);

            float push = (targetHeight - hit.distance) * floatStrength - upSpeed * floatAntiBounce + Physics.gravity.magnitude * up.y;

            if (push > 0f)
                body.AddForceAtPosition(up * push * massPerPoint, point);
        }

        IsGrounded = pointsOnWater > 0;

        if (IsGrounded)
        {
            waterNormal = (normalSum / pointsOnWater).normalized;

            body.AddForce(-Vector3.ProjectOnPlane(Physics.gravity, waterNormal), ForceMode.Acceleration);
        }
        else
        {
            waterNormal = Vector3.up;
        }

        KeepUpright(up);
    }

    void Steer()
    {
        float maxTurn = turnSpeed * Mathf.Deg2Rad * turnAmountBySpeed.Evaluate(SpeedRatio);
        float targetTurn = input.Steer * maxTurn;

        if (ForwardSpeed < -0.5f)
            targetTurn = -targetTurn;
        if (!IsGrounded)
            targetTurn *= airSteerAmount;

        float currentTurn = Vector3.Dot(body.angularVelocity, transform.up);
        body.AddTorque(transform.up * (targetTurn - currentTurn) * turnReactivity, ForceMode.Acceleration);
    }

    void Drive()
    {
        Vector3 forward = Vector3.ProjectOnPlane(transform.forward, waterNormal).normalized;
        ForwardSpeed = Vector3.Dot(body.linearVelocity, forward);

        if (!IsGrounded)
            return;

        float throttle = input.Throttle;
        float targetSpeed = throttle * maxSpeed;
        if (throttle < 0f)
            targetSpeed = throttle * maxReverseSpeed;

        float rate = idleSlowdown;

        if (input.IsBraking)
        {
            targetSpeed = 0f;
            rate = brakeStrength;
        }
        else if (Mathf.Abs(throttle) > 0.05f)
        {
            rate = acceleration;

            bool movingForward = ForwardSpeed > 0f;
            bool wantsForward = targetSpeed > 0f;
            if (Mathf.Abs(ForwardSpeed) > 0.5f && movingForward != wantsForward)
                rate = brakeStrength;
        }

        float newSpeed = Smooth.Toward(ForwardSpeed, targetSpeed, rate, Time.fixedDeltaTime);
        body.AddForce(forward * (newSpeed - ForwardSpeed), ForceMode.VelocityChange);

        float sideSpeed = Vector3.Dot(body.linearVelocity, transform.right);
        body.AddForce(-transform.right * sideSpeed * sideGrip, ForceMode.Acceleration);
    }

    void KeepUpright(Vector3 up)
    {
        float pull = uprightPull;
        float antiBounce = uprightAntiBounce;
        if (!IsGrounded)
        {
            pull = airUprightPull;
            antiBounce = airUprightAntiBounce;
        }

        Vector3 tiltSpeed = body.angularVelocity - Vector3.Project(body.angularVelocity, up);
        body.AddTorque(Vector3.Cross(up, waterNormal) * pull - tiltSpeed * antiBounce, ForceMode.Acceleration);
    }
}
