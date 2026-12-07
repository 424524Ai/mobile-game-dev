// Connects the audio settings sliders to the persistent audio manager.

using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class AudioSettingsUI : MonoBehaviour
{
    [Header("Music Volume")]
    [SerializeField] private Slider musicSlider;
    [SerializeField] private TMP_Text musicVolumeText;

    [Header("SFX Volume")]
    [SerializeField] private Slider sfxSlider;
    [SerializeField] private TMP_Text sfxVolumeText;

    private void OnEnable()
    {
        // Restore the current volume settings.
        RefreshUI();

        // Register slider change listeners.
        musicSlider.onValueChanged.AddListener(OnMusicVolumeChanged);
        sfxSlider.onValueChanged.AddListener(OnSFXVolumeChanged);
    }

    private void Start()
    {
        // Refresh after the initial scene setup.
        RefreshUI();
    }

    private void OnDisable()
    {
        // Remove listeners to prevent duplicate callbacks.
        musicSlider.onValueChanged.RemoveListener(OnMusicVolumeChanged);
        sfxSlider.onValueChanged.RemoveListener(OnSFXVolumeChanged);

        // Save settings when the panel closes.
        PlayerPrefs.Save();
    }

    private void RefreshUI()
    {
        AudioManager audioManager = AudioManager.Instance;

        if (audioManager == null)
            return;

        // Update sliders without triggering change events.
        musicSlider.SetValueWithoutNotify(audioManager.MusicVolume);
        sfxSlider.SetValueWithoutNotify(audioManager.SFXVolume);

        UpdateVolumeText(musicVolumeText, musicSlider.value);
        UpdateVolumeText(sfxVolumeText, sfxSlider.value);
    }

    private void OnMusicVolumeChanged(float value)
    {
        AudioManager.Instance?.SetMusicVolume(value);
        UpdateVolumeText(musicVolumeText, value);
    }

    private void OnSFXVolumeChanged(float value)
    {
        AudioManager.Instance?.SetSFXVolume(value);
        UpdateVolumeText(sfxVolumeText, value);
    }

    // Convert the normalized volume into a percentage.
    private void UpdateVolumeText(TMP_Text volumeText, float value)
    {
        volumeText.text = $"{Mathf.RoundToInt(value * 100f)}";
    }
}