using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(AudioSource))]
public class ClickPlaySound : MonoBehaviour, IPointerClickHandler
{
    [Header("Audio")]
    [SerializeField] private AudioClip clickClip;     // 点击播放的音频
    [SerializeField] private bool usePlayOneShot = true;
    [SerializeField] private float volume = 1f;

    [Header("Optional")]
    [SerializeField] private bool disableAfterClick = false; // 播放后禁用交互

    private AudioSource audioSource;
    private bool clicked;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();

        // 如果没指定 clip，默认用 AudioSource 上的 clip
        if (clickClip == null)
            clickClip = audioSource.clip;
    }

    // UI/EventSystem 点击（推荐）
    public void OnPointerClick(PointerEventData eventData)
    {
        PlayClickSound();
    }

    // 场景物体点击兜底（需要 Collider）
    private void OnMouseDown()
    {
        PlayClickSound();
    }

    private void PlayClickSound()
    {
        if (disableAfterClick && clicked) return;
        if (clickClip == null) return;

        if (usePlayOneShot)
            audioSource.PlayOneShot(clickClip, volume);
        else
        {
            audioSource.clip = clickClip;
            audioSource.volume = volume;
            audioSource.Play();
        }

        if (disableAfterClick)
            clicked = true;
    }
}