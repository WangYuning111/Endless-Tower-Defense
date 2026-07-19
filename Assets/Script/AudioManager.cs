using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Sources")]
    public AudioSource musicSource;
    public AudioSource sfxSource;
    public AudioSource uiSource;

    [Header("Audio Clips")]
    public AudioClip mainMenuMusic;
    public AudioClip battleMusic;
    public AudioClip victoryMusic;
    public AudioClip defeatMusic;
    
    public AudioClip shootSound;
    public AudioClip enemyHitSound;
    public AudioClip enemyDeathSound;
    public AudioClip towerBuildSound;
    public AudioClip notEnoughMoneySound;
    public AudioClip waveStartSound;
    public AudioClip buttonClickSound;

    private float masterVolume = 1f;
    private float musicVolume = 0.7f;
    private float sfxVolume = 1f;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        LoadVolumeSettings();
        
        if (musicSource == null)
        {
            musicSource = gameObject.AddComponent<AudioSource>();
            musicSource.loop = true;
            musicSource.volume = musicVolume * masterVolume;
        }
        
        if (sfxSource == null)
        {
            sfxSource = gameObject.AddComponent<AudioSource>();
            sfxSource.volume = sfxVolume * masterVolume;
        }
        
        if (uiSource == null)
        {
            uiSource = gameObject.AddComponent<AudioSource>();
            uiSource.volume = sfxVolume * masterVolume;
        }
    }

    private void LoadVolumeSettings()
    {
        masterVolume = SaveManager.MasterVolume;
        musicVolume = SaveManager.MusicVolume;
        sfxVolume = SaveManager.SFXVolume;
    }

    public void SetMasterVolume(float volume)
    {
        masterVolume = volume;
        UpdateVolumes();
        SaveManager.MasterVolume = volume;
    }

    public void SetMusicVolume(float volume)
    {
        musicVolume = volume;
        if (musicSource != null)
            musicSource.volume = musicVolume * masterVolume;
        SaveManager.MusicVolume = volume;
    }

    public void SetSFXVolume(float volume)
    {
        sfxVolume = volume;
        if (sfxSource != null)
            sfxSource.volume = sfxVolume * masterVolume;
        if (uiSource != null)
            uiSource.volume = sfxVolume * masterVolume;
        SaveManager.SFXVolume = volume;
    }

    private void UpdateVolumes()
    {
        if (musicSource != null)
            musicSource.volume = musicVolume * masterVolume;
        if (sfxSource != null)
            sfxSource.volume = sfxVolume * masterVolume;
        if (uiSource != null)
            uiSource.volume = sfxVolume * masterVolume;
    }

    public void PlayMainMenuMusic()
    {
        PlayMusic(mainMenuMusic);
    }

    public void PlayBattleMusic()
    {
        PlayMusic(battleMusic);
    }

    public void PlayVictoryMusic()
    {
        PlayMusic(victoryMusic);
    }

    public void PlayDefeatMusic()
    {
        PlayMusic(defeatMusic);
    }

    private void PlayMusic(AudioClip clip)
    {
        if (clip == null) return;
        
        if (musicSource.clip != clip)
        {
            musicSource.clip = clip;
            musicSource.Play();
        }
        else if (!musicSource.isPlaying)
        {
            musicSource.Play();
        }
    }

    public void PlayShootSound()
    {
        PlaySFX(shootSound);
    }

    public void PlayEnemyHitSound()
    {
        PlaySFX(enemyHitSound);
    }

    public void PlayEnemyDeathSound()
    {
        PlaySFX(enemyDeathSound);
    }

    public void PlayTowerBuildSound()
    {
        PlaySFX(towerBuildSound);
    }

    public void PlayNotEnoughMoneySound()
    {
        PlaySFX(notEnoughMoneySound);
    }

    public void PlayWaveStartSound()
    {
        PlaySFX(waveStartSound);
    }

    public void PlayButtonClickSound()
    {
        PlaySFX(buttonClickSound);
    }

    private void PlaySFX(AudioClip clip)
    {
        if (clip != null && sfxSource != null)
        {
            sfxSource.PlayOneShot(clip);
        }
    }

    public void PlayUIButtonClick()
    {
        if (buttonClickSound != null && uiSource != null)
        {
            uiSource.PlayOneShot(buttonClickSound);
        }
    }
}
