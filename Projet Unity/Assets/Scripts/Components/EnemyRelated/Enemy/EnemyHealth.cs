using UnityEngine;

public class EnemyHealth : MonoBehaviour, IDamageable
{
    public float Health {get;private set;}
    public void TakeDamage(float damage)
    {
        Health-=damage;
        if (Health <= 0)
        {
            DB.Log("Damage"+damage+"health"+Health);
            Destroy(gameObject);

        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
