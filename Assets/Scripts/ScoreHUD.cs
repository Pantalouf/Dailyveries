using UnityEngine;

public class ScoreHUD : MonoBehaviour
{
    [SerializeField] private ScoreView scoreView;
    [SerializeField] private ScoreManager scoreManager;

    void Start()
    {
        scoreView.Show(scoreManager._score); //Initialisation de l'affichage du score
    }

    private void OnEnable()
    {
        scoreManager.OnScoreChanged += ScoreChanged;
    }

    private void OnDisable()
    {
        scoreManager.OnScoreChanged -= ScoreChanged;
    }

    private void ScoreChanged(int score)
    {
        scoreView.Show(score); //Actualisation de l'affichage du chose
    }
}
