using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Splines;
using UnityEngine.UIElements;

public class PathFollower : MonoBehaviour
{
    public SplineContainer Path;
    
    private float Speed=5;
    [SerializeField] private BaseDamageRes baseDamageRes;
    [SerializeField] private EnemyData enemyData;
    /*public SphereCollider DetectionCollider;
    private List<PathFollower> others=new List<PathFollower>();
    private float mindist=1.1f;
    public float Progress;
    float slow=1;
    float stopDistance;
    float slowDistance;
    float pointOffset;*/
    //private int index=0;
    private SplineAnimate splineanimate;
    private GameObject follower;
    private Transform target;
    private WaveData.EEnemyType type;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        type=GetComponent<EnemyBase>().GetEnemyType();
        Speed=enemyData.EnemyStats[type].Speed;
        DB.Log(Speed+"speed"+type);
        follower=new GameObject();
        follower.transform.SetParent(transform.parent);
        SplineAnimate animate=follower.AddComponent<SplineAnimate>();
        animate.AnimationMethod=SplineAnimate.Method.Speed;
        animate.Loop=SplineAnimate.LoopMode.Once;
        animate.Container=Path;
        animate.MaxSpeed=Speed;
        animate.Play();
        
        splineanimate=animate;
        target=splineanimate.gameObject.transform;
        splineanimate.Completed+=OnPathFinished;
        /*DetectionCollider=GetComponent<SphereCollider>();
        stopDistance=0.6f;
        slowDistance= stopDistance *1.5f;*/

        /*animate=gameObject.AddComponent<SplineAnimate>();
        animate.AnimationMethod=SplineAnimate.Method.Speed;
        animate.Loop=SplineAnimate.LoopMode.Once;
        animate.Container=Path;
        animate.MaxSpeed=speed;
        animate.Play();*/
        
        
        
    }
    //se recup avec .NormalizedTime
    public SplineAnimate GetSplineAnimate()
    {
        return splineanimate;
                
    }
    public void Pause()
    {
        if(splineanimate.IsPlaying)splineanimate.Pause();
    }
    public void Play()
    {
        if(!splineanimate.IsPlaying)splineanimate.Play();
    }
    /*void OnTriggerEnter(Collider other)
    {
        if(other.TryGetComponent(out PathFollower lother))others.Add(lother);
    }
    void OnTriggerExit(Collider other)
    {
        if(other.TryGetComponent(out PathFollower lother))others.Remove(lother);
    }*/
    void OnPathFinished()
    {
        splineanimate.Completed-=OnPathFinished;
        baseDamageRes.InflictDamageOnBase(enemyData.EnemyStats[type].DMG);
       
        Destroy(gameObject);
        Destroy(follower);
    }
    void Update()
    {
        Move();
    }
    
    /*private void CheckPoint()
    {
        if (Vector3.Distance(transform.position, currentDestination.position) <= speed*Time.deltaTime)
        {
            SetNextPoint();
        }
    }*/
    private void Move()
    {

        /*Progress+=(Speed*slow/Path.CalculateLength())*Time.deltaTime;
    //need to add ground suppport
    // if colision, need to prioritise getting back in line
        Path.Evaluate(Progress, out Unity.Mathematics.float3 splinePos, out Unity.Mathematics.float3 tangent, out Unity.Mathematics.float3 upVector);
        //transform.position=new Vector3(splinePos.x,splinePos.y,splinePos.z);
        float closestAhead=10;
        Vector3 splineRight = Vector3.Cross(upVector, tangent).normalized;
        float targetOffset=0;
        
        foreach(PathFollower other in others)
        {
            float progressDiff = other.Progress - Progress;
            
            DB.Log(progressDiff);
            if (progressDiff < 0)
                continue;
            if(progressDiff<closestAhead)closestAhead=progressDiff;
            Vector3 delta = transform.position - other.transform.position;
            float lateralDistance = Vector3.Dot(delta, splineRight);

            float wantedDistance =
                stopDistance + stopDistance;//other.DetectionCollider.radius;

            float overlap = wantedDistance - Mathf.Abs(delta.magnitude*2);//need to be redone with difference between 2 axis or a distance/progress pytagore
            
            if (overlap > 0)
            {
                DB.Log("overlap"+ overlap+"w"+ wantedDistance+"d"+Vector3.Distance(other.transform.position,transform.position));
                GetComponent<Renderer>().material.color=Color.red;
                pointOffset += Mathf.Sign(lateralDistance) * overlap;
            }
            else
            {
                GetComponent<Renderer>().material.color=Color.red;
            }
            
            

            pointOffset = Mathf.Clamp(pointOffset,-1,1);
            
        }
        

        slow=1;
        if (closestAhead < slowDistance)
        {

            slow = Mathf.InverseLerp(stopDistance,slowDistance,closestAhead);
            slow = Mathf.Clamp(slow,0.1f,1f);
            DB.Log(Progress+"closest"+closestAhead);
            
        }
        targetOffset -= pointOffset * 2*slow;
        pointOffset = Mathf.Lerp(pointOffset,targetOffset,2 * Time.deltaTime);
        transform.position=new Vector3(splinePos.x,splinePos.y,splinePos.z)+Vector3.right*pointOffset;
        
        */
        


        
        transform.LookAt(target.position);
        transform.position+=Speed*Time.deltaTime*transform.forward;
        //Vector3 direction=(currentDestination.position-transform.position).normalized;
        //transform.position+=direction*speed*Time.deltaTime;
    }
    /*private void SetNextPoint()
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
