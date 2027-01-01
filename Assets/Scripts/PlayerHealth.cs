using System;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private int maxLives = 3;
    public int _maxLives => maxLives;
    [SerializeField] private float invulnDuration = 1.0f;

    private int currentLives;
    public int _currentLives => currentLives;
    private float invulnTimer;

    public event Action<int> OnLivesChanged;
    public event Action OnDied;

    void Awake()
    {
        currentLives = maxLives;
    }

    //Invulnérabilité après s'être fait toucher une fois
    void Update()
    {
        if (invulnTimer > 0)
        {
            invulnTimer -= Time.deltaTime;
        }
    }

    //Perte d'une vie
    public void TakeHit()
    {
        if (invulnTimer > 0 || currentLives <= 0) return;

        currentLives--;
        invulnTimer = invulnDuration;
        OnLivesChanged?.Invoke(currentLives);

        if (currentLives == 0)
        {
            OnDied?.Invoke();
        }
    }
}
