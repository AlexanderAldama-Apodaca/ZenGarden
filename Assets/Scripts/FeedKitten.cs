using UnityEngine;
using System.Collections;

/// <summary>
/// Handles interactions when the kitten collides with food.
/// Plays a sound, removes the food object, and displays a temporary UI message.
/// </summary>
public class FeedKitten : MonoBehaviour
{
    // Reference to the AudioSource component used to play sounds
    public AudioSource audioSource;

    // Sound clip that plays when the kitten "eats" the food
    public AudioClip eatSound;

    // Reference to a UI GameObject
    public GameObject messageUI;

    // How long the message should stay visible (in seconds)
    public float messageDuration = 3f;

    /// <summary>
    /// Called automatically by Unity when this GameObject collides with another collider
    /// </summary>
    /// <param name="collision"></param>
    private void OnCollisionEnter(Collision collision)
    {
        // Check if the object collided with has the tag "Food"
        if (collision.gameObject.CompareTag("Food"))
        {
            // Play sound
            audioSource.PlayOneShot(eatSound);

            // Destroy the food
            Destroy(collision.gameObject);

            // Show a temporary UI message
            ShowMessage();
        }
    }

    /// <summary>
    /// Starts the process of displaying the UI message.
    /// Stops any currently running mesage coroutine to prevent overlap.
    /// </summary>
    void ShowMessage()
    {
        // Stop any existing message coroutine to reset the timer if triggered again
        StopAllCoroutines();

        // Start a new coroutine to display the message
        StartCoroutine(DisplayMessage());
    }

    /// <summary>
    /// Coroutine that shows the message UI for a set duration, then hides it.
    /// </summary>
    IEnumerator DisplayMessage()
    {
        // Enable the message UI so it becomes visible
        messageUI.SetActive(true);

        // Wait for the specified duration
        yield return new WaitForSeconds(messageDuration);

        // Hide the message UI after the delay
        messageUI.SetActive(false);
    }
}