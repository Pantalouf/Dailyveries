using UnityEngine;

public class GameOver : MonoBehaviour
{
    [SerializeField] private PlayerHealth playerHealth;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnEnable()
    {
        playerHealth.OnDied += Died;
    }

    private void OnDisable()
    {
        playerHealth.OnDied -= Died;
    }

    private void Died()
    {
        Time.timeScale = 0f;
        Debug.Log("Player dies");
    }
}
