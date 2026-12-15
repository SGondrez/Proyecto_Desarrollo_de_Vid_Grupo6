using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class PlayerRunSound : MonoBehaviour
{
    [SerializeField] private AudioClip runSound;
    [SerializeField, Range(0f, 1f)] private float volume = 0.6f;

    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.clip = runSound;
        audioSource.loop = true;
        audioSource.playOnAwake = false;
        audioSource.volume = volume;
    }

    private void Update()
    {
        // Horizontal y Vertical ya incluyen WASD y las flechas
        bool isMoving = Input.GetAxisRaw("Horizontal") != 0 ||
                        Input.GetAxisRaw("Vertical") != 0;

        if (isMoving && !audioSource.isPlaying)
            audioSource.Play();
        else if (!isMoving && audioSource.isPlaying)
            audioSource.Stop();
    }
}