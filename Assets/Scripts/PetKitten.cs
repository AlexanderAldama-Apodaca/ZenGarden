using UnityEngine;

public class PetKitten : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip purrSound;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Hand"))
        {
            audioSource.PlayOneShot(purrSound);
        }
    }
}
