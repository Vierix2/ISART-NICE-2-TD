using UnityEngine;

public class Base : MonoBehaviour,IDamageable
{   
    [SerializeField] private BaseDamageRes baseDamageRes;
    [field:SerializeField] public float Health {get;private set;}
    void Start()
    {
        baseDamageRes.TakeDamage+=TakeDamage;
    }
    public void TakeDamage(float damage)
    {
        Health-=damage;
        DB.Log("Damage"+damage+"health"+Health);
        if (Health <= 0)
        {
            
            Destroy(gameObject);
            DB.Log("Loss");

        }
    }
    void OnDestroy()
    {
        baseDamageRes.TakeDamage-=TakeDamage;
    }


}
