using System.Collections.Generic;
using UnityEngine;

public class PathFollower : MonoBehaviour
{
    private List<Transform> pathPoints;
    [SerializeField] private Path path;
    [SerializeField] private float speed;
    
    private Transform currentDestination;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pathPoints=path.GetPathPoints();
        Debug.Log(pathPoints.Count);
        currentDestination=pathPoints[0];
    }

    
    
    void Update()
    {
        Move();
        CheckPoint();
    }
    
    private void CheckPoint()
    {
        if (Vector3.Distance(transform.position, currentDestination.position) <= speed*Time.deltaTime)
        {
            SetNextPoint();
        }
    }
    private void Move()
    {
        //move need to be switched to foward+rotation
    //need to add ground suppport
        Vector3 direction=(currentDestination.position-transform.position).normalized;
        transform.position+=direction*speed*Time.deltaTime;
    }
    private void SetNextPoint()
    {
        Transform point=pathPoints[0];
        pathPoints.Remove(point);
        pathPoints.Add(point);
        currentDestination=pathPoints[0];
    }
}
