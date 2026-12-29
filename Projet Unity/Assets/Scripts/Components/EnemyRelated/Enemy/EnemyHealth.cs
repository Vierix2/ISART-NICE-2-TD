using UnityEngine;

public class EnemyHealth : MonoBehaviour, IDamageable
{
    
    public float Health {get;private set;}
    [SerializeField] private float damageReduction=0.4f;
    [SerializeField] private EnemyData enemyData;
    public bool HasDMGReduction;
    
    void Start()
    {
        Health=enemyData.EnemyStats[GetComponent<EnemyBase>().GetEnemyType()].Health;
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
