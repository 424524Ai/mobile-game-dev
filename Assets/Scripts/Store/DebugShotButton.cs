// Provides a development-only button for capturing store screenshots.
using UnityEngine;
using UnityEngine.UI;

public class DebugShotButton : MonoBehaviour
{
    [SerializeField] private StoreShot shot;
    [SerializeField] private Button button;

    // Sequential screenshot counter.
    private int _n;

    private void Awake()
    {
        // Hide the capture button in release builds.
        gameObject.SetActive(Debug.isDebugBuild);

        // Capture a screenshot with a unique sequential tag.
        button.onClick.AddListener(() => _ = shot.CaptureAsync($"shot{_n++:00}"));
    }
}