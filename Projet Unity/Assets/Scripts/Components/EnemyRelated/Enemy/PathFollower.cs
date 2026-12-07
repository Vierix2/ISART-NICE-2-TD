using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Splines;

public class PathFollower : MonoBehaviour
{
    [SerializeField] public SplineContainer Path;
    [SerializeField] private float speed=5;
    private SplineAnimate animate;
    public enum EMode
    {
        LOOP,
        TP,
        ONCE
    }
    //private int index=0;
    //private Transform currentDestination;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animate=gameObject.AddComponent<SplineAnimate>();
        animate.AnimationMethod=SplineAnimate.Method.Speed;
        animate.Loop=SplineAnimate.LoopMode.Once;
        animate.Container=Path;
        animate.MaxSpeed=speed;
        animate.Play();
        
    }

    
    
    void Update()
    {
        
        /*CheckPoint();
        Move();*/
    }
    
    /*private void CheckPoint()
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
    // if colision, need to prioritise getting back in line
        transform.LookAt(currentDestination.position);
        transform.position+=speed*Time.deltaTime*transform.forward;
        //Vector3 direction=(currentDestination.position-transform.position).normalized;
        //transform.position+=direction*speed*Time.deltaTime;
    }
    private void SetNextPoint()
    {
        index++;
        switch (Mode)
        {
            case EMode.LOOP:
                currentDestination =pathPoints[index%pathPoints.Count];
                break;
            case EMode.TP:
                if(index==pathPoints.Count){
                    index=1;
                    gameObject.transform.position=pathPoints[0].position;
                    }

                currentDestination =pathPoints[index];
                break;
            case EMode.ONCE:
                if(index==pathPoints.Count)Destroy(gameObject);
                else currentDestination =pathPoints[index];
                break;
            default:
                break;
        }
        
    }*/
}
