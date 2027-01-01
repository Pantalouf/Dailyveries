using System;
using UnityEngine;

public class OrderManager : MonoBehaviour
{
    public enum OrderState { None, Accepted, PickedUp, Delivered, Failed };
    private OrderState currentState = OrderState.None;
    public OrderState _currentState => currentState;

    public event Action<OrderState> OnOrderStateChanged;

    [SerializeField] private float orderDuration = 30.0f;
    private float orderTimer;
    public float _remainingTime => orderTimer;

    //Timer de livraison
    private void Update()
    {
        if (currentState != OrderState.Accepted && currentState != OrderState.PickedUp) return;
        orderTimer -= Time.deltaTime;
        if (orderTimer <= 0.0f) Fail();
    }

    private void SetState(OrderState newState)
    {
        currentState = newState;
        OnOrderStateChanged?.Invoke(newState);
    }

    public void AcceptOrder()
    {
        if (currentState != OrderState.None) return;
        orderTimer = orderDuration;
        SetState(OrderState.Accepted);
    }

    public void PickUp()
    {
        if (currentState != OrderState.Accepted) return;
        SetState(OrderState.PickedUp);
    }

    public void Deliver()
    {
        if (currentState != OrderState.PickedUp) return;
        SetState(OrderState.Delivered);
        SetState(OrderState.None);
    }

    public void Fail()
    {
        if (currentState != OrderState.PickedUp && currentState != OrderState.Accepted) return;
        SetState(OrderState.Failed);
        SetState(OrderState.None);
    }
}
