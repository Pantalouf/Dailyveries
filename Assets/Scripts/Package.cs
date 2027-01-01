using UnityEngine;

public class Package : MonoBehaviour
{
    private OrderManager orderManager;
    public static event System.Action OnPackageMissed;

    public void Initialize(OrderManager manager)
    {
        orderManager = manager;
        orderManager.OnOrderStateChanged += HandleOrderState;
    }

    private void OnDestroy()
    {        
        if (orderManager == null) return;

        orderManager.OnOrderStateChanged -= HandleOrderState;

        //Le joueur rate le colis
        if (orderManager._currentState == OrderManager.OrderState.Accepted)
            OnPackageMissed?.Invoke();
    }

    private void HandleOrderState(OrderManager.OrderState orderState)
    {
        if (orderState == OrderManager.OrderState.Failed)
            Destroy(gameObject);
    }

    //Le joueur ramasse le colis
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (orderManager._currentState != OrderManager.OrderState.Accepted) return;

        orderManager.PickUp();
        Destroy(gameObject);
    }
}
