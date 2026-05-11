using UnityEngine;

/// <summary>
/// Detects when the bird passes through the gap between pipes and awards a point.
/// </summary>
public class PipeMiddleScript : MonoBehaviour
{
    private LogicScript logic;

    void Start()
    {
        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();
    }

    /// <summary>
    /// Awards a score point when the bird (layer 3) passes through the trigger zone.
    /// </summary>
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Layer 3 is assigned to the Bird object in the Unity Editor
        if (collision.gameObject.layer == 3)
        {
            logic.addScore(1);
        }
    }
}