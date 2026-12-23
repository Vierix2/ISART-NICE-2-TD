using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class OpenUp : MonoBehaviour
{
    [SerializeField] private GameObject ListButton;
    public void OnPopUpPressed()
    {
        ListButton.SetActive(true);
    }
}
