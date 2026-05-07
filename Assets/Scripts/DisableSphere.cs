using UnityEngine;
using System.Collections;

/// <summary>
/// This script disables a sphere GameObject after a specified delay.
/// It ensures the disable action is only triggered once.
/// </summary>
public class DisableSphere : MonoBehaviour
{
    // The amount of time (in seconds) to wait before disabling the sphere
    public float delay = 2f;

    // Makes sure the disable process is only started once
    private bool alreadyTriggered = false;

    /// <summary>
    /// Begins the delayed disable process.
    /// </summary>
    public void DisableAfterDelay()
    {
        // If the process has already been triggered, exit early
        // to prevent multiple coroutines from running at the same time
        if (alreadyTriggered) return;

        // Mark as triggered so it cannot run again
        alreadyTriggered = true;

        // Start the coroutine that handles the delay and disabling
        StartCoroutine(DisableRoutine());
    }

    /// <summary>
    /// Coroutine that waits for a specific delay, then disables the GameObject
    /// </summary>
    private IEnumerator DisableRoutine()
    {
        // Pause execution for the specified number of seconds
        yield return new WaitForSeconds(delay);

        // Disable the GameObject this script is attached to, making it invsible
        gameObject.SetActive(false);
    }
}