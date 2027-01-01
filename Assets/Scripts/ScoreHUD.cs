using UnityEngine;

public class ScoreHUD : MonoBehaviour
{
    [SerializeField] private ScoreView scoreView;
    [SerializeField] private ScoreManager scoreManager;
    [SerializeField] private ComboManager comboManager;
    [SerializeField] private float comboTextDuration = 2.0f;

    private float comboTextTimer;
    private bool isComboTextVisible;

    //Initialisation de l'affichage du score
    void Start()
    {
        scoreView.Show(scoreManager._score);
        scoreView.HideCombo();
        scoreView.ShowMultiplier(comboManager.CurrentMultiplier());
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

    //Actualisation de l'affichage du score
    private void ScoreChanged(int score)
    {
        scoreView.Show(score);
    }

    //Livraison avec combo
    private void ComboApplied(float multiplier)
    {
        string message = multiplier > 1.0f ? "Livré ! x" + multiplier : "Livré !";
        ShowComboText(message);
        scoreView.ShowMultiplier(comboManager.CurrentMultiplier());
    }

    //Livraison ratée, combo perdu
    private void ComboFailed(bool hadCombo)
    {
        string message = hadCombo ? "Livraison ratée. Combo perdu" : "Livraison ratée";
        ShowComboText(message);
        scoreView.ShowMultiplier(comboManager.CurrentMultiplier());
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
