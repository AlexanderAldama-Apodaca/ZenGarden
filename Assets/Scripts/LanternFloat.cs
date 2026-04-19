using System;
using UnityEngine;

public class LanternFloat : MonoBehaviour
{
    private bool floatUpToggle = false; // marks whether the lantern is floating up
    [SerializeField] float floatUpSpeed = 1.2f;

    // Update is called once per frame
    void Update()
    {
        // if the float up toggle is enabled, the lantern should be floating up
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
        floatUpToggle = val;
    }

    /// <summary>
    /// This increases the y value of the lantern by the speed * the delta time,
    /// which allows it to slowly float up over time according to the set speed.
    /// </summary>
    public void FloatLanternUp()
    {
        transform.position += new Vector3(0, floatUpSpeed * Time.deltaTime, 0);
    }
}