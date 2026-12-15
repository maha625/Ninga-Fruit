using UnityEngine;

/// <summary>
/// Central audio: looping background music, bomb + game-over sounds,
/// and two persistent toggles (music / slicing sounds).
/// </summary>
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Clips (assign in Inspector)")]
    public AudioClip backgroundMusic;
    public AudioClip bombSound;
    public AudioClip gameOverSound;

    [Header("Volumes")]
    [Range(0f, 1f)] public float musicVolume = 0.5f;
    [Range(0f, 1f)] public float sfxVolume = 1f;

    private const string MusicKey = "music_on";
    private const string SliceKey = "slice_sfx_on";

    private AudioSource musicSource;
    private AudioSource sfxSource;
    private AudioSource bladeSource;

    public bool MusicOn { get; private set; }
    public bool SliceSoundOn { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.clip = backgroundMusic;
        musicSource.loop = true;
        musicSource.playOnAwake = false;
        musicSource.volume = musicVolume;
        musicSource.ignoreListenerPause = true;

        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.playOnAwake = false;
        sfxSource.volume = sfxVolume;

        MusicOn = PlayerPrefs.GetInt(MusicKey, 1) == 1;
        SliceSoundOn = PlayerPrefs.GetInt(SliceKey, 1) == 1;
    }

    private void Start()
    {
        // Slicing sounds are played by the Blade's own AudioSource,
        // so we simply mute / unmute it.
        Blade blade = FindObjectOfType<Blade>();
        if (blade != null)
            bladeSource = blade.GetComponent<AudioSource>();

        ApplyMusic();
        ApplySlice();
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public void SetMusic(bool on)
    {
        MusicOn = on;
        PlayerPrefs.SetInt(MusicKey, on ? 1 : 0);
        PlayerPrefs.Save();
        ApplyMusic();
    }

    public void SetSliceSound(bool on)
    {
        SliceSoundOn = on;
        PlayerPrefs.SetInt(SliceKey, on ? 1 : 0);
        PlayerPrefs.Save();
        ApplySlice();
    }

    private void ApplyMusic()
    {
        if (musicSource == null) return;

        if (MusicOn)
        {
            if (musicSource.clip != null && !musicSource.isPlaying)
                musicSource.Play();
        }
        else
        {
            musicSource.Pause();
        }
    }

    private void ApplySlice()
    {
        if (bladeSource != null)
            bladeSource.mute = !SliceSoundOn;
    }

    // Bomb and game-over sounds always play (they are not part of the two toggles).
    public void PlayBomb()
    {
        if (bombSound != null) sfxSource.PlayOneShot(bombSound, sfxVolume);
    }

    public void PlayGameOver()
    {
        if (gameOverSound != null) sfxSource.PlayOneShot(gameOverSound, sfxVolume);
    }
}
