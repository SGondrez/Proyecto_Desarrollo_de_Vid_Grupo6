using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class AmbientSound : MonoBehaviour
{
    [SerializeField] private AudioClip ambientClip;
    [SerializeField, Range(0f, 1f)] private float targetVolume = 0.3f;
    [SerializeField] private float fadeInTime = 2f;

    private AudioSource source;

    private void Awake()
    {
        source = GetComponent<AudioSource>();
        source.clip = ambientClip;
        source.loop = true;
        source.spatialBlend = 0f;   // 2D
        source.volume = 0f;
        source.Play();
    }

    private void Update()
    {
        if (source.volume < targetVolume)
            source.volume = Mathf.MoveTowards(source.volume, targetVolume,
                                              (targetVolume / fadeInTime) * Time.deltaTime);
    }
}