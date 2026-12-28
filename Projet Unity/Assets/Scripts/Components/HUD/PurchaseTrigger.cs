using UnityEngine;
using UnityEngine.Events;

public enum ResourceType
{
    Gold,
    Rune,
    Wisp
}

public class PurchaseTrigger : MonoBehaviour
{
    [Header("Référence")]
    [SerializeField] private ResourceCounters counters;

    [Header("Coût de l'achat")]
    [SerializeField] private ResourceType resourceType = ResourceType.Gold;
    [SerializeField] private int cost = 1;

    [Header("Actions")]
    [SerializeField] private UnityEvent onPurchaseSuccess;
    [SerializeField] private UnityEvent onPurchaseFailed;

    public void Buy()
    {
        if (counters == null) return;

        bool bought = false;

        switch (resourceType)
        {
            case ResourceType.Gold:
                bought = counters.TrySpendGold(cost);
                break;
            case ResourceType.Rune:
                bought = counters.TrySpendRunes(cost);
                break;
            case ResourceType.Wisp:
                bought = counters.TrySpendWisps(cost);
                break;
        }

        if (bought)
            onPurchaseSuccess?.Invoke();
        else
            onPurchaseFailed?.Invoke();
    }
}