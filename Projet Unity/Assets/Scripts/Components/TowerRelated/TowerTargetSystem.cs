using System;
using UnityEngine;

public class TowerTargetSystem : MonoBehaviour
{

    private float _tickbeforeaction = 0.1f;
    private float _itick = 0;
    private ITower tower;
    private ITargetType targetType;


    // Update is called once per frame
    void Update()
    {
        // itick += Time.deltaTime;
        // Quaternion newRotation = Quaternion.identity;
        // if (itick >= tickbeforeaction)
        // {
        //     newRotation = new Quaternion(0,this.transform.rotation.y + 10,0,0);
        //     itick = 0;
        // }
        // transform.rotation = Quaternion.Lerp(transform.rotation, newRotation, Time.deltaTime * 1.9f);
    }

    public void Initialisation(ITower towerToGive)
    {
        tower = towerToGive;   
    }

    public ITargetType ChangeTowerTargeting(ITargetType newTargetType)
    {
        targetType = newTargetType;
        return targetType;
    }
}