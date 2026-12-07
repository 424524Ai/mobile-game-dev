using UnityEngine;

public class LifecycleGuard : MonoBehaviour
{
    public static bool IsPaused { get; private set; }
    public static event System.Action<bool> PausedChanged;

    // Pause audio when the application enters the background.
    void OnApplicationPause(bool paused)
    {
        AudioListener.pause = paused;

        if (!paused)
            return;

        PlayerPrefs.Save();
        SetPaused(true);
    }


    // Notification shade, permission dialog, on-screen keyboard.
    void OnApplicationFocus(bool f) { if (!f) SetPaused(true); }

    // Updates the pause state only when it changes.
    public void SetPaused(bool value)
    {
        // Avoid triggering the pause event if the state is unchanged.
        if (IsPaused == value)
            return;

        IsPaused = value;
        Time.timeScale = value ? 0f : 1f;

        PausedChanged?.Invoke(value);
    }
}
