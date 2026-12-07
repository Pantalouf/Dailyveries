using TMPro;
using UnityEngine;

public class ScoreTextView : ScoreView
{
    [SerializeField] private TextMeshProUGUI scoreText;

    public override void Show(int score)
    {
        scoreText.text = "Score : " + score;
    }
}
