using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public interface IDamageable
{
    public float Health { get; }
    public void TakeDamage(float Damage);

}