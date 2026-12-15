using UnityEngine;

public class BoatVisualLean : MonoBehaviour
{
    [SerializeField] BoatMovement movement;
    [SerializeField] BoatTurnLoad turnLoad;

    [Header("Lean in turns")]
    [SerializeField] float maxLeanAngle;
    [SerializeField] float leanInStrength;
    [SerializeField] float leanOutStrength = 12f;
    [SerializeField] float leanAntiBounce;
    [SerializeField] float sharpTurnShake;

    [Header("Nose tilt")]
    [SerializeField] float maxNoseTilt;
    [SerializeField] float noseTiltPerAcceleration;
    [SerializeField] float noseTiltSmoothing;

    public float Roll { get; private set; }

    float leanSpeed;
    float noseTilt;
    float lastStepSpeed;
    float acceleration;

    void FixedUpdate()
    {
        float rawAcceleration = (movement.ForwardSpeed - lastStepSpeed) / Time.fixedDeltaTime;
        lastStepSpeed = movement.ForwardSpeed;
        acceleration = Mathf.Lerp(acceleration, rawAcceleration, 0.2f);
    }

    void Update()
    {
        float dt = Time.deltaTime;

        float wantedLean = -turnLoad.LateralLoad * maxLeanAngle;
        float strength = leanOutStrength;
        if (Mathf.Abs(wantedLean) > Mathf.Abs(Roll))
            strength = leanInStrength;

        leanSpeed += ((wantedLean - Roll) * strength - leanSpeed * leanAntiBounce) * dt;
        Roll += leanSpeed * dt;

        float wantedNoseTilt = Mathf.Clamp(-acceleration * noseTiltPerAcceleration, -maxNoseTilt, maxNoseTilt);
        noseTilt = Smooth.Toward(noseTilt, wantedNoseTilt, noseTiltSmoothing, dt);

        transform.localRotation = Quaternion.Euler(noseTilt, 0f, Roll);
    }

    public void KickRoll(float sharpTurnStrength)
    {
        leanSpeed -= sharpTurnStrength * sharpTurnShake;
    }
}
