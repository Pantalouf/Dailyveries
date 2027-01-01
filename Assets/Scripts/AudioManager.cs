using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [Header("Références")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private OrderManager orderManager;

    [Header("Livraisons")]
    [SerializeField] private AudioClip acceptedSound;
    [SerializeField] private AudioClip pickedUpSound;
    [SerializeField] private AudioClip deliveredSound;
    [SerializeField] private AudioClip failedSound;
    [SerializeField] private AudioClip timerSound;

    [Header("Joueur")]
    [SerializeField] private AudioClip hitSound;
    [SerializeField] private AudioClip gameOverSound;

    [Header("Volumes")]
    [SerializeField, Range(0.0f, 1.0f)] private float acceptedVolume = 1.0f;
    [SerializeField, Range(0.0f, 1.0f)] private float pickedUpVolume = 1.0f;
    [SerializeField, Range(0.0f, 1.0f)] private float deliveredVolume = 1.0f;
    [SerializeField, Range(0.0f, 1.0f)] private float failedVolume = 1.0f;
    [SerializeField, Range(0.0f, 1.0f)] private float timerVolume = 1.0f;
    [SerializeField, Range(0.0f, 1.0f)] private float hitVolume = 1.0f;
    [SerializeField, Range(0.0f, 1.0f)] private float gameOverVolume = 1.0f;

    private AudioSource sfxSource;
    private int lastSecond;

    private void Awake()
    {
        sfxSource = GetComponent<AudioSource>();
    }

    private void OnEnable()
    {
        orderManager.OnOrderStateChanged += HandleOrderState;
        playerHealth.OnLivesChanged += HandleLivesChanged;
        playerHealth.OnDied += HandleDied;
    }

    private void OnDisable()
    {
        orderManager.OnOrderStateChanged -= HandleOrderState;
        playerHealth.OnLivesChanged -= HandleLivesChanged;
        playerHealth.OnDied -= HandleDied;
    }

    private void Update()
    {
        OrderManager.OrderState state = orderManager._currentState;
        if (state != OrderManager.OrderState.Accepted && state != OrderManager.OrderState.PickedUp) return;

        //Un bip à 10s du timer de livraison, puis toutes les 5 dernières secondes
        int second = Mathf.CeilToInt(orderManager._remainingTime);
        if (second == lastSecond) return;
        lastSecond = second;

        if (second == 10 || (second >= 1 && second <= 5))
            sfxSource.PlayOneShot(timerSound, timerVolume);
    }

    //SFX pour chaque étape de la commande
    private void HandleOrderState(OrderManager.OrderState state)
    {
        if (state == OrderManager.OrderState.Accepted)
            sfxSource.PlayOneShot(acceptedSound, acceptedVolume);
        if (state == OrderManager.OrderState.PickedUp)
            sfxSource.PlayOneShot(pickedUpSound, pickedUpVolume);
        if (state == OrderManager.OrderState.Delivered)
            sfxSource.PlayOneShot(deliveredSound, deliveredVolume);
        if (state == OrderManager.OrderState.Failed)
            sfxSource.PlayOneShot(failedSound, failedVolume);
    }

    //SFX d'une perte de vie
    private void HandleLivesChanged(int lives)
    {
        if (lives > 0)
            sfxSource.PlayOneShot(hitSound, hitVolume);
    }

    //SFX de mort
    private void HandleDied()
    {
        musicSource.Stop();
        sfxSource.PlayOneShot(hitSound, hitVolume);
        sfxSource.PlayOneShot(gameOverSound, gameOverVolume);
    }
}
