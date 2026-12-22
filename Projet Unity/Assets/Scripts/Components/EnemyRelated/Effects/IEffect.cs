using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public interface IEffect 
{
    public void Init(EnemyBase enemyBase);
    public void Update();

}
