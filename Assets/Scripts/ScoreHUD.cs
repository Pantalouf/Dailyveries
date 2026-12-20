using Unity.VisualScripting;
using UnityEngine;

public class ScoreHUD : MonoBehaviour
{
    [SerializeField] private ScoreView scoreView;
    [SerializeField] private ScoreManager scoreManager;
    [SerializeField] private ComboManager comboManager;
    [SerializeField] private float comboTextDuration = 2.0f;

    private float comboTextTimer;
    private bool isComboTextVisible;

    void Start()
    {
        scoreView.Show(scoreManager._score); //Initialisation de l'affichage du score
        scoreView.HideCombo();
    }

    private void OnEnable()
    {
        scoreManager.OnScoreChanged += ScoreChanged;
        comboManager.OnComboApplied += ComboApplied;
        comboManager.OnComboFailed += ComboFailed;
    }

    private void OnDisable()
    {
        scoreManager.OnScoreChanged -= ScoreChanged;
        comboManager.OnComboApplied -= ComboApplied;
        comboManager.OnComboFailed -= ComboFailed;
    }

    private void ScoreChanged(int score)
    {
        scoreView.Show(score); //Actualisation de l'affichage du chose
    }

    private void ComboApplied(float multiplier)
    {
        if (multiplier <= 1.0f) return;
        ShowComboText("x " + multiplier.ToString() + " !");
    }

    private void ComboFailed(bool hadCombo)
    {
        string message = hadCombo ? "Livraison ratée. Combo perdu" : "Livraison ratée";
        ShowComboText(message);
    }

    private void ShowComboText(string message)
    {
        scoreView.ShowCombo(message);
        comboTextTimer = comboTextDuration;
        isComboTextVisible = true;
    }

    private void Update()
    {
        if (!isComboTextVisible) return;

        comboTextTimer -= Time.deltaTime;
        if (comboTextTimer <= 0.0f)
        {
            scoreView.HideCombo();
            isComboTextVisible = false;
        }
    }
}
