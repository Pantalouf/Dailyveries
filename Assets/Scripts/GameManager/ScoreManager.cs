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
    private ComboManager comboManager;

    void Awake()
    {
        orderManager = GetComponent<OrderManager>();
        comboManager = GetComponent<ComboManager>();
    }

    private void OnEnable()
    {
        orderManager.OnOrderStateChanged += HandleOrderState;
    }

    private void OnDisable()
    {
        orderManager.OnOrderStateChanged -= HandleOrderState;
    }

    //Gère le score selon le résultat de la commande
    private void HandleOrderState(OrderManager.OrderState state)
    {
        //Combo interrompu en cas d'échec
        if (state == OrderManager.OrderState.Failed)
        {
            comboManager.ComboFailed();
            return;
        }

        if (state != OrderManager.OrderState.Delivered) return;

        //Calcul du combo et du bonus de temps
        float multiplier = comboManager.ComboSuccess();
        int bonus = Mathf.RoundToInt(orderManager._remainingTime * pointsPerSecondLeft);
        score += Mathf.RoundToInt((basePoints + bonus) * multiplier);
        OnScoreChanged?.Invoke(score);
    }
}
