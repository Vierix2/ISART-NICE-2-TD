using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

public class GlobalInventory : MonoBehaviour
{
    public int GoldAmount { get; private set; }
    public List<TrapData> TrapList { get; private set; } = new List<TrapData>();
    public List<MutationData> MutationList { get; private set; } = new List<MutationData>();
    [SerializeField] private IntGameEvent addGoldEvent;
    [SerializeField] private ItemGameEvent addItemEvent;

    private void Awake()
    {
        DontDestroyOnLoad(transform.gameObject);
    }

    void Start()
    {
        addGoldEvent.gameEvent += AddGold;
        addItemEvent.gameEvent += AddItem;

    }

    void Update()
    {
        
    }

    public void AddGold(int pAmount)
    {
        GoldAmount += pAmount;
    }

    public void AddItem(IItem pItem)
    {
        if (pItem.GetType() == typeof(TrapData))
        {
            TrapList.Add((TrapData)pItem);
        }
        else if (pItem.GetType() == typeof(MutationData))
        {
            MutationList.Add((MutationData)pItem);
        }
    }

    public void OnDestroy()
    {
        addGoldEvent.gameEvent -= AddGold;
        addItemEvent.gameEvent -= AddItem;
    }
}
