using UnityEngine;

public class Package : MonoBehaviour
{
    private OrderManager orderManager;

    public void Initialize(OrderManager manager)
    {
        orderManager = manager;
        orderManager.OnOrderStateChanged += HandleOrderState;
    }

    private void OnDestroy()
    {
        if (orderManager != null)
            orderManager.OnOrderStateChanged -= HandleOrderState;
    }

    private void HandleOrderState(OrderManager.OrderState orderState)
    {
        if (orderState == OrderManager.OrderState.Failed)
            Destroy(gameObject);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (orderManager._currentState != OrderManager.OrderState.Accepted) return;

        orderManager.PickUp();
        Destroy(gameObject);
    }
}
