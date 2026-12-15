using UnityEngine;

public class EnemyHealth : MonoBehaviour, IDamageable
{
    
    [field:SerializeField] public float Health {get;private set;}
    public void TakeDamage(float damage)
    {
        Health-=damage;
        if (Health <= 0)
        {
            DB.Log("Damage"+damage+"health"+Health);
            Destroy(gameObject);

        }
    }
    
}
