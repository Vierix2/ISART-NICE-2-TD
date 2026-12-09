using UnityEngine;

public class TowerTargetSystem : MonoBehaviour
{

    private float tickbeforeaction = 0.5f;
    private float itick = 0;


    // Update is called once per frame
    void Update()
    {
        itick += Time.deltaTime;
        if (itick >= tickbeforeaction)
        {
            Quaternion newRotation = new Quaternion(Random.Range(-90f,90f),Random.Range(-90f,90f),Random.Range(-90f,90f),0);
            transform.rotation = Quaternion.Lerp(transform.rotation, newRotation, (float)Time.deltaTime*2%1);
            itick = 0;
        }
    }
}
