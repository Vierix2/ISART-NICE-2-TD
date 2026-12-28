using TMPro;
using UnityEngine;

public class ResourceHUD : MonoBehaviour
{
    [Header("Source des compteurs")]
    [SerializeField] private ResourceCounters counters;

    [Header("Textes UI")]
    [SerializeField] private TMP_Text goldText;
    [SerializeField] private TMP_Text runeText;
    [SerializeField] private TMP_Text wispText;

    [Header("Format d'affichage")]
    [SerializeField] private string goldPrefix = "";
    [SerializeField] private string runePrefix = "";
    [SerializeField] private string wispPrefix = "";

    private void OnEnable()
    {
        if (counters == null) return;

        counters.OnGoldChanged += UpdateGold;
        counters.OnRuneChanged += UpdateRune;
        counters.OnWispChanged += UpdateWisp;

        UpdateGold(counters.GoldCount);
        UpdateRune(counters.RuneCount);
        UpdateWisp(counters.WispCount);
    }

    private void OnDisable()
    {
        if (counters == null) return;

        counters.OnGoldChanged -= UpdateGold;
        counters.OnRuneChanged -= UpdateRune;
        counters.OnWispChanged -= UpdateWisp;
    }

    private void UpdateGold(int value)
    {
        if (goldText != null)
            goldText.text = goldPrefix + value;
    }

    private void UpdateRune(int value)
    {
        if (runeText != null)
            runeText.text = runePrefix + value;
    }

    private void UpdateWisp(int value)
    {
        if (wispText != null)
            wispText.text = wispPrefix + value;
    }
}