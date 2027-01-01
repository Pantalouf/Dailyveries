using UnityEngine;

public class ClickSound : MonoBehaviour
{
    [SerializeField] private AudioClip clip;

    //Jouer le son du clic. Création d'un GameObject pour que le son survive au changement de scène
    public void Play()
    {
        GameObject sound = new GameObject("ClickSound");
        DontDestroyOnLoad(sound);
        sound.AddComponent<AudioSource>().PlayOneShot(clip);
        Destroy(sound, clip.length);
    }
}
