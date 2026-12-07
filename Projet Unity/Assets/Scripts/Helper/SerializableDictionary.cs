using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class SerializableDictionary<TKey, TValue> :
    ISerializationCallbackReceiver,
    IEnumerable<KeyValuePair<TKey, TValue>>
{
    [Serializable]
    public struct Entry
    {
        public TKey Key;
        public TValue Value;
    }
    
    [SerializeField]
    private List<Entry> entries = new();

    private Dictionary<TKey, TValue> dictionary = new();

    public int Count => dictionary.Count;

    public TValue this[TKey key]
    {
        get => dictionary[key];
        set => dictionary[key] = value;
    }

    public bool ContainsKey(TKey key)
    {
        
        return dictionary.ContainsKey(key);
    }

    public bool TryGetValue(TKey key, out TValue value)
    {
        return dictionary.TryGetValue(key, out value);
    }

    public void Add(TKey key, TValue value)
    {
        dictionary.Add(key, value);
    }

    public bool Remove(TKey key)
    {
        return dictionary.Remove(key);
    }

    public void Clear()
    {
        dictionary.Clear();
    }

    public void OnBeforeSerialize()
    {
        /*entries.Clear();

        foreach (var pair in dictionary)
        {
            entries.Add(new Entry
            {
                Key = pair.Key,
                Value = pair.Value
            });
        }*/
    }

    public void OnAfterDeserialize()
    {
        dictionary.Clear();

        foreach (var entry in entries)
        {
            if (!dictionary.ContainsKey(entry.Key))
                dictionary.Add(entry.Key, entry.Value);
        }
        
    }

    public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
    {
        return dictionary.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}