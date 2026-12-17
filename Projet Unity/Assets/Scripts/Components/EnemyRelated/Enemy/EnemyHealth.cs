using UnityEngine;

public class EnemyHealth : MonoBehaviour, IDamageable
{
    
    [field:SerializeField] public float Health {get;private set;}
    public void TakeDamage(float damage)
    {
        Health-=damage;
        DB.Log("Damage"+damage+"health"+Health);
        if (Health <= 0)
        {
            
            Destroy(gameObject);

        }
    }
    
}
