using System.Collections.Generic;
using UnityEngine;

public class Gold : MonoBehaviour, ICollectible
{
    //All collectibles could have been coded better in a more modular way, but issues kept on coming up.
    //I retreated back to just a working version, even if it's significantly less complex and doesn't allow for much legroom.

    [SerializeField] private IntGameEvent addGoldEvent;
    [SerializeField] private int goldAmount;


    public void Collect()
    {
        addGoldEvent?.CallEvent(goldAmount);
        Debug.Log("Collected " + goldAmount + " Gold");
        Destroy(gameObject);
    }

}
