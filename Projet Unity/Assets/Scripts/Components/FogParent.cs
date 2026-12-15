using UnityEngine;
using System.Collections.Generic;

public class FogParent : MonoBehaviour
{
    //This class should be assigned to an empty object that has the fog models of an entire area as its children. 
    //Once the level of the game has reached unlockLevel, the fog dissapears. Unclear if this should be instant or have an animation.
    //For now this class is very empty because the meta-progression hasn't been designed, so it's still unclear where the class will get the information from.


    [SerializeField] private int unlockLevel;

    //this is defined so the class doesnt have to use GetChildren multiple times, as this is ressource consuming.
    private GameObject[] children; 


    void Start()
    {
        Transform[] lList= GetComponentsInChildren<Transform>();
        children = new GameObject[lList.Length];
        for (int i = 0; i < lList.Length; i++)
        {
            children[i] = lList[i].gameObject;
        }

    }

    
    private void Unlock()
    {
        for (int i = 0; i < children.Length; i++)
        {
            children[i].SetActive(false);
            //note: this line might be chnaged later. This will make objects dissapear, but also generally make it so the physics engine doesn't process them.
            //could be redefined as a fade-out possibly?
        }
    }



    public void OnDestroy()
    {
        
    }
}
