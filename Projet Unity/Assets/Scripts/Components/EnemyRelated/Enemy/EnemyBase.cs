using UnityEngine;
using System;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
public class EnemyBase : MonoBehaviour, ICharacter
{
    [SerializeField] private WaveHandlerRes waveHandlerRes;
    public Dictionary<Type, object> Capabilities { get; private set;}
    public void Add<T>(T capability) => Capabilities[typeof(T)] = capability;
    public void AddComponent<T>(object dependency=null) where T : Component,ICharacterComponent
    {
        T capability= gameObject.AddComponent<T>();
        capability.Init(dependency);
        Capabilities[typeof(T)] = capability;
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
    void OnDestroy()
    {
        waveHandlerRes.SubstractEnemyCount();
    }
}
