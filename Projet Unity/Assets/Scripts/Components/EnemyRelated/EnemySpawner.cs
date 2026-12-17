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
    
    [SerializeField] private WaveData[] waves = new WaveData[5];
    
    private float nextSpawn;
    private WaveSpreadData[] spreadedWave;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        waveHandlerRes.StartNextWave+=NextWave;
        path.Evaluate(0, out float3 position,out float3 tangent, out float3 upVector);
        transform.position=position;
        spreadedWave=new WaveSpreadData[waves.Length];
        for(int i=0; i < waves.Length; i++)
        {
            DB.Log(waves[i]);
            if(waves[i].Elements!=null)spreadedWave[i]=WaveSpreadData.Spread(waves[i]);
        }
        foreach(WaveIndividualElement element in spreadedWave[waveHandlerRes.CurrentWave].Elements)
        {
            DB.Log("Type"+element.Type.ToString()+" time"+element.TimeSinceStart);
        }
        NextWave();
        
    }
    private void NextWave()
    {
        int nEnemy=0;
        
        
            foreach(WaveIndividualElement element in spreadedWave[waveHandlerRes.CurrentWave].Elements)
            {
                nEnemy++;
            }
        
        waveHandlerRes.AddEnemyCount(nEnemy);
        
        nextSpawn=spreadedWave[waveHandlerRes.CurrentWave].Elements[0].TimeSinceStart;
        time=0;
    }

    // Update is called once per frame
    void Update()
    {
        time+=Time.deltaTime;
        //Debug.Log("time"+time);
        if (time >= nextSpawn&&spreadedWave[waveHandlerRes.CurrentWave].Elements.Count>0)
        {
            WaveIndividualElement element=spreadedWave[waveHandlerRes.CurrentWave].Elements[0];
            //Debug.Log("spawn"+time);
            time=nextSpawn;

            PathFollower enemy;
            if(container!=null)enemy=Instantiate(Prefabs[element.Type],transform.position,transform.rotation,container.transform).GetComponent<PathFollower>();
            else enemy=Instantiate(Prefabs[element.Type],transform.position,transform.rotation).GetComponent<PathFollower>();
            
            if(spreadedWave[waveHandlerRes.CurrentWave].Elements.Count>1)nextSpawn=spreadedWave[waveHandlerRes.CurrentWave].Elements[1].TimeSinceStart;
            spreadedWave[waveHandlerRes.CurrentWave].Elements.RemoveAt(0);
            enemy.Path=path;
            
            
            
            
        }
    }
}
