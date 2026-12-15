using UnityEngine;

public class SwordSound : MonoBehaviour
{
    [SerializeField] private AudioClip swordSound;
    [SerializeField, Range(0f, 1f)] private float volume = 0.8f;
    [SerializeField] private KeyCode attackKey = KeyCode.Space;

    private AudioSource audioSource;

    private void Awake()
    {
        // AudioSource propio en un objeto hijo, para no mezclarse con el de correr
        GameObject child = new GameObject("SwordAudio");
        child.transform.SetParent(transform);
        child.transform.localPosition = Vector3.zero;

        audioSource = child.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;
    }

    private void Update()
    {
        if (Input.GetKeyDown(attackKey) && swordSound != null)
            audioSource.PlayOneShot(swordSound, volume);
    }
}