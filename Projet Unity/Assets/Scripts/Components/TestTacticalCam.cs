using UnityEngine;

public class TestTacticalCam : MonoBehaviour
{
    [SerializeField] Camera Camera;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.D))
        {
            Camera.transform.position+=transform.right;
        }
        if (Input.GetKey(KeyCode.A))
        {
            Camera.transform.position-=transform.right;
        }
        if (Input.GetKey(KeyCode.W))
        {
            Camera.transform.position+=transform.up;
        }
        if (Input.GetKey(KeyCode.S))
        {
            Camera.transform.position-=transform.up;
        }
        if (Input.GetAxis("Mouse ScrollWheel")<0)
        {
            if(Camera.fieldOfView<60)
            Camera.fieldOfView++;
        }
        if (Input.GetAxis("Mouse ScrollWheel")>0)
        {
            if(Camera.fieldOfView>30)
            Camera.fieldOfView--;
        }
    }
}
