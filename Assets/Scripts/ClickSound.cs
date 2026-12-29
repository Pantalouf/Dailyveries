using UnityEngine;

public class ClickSound : MonoBehaviour
{
    [SerializeField] private AudioClip clip;

    public void Play()
    {
        GameObject sound = new GameObject("ClickSound");
        DontDestroyOnLoad(sound);
        sound.AddComponent<AudioSource>().PlayOneShot(clip);
        Destroy(sound, clip.length);
    }
}
