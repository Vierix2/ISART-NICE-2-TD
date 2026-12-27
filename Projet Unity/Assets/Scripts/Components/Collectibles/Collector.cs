using UnityEngine;

public class Collector : MonoBehaviour
{

    void Start()
    {
        
    }

    void Update()
    {
        
    }


    public void OnTriggerEnter(Collider other)
    {
        Debug.Log("collision");
        if (other.gameObject.TryGetComponent<ICollectible>(out ICollectible lCollectible))
        {
            Debug.Log("found collectible");
            lCollectible.Collect();
        }


        
    }

}
