using UnityEngine;

/// <summary>
/// Plays background music on loop throughout the game.
/// </summary>
public class MusicScript : MonoBehaviour
{
    [Header("Audio")]
    public AudioClip backgroundMusic;

    [Range(0f, 1f)]
    public float volume = 0.5f;

    private AudioSource audioSource;

    void Start()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.clip = backgroundMusic;
        audioSource.loop = true;
        audioSource.volume = volume;
        audioSource.Play();
    }
}