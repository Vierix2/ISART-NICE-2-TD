using UnityEngine;

public enum ETrapElement
{
    NONE,
    ICE,
    FIRE,
}

public class TrapData : IItem
{
    public ETrapElement Element { get; private set; }

    public TrapData(ETrapElement pElement)
    {
        Element = pElement;
    }

}
