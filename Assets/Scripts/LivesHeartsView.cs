using UnityEngine;
using UnityEngine.UI;

public class LivesHeartsView : LivesView
{
    [SerializeField] private Image[] hearts;
    [SerializeField] private Color fullColor = Color.red;
    [SerializeField] private Color emptyColor = Color.gray;
    [SerializeField] private float popDuration = 0.3f;

    private Transform lostHeart;
    private float popTimer;

    public override void Show(int current, int max)
    {
        for (int i = 0; i < hearts.Length; i++)
            hearts[i].color = i < current ? fullColor : emptyColor;

        //Animation du coeur perdu
        if (current < max)
        {
            lostHeart = hearts[current].transform;
            popTimer = popDuration;
        }
    }

    private void Update()
    {
        if (popTimer <= 0.0f) return;

        //Temps non figé par le game over
        popTimer -= Time.unscaledDeltaTime;
        float scale = 1.0f + 0.5f * Mathf.Max(0.0f, popTimer) / popDuration;
        lostHeart.localScale = Vector3.one * scale;
    }
}
