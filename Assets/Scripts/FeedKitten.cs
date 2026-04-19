using UnityEngine;

public class FeedKitten : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip eatSound;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Food"))
        {
            // Play sound
            audioSource.PlayOneShot(eatSound);

            // Destroy the food
            Destroy(collision.gameObject);
        }
    }
}
