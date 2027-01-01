using TMPro;
using UnityEngine;

public class ScoreTextView : ScoreView
{
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI comboText;
    [SerializeField] private TextMeshProUGUI multiplierText;
    [SerializeField] private Color lowColor = Color.yellow;
    [SerializeField] private Color highColor = Color.red;
    [SerializeField] private float countDuration = 0.6f;
    [SerializeField] private float popDuration = 0.3f;

    private float shownScore;
    private int targetScore;
    private float countSpeed;
    private float multiplierSize = 1.0f;
    private float popTimer;

    //Affiche le score
    public override void Show(int score)
    {
        targetScore = score;
        countSpeed = (targetScore - shownScore) / countDuration;
        scoreText.text = Mathf.RoundToInt(shownScore).ToString();
    }

    public override void ShowCombo(string message)
    {
        comboText.text = message;
    }

    public override void HideCombo()
    {
        comboText.text = "";
    }

    public override void ShowMultiplier(float multiplier)
    {
        if (multiplier <= 1.0f)
        {
            multiplierText.text = "";
            return;
        }

        multiplierText.text = "x" + multiplier;
        //Plus le combo monte, plus le texte est gros et rouge
        multiplierText.color = Color.Lerp(lowColor, highColor, Mathf.InverseLerp(1.5f, 3.0f, multiplier));
        multiplierSize = 1.0f + 0.15f * (multiplier - 1.0f);
        popTimer = popDuration;
    }

    private void Update()
    {
        //Les chiffres défilent jusqu'au nouveau score
        shownScore = Mathf.MoveTowards(shownScore, targetScore, countSpeed * Time.deltaTime);
        scoreText.text = Mathf.RoundToInt(shownScore).ToString();

        popTimer = Mathf.Max(0.0f, popTimer - Time.deltaTime);
        float pop = 0.5f * popTimer / popDuration;
        multiplierText.transform.localScale = Vector3.one * (multiplierSize + pop);
    }
}