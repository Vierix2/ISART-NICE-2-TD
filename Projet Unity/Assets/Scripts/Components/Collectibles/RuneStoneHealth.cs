using System;
using UnityEngine;

public class RuneStoneHealth : MonoBehaviour, IDamageable
{
    
    [field:SerializeField] public float Health {get;private set;}
    public Action HealthDepleted { get; set; } 
    public void TakeDamage(float damage)
    {
        Health-=damage;
        //DB.Log("Damage"+damage+"health"+Health);
        if (Health <= 0)
        {
            HealthDepleted?.Invoke();

        }
    }
    
}
