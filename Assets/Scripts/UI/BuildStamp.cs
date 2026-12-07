
using UnityEngine;
using TMPro;

// Displays the build version and device information on the About panel.
public class BuildStamp : MonoBehaviour
{
    [SerializeField] private TMP_Text label;
    // Set the actual build date before creating the final APK.
    [SerializeField] private string buildDate;

    private void Start()
    {
        if (label == null)
        {
            Debug.LogWarning("[BuildStamp] BuildLabel is not assigned.");
            return;
        }

        string buildId = Application.buildGUID;
        if (string.IsNullOrEmpty(buildId))
            buildId = "Unknown";
        else
            buildId = buildId.Substring(0, Mathf.Min(8, buildId.Length));

        float ramGB = SystemInfo.systemMemorySize / 1024f;

        Resolution resolution = Screen.currentResolution;
        double refreshRate = resolution.refreshRateRatio.value;

        label.text =
            $"Version: v{Application.version}\n" +
            $"Build Date: {buildDate}\n" +
            $"Build ID: {buildId}\n" +
            $"Device: {SystemInfo.deviceModel}\n" +
            $"OS: {SystemInfo.operatingSystem}\n" +
            $"RAM: {ramGB:0.0} GB\n" +
            $"Resolution: {Screen.width} x {Screen.height}\n" +
            $"Refresh Rate: {refreshRate:0} Hz";
    }
}
