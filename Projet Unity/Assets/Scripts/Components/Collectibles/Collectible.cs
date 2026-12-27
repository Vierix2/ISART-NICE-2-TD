using UnityEngine;
using System.Collections.Generic;
using Unity.VisualScripting;

public enum ECollectibleType
{
    NONE,
    GOLD,
    TRAP,
    MUTATION
}

public class Collectible : MonoBehaviour
{
    [Header("Base")]
    [SerializeField] private List<Transform> posList;
    [SerializeField] private ECollectibleType collectibleType;
    [SerializeField] private Transform visual;
    [SerializeField] private Collider customCollider;
    //this isn't an optional field to fill out! Make sure to move the collider component to Collectible directly, NOT the visual.

    [Header("Gold settings")]
    [SerializeField] private IntGameEvent addGold;
    [SerializeField] private int goldAmount;

    [Header("Item settings")]
    [SerializeField] private ItemGameEvent addItem;

    [Header("Trap settings")]
    

    [Header("Mutation settings")]

    private int progress = 0;
    private IItem item;

    void Start()
    {
        //i have to restructure all this


        //gold is checked first because most collectibles will be gold. this way it doesnt need 3 other ifs.
        if (collectibleType == ECollectibleType.GOLD) 
        {
            //pass
        } 
        else if (collectibleType == ECollectibleType.TRAP)
        {
            //item = new TrapData();
        }
        else
        {
            item = new MutationData();
        }

        UpdateVisual();

    }

    void Update()
    {
        
    }

    public void Collect()
    {

        if (progress < posList.Count -1)
        {
            progress += 1;
            UpdateVisual();
        }
        else
        {
            if (collectibleType == ECollectibleType.GOLD)
            {
                addGold?.CallEvent(goldAmount);
                Debug.Log("Collected "+ goldAmount+ " Gold");
            }
            else
            {
                addItem?.CallEvent(item);
                Debug.Log("Collected " + collectibleType.ToString());
            }
        }


        
    }

    private void UpdateVisual()
    {
        visual.transform.position = posList[progress].position;
    }

}
