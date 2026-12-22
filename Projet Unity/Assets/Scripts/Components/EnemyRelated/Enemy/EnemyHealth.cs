using UnityEngine;

public class EnemyHealth : MonoBehaviour, IDamageable
{
    
    [field:SerializeField] public float Health {get;private set;}
    [SerializeField] private float damageReduction=0.4f;
    public bool HasDMGReduction;
    
    void Start()
    {
        HasDMGReduction=false;
    }
    public void TakeDamage(float damage)
    {
        if(HasDMGReduction)Health-=damage*(1-damageReduction);
        else Health-=damage;
        DB.Log("Damage"+damage+"health"+Health);
        if (Health <= 0)
        {
            
            Destroy(gameObject);

        }
    }
    
}
