using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class WaveHandler : MonoBehaviour
{
    //need a SO for connection
    private int EnemyLeft=0;
    [SerializeField] private float timeBetweenWaves;
    [SerializeField] private WaveHandlerRes waveHandlerRes;
    [SerializeField] private WaveData[] waves = new WaveData[5];
    [SerializeField] private List<EnemySpawner> spawners;
    [SerializeField] private int StartOnThisWave=0;
    private int nTotalWave=0;
    private int CurrentWave=-1;
    private float time=0;
    private bool waitingForNextWave=true;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        time=0;
        
        nTotalWave=0;
        foreach(WaveData waveData in waves)
        {
            if (waveData.Elements != null&&waveData.Elements.Count>0)
            {
                nTotalWave++;
            }
        }
        if (StartOnThisWave < nTotalWave)
        {
            CurrentWave=StartOnThisWave-1;
        }
        waveHandlerRes.SubstractEnemyCountEvent+=SubstractEnemyCount;
    }

    // Update is called once per frame
    void Update()
    {
        if (waitingForNextWave&&CurrentWave<=nTotalWave)
        {
            time-=Time.deltaTime;
            //DB.Log(time);
            if (time<=0)
            {
                waitingForNextWave=false;
                StartNextWave();
                DB.Log("startwave");
            }
        }
    }
    private void StartNextWave()
    {
        CurrentWave++;
        for(int i=0; i<spawners.Count; i++)
        {
            WaveData wave=new WaveData();
            wave.Elements=new List<WaveElement>();
            foreach(WaveElement element in waves[CurrentWave].Elements)
            {
                if (element.PathIndex.Count() == 0)
                {
                    DB.LogError($"Element {waves[CurrentWave].Elements.IndexOf(element)} of wave {CurrentWave} has no valid path, check path index or exported spawner");
                }
                foreach(int index in element.PathIndex)
                {
                    if (index >= spawners.Count)
                    {
                        DB.LogError($"Element {waves[CurrentWave].Elements.IndexOf(element)} of wave {CurrentWave} has a invalid path (index>path number), check path index or exported spawner");
                   
                    }
                }
                if (element.PathIndex.Contains(i))
                {
                    wave.Elements.Add(element);
                    EnemyLeft+=element.Number;
                }
            }
            spawners[i].StartWave(wave);
        }
    }

    
    public void SubstractEnemyCount()
    {
        EnemyLeft--;
        DB.Log("Enemy Count - =" + EnemyLeft);
        if (EnemyLeft == 0)
        {
            DB.Log("endwave"+CurrentWave+(nTotalWave-1));
            if (CurrentWave == (nTotalWave-1))
            {
                DB.Log("LevelEnd");
            }
            else
            {
              time=timeBetweenWaves;
            waitingForNextWave=true;  
            }
            
        }
    }
    void OnDestroy()
    {
        
        waveHandlerRes.SubstractEnemyCountEvent-=SubstractEnemyCount;
    }
}
