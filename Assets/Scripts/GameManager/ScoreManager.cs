using System;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    [SerializeField] private int basePoints = 100;
    [SerializeField] private int pointsPerSecondLeft = 5;

    private int score;
    public int _score => score;

    public event Action<int> OnScoreChanged;

    private OrderManager orderManager;

    void Awake()
    {
        orderManager = GetComponent<OrderManager>();
    }

    private void OnEnable()
    {
        orderManager.OnOrderStateChanged += HandleOrderState;
    }

    private void OnDisable()
    {
        orderManager.OnOrderStateChanged -= HandleOrderState;
    }

    private void HandleOrderState(OrderManager.OrderState state)
    {
        if (state != OrderManager.OrderState.Delivered) return;

        int bonus = Mathf.RoundToInt(orderManager._remainingTime * pointsPerSecondLeft);
        score += basePoints + bonus;
        Debug.Log("Score : " + score);
        OnScoreChanged?.Invoke(score);
    }

}
