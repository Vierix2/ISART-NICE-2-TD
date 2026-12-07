using System.Collections.Generic;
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
        
    }

    // Update is called once per frame
    void Update()
    {
        time+=Time.deltaTime;
        if (time >= nextSpawn&&spreadedWave[WaveToTest].Elements.Count>0)
        {
            time=nextSpawn;
            Debug.Log("spawn");
            EnemyBase enemy=Instantiate(factory[spreadedWave[WaveToTest].Elements[0].Type],transform.position,transform.rotation).GetComponent<EnemyBase>();
            if(spreadedWave[WaveToTest].Elements.Count>1)nextSpawn=spreadedWave[WaveToTest].Elements[1].TimeSinceStart;
            spreadedWave[WaveToTest].Elements.RemoveAt(0);
            enemy.AddComponent<EnemyHealth>();
            enemy.AddComponent<PathFollower>();
            enemy.AddComponent<EnemyCollision>();
            if(enemy.TryGet(out PathFollower pathFollower))
            {
                pathFollower.Path=path;
            }
            
            
        }
    }
}
