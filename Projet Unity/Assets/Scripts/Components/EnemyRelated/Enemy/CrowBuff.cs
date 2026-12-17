using UnityEngine;

public class CrowBuff : MonoBehaviour
{
    [SerializeField] private SphereCollider zone;

    void OnTriggerEnter(Collider other)
    {
        if(other.TryGetComponent(out EnemyHealth enemyHealth))
        {
            enemyHealth.HasDMGReduction=true;
        }
    }
    void OnTriggerExit(Collider other)
    {
        if(other.TryGetComponent(out EnemyHealth enemyHealth))
        {
            enemyHealth.HasDMGReduction=false;
        }
    }
}
