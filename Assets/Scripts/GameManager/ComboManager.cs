using System;
using UnityEngine;

public class ComboManager : MonoBehaviour
{
    [SerializeField] private float baseMultiplier = 1.0f;
    [SerializeField] private float multiplierStep = 0.5f;
    [SerializeField] private float maxMultiplier = 3.0f;

    private int combo; //livraisons réussies à la suite
    public int _combo => combo;

    public event Action<float> OnComboApplied; //combo réussi (on passe le multiplier)
    public event Action<bool> OnComboFailed; //combo échoué (on passe true si un combo était en cours)

    
    public float CurrentMultiplier()
    {
        return Mathf.Min(baseMultiplier + multiplierStep * combo, maxMultiplier);
    }

    //Livraison réussie, on renvoie le multiplicateur à utiliser
    public float ComboSuccess()
    {
        float multiplier = CurrentMultiplier();
        combo++;
        OnComboApplied?.Invoke(multiplier);
        return multiplier;
    }

    //Livraison ratée
    public void ComboFailed()
    {
        bool hadCombo = combo > 0;
        combo = 0;
        OnComboFailed?.Invoke(hadCombo);
    }
}
