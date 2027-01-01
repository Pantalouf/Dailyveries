using UnityEngine;

public class HealthHUD : MonoBehaviour
{
    [SerializeField] private LivesView livesView;
    [SerializeField] private PlayerHealth playerHealth;

    //Initialisation de l'affichage des vies
    void Start()
    {
        livesView.Show(playerHealth._currentLives, playerHealth._maxLives); 
    }

    private void OnEnable()
    {
        playerHealth.OnLivesChanged += LivesChanged;
    }

    private void OnDisable()
    {
        playerHealth.OnLivesChanged -= LivesChanged;
    }

    //Actualisation de l'affichage des vies
    private void LivesChanged(int currentLives)
    {
        livesView.Show(currentLives, playerHealth._maxLives); 
    }
}
