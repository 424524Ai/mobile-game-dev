// Plays a shared click sound for UI buttons and toggles.

using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public class UIClickSFX : MonoBehaviour
{
    private Button button;
    private Toggle toggle;

    private void Awake()
    {
        // Detect the UI component on this object.
        button = GetComponent<Button>();
        toggle = GetComponent<Toggle>();
    }

    private void OnEnable()
    {
        // Register the appropriate UI event.
        if (button != null)
            button.onClick.AddListener(PlayClickSound);

        if (toggle != null)
            toggle.onValueChanged.AddListener(OnToggleChanged);
    }

    private void OnDisable()
    {
        // Remove registered listeners.
        if (button != null)
            button.onClick.RemoveListener(PlayClickSound);

        if (toggle != null)
            toggle.onValueChanged.RemoveListener(OnToggleChanged);
    }

    private void OnToggleChanged(bool value)
    {
        PlayClickSound();
    }

    private void PlayClickSound()
    {
        AudioManager.Instance?.PlayButtonClick();
    }
}