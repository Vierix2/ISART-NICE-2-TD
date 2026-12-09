using UnityEngine;

public class BoatCameraShake : MonoBehaviour
{
    [Tooltip("landing speed for the biggest shake")]
    [SerializeField] float landingSpeedForMaxShake;
    [SerializeField] float maxPositionShake;
    [SerializeField] float maxRotationShake;
    [SerializeField] float shakeSpeed = 25f;
    [SerializeField] float shakeFadeSpeed;

    float shakeLevel;

    void LateUpdate()
    {
        float strength = shakeLevel * shakeLevel;
        float time = Time.time * shakeSpeed;

        Vector3 offset = new Vector3(Noise(time, 0f), Noise(time, 10f), Noise(time, 20f));
        transform.localPosition = offset * maxPositionShake * strength;

        float pitch = Noise(time, 30f) * maxRotationShake * strength;
        float roll = Noise(time, 40f) * maxRotationShake * strength;
        transform.localRotation = Quaternion.Euler(pitch, 0f, roll);

        shakeLevel = Mathf.Max(0f, shakeLevel - shakeFadeSpeed * Time.deltaTime);
    }

    public void Shake(float landingSpeed)
    {
        shakeLevel = Mathf.Clamp01(shakeLevel + landingSpeed / landingSpeedForMaxShake);
    }

    float Noise(float time, float seed)
    {
        return Mathf.PerlinNoise(time, seed) * 2f - 1f;
    }
}
