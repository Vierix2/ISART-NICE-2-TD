using UnityEngine;
using System;
using System.Collections.Generic;
public class EnemyBase : MonoBehaviour, ICharacter
{
    public Dictionary<Type, object> Capabilities { get; private set;}
    public void Add<T>(T capability) => Capabilities[typeof(T)] = capability;
    public void AddComponent<T>() where T : Component
    {
        Add(gameObject.AddComponent<T>());
    }
    public bool TryGet<T>(out T capability)
    {
        bool found = Capabilities.TryGetValue(typeof(T), out var c);
        capability = found ? (T)c : default;
        return found;
    }
    void Awake()
    {
        Capabilities=new Dictionary<Type, object>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
