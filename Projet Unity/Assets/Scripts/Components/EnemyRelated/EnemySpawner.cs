using System.Collections.Generic;
using System.Linq;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Splines;

public class EnemySpawner : MonoBehaviour
{
    
    [SerializeField] private SplineContainer path;
    [SerializeField] private int WaveToTest=0;
    [SerializeField] private EnemyData enemyData;
    [SerializeField] private WaveHandlerRes waveHandlerRes;
    
    private float time;
    
    [SerializeField] private WaveData[] waves = new WaveData[5];
    
    private float nextSpawn;
    private WaveSpreadData[] spreadedWave;
    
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
        int nEnemy=0;
        
        foreach(WaveSpreadData wave in spreadedWave)
        {
            
            foreach(WaveIndividualElement element in wave.Elements)
            {
                nEnemy++;
            }
        }
        waveHandlerRes.AddEnemyCount(nEnemy);
        waveHandlerRes.SetWaveNumber(spreadedWave.Count());
    }

    // Update is called once per frame
    void Update()
    {
        time+=Time.deltaTime;
        //Debug.Log("time"+time);
        if (time >= nextSpawn&&spreadedWave[WaveToTest].Elements.Count>0)
        {
            WaveIndividualElement element=spreadedWave[WaveToTest].Elements[0];
            //Debug.Log("spawn"+time);
            time=nextSpawn;
            EnemyBase enemy=Instantiate(enemyData.EnemyStats[element.Type].Prefab,transform.position,transform.rotation).GetComponent<EnemyBase>();
            if(spreadedWave[WaveToTest].Elements.Count>1)nextSpawn=spreadedWave[WaveToTest].Elements[1].TimeSinceStart;
            spreadedWave[WaveToTest].Elements.RemoveAt(0);
            enemy.AddComponent<EnemyHealth>(enemyData.EnemyStats[element.Type].Health);
            enemy.AddComponent<PathFollower>((path,enemyData.EnemyStats[element.Type].Speed));
            enemy.AddComponent<EnemyCollision>();
            
            
            
            
        }
    }
}
