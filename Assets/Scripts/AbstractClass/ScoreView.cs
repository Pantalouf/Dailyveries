using UnityEngine;

public abstract class ScoreView : MonoBehaviour
{
    public abstract void Show(int score);
    public abstract void ShowCombo(string message);
    public abstract void HideCombo();
    public abstract void ShowMultiplier(float multiplier);
}
