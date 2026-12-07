// Manages persistent background music, sound effects and audio settings.

using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Sources")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("Audio Mixer")]
    [SerializeField] private AudioMixer audioMixer;

    [Header("Sound Effects")]
    [SerializeField] private AudioClip buttonClickClip;
    [SerializeField] private AudioClip jumpClip;
    [SerializeField] private AudioClip PickupClip;
    [SerializeField] private AudioClip upgradeClip;
    [SerializeField] private AudioClip collisionClip;

    private const string MusicVolumeKey = "MusicVolume";
    private const string SFXVolumeKey = "SFXVolume";

    public float MusicVolume { get; private set; }
    public float SFXVolume { get; private set; }

    private void Awake()
    {
        // Prevent duplicate audio managers.
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        // Keep audio playing across scene transitions.
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        // Restore saved volume settings.
        SetMusicVolume(PlayerPrefs.GetFloat(MusicVolumeKey, 0.7f));
        SetSFXVolume(PlayerPrefs.GetFloat(SFXVolumeKey, 1f));

        // Start background music.
        if (musicSource != null && !musicSource.isPlaying)
        {
            musicSource.Play();
        }
    }

    // Play individual sound effects.
    public void PlayButtonClick()
    {
        PlaySFX(buttonClickClip);
    }

    public void PlayJump()
    {
        PlaySFX(jumpClip);
    }

    public void PlayCoinPickup()
    {
        PlaySFX(PickupClip);
    }

    public void PlayUpgrade()
    {
        PlaySFX(upgradeClip);
    }

    public void PlayCollision()
    {
        PlaySFX(collisionClip);
    }

    private void PlaySFX(AudioClip clip)
    {
        if (sfxSource != null && clip != null)
        {
            sfxSource.PlayOneShot(clip);
        }
    }

    // Update and store background music volume.
    public void SetMusicVolume(float volume)
    {
        MusicVolume = Mathf.Clamp01(volume);

        audioMixer.SetFloat(
            "MusicVolume",
            LinearToDecibel(MusicVolume)
        );

        PlayerPrefs.SetFloat(MusicVolumeKey, MusicVolume);
    }

    // Update and store sound effect volume.
    public void SetSFXVolume(float volume)
    {
        SFXVolume = Mathf.Clamp01(volume);

        audioMixer.SetFloat(
            "SFXVolume",
            LinearToDecibel(SFXVolume)
        );

        PlayerPrefs.SetFloat(SFXVolumeKey, SFXVolume);
    }

    // Convert linear volume to the mixer's decibel scale.
    private float LinearToDecibel(float volume)
    {
        return volume <= 0f
            ? -80f
            : Mathf.Max(-80f, Mathf.Log10(volume) * 20f);
    }

    // Save audio settings when the application enters the background.
    private void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus)
        {
            PlayerPrefs.Save();
        }
    }

    // Save audio settings before the application exits.
    private void OnApplicationQuit()
    {
        PlayerPrefs.Save();
    }
}