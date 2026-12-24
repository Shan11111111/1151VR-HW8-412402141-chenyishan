using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("音樂與音效播放器")]
    public AudioSource bgmSource;
    public AudioSource sfxSource;

    [Header("音量設定")]
    [Range(0f, 1f)]
    public float bgmVolume = 0.25f;

    [Range(0f, 1f)]
    public float sfxVolume = 0.7f;

    [Header("遊戲音效")]
    public AudioClip startSound;
    public AudioClip jumpSound;
    public AudioClip hurtSound;
    public AudioClip stompSound;
    public AudioClip collectSound;
    public AudioClip fallSound;
    public AudioClip deathSound;
    public AudioClip clearSound;

    void Awake()
    {
        Instance = this;

        UpdateVolume();
    }

    void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    void Update()
    {
        UpdateVolume();
    }

    void UpdateVolume()
    {
        if (bgmSource != null)
            bgmSource.volume = bgmVolume;

        if (sfxSource != null)
            sfxSource.volume = sfxVolume;
    }

    public void PlaySFX(AudioClip clip)
    {
        if (sfxSource != null && clip != null)
        {
            sfxSource.PlayOneShot(clip);
        }
    }

    public void PlayStart()
    {
        PlaySFX(startSound);
    }

    public void PlayJump()
    {
        PlaySFX(jumpSound);
    }

    public void PlayHurt()
    {
        PlaySFX(hurtSound);
    }

    public void PlayStomp()
    {
        PlaySFX(stompSound);
    }

    public void PlayCollect()
    {
        PlaySFX(collectSound);
    }

    public void PlayFall()
    {
        PlaySFX(fallSound);
    }

    public void PlayDeath()
    {
        PlaySFX(deathSound);
    }

    public void PlayClear()
    {
        PlaySFX(clearSound);
    }
}