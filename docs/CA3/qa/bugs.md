# Forward – Bug List and Known Issues

**Game:** Forward  
**Final Version:** 1.0.0 (Version Code 9)  
**Final QA Date:** 11 December 2026  
**Final Test Device:** OnePlus PHB110 (Android 16, API 36)  
**Final Build:** Signed Release APK (IL2CPP, ARM64)

## 1. Severity Classification

|Severity|Description|
|---|---|
|S1 – Critical|Crash, data loss, inability to progress or another blocking failure|
|S2 – Major|Broken functionality, significant performance problems or an issue requiring a workaround|
|S3 – Minor|Cosmetic defects, minor usability issues or non-blocking technical errors|

## 2. Bug Summary

|ID|Issue|Severity|Status|Final Release Result|
|---|---|---|---|---|
|BUG-01|Screen orientation causing black screen|S2|Fixed|Portrait orientation verified across all tested screens|
|BUG-02|Delayed Pause Menu after background resume|S2|Not Reproduced|Immediate Pause Menu in final Release QA|
|BUG-03|Google Play AssetPackManager class not found|S3 (Provisional)|Known Issue|Reproduced without observed functional impact|
|BUG-04|Minor frame drops in Battery Saver|S3|Not Reproduced|No severe stuttering observed during final functional testing|

## 3. Detailed Bug Records

### BUG-01 – Screen Orientation Black Screen

**Severity:** S2 – Major  
**Frequency:** Reproduced in the original Week 8 test build  
**Status:** Fixed and Verified

**Description:**  
The game previously allowed landscape rotation, resulting in a partially black screen and incorrect display layout.

**Reproduction Steps:**

1. Launch the affected Android build.
    
2. Enable Auto-rotate.
    
3. Rotate the device into landscape orientation.
    
4. Observe the incorrect display area.
    

**Resolution:**  
Changed Unity Player Settings → Default Orientation from Auto Rotation to Portrait.

**Verification:**  
QA-03 tested Main Menu, Gameplay, Pause Menu and Result Scene on the final Release APK. Portrait orientation was maintained and no black-screen or UI layout problems were observed.

---

### BUG-02 – Background Resume Delay

**Severity:** S2 – Major  
**Frequency:** Observed during the initial Week 8 test; not reproduced during subsequent testing  
**Status:** Not Reproduced

**Description:**  
The Pause Menu initially took approximately 5–7 seconds to appear after returning to the application from the background.

**Reproduction Steps:**

1. Launch Forward and enter Gameplay.
    
2. Press Home to background the application.
    
3. Wait approximately 30 seconds.
    
4. Return through Recent Apps.
    
5. Observe the delay before the Pause Menu becomes visible.
    

**Investigation and Outcome:**  
The issue was not reproduced during a subsequent Week 8 test after rebuilding the application. No confirmed root cause was identified.

**Final Verification:**  
QA-01 passed on the final Release APK. The Pause Menu appeared immediately, gameplay remained paused in the background and Resume worked correctly.

**Resolution:**  
No verified code-level fix can be attributed to this result. The issue is recorded as not reproduced rather than definitively fixed.

---

### BUG-03 – Missing Google Play AssetPackManager Class

**Severity:** S3 – Minor (Provisional)  
**Frequency:** Reproduced across multiple application launches  
**Status:** Known Issue – Deferred

**Description:**  
Android Logcat reported a missing Google Play Core class during application initialisation.

**Logcat Error:**

`java.lang.ClassNotFoundException: com.google.android.play.core.assetpacks.AssetPackManager`

**Observed Occurrences:**

- 11 December 2026, 11:15:35 – Application process 8491.
    
- 11 December 2026, 11:22:13 – Application process 15771.
    

**Reproduction Steps:**

1. Install the final signed Release APK.
    
2. Launch Forward.
    
3. Monitor Android Logcat for Unity errors.
    
4. Observe the reported ClassNotFoundException during application initialisation.
    

**Impact:**  
No crashes, gameplay failures, data loss or blocking issues were observed during final QA testing.

The issue was observed during different application processes, indicating that it can recur across launches.

**Investigation:**  
The error concerns a missing Google Play Core Asset Delivery class. Earlier testing also reported Adaptive Performance initialisation errors. However, the exact component triggering this exception has not been confirmed.

**Resolution:**  
Deferred. No additional Google Play dependencies or unverified configuration changes were introduced during final Release preparation.

**Workaround:**  
No user action was required during the tested gameplay sessions.

**Evidence:**  
`docs/CA3/qa/logcat-final-release-excerpt.txt`

---

### BUG-04 – Minor Frame Drops in Battery Saver

**Severity:** S3 – Minor  
**Frequency:** Observed during Week 8 Battery Saver testing  
**Status:** Not Reproduced during final functional testing

**Description:**  
Minor frame drops were observed when the device was running in Battery Saver mode during Week 8 testing.

**Reproduction Steps:**

1. Enable the device's Power Saving Mode.
    
2. Launch Forward.
    
3. Play for approximately two minutes.
    
4. Observe gameplay responsiveness and frame pacing.
    

**Final Verification:**  
QA-04 passed on the final Release APK. Gameplay, character controls, upgrades, pause/resume and scene transitions remained functional.

No severe stuttering or gameplay-blocking performance problems were observed.

**Limitation:**  
The final Battery Saver test did not collect quantitative frame-time measurements. Minor frame-time variations therefore cannot be ruled out.

**Resolution:**  
No specific code change was verified as a fix. Continue to treat Battery Saver performance as a monitoring consideration.

## 4. Other Known Limitations

The following limitations are not classified as newly discovered defects in the final QA cycle:

|Limitation|Description|
|---|---|
|Obstacle repetition|Repeated obstacle patterns may become noticeable during extended gameplay|
|Mission system|A mission system was not implemented within the final project scope|
|Device coverage|Final Release QA was completed on one physical Android device|
|GPU profiling|Reliable GPU frame-time measurements were unavailable|

These limitations should not be reported as completed features or fixed defects.

## 5. Final QA Assessment

All six final QA scenarios passed their functional checks.

The previously identified orientation problem was fixed and verified. The background resume delay was not reproduced in the final Release build.

The AssetPackManager initialisation exception remains an unresolved technical issue, but no associated functional failure was observed.

No S1 critical defects were observed during the final QA tests on the tested device.

This assessment applies to the tested build and device and does not guarantee that the application is free of defects on other Android configurations.