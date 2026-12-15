using UnityEngine;

public class ButtonClickAudio : MonoBehaviour
{
    public AudioClip clickClip;

    [Range(0f, 1f)]
    public float volume = 0.5f;

    private static AudioSource audioSource;

    public void PlayClick()
    {
        if (clickClip == null)
            return;

        if (audioSource == null)
        {
            GameObject obj = new GameObject("UIAudio");

            DontDestroyOnLoad(obj);

            audioSource = obj.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
            audioSource.spatialBlend = 0f;
            audioSource.ignoreListenerPause = true;
        }

        audioSource.PlayOneShot(clickClip, volume);
    }
}