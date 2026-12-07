using UnityEngine;

public abstract class OrderView : MonoBehaviour
{
    public abstract void ShowState(OrderManager.OrderState state);
    public abstract void ShowTime(float remainingTime);
}
