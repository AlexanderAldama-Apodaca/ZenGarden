using System;
using System.Collections;
using UnityEngine;

/// <summary>
/// Controls the upward floating behavior of a lantern after it is released,
/// and displays a temporary UI message when that happens.
/// </summary>
public class LanternFloat : MonoBehaviour
{
    // Determines whether the lantern should currently be floating upward
    private bool floatUpToggle = false;

    // Speed at which the lantern rises (units per second)
    [SerializeField] float floatUpSpeed = 1.2f;

    // Reference to a UI GameObject
    public GameObject messageUI;

    // How long the message should remain visible (in seconds)
    public float messageDuration = 3f;

    /// <summary>
    /// Called once per frame.
    /// If floating is enabled, move the lantern upward continuously.
    /// </summary>
    void Update()
    {
        // if the float up toggle is enabled, move the lantern upward
        if (floatUpToggle)
        {
            FloatLanternUp();
        }
    }

    /// <summary>
    /// Determines whether the lantern should be floating up.
    /// Call this method in the When Unselect() Interactable Unity Event Wrapper event with a value of true
    /// in order to make the lantern start floating up when the player lets go of it.
    /// </summary>
    /// <param name="val"></param>
    public void SetFloatUpToggle(bool val)
    {
        // Set the floating state
        floatUpToggle = val;

        // Show the associated UI message
        ShowMessage();
    }

    /// <summary>
    /// This increases the y value of the lantern by the speed * the delta time,
    /// which allows it to slowly float up over time according to the set speed.
    /// </summary>
    public void FloatLanternUp()
    {
        // Increase the Y position gradually based on speed and frame time
        transform.position += new Vector3(0, floatUpSpeed * Time.deltaTime, 0);
    }

    /// <summary>
    /// Starts the process of showing the message UI.
    /// Stops any currently running message coroutine to prevent overlap.
    /// </summary>
    void ShowMessage()
    {
        // Stop any existing message display coroutine to prevent multiple overlapping timers
        StopAllCoroutines();

        // Start a new coroutine to display the message
        StartCoroutine(DisplayMessage());
    }

    /// <summary>
    /// Coroutine that handles showing the message for a set duration, then hiding it again.
    /// </summary>
    IEnumerator DisplayMessage()
    {
        // Enable the message UI so it becomes visible
        messageUI.SetActive(true);

        // Wait for the specified duration
        yield return new WaitForSeconds(messageDuration);

        // Disable the message UI after the delay
        messageUI.SetActive(false);
    }
}