using UnityEngine;
using Vuforia;

[RequireComponent(typeof(AudioSource))]
public class BirdCallOnTracked : MonoBehaviour
{
    [Header("Bird Call")]
    [SerializeField] private AudioClip birdCall;
    [SerializeField, Range(0f, 1f)] private float volume = 1f;

    private ObserverBehaviour observerBehaviour;
    private AudioSource audioSource;
    private bool wasTracking;

    private void Awake()
    {
        observerBehaviour = GetComponent<ObserverBehaviour>();
        audioSource = GetComponent<AudioSource>();

        audioSource.playOnAwake = false;
        audioSource.loop = false;
        // AR 鳥叫聲使用 2D 音效，避免距離或手機空間位置影響音量。
        audioSource.spatialBlend = 0f;

        if (observerBehaviour == null)
        {
            Debug.LogError("BirdCallOnTracked：找不到 Vuforia ObserverBehaviour，請將腳本掛在 Image Target 上。", this);
        }

        if (birdCall == null)
        {
            Debug.LogWarning("BirdCallOnTracked：請在 Inspector 指定 Bird Call 音檔。", this);
        }
    }

    private void OnEnable()
    {
        if (observerBehaviour == null)
        {
            observerBehaviour = GetComponent<ObserverBehaviour>();
        }

        if (observerBehaviour != null)
        {
            observerBehaviour.OnTargetStatusChanged += OnTargetStatusChanged;
            HandleTargetStatus(observerBehaviour.TargetStatus);
        }
    }

    private void OnDisable()
    {
        if (observerBehaviour != null)
        {
            observerBehaviour.OnTargetStatusChanged -= OnTargetStatusChanged;
        }

        wasTracking = false;
    }

    private void OnTargetStatusChanged(ObserverBehaviour behaviour, TargetStatus status)
    {
        HandleTargetStatus(status);
    }

    private void HandleTargetStatus(TargetStatus status)
    {
        bool isTracking =
            status.Status == Status.TRACKED ||
            status.Status == Status.EXTENDED_TRACKED;

        // 只在「尚未追蹤 → 開始追蹤」時播放。
        // TRACKED 與 EXTENDED_TRACKED 互相切換不會重複播放。
        if (isTracking && !wasTracking)
        {
            PlayBirdCall();
        }

        wasTracking = isTracking;
    }

    private void PlayBirdCall()
    {
        if (birdCall == null || audioSource == null)
        {
            return;
        }

        audioSource.PlayOneShot(birdCall, volume);
    }
}
