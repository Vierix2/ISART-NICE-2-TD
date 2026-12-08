using System.Collections.Generic;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Splines;

public class EnemySpawner : MonoBehaviour
{
    
    [SerializeField] private SplineContainer path;
    [SerializeField] private int WaveToTest=0;
    
    
    private float time;
    
    [SerializeField] private SerializableDictionary<EEnemyType,GameObject> factory;
    [SerializeField] private WaveData[] waves = new WaveData[5];
    
    private float nextSpawn;
    private WaveSpreadData[] spreadedWave;
    public enum EEnemyType
    {
        Spirit,
        Golem,
        Crow
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        path.Evaluate(0, out float3 position,out float3 tangent, out float3 upVector);
        transform.position=position;
        spreadedWave=new WaveSpreadData[waves.Length];
        for(int i=0; i < waves.Length; i++)
        {
            DB.Log(waves[i]);
            if(waves[i].Elements!=null)spreadedWave[i]=WaveSpreadData.Spread(waves[i]);
        }
        foreach(WaveIndividualElement element in spreadedWave[WaveToTest].Elements)
        {
            DB.Log("Type"+element.Type.ToString()+" time"+element.TimeSinceStart);
        }
        nextSpawn=spreadedWave[WaveToTest].Elements[0].TimeSinceStart;
        
    }

    // Update is called once per frame
    void Update()
    {
        time+=Time.deltaTime;
        //Debug.Log("time"+time);
        if (time >= nextSpawn&&spreadedWave[WaveToTest].Elements.Count>0)
        {
            
            //Debug.Log("spawn"+time);
            time=nextSpawn;
            EnemyBase enemy=Instantiate(factory[spreadedWave[WaveToTest].Elements[0].Type],transform.position,transform.rotation).GetComponent<EnemyBase>();
            if(spreadedWave[WaveToTest].Elements.Count>1)nextSpawn=spreadedWave[WaveToTest].Elements[1].TimeSinceStart;
            spreadedWave[WaveToTest].Elements.RemoveAt(0);
            enemy.AddComponent<EnemyHealth>();
            enemy.AddComponent<PathFollower>();
            enemy.AddComponent<EnemyCollision>();
            if(enemy.TryGet(out PathFollower pathFollower))
            {
                /*SplineAnimate animate=new GameObject().AddComponent<SplineAnimate>();
                animate.AnimationMethod=SplineAnimate.Method.Speed;
                animate.Loop=SplineAnimate.LoopMode.Once;
                animate.Container=path;
                animate.MaxSpeed=pathFollower.Speed;
                animate.Play();
                pathFollower.Target=animate.gameObject.transform;*/
                pathFollower.Path=path;
            }
            
            
        }
    }
}
