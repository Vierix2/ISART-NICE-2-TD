using UnityEngine;

public class CollectibleCollector : MonoBehaviour
{




    void Start()
    {
        
    }

    void Update()
    {
        
    }

    public void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.TryGetComponent<Collectible>(out Collectible lCollectible))
        {
            lCollectible.Collect();
        }
    }

}
