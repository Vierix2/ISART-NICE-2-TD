using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public interface ICharacter 
{
    public Dictionary<Type, object> Capabilities { get; }
    public void Add<T>(T capability);

    public bool TryGet<T>(out T capability);

}
