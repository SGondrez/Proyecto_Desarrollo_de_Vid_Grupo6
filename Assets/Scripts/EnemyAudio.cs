using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class EnemyAudio : MonoBehaviour
{
    public AudioClip attackClip;
    public AudioClip deathClip;

    private AudioSource audioSource;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void PlayAttack()
    {
        if (attackClip != null)
            audioSource.PlayOneShot(attackClip);
    }

    public void PlayDeath()
    {
        if (deathClip == null)
            return;

        GameObject sound = new GameObject("EnemyDeathSound");

        AudioSource source = sound.AddComponent<AudioSource>();

        source.clip = deathClip;
        source.volume = 0.6f;
        source.spatialBlend = 0f;

        source.Play();

        Destroy(sound, deathClip.length + 0.1f);
    }
}