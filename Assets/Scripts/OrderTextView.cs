using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class OrderTextView : OrderView
{
    [SerializeField] private TextMeshProUGUI stateText;
    [SerializeField] private TextMeshProUGUI timeText;

    [SerializeField] private GameObject timeBar;
    [SerializeField] private Image timeFill;
    [SerializeField] private Color startColor = Color.green;
    [SerializeField] private Color middleColor = new Color(1.0f, 0.6f, 0.0f);
    [SerializeField] private Color endColor = Color.red;

    //Temps total de la commande en cours
    private float duration;

    private void Awake()
    {
        timeBar.SetActive(false);
    }

    public override void ShowState(OrderManager.OrderState state)
    {
        //La barre n'est visible que pendant une commande
        timeBar.SetActive(state == OrderManager.OrderState.Accepted || state == OrderManager.OrderState.PickedUp);

        if (state == OrderManager.OrderState.Accepted)
            duration = 0.0f;

        switch (state)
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

        duration = Mathf.Max(duration, remainingTime);
        float ratio = Mathf.Clamp01(remainingTime / duration);
        timeFill.fillAmount = ratio;

        //Vert, orange puis rouge en fonction du temps restant
        if (ratio > 0.5f)
            timeFill.color = Color.Lerp(middleColor, startColor, (ratio - 0.5f) * 2.0f);
        else
            timeFill.color = Color.Lerp(endColor, middleColor, ratio * 2.0f);

        //Animation de la barre à chaque seconde à la fin
        float beat = remainingTime <= 5.0f ? 0.15f * (remainingTime % 1.0f) : 0.0f;
        timeBar.transform.localScale = Vector3.one * (1.0f + beat);
    }
}
