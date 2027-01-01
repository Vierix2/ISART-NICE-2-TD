using System;
using System.Collections.Generic;
using UnityEngine;

public class GlobalInventory : MonoBehaviour
{
    public int GoldAmount { get; private set; }
    public List<TrapData> TrapList { get; private set; } = new List<TrapData>();
    public List<MutationData> MutationList { get; private set; } = new List<MutationData>();

    [SerializeField] private IntGameEvent addGoldEvent;
    [SerializeField] private ItemGameEvent addItemEvent;

    public event Action OnInventoryChanged;

    private void Awake()
    {
        DontDestroyOnLoad(transform.gameObject);
    }

    void Start()
    {
        addGoldEvent.gameEvent += AddGold;
        addItemEvent.gameEvent += AddItem;
    }

    public void AddGold(int pAmount)
    {
        GoldAmount += pAmount;
        OnInventoryChanged?.Invoke(); 
    }

    public void AddItem(IItem pItem)
    {
        if (pItem.GetType() == typeof(TrapData))
        {
            TrapList.Add((TrapData)pItem);
            OnInventoryChanged?.Invoke(); 
        }
        else if (pItem.GetType() == typeof(MutationData))
        {
            MutationList.Add((MutationData)pItem);
            OnInventoryChanged?.Invoke(); 
        }
    }

    public void OnDestroy()
    {
        addGoldEvent.gameEvent -= AddGold;
        addItemEvent.gameEvent -= AddItem;
    }
}