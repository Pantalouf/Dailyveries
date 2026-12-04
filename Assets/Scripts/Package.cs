using UnityEngine;

public class Package : MonoBehaviour
{
    private OrderManager orderManager;


    public void Initialize(OrderManager manager)
    {
        orderManager = manager;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        orderManager.PickUp();
        Destroy(gameObject);
    }
}
