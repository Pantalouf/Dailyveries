using UnityEngine;

public class HealthHUD : MonoBehaviour
{
    [SerializeField] private LivesView livesView;
    [SerializeField] private PlayerHealth playerHealth;


    void Start()
    {
        livesView.Show(playerHealth._currentLives, playerHealth._maxLives); //Initialisation de l'affichage des vies
    }

    private void OnEnable()
    {
        playerHealth.OnLivesChanged += LivesChanged;
    }

    private void OnDisable()
    {
        playerHealth.OnLivesChanged -= LivesChanged;
    }

    private void LivesChanged(int currentLives)
    {
        livesView.Show(currentLives, playerHealth._maxLives); //Actualisation de l'affichage des vies
    }
}
