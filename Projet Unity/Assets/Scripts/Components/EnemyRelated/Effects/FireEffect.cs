using Unity.VisualScripting;
using UnityEngine;

public class FireEffect: Effect
{   
    float DPS;
    public FireEffect(float duration,float dps):base(duration)
    {
        DPS=dps;
    }
    public override void Update()
    {
        base.Update();
        if(entity.TryGetComponent(out EnemyHealth enemyHealth))
        {
            enemyHealth.TakeDamage(DPS*Time.deltaTime);
        }
    }
    public override void Init(EnemyBase enemyBase)
    {
        base.Init(enemyBase);
    }


}
