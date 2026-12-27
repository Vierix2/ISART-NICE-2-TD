using UnityEngine;

public class BoatCameraFollow : MonoBehaviour
{
    [SerializeField] Transform boat;
    [SerializeField] Vector3 offsetFromBoat;
    [SerializeField] Vector3 lookAtOffset;
    [SerializeField] float followDelay;
    [SerializeField] float rotationSmoothing;

    Vector3 followVelocity;

    void Start()
    {
        transform.position = boat.position + BoatHeading() * offsetFromBoat;
        transform.rotation = LookAtBoat();
    }

    void LateUpdate()
    {
        Vector3 targetPosition = boat.position + BoatHeading() * offsetFromBoat;
        transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref followVelocity, followDelay);
        transform.rotation = Smooth.Toward(transform.rotation, LookAtBoat(), rotationSmoothing, Time.deltaTime);
    }

    Quaternion LookAtBoat()
    {
        Vector3 lookAtPoint = boat.position + BoatHeading() * lookAtOffset;
        return Quaternion.LookRotation(lookAtPoint - transform.position);
    }

    Quaternion BoatHeading()
    {
        return Quaternion.LookRotation(Vector3.ProjectOnPlane(boat.forward, Vector3.up));
    }
}
