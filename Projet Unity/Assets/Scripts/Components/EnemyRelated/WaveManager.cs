using UnityEngine;

public class WaveManager : MonoBehaviour
{
    //need a SO for connection
    private int EnemyLeft=0;
    [SerializeField] private float timeBetweenWaves;
    [SerializeField] private WaveHandlerRes waveHandlerRes;
    private int nTotalWave=0;
    
    private float time=0;
    private bool waitingForNextWave=false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        time=0;
        waveHandlerRes.SetWaveNumberEvent+=SetWaveNumber;
        waveHandlerRes.AddEnemyCountEvent+=AddEnemyCount;
        waveHandlerRes.SubstractEnemyCountEvent+=SubstractEnemyCount;
    }

    // Update is called once per frame
    void Update()
    {
        if (waitingForNextWave&&waveHandlerRes.CurrentWave<=nTotalWave)
        {
            time-=Time.deltaTime;
            if (time<=0)
            {
                waveHandlerRes.SetNextWave();
                DB.Log("startwave");
            }
        }
    }
    public void SetWaveNumber(int nWave)
    {
        if (nWave > nTotalWave)
        {
            nTotalWave=nWave;
        }
    }

    public void AddEnemyCount(int enemyToAdd)
    {
        EnemyLeft+=enemyToAdd;
        // DB.Log("Enemy Count + =" + EnemyLeft);
    }
    public void SubstractEnemyCount()
    {
        EnemyLeft--;
        // DB.Log("Enemy Count - =" + EnemyLeft);
        if (EnemyLeft == 0)
        {
            DB.Log("endwave");
            time=timeBetweenWaves;
            waitingForNextWave=true;
        }
    }
    void OnDestroy()
    {
        waveHandlerRes.SetWaveNumberEvent-=SetWaveNumber;
        waveHandlerRes.AddEnemyCountEvent-=AddEnemyCount;
        waveHandlerRes.SubstractEnemyCountEvent-=SubstractEnemyCount;
    }
}
