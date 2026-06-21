using UnityEngine;

[RequireComponent(typeof(Collider))]
public class NpcClickPlayAudio : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip clickClip;
    [SerializeField] private bool usePlayOneShot = true;
    [SerializeField] private float volume = 1f;

    private void Awake()
    {
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();
    }

    private void OnMouseDown()
    {
        if (clickClip == null && audioSource.clip == null) return;

        if (usePlayOneShot)
        {
            AudioClip clipToPlay = clickClip != null ? clickClip : audioSource.clip;
            audioSource.PlayOneShot(clipToPlay, volume);
        }
        else
        {
            if (clickClip != null) audioSource.clip = clickClip;
            audioSource.volume = volume;
            audioSource.Play();
        }
    }
}