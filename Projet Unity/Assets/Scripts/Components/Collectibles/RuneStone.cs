using UnityEngine;

public class RuneStone : MonoBehaviour
{
    [Header("Base")]
    [SerializeField] private ItemGameEvent addItemEvent;

    [Header("Item settings")]
    [SerializeField] private ETrapElement trapElement;


    private RuneStoneHealth health;
    private IItem item;

    void Start()
    {
        health = GetComponent<RuneStoneHealth>();
        health.HealthDepleted += OnDepleted;

        item = new TrapData(trapElement);

    }

    void Update()
    {
        
    }

    private void OnDepleted()
    {
        addItemEvent.CallEvent(item);
        Debug.Log("Collected Trap");
        Destroy(gameObject);
    }

    public void OnDestroy()
    {
        health.HealthDepleted -= OnDepleted;
    }

}
