using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class BGMManager : MonoBehaviour
{
    private static BGMManager instance;

    private AudioSource audioSource;

    private void Awake()
    {
        // 避免切換場景時重複建立 BGMManager，造成音樂疊播。
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        audioSource = GetComponent<AudioSource>();
        audioSource.loop = true;

        if (audioSource.clip == null)
        {
            Debug.LogWarning("BGMManager：請在 Audio Source 的 AudioClip 欄位指定背景音樂。", this);
            return;
        }

        if (!audioSource.isPlaying)
        {
            audioSource.Play();
        }
    }

    private void OnDestroy()
    {
        if (instance == this)
        {
            instance = null;
        }
    }
}
