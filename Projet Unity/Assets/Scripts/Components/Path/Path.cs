using System.Collections.Generic;
using UnityEngine;

public class Path : MonoBehaviour
{
    private List<Transform> PathPoint=new List<Transform>();
    [SerializeField] private bool debug=false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        foreach(Transform child in GetComponentInChildren<Transform>())
        {

            PathPoint.Add(child);
        }
        for(int i = 0; i < PathPoint.Count; i++)
        {
            Debug.DrawLine(PathPoint[i].position,PathPoint[(i+1)%PathPoint.Count].position,Color.red,30);
            Debug.Log(PathPoint[i].position);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
