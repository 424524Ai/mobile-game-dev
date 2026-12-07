# Forward — CA2 Performance Baseline

**Device:** HUAWEI SEA-AL10 (Kirin 980 / Mali-G76 MP10, 8 GB RAM), Android 10, 2340 × 1080 display, 60 Hz. **Engine:** Unity 6000.6.0f1. **Graphics API:** Vulkan. **Target:** 60 FPS. **Battery health:** Not available (device does not report a percentage).

> **Evidence scope:** Measurements below come from different stages/builds. Historical frame-time results are not measurements of the final v0.8.0 APK. Profiler metrics are from Android Development Builds; Android launch timings and APK size refer to v0.8.0. Reported sample values are **single-frame observations**, not averages.

| Metric                                   |                           Result | Test context / limitation                                                                    |
| ---------------------------------------- | -------------------------------: | -------------------------------------------------------------------------------------------- |
| Frame time, steady gameplay (mean / p99) |                 16.57 / 16.53 ms | Week 3, Release; recorded values, p99 lower than mean requires verification                  |
| Frame time (mean / p99)                  |                 16.59 / 33.04 ms | Week 5, Development Build                                                                    |
| Frame time, before → after (mean / p99)  | 16.64 / 16.92 → 16.58 / 16.53 ms | Week 7 thermal test, Balanced mode; not a controlled optimization comparison                 |
| CPU frame time                           |                         17.74 ms | CA2, Development Build, one sampled frame                                                    |
| GPU frame time                           |                    Not available | Unity Profiler reports GPU profiling unsupported with Vulkan                                 |
| GC Alloc, PlayerLoop                     |                          ~1.0 KB | CA2, Development Build, one sampled frame; ~0.9 KB in `FinishFrameRendering`                 |
| GC Alloc, script Update                  |                              0 B | CA2 sampled `Update.ScriptRunBehaviourUpdate`                                                |
| Peak reserved memory / TOTAL PSS         |             361.7 MB / 213.6 MiB | Week 3, Development Build; historical                                                        |
| Reserved memory                          |                         ~0.63 GB | CA2, Development Build, sampled Profiler display                                             |
| SetPass / triangles / vertices           |            33 / ~69.5k / ~135.2k | CA2, Development Build, one sampled frame                                                    |
| Draw calls / batches                     |        Unverified / not measured | Profiler displayed 0 draw calls; not a reliable actual draw-call count                       |
| Android cold / hot launch `TotalTime`    |                      279 / 67 ms | CA2 v0.8.0, ADB `am start -W`; second cold sample 233 ms                                     |
| Startup screen → main menu               |                           ~2.5 s | CA2 video estimate; PLAY response verified, precise command-to-interactive time not measured |
| Final Release APK size                   |     35.33 MiB (37,044,218 bytes) | v0.8.0, version code 7, ARM64                                                                |
| Week 8 cold/hot launch `Total Time`      |                      400 / 73 ms | Week 8 Lab B, v0.8.0 Release, HUAWEI SEA-AL10, ADB `am start -W`; single measurements        |
| Week 8 TOTAL PSS (5-minute gameplay)     |         280.35 MiB (287,082 KiB) | Week 8 Lab B, v0.8.0 Release, `adb shell dumpsys meminfo`; single snapshot                   |

### Week 8 Lab B – Additional QA Measurements

Additional measurements were collected on 17 November 2026 using the orientation-fixed Android build (`Forward-v0.8.0-qa-orientation-fix.apk`).

|Metric|Result|
|---|---|
|Cold Start TotalTime|227 ms|
|Background Relaunch TotalTime|64 ms (HOT)|
|Total PSS|193.57 MiB (198,215 KiB)|
|Total Swap PSS|187 KiB|

The application launched successfully during both startup tests. Android classified the background relaunch as HOT because the existing Activity was brought to the foreground.

These values represent single measurements and should not be interpreted as averages, peak memory usage or full time-to-interactive measurements.


**Thermal / throttling (Week 7):** 10-minute Balanced-mode soak; 35.0°C start and end (**Δ 0.0°C**). Adaptive Performance remained inactive at minutes 0, 5 and 10; no throttling or `ThrottlingImminent` event observed.

**Optimization investigated (Week 5):** Track and corner object pools with prewarming; replaced `Physics.OverlapBox` with `Physics.OverlapBoxNonAlloc`; reduced score-text updates. After implementation, `TrackGenerator.GenerateNextTrack` and `RunnerMovement.Update` each showed **0 B GC Alloc** in sampled Development Build profiling. **Limitation:** no equivalent before-optimization allocation measurement was retained, so a quantified before/after improvement cannot be claimed.

**Outstanding measurement limitations:** Precise first-interactive startup time, reliable GPU frame time, batches/draw calls, battery health estimate, and controlled optimization before/after measurements were not available. Physical screen resolution is shown above; Unity internal render scale was not recorded.

*Source: `baseline-sheet.md` (Week 3, Week 5, Week 7 and CA2 entries).*



## Week 9 Lab A — Memory and Performance Baseline

### Test Environment

|Field|Value|
|---|---|
|Date|7 December 2026|
|Device|OnePlus PHB110|
|Android Version|Android 16 (API 36)|
|Unity Version|6000.6.0f1|
|Build|Android Development Build|
|Quality Tier|Auto (Mid)|
|High FPS|Off|
|Target FPS|60|
|Gameplay Test Duration|60 seconds|

### Memory Budget Results

|Category|Budget|Measured|Inside Budget?|
|---|---|---|---|
|Textures (incl. atlases)|64 MB|28.3 MB|Yes|
|Audio (AudioClip)|8 MB|0.38 MB|Yes|
|Managed Memory|64 MB|33.0 MB|Yes|
|Total PSS|512 MiB|415.23 MiB|Yes|

The project-specific memory budgets were established during Week 9. All sampled memory measurements are within these budgets.

### Performance Results

|Metric|Result|
|---|---|
|Mean Frame Time|16.63 ms|
|P99 Frame Time|16.63 ms|
|Estimated Average FPS|60.13 FPS|
|GC Alloc (PlayerLoop, sample)|34 B|
|GC Alloc (Script Update, sample)|0 B|
|SetPass Calls (sample)|25|
|Draw Calls|Unverified|
|Batches|Not available|
|Triangles (sample)|~53.78k|
|Vertices (sample)|~103.85k|
|Total Reserved Memory (sample)|0.77 GB|
|Total PSS|415.23 MiB|
|Total RSS|579.92 MiB|

### Historical Comparison

|Stage|Mean Frame Time|P99 Frame Time|
|---|---|---|
|Week 3|16.57 ms|16.53 ms|
|Week 7 (Before Thermal Soak)|16.64 ms|16.92 ms|
|Week 7 (After Thermal Soak)|16.58 ms|16.53 ms|
|Week 9|16.63 ms|16.63 ms|

### Conclusion

The Week 9 build meets the 16.7 ms mean frame time budget and the P99 target of under 25 ms.

Despite the addition of polished UI assets, background music, sound effects and additional gameplay features, measured frame times remain close to the previous baselines.

All sampled memory measurements are within the proposed project budgets. No immediate memory optimization is required based on the available evidence.

### Measurement Limitations

- Historical and current measurements were collected on different devices and Android versions.
    
- Differences in build configurations and quality settings limit direct performance comparisons.
    
- Memory measurements represent individual snapshots rather than peak memory usage.
    
- Mean and P99 frame times were obtained using the existing frame-time logging script.
    
- Rendering and GC allocation results represent individual sampled frames.
    
- The Profiler reported zero draw calls despite active rendering. Draw calls and batches could not be reliably verified.
    
- The sampled PlayerLoop allocation of 34 B exceeds the 0 B steady-state allocation target.
    
- The actual duration represented by the saved Profiler capture was not independently verified.


### Release APK Size

|Metric|Value|
|---|---|
|APK Name|Forward-W09-release-test.apk|
|Build Type|Signed Release|
|CA2 APK Size|35.33 MiB|
|Week 9 APK Size|40.3 MiB|
|Size Increase|4.97 MiB (14.1%)|

The APK size increased following the addition of polished UI assets, background music, sound effects and other project changes.

The signed Release APK was successfully installed directly through the file manager on OnePlus PHB110 without ADB.

Application launch, gameplay and ten pause-and-resume cycles were tested successfully.

The contribution of individual assets to the APK size increase was not measured separately.


