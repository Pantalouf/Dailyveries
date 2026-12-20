using TMPro;
using UnityEngine;

public class ScoreTextView : ScoreView
{
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI comboText;

    public override void Show(int score)
    {
        scoreText.text = "Score : " + score;
    }

    public override void ShowCombo(string message)
    {
        comboText.text = message;
    }

    public override void HideCombo()
    {
        comboText.text = "";
    }
}
