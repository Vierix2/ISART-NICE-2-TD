using System;
using UnityEngine;

public class ResourceCounters : MonoBehaviour
{
    [Header("Events de Cams (lecture seule)")]
    [SerializeField] private IntGameEvent onGoldAdded;
    [SerializeField] private ItemGameEvent onItemAdded;

    [Header("Valeurs actuelles (debug / inspecteur)")]
    [SerializeField] private int goldCount;
    [SerializeField] private int runeCount;
    [SerializeField] private int wispCount;

    public int GoldCount => goldCount;
    public int RuneCount => runeCount;
    public int WispCount => wispCount;

    public event Action<int> OnGoldChanged;
    public event Action<int> OnRuneChanged;
    public event Action<int> OnWispChanged;

    private void OnEnable()
    {
        if (onGoldAdded != null)
            onGoldAdded.gameEvent += HandleGoldAdded;

        if (onItemAdded != null)
            onItemAdded.gameEvent += HandleItemAdded;
    }

    private void OnDisable()
    {
        if (onGoldAdded != null)
            onGoldAdded.gameEvent -= HandleGoldAdded;

        if (onItemAdded != null)
            onItemAdded.gameEvent -= HandleItemAdded;
    }

    private void Start()
    {
        NotifyAll();
    }

    private void HandleGoldAdded(int amount)
    {
        if (amount == 0) return;
        goldCount += amount;
        OnGoldChanged?.Invoke(goldCount);
    }

    private void HandleItemAdded(IItem item)
    {
        if (item == null) return;

        if (item is TrapData)
        {
            runeCount++;
            OnRuneChanged?.Invoke(runeCount);
        }
        else if (item is MutationData)
        {
            wispCount++;
            OnWispChanged?.Invoke(wispCount);
        }
    }

    //a appeler plus tard pour les achats

    public bool TrySpendGold(int amount)
    {
        if (amount <= 0 || goldCount < amount)
            return false;

        goldCount -= amount;
        OnGoldChanged?.Invoke(goldCount);
        return true;
    }

    public bool TrySpendRunes(int amount)
    {
        if (amount <= 0 || runeCount < amount)
            return false;

        runeCount -= amount;
        OnRuneChanged?.Invoke(runeCount);
        return true;
    }

    public bool TrySpendWisps(int amount)
    {
        if (amount <= 0 || wispCount < amount)
            return false;

        wispCount -= amount;
        OnWispChanged?.Invoke(wispCount);
        return true;
    }

    public void NotifyAll()
    {
        OnGoldChanged?.Invoke(goldCount);
        OnRuneChanged?.Invoke(runeCount);
        OnWispChanged?.Invoke(wispCount);
    }
}