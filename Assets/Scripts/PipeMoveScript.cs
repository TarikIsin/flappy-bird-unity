using UnityEngine;

/// <summary>
/// Moves the pipe to the left and destroys it once it goes off screen.
/// </summary>
public class PipeMoveScript : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public float deadZone = -45f;

    void Update()
    {
        // Move pipe to the left at a constant speed
        transform.position += Vector3.left * moveSpeed * Time.deltaTime;

        // Destroy the pipe once it moves past the dead zone (off screen)
        if (transform.position.x < deadZone)
        {
            Destroy(gameObject);
        }
    }
}