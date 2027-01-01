using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverHandler : MonoBehaviour
{
    [SerializeField] private PlayerHealth playerHealth;    
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private TextMeshProUGUI finalScoreText;
    [SerializeField] private TextMeshProUGUI highScoresText;

    private ScoreManager scoreManager;

    private void Awake()
    {
        scoreManager = GetComponent<ScoreManager>();
    }

    private void OnEnable()
    {
        playerHealth.OnDied += HandleDeath;
    }

    private void OnDisable()
    {
        playerHealth.OnDied -= HandleDeath;
    }

    //Écran de game over
    private void HandleDeath()
    {
        finalScoreText.text = "Score : " + scoreManager._score;
        gameOverPanel.SetActive(true);
        Time.timeScale = 0f;
        DisplayHighScores();
    }

    //Bouton "Rejouer"
    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    //Bouton "Quitter"
    public void Quit()
    {
        Application.Quit();
    }

    //Affichage des meilleurs scores sauvegardés
    private void DisplayHighScores()
    {
        var scores = HighScoresSave.AddScore(scoreManager._score);
        string text = "Meilleurs scores";
        for (int i = 0; i < scores.Count; i++)
        {
            text += $" \n {i + 1} . {scores[i].ToString()}";
        }
        highScoresText.text = text;
    }
}
