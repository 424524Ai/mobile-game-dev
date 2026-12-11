# Forward – QA Test Plan and Results

## Week 8 Lab B – QA Testing

**Date:** 17 November 2026  
**Game:** Forward  
**Device:** HUAWEI nova 5 Pro (Android 10)  
**Package:** `com.ai.forward`  
**Build:** `Forward-v0.8.0-qa-orientation-fix.apk`

## Test Results

|#|Scenario|Trigger|Expected|Pass/Fail|Evidence|
|---|---|---|---|---|---|
|1|Resume / Background|Home, wait 30 seconds, return; force-stop and relaunch|Game resumes correctly, Pause Menu works and settings persist|Pass (Retest)|Initial 5–7s delay; later retest showed immediate Pause Menu. Force-stop preserved Haptics settings|
|2|No Network|Enable Airplane Mode before launch and during gameplay|Game remains playable without network access|Pass|Both offline tests completed without gameplay issues or new network errors|
|3|Rotation|Rotate device between portrait and landscape|Portrait orientation maintained, UI remains visible|Pass (Fixed)|Initial black screen in landscape; changed Default Orientation to Portrait; retest passed|
|4|Battery Saver|Enable Power Saving Mode and play for 2 minutes|Game remains playable with responsive controls|Pass|Minor frame drops observed; no crashes or new Logcat errors|
|5|Low RAM|Send RUNNING_CRITICAL trim notification, background game and open other apps|Game resumes without black screen or crash|Pass|No issues after memory trim or background multitasking|
|6|Cold / Background Relaunch|Force-stop and launch; Home for 10 seconds and relaunch|Game launches successfully without hanging|Pass|Cold: 227 ms; Hot: 64 ms|

## Issues Identified

**Issue 1 – Background Resume Delay**

The initial build experienced a 5–7 second delay before displaying the Pause Menu after returning from the background. A subsequent test after rebuilding did not reproduce the issue. Further repeated testing is recommended.

**Issue 2 – Screen Orientation**

The initial build allowed landscape rotation, resulting in a partially black screen. The issue was resolved by changing Unity's Default Orientation from Auto Rotation to Portrait.

**Issue 3 – Adaptive Performance Initialisation**

Logcat repeatedly reported Google Android Adaptive Performance initialisation errors. The game remained playable, but the underlying cause has not yet been investigated.

## Performance Measurements

|Metric|Result|
|---|---|
|Total PSS|198,215 KB (193.57 MiB)|
|Total Swap PSS|187 KB|
|Cold Start|227 ms|
|Background Relaunch (HOT)|64 ms|

## Overall Result

All six scenarios completed their initial test procedures. The orientation issue was fixed and verified. The background resume delay was not reproduced in a subsequent test, while minor frame drops under Battery Saver and Adaptive Performance initialisation errors remain documented observations.


---

## Final Release – QA Testing

**Game:** Forward  
**Device:** OnePlus PHB110 (Android 16, API 36)  
**Package:** `com.ai.forward`  
**Version:** 1.0.0  
**Version Code:** 9  
**Build:** `Forward-1.0.0-arm64.apk`  
**Build Type:** Signed Release (IL2CPP, ARM64)

### Test Results

| ID | Scenario | Trigger | Expected | Result | Observed Results |
|---|---|---|---|---|---|
| QA-01 | Resume / Background | Press Home, wait 30 seconds, return through Recent Apps and resume gameplay | Pause Menu appears immediately and gameplay resumes correctly | Pass | Pause Menu appeared immediately. Gameplay state was retained and no crashes or black screens occurred |
| QA-02 | No Network | Enable Airplane Mode, disable Wi-Fi and mobile data, launch and complete a gameplay session | Game remains fully playable without network access | Pass with Known Issue | Offline gameplay, upgrades and data persistence worked correctly. An AssetPackManager initialisation error appeared in Logcat without observed functional impact |
| QA-03 | Rotation | Enable Auto-rotate and rotate the device in Main Menu, Gameplay, Pause Menu and Result Scene | Portrait orientation is maintained and UI remains visible | Pass | All tested screens remained in portrait orientation. No black screens, UI clipping or input issues occurred |
| QA-04 | Battery Saver | Enable Power Saving Mode and play for approximately two minutes | Game remains playable with responsive controls | Pass | Core gameplay, upgrades, pause/resume and scene transitions worked correctly. No severe stuttering or crashes were observed |
| QA-05 | Low RAM | Simulate a memory trim notification and perform background multitasking | Game recovers correctly and saved data remains intact | Pass | Game recovery, saved data and gameplay functionality passed all checks |
| QA-06 | Cold / Background Relaunch | Force-stop and launch; press Home, wait 10 seconds and relaunch | Game launches and returns to the foreground without hanging | Pass with Known Issue | Cold Start: 256 ms. Hot Start: 101 ms. Both launches succeeded. The known AssetPackManager error was reproduced without observed functional impact |

### Startup Measurements

| Metric | Cold Start | Background Relaunch |
|---|---:|---:|
| Status | OK | OK |
| Launch State | COLD | HOT |
| Total Time | 256 ms | 101 ms |
| Wait Time | 261 ms | 106 ms |

Both launch tests were performed using Android Debug Bridge (ADB).

The reported TotalTime represents Android Activity launch
time rather than the time required for the Unity Main Menu
to become fully interactive.

### Previous Issue Verification

| Issue | Week 8 Observation | Final Release Result | Status |
|---|---|---|---|
| Background Resume Delay | Initial 5–7 second delay before displaying the Pause Menu | Pause Menu appeared immediately after returning from the background | Not reproduced |
| Screen Orientation | Partially black screen during landscape rotation | Portrait orientation maintained across all tested screens | Fixed and verified |
| Battery Saver Performance | Minor frame drops | No severe stuttering or functional issues observed | Passed |
| Initialisation Errors | Google Android Adaptive Performance initialisation errors | AssetPackManager ClassNotFoundException reproduced across multiple app launches | Known Issue |

### Known Issue

The following error was observed during final Release testing:

`java.lang.ClassNotFoundException: com.google.android.play.core.assetpacks.AssetPackManager`

The error was recorded at 11:15:35 and 11:22:13 in
different application processes.

No associated crashes, data loss or gameplay failures
were observed during testing. The exact component
responsible for triggering the error has not been confirmed.

The issue remains documented and its resolution is
deferred.

### Test Evidence

- Final Release APK: `Builds/Final/Forward-1.0.0-arm64.apk`
- Android Logcat: `docs/CA3/qa/logcat-final-release-excerpt.txt`
- ADB Cold Start and Hot Start measurements
- Manual functional testing on a physical Android device

### Testing Limitations

- Final Release testing was conducted on one physical
  Android device.
- Low RAM testing used a simulated memory pressure
  notification and background multitasking rather than
  actual physical memory exhaustion.
- Battery Saver performance was assessed through manual
  observation rather than quantitative frame-time measurements.
- Startup measurements were collected from a single
  Cold Start and a single Hot Start.
- A separate Warm Start measurement was not performed.
- The player survey was not completed.

### Overall Result

All six final QA scenarios passed their functional checks.
Four scenarios passed without identified functional issues,
while two passed with a documented non-blocking
initialisation error.

The previously reported screen orientation issue was
verified as fixed, and the background resume delay was
not reproduced.

No crashes, data loss or blocking gameplay issues were
observed during the final Release QA testing.