using UnityEngine;
using TMPro;

/// <summary>
/// This script keeps track  of how many lanterns remain
/// and updates a UI text element accordingly.
/// </summary>
public class LanternCounter : MonoBehaviour
{
    // Reference to the TextMeshPro UI element that displays the counter
    public TextMeshProUGUI counterText;

    // Total number of Lanterns at the start
    public int totalLanterns = 5;

    // Tracks how many lanterns are still remaining
    private int remaining;

    /// <summary>
    /// Called once when the script is first initialized.
    /// Sets the initial remaining lantern count and updates the UI.
    /// </summary>
    void Start()
    {
        // Initialize remaining lanterns to the total value
        remaining = totalLanterns;

        // Update the UI text to reflect the starting value
        UpdateUI();
    }

    /// <summary>
    /// Called whenever a lantern is released.
    /// Decreases the remaining count and updates the UI.
    /// </summary>
    public void RegisterRelease()
    {
        // Prevent the count from going below zero
        if (remaining <= 0) return;

        // Decrease the number of remaining lanterns
        remaining--;
        
        // Update the UI text to reflect the new value
        UpdateUI();
    }

    /// <summary>
    /// Updates the on-screen text to show how many lanterns remain.
    /// </summary>
    void UpdateUI()
    {
        // Set the text with the current remaining count
        counterText.text = "Lanterns Remaining: " + remaining;
    }
}