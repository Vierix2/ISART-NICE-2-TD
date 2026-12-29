using System.Collections.Generic;
using System.Linq;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Splines;

public class EnemySpawner : MonoBehaviour
{
    
    [SerializeField] private SplineContainer path;
    [SerializeField] private GameObject container;


    [SerializeField] private WaveHandlerRes waveHandlerRes;
    
    private float time;
    [SerializeField] private SerializableDictionary<WaveData.EEnemyType,GameObject> Prefabs;
    
    //[SerializeField] private WaveData[] waves = new WaveData[5];
    
    private float nextSpawn;
    private WaveSpreadData spreadedWave;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        path.Evaluate(0, out float3 position,out float3 tangent, out float3 upVector);
        transform.position=position;
        
        
    }
    public void StartWave(WaveData wave)
    {
        spreadedWave=new WaveSpreadData();
        
        if(wave.Elements!=null&&wave.Elements.Count>0)spreadedWave=WaveSpreadData.Spread(wave);
        else return;
        foreach(WaveIndividualElement element in spreadedWave.Elements)
        {
            DB.Log("Type"+element.Type.ToString()+" time"+element.TimeSinceStart);
        }
        NextWave();
    }    
    private void NextWave()
    {

        nextSpawn=spreadedWave.Elements[0].TimeSinceStart;
        time=0;
    }

    // Update is called once per frame
    void Update()
    {
        time+=Time.deltaTime;
        //Debug.Log("time"+time);
        if (time >= nextSpawn&&spreadedWave.Elements!=null&&spreadedWave.Elements.Count>0)
        {
            WaveIndividualElement element=spreadedWave.Elements[0];
            Debug.Log("spawn"+element.Type);
            time=nextSpawn;

            PathFollower enemy;
            if(container!=null)enemy=Instantiate(Prefabs[element.Type],transform.position,transform.rotation,container.transform).GetComponent<PathFollower>();
            else enemy=Instantiate(Prefabs[element.Type],transform.position,transform.rotation).GetComponent<PathFollower>();
            
            if(spreadedWave.Elements.Count>1)nextSpawn=spreadedWave.Elements[1].TimeSinceStart;
            spreadedWave.Elements.RemoveAt(0);
            enemy.Path=path;
            
            
            
            
        }
    }
}
