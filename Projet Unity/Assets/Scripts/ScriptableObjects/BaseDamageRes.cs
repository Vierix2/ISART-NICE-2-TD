using System;
using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(fileName = "BaseDamageRes", menuName = "Scriptable Objects/BaseDamageRes")]
public class BaseDamageRes : ScriptableObject
{
    public event Action<float> TakeDamage;
    public void InflictDamageOnBase(float damage)
    {
        TakeDamage?.Invoke(damage);
    }

}


