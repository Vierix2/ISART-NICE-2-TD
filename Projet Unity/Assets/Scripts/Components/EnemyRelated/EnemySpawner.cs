using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject EnemyPrefab;
    [SerializeField] private Path path;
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
            PathFollower enemy=Instantiate(EnemyPrefab,pathPoints[0].position,transform.rotation).GetComponent<PathFollower>();
            if (nb == 1)
            {
                enemy.GetComponent<Renderer>().material.color=Color.red;
            }
            enemy.Path=path;
            
            
        }
    }
}
