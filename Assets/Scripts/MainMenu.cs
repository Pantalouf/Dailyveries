using UnityEngine.SceneManagement;
using UnityEngine;

public class MainMenu : MonoBehaviour
{
    private const string gameSceneName = "Game";

    //Bouton "Jouer"
    public void Play()
    {
        SceneManager.LoadScene(gameSceneName);
    }

    //Bouton "Quitter"
    public void Quit()
    {
        Application.Quit();
    }
}
