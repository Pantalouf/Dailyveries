using TMPro;
using UnityEngine;

public class OrderTextView : OrderView
{
    [SerializeField] private TextMeshProUGUI stateText;
    [SerializeField] private TextMeshProUGUI timeText;

    public override void ShowState(OrderManager.OrderState state)
    {
        switch(state)
        {
            case OrderManager.OrderState.Accepted:
                stateText.text = "Récupère le colis";
                break;
            case OrderManager.OrderState.PickedUp:
                stateText.text = "Livre le colis";
                break;
            case OrderManager.OrderState.Delivered:
                stateText.text = "Colis livré";
                break;
            case OrderManager.OrderState.Failed:
                stateText.text = "Livraison ratée";
                break;
            case OrderManager.OrderState.None:
                stateText.text = "Accepte une livraison";
                timeText.text = "";
                break;
            default:
                stateText.text = "";
                timeText.text = "";
                break;
        }
    }

    public override void ShowTime(float remainingTime)
    {
        timeText.text = Mathf.CeilToInt(remainingTime).ToString();
    }

}
