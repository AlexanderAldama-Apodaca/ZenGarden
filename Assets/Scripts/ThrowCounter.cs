using UnityEngine;
using TMPro;

/// <summary>
/// Tracks how many spheres have been thrown
/// and updates a UI text element to display the count.
/// </summary>
public class ThrowCounter : MonoBehaviour
{
    // Reference to the TextMeshPro UI element that displays the throw count
    public TextMeshProUGUI counterText;

    // Internal counter that tracks how many throws have occurred
    private int count = 0;

    /// <summary>
    /// Called whenever a sphere is thrown.
    /// Increments the counter and updates the UI text.
    /// </summary>
    public void RegisterThrow()
    {
        // Increase the throw count by 1
        count++;

        // Update the UI text to reflect the new count
        counterText.text = "Spheres Thrown: " + count;
    }
}