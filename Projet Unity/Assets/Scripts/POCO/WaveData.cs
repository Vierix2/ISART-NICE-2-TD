using System.Collections.Generic;
using UnityEngine;
using System;

[Serializable]
public struct WaveData
{
    public List<WaveElement> Elements;
    public enum EEnemyType
    {
        Spirit,
        Golem,
        Crow
    }
    
}
[Serializable]
public struct WaveSpreadData
{
    public List<WaveIndividualElement> Elements;
    public static WaveSpreadData Spread(WaveData waveData)
    {
        WaveSpreadData wave=new WaveSpreadData();
        wave.Elements=new List<WaveIndividualElement>();
        foreach(WaveElement element in waveData.Elements)
        {
            
            for(int i=0; i<element.Number; i++)
            {
                wave.Elements.Add(WaveIndividualElement.Init(element.Type,element.TimeSinceStart+i*element.IntervalIfMany));
            }
            
        }
        wave.Elements.Sort((a, b) => a.TimeSinceStart.CompareTo(b.TimeSinceStart));
        return wave;
    }
}
[Serializable]
public struct WaveElement
{
    public WaveData.EEnemyType Type;
    public float TimeSinceStart;
    public int Number;
    public float IntervalIfMany;
    public int[] PathIndex;
    
}
[Serializable]
public struct WaveIndividualElement
{
    
    public WaveData.EEnemyType Type;
    public float TimeSinceStart;
    public static WaveIndividualElement Init(WaveData.EEnemyType type, float timeSinceStart)
    {
        WaveIndividualElement element=new WaveIndividualElement();
        element.Type=type;
        element.TimeSinceStart=timeSinceStart;
        return element;
    }
}
