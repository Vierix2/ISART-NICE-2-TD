using Unity.VisualScripting;
using UnityEngine;

public class Effect: IEffect
{   
    protected float Duration;
    protected EnemyBase entity;
    public Effect(float duration)
    {
        Duration=duration;
    }
    public virtual void Update()
    {
        Duration-=Time.deltaTime;
        if (Duration <= 0)
        {
            EndCondition();
        }
    }
    protected virtual void EndCondition()
    {
        entity.EndCondition(this);
    }
    public virtual void Init(EnemyBase enemyBase)
    {
        entity=enemyBase;
    }
    


}
