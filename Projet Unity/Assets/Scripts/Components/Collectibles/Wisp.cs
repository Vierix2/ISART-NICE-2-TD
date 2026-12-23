using System.Collections.Generic;
using UnityEngine;
using static UnityEditor.Timeline.Actions.MenuPriority;

public class Wisp : MonoBehaviour, ICollectible
{
    [Header("Base")]
    //The positions in this list need to be on another object at the same level or higher than this component.
    [SerializeField] private List<Transform> posList; 
    [SerializeField] private ItemGameEvent addItemEvent;
    [SerializeField] private float maxDetectionRadius = 3;

    [Header("Item settings")]
    //To be filled out once MutationData has more going on


    private int progress = 0;
    private IItem item;
    private int posCount; //this is just for optimisation
    private SphereCollider actualCollider; //unity goes on a crying fit if you call it collider but the collider property is deprecated so you cant use it.
    //also Collider needs to be a SphereCollider!!

    void Start()
    {
        item = new MutationData();
        posCount = posList.Count;
        actualCollider = (SphereCollider) GetComponent<Collider>();
        UpdatePosAndCollision();
    }

    public void Collect()
    {
        if (progress < posCount - 1)
        {
            progress += 1;
            UpdatePosAndCollision();
        }
        else
        {
            addItemEvent?.CallEvent(item);
            Debug.Log("Collected Mutation");
            Destroy(gameObject);
        }
    }

    private void UpdatePosAndCollision()
    {
        transform.position = posList[progress].position;
        actualCollider.radius = Mathf.Lerp(maxDetectionRadius, 1, ((float)progress+1f)/(float)posCount);
        //these force-types are necessary even if VSCode says otherwise!
        //Debug.Log(Mathf.Lerp(1, maxDetectionRadius, ((float)progress + 1f) / (float)posCount));
    }
    void Update()
    {
        
    }
}
