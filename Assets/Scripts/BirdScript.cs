using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Controls the player bird: handles flap input and collision detection.
/// </summary>
public class BirdScript : MonoBehaviour
{
    [SerializeField] private float flapStrength = 5f;

    private Rigidbody2D myRigidbody;
    private LogicScript logic;
    private bool birdIsAlive = true;

    void Start()
    {
        myRigidbody = GetComponent<Rigidbody2D>();
        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();
    }

    void Update()
    {
        // Flap upward when Space is pressed and bird is alive
        if (Keyboard.current.spaceKey.wasPressedThisFrame && birdIsAlive)
        {
            myRigidbody.linearVelocity = Vector2.up * flapStrength;
        }
    }

    /// <summary>
    /// Triggers game over when the bird collides with any object (pipes or edges).
    /// </summary>
    private void OnCollisionEnter2D(Collision2D collision)
    {
        logic.gameOver();
        birdIsAlive = false;
    }
}