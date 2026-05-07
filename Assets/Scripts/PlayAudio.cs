using UnityEngine;

public class PlayAudio : MonoBehaviour
{
    // A sound (e.g. a chime)
    public AudioSource audioSource;

    // Play the sound
    public void PlaySound()
    {
        audioSource.Play();
    }
}