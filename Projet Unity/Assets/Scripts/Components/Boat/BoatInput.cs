using UnityEngine;
using UnityEngine.InputSystem;

public class BoatInput : MonoBehaviour
{
    [SerializeField] InputActionReference throttleAction;
    [SerializeField] InputActionReference steerAction;
    [SerializeField] InputActionReference brakeAction;

    [SerializeField] float throttleSmoothing;
    [SerializeField] float steerSmoothing = 5f;

    public float Throttle { get; private set; }
    public float Steer { get; private set; }
    public float RawSteer { get; private set; }
    public bool IsBraking { get; private set; }

    void FixedUpdate()
    {
        RawSteer = steerAction.action.ReadValue<float>();
        IsBraking = brakeAction.action.IsPressed();

        float rawThrottle = throttleAction.action.ReadValue<float>();
        Throttle = Smooth.Toward(Throttle, rawThrottle, throttleSmoothing, Time.fixedDeltaTime);
        Steer = Smooth.Toward(Steer, RawSteer, steerSmoothing, Time.fixedDeltaTime);
    }
}
