using UnityEngine;
using UnityEngine.EventSystems;

public class HUD : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{

    [SerializeField] GameObject test;
    public void OnPointerEnter(PointerEventData eventData)
    {
       test.SetActive(true);
    }
    public void OnPointerExit(PointerEventData eventData)
    {
        test.SetActive(false);

    }
}