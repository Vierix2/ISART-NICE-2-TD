using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject EnemyPrefab;
    [SerializeField] private Path path;
    [SerializeField] private PathFollower.EMode mode;
    private List<Transform> pathPoints;
    private float timeleft;
    [SerializeField]private float timeBetweenSpawn=3;
    [SerializeField]private int nb=2;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pathPoints=path.GetPathPoints();
    }

    // Update is called once per frame
    void Update()
    {
        timeleft-=Time.deltaTime;
        if (timeleft <= 0 && nb>0)
        {
            timeleft=timeBetweenSpawn;
            nb--;
            Debug.Log("spawn");
            EnemyBase enemy=Instantiate(EnemyPrefab,pathPoints[0].position,transform.rotation).GetComponent<EnemyBase>();
            
            enemy.AddComponent<EnemyHealth>();
            enemy.AddComponent<PathFollower>();
            if(enemy.TryGet(out PathFollower pathFollower))
            {
                pathFollower.Path=path;
                pathFollower.Mode=mode;
            }
            
            
        }
    }
}
