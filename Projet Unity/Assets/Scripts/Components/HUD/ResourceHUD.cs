using TMPro;
using UnityEngine;

public class ResourceHUD : MonoBehaviour
{
    [Header("Source unique")]
    [SerializeField] private GlobalInventory globalInventory;

    [Header("Textes UI")]
    [SerializeField] private TMP_Text goldText;
    [SerializeField] private TMP_Text runeText;
    [SerializeField] private TMP_Text wispText;

    private void OnEnable()
    {
        if (globalInventory == null) return;

        globalInventory.OnInventoryChanged += RefreshUI;
        RefreshUI();
    }

    private void OnDisable()
    {
        if (globalInventory == null) return;

        globalInventory.OnInventoryChanged -= RefreshUI;
    }

    private void RefreshUI()
    {
        if (goldText != null)
            goldText.text = globalInventory.GoldAmount.ToString();

        if (runeText != null)
            runeText.text = globalInventory.TrapList.Count.ToString();

        if (wispText != null)
            wispText.text = globalInventory.MutationList.Count.ToString();
    }
}