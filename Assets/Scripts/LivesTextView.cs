using TMPro;
using UnityEngine;

public class LivesTextView : LivesView
{
    [SerializeField] private TextMeshProUGUI livesText;

    public override void Show(int current, int max)
    {
        livesText.text = "Vies restantes : " + current + "/" + max;
    }
}
