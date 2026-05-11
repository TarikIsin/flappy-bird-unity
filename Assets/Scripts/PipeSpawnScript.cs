using UnityEngine;

/// <summary>
/// Spawns pipes at regular intervals at randomized heights within a defined range.
/// </summary>
public class PipeSpawnScript : MonoBehaviour
{
    [Header("Pipe Settings")]
    public GameObject pipe;
    public float spawnRate = 2f;

    [Header("Height Limits")]
    public float minY = -3f;
    public float maxY = 3f;

    private float timer = 0f;

    void Start()
    {
        // Spawn the first pipe immediately on game start
        spawnPipe();
    }

    void Update()
    {
        // Increment timer and spawn a new pipe when the interval is reached
        if (timer < spawnRate)
        {
            timer += Time.deltaTime;
        }
        else
        {
            spawnPipe();
            timer = 0f;
        }
    }

    /// <summary>
    /// Instantiates a pipe prefab at a random Y position within the allowed height range.
    /// </summary>
    private void spawnPipe()
    {
        float randomY = Random.Range(minY, maxY);
        Instantiate(pipe, new Vector3(transform.position.x, randomY, 0f), transform.rotation);
    }
}