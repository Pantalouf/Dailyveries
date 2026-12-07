using UnityEngine;
using UnityEngine.SceneManagement;

public class OrderHUD : MonoBehaviour
{
    [SerializeField] private OrderManager manager;
    [SerializeField] private OrderView orderView;

    private void OnEnable()
    {
        manager.OnOrderStateChanged += HandleStateChanged;
    }

    private void OnDisable()
    {
        manager.OnOrderStateChanged -= HandleStateChanged;
    }

    private void Update()
    {
        OrderManager.OrderState state = manager._currentState;
        if (state == OrderManager.OrderState.Accepted || state == OrderManager.OrderState.PickedUp)
            orderView.ShowTime(manager._remainingTime);
    }

    private void HandleStateChanged(OrderManager.OrderState state)
    {
        orderView.ShowState(state);
    }
}
