using System.Collections.Generic;
using UnityEngine;

public class Path : MonoBehaviour
{
    private List<Transform> pathPoints=new List<Transform>();
    [SerializeField] private bool debug=false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        foreach(Transform child in GetComponentInChildren<Transform>())
        {
            if(child.CompareTag("PathPoint"))
            pathPoints.Add(child);
        }
        if(!debug)return;
        for(int i = 0; i < pathPoints.Count; i++)
        {
            Debug.DrawLine(pathPoints[i].position,pathPoints[(i+1)%pathPoints.Count].position,Color.red,30);
            Debug.Log(pathPoints[i].position);
        }
    }
    

    // Update is called once per frame
    void Update()
    {
        
    }
    public List<Transform> GetPathPoints()
    {
        return pathPoints;
    }
}
