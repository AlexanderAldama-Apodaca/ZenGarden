using UnityEngine;
using System.Collections;

/// <summary>
/// Handles interaction when the player pets the kitten.
/// When a GameObject tagged as "Hand" collides with the kitten,
/// a purring sound is played and a UI message is displayed.
/// </summary>
public class PetKitten : MonoBehaviour
{
    // Reference to the AudioSource component used to play sounds
    public AudioSource audioSource;

    // Sound clip that plays when the kitten is petted
    public AudioClip purrSound;

    // Reference to a UI GameObject
    public GameObject messageUI;

    // Duration (in seconds) that the message should remain visible)
    public float messageDuration = 3f;

    /// <summary>
    /// Called automatically by Unity when this GameObject collides with another collider.
    /// </summary>
    /// <param name="collision"></param>
    private void OnCollisionEnter(Collision collision)
    {
        // Check if the colliding object is tagged as "Hand"
        if (collision.gameObject.CompareTag("Hand"))
        {
            // Play the purring sound once
            audioSource.PlayOneShot(purrSound);

            // Show a temporary UI message as feedback
            ShowMessage();
        }
    }

    /// <summary>
    /// Starts displaying the message UI.
    /// Stops any currently running message coroutine to prevent overlapping timers.
    /// </summary>
    void ShowMessage()
    {
        // Stop any active message coroutine so the timer resets if triggered again quickly
        StopAllCoroutines();
        
        // Start a new coroutine to handle showing and hiding the message
        StartCoroutine(DisplayMessage());
    }

    /// <summary>
    /// Coroutine that enables the message UI, waits for a set duration, then disables it again.
    /// </summary>
    /// <returns></returns>
    IEnumerator DisplayMessage()
    {
        // Make the message visible
        messageUI.SetActive(true);

        // Wait for the specific duration
        yield return new WaitForSeconds(messageDuration);

        // Hide the message after the delay
        messageUI.SetActive(false);
    }
}
