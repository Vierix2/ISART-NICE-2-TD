using UnityEngine;

public static class Smooth
{
    public static float Toward(float current, float target, float speed, float dt)
    {
        return Mathf.Lerp(current, target, 1f - Mathf.Exp(-speed * dt));
    }

    public static Quaternion Toward(Quaternion current, Quaternion target, float speed, float dt)
    {
        return Quaternion.Slerp(current, target, 1f - Mathf.Exp(-speed * dt));
    }
}
