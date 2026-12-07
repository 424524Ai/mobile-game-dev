
# Week 3 Performance Baseline

| Field                                     | Row 1                                                 |
| ----------------------------------------- | ----------------------------------------------------- |
| Date                                      | 12 October 2026                                       |
| Commit                                    | TBD                                                   |
| Version Name / Code                       | 0.8.0 / 7                                             |
| Build                                     | Android Release (frame times), Android Dev (Profiler) |
| Unity Version                             | 6000.6.0f1                                            |
| Device                                    | HUAWEI SEA-AL10                                       |
| Android Version                           | 10                                                    |
| SoC / GPU                                 | HiSilicon Kirin 980 / Mali-G76 MP10                   |
| RAM                                       | 8GB                                                   |
| Screen Resolution                         | 2340 × 1080                                           |
| Graphics API                              | Vulkan                                                |
| Refresh Rate                              | 60 Hz                                                 |
| Target FPS                                | 60                                                    |
| Menu (Pause Menu): avg / p99              | 16.57 ms / 16.53 ms                                   |
| Steady Gameplay: avg / p99                | 16.57 ms / 16.53 ms                                   |
| Worst Case: avg / p99                     | 16.55 ms / 16.53 ms                                   |
| GC Allocated in Frame                     | 34 B                                                  |
| Allocating Markers                        | PlayerSendFrameStarted (17 B), NewInputUpdate (17 B)  |
| GC.Collect                                | Not observed during the capture                       |
| Peak Total Reserved                       | 361.7 MB                                              |
| TOTAL PSS                                 | 213.6 MiB                                             |
| Worst Case: SetPass / Batches / Triangles | 25 / N/A / ~1.8k                                      |
| Cold Start Median                         | 195 ms (Displayed)                                    |
| Fully Drawn Median                        | 729 ms                                                |
| First Interactive Time                    | Not measured                                          |
| Thermal Delta / Throttling (Week 7)       |                                                       |
| Load Time (Week 5)                        |                                                       |
## Notes

- The Pause Menu was used because the main menu has not been implemented yet.
- Steady gameplay and worst-case gameplay are similar in the current prototype.
- Batches Count was not available in the current Profiler capture.
- Frame times were measured using the Android Release build.
- GC, memory and rendering measurements were taken using the Android Dev build.



## Week 5 Lab A — Object Pooling Performance

### Test Environment
- Platform: Android
- Device: HUAWEI SEA-AL10
- Build: Development Build
- Profiler: Unity CPU Usage

### GC Allocation Results

| Method | GC Alloc |
|---|---|
| TrackGenerator.GenerateNextTrack | 0 B |
| RunnerMovement.Update | 0 B |

### Optimizations
- Implemented TrackPool and CornerPool.
- Added object pool prewarming.
- Replaced Physics.OverlapBox with Physics.OverlapBoxNonAlloc.
- Optimized score text updates to avoid unnecessary allocations.

### Evidence
- Profiler capture: w05-spawner.data

### Frame Time Results

| Metric | Result |
|---|---|
| Mean Frame Time | 16.59 ms |
| P99 Frame Time  | 33.04 ms |

### Thermals
| Field                                    | Value                                                 |
| ---------------------------------------- | ----------------------------------------------------- |
| Build ID and mode                        | Week 7 Lab B Development Build, Balanced              |
| Start temperature (°C)                   | 35.0                                                  |
| End temperature (°C) and 10-minute delta | 35.0, Δ 0.0°C                                         |
| Overlay level at minute 0 / 5 / 10       | AP inactive / AP inactive / AP inactive               |
| First `ThrottlingImminent`               | Not observed in 10 minutes                            |
| `Throttling` observed                    | No event observed; AP inactive                        |
| Frame time before: mean / 99th (ms)      | 16.64 / 16.92                                         |
| Frame time after: mean / 99th (ms)       | 16.58 / 16.53                                         |
| Conditions                               | Balanced mode, 10-minute soak, Huawei SEA-AL10, 60 Hz |

| Startup Screen to Main Menu (Video Estimate)        | ~2.5 s                                                             |
| :-------------------------------------------------- | ------------------------------------------------------------------ |
| PLAY Button Interaction                             | Verified on device                                                 |
| First Interactive Time (ADB Command to Interactive) | Not measured                                                       |
| CPU Frame Time (Sample)                             | 17.74 ms                                                           |
| GPU Frame Time                                      | Not available (Unity Profiler / Vulkan)                            |
| Graphics API                                        | Vulkan                                                             |
| Profiling Build                                     | Android Development Build                                          |
| SetPass Calls (Sample)                              | 33                                                                 |
| Triangles (Sample)                                  | ~69.5k                                                             |
| Vertices (Sample)                                   | ~135.2k                                                            |
| Draw Calls                                          | 0 (Profiler reported; requires verification)                       |
| Batches                                             | Not measured                                                       |
| Profiling Build                                     | Android Development Build                                          |
| GC Alloc (PlayerLoop, Sample)                       | ~1.0 KB                                                            |
| GC Alloc (ScriptRunBehaviourUpdate, Sample)         | 0 B                                                                |
| Main Allocation Source                              | PostLateUpdate.FinishFrameRendering (~0.9 KB)                      |
| Profiling Build                                     | Android Development Build                                          |
| APK Size                                            | 35.33 MiB (37044218 bytes)                                         |
| Cold Start (Android TotalTime)                      | 279 ms                                                             |
| Hot Start (Android TotalTime)                       | 67 ms                                                              |
| SoC / GPU                                           | HiSilicon Kirin 980 / Mali-G76 MP10                                |
| RAM                                                 | 8GB                                                                |
| Version Name / Code                                 | 0.8.0 / 7                                                          |
| Battery Health Estimate                             | Not available (device does not report a battery health percentage) |


## Week 8 Lab B — QA Performance Measurements

| Field                         | Value                            |
| ----------------------------- | -------------------------------- |
| Date                          | 17 November 2026                 |
| Device                        | HUAWEI SEA-AL10                  |
| Android Version               | 10                               |
| Version Name / Code           | 0.8.0 / 7                        |
| Build ID                      | 69678012                         |
| Build                         | Android Release (Signed)         |
| Cold Start (TotalTime)        | 400 ms                           |
| Warm / Hot Start (TotalTime)  | 73 ms                            |
| TOTAL PSS (5-minute gameplay) | 280.35 MiB (287,082 KiB)         |
| Measurement Tools             | ADB am start -W, dumpsys meminfo |

### Notes

- Cold start was measured after force-stopping the application.
- Hot start was measured after returning from the background.
- PSS was captured after approximately five minutes of gameplay.
- Results are single measurements, not medians or peak values.
- First interactive time was not measured.

### Week 8 Lab B – Additional QA Measurements

|Field|Value|
|---|---|
|Date|17 November 2026|
|Device|HUAWEI SEA-AL10|
|Android Version|10|
|Build|Forward-v0.8.0-qa-orientation-fix.apk|
|Cold Start (TotalTime)|227 ms|
|Background Relaunch (TotalTime)|64 ms|
|Background Relaunch State|HOT|
|TOTAL PSS|198,215 KiB (193.57 MiB)|
|TOTAL Swap PSS|187 KiB|
|Measurement Tools|ADB `am start -W`, `dumpsys meminfo`|

**Notes:**

- The cold start was measured after force-stopping the application.
    
- The HOT launch was measured after returning from the background.
    
- PSS was captured using Android Debug Bridge.
    
- These are individual measurements, not medians.
    
- The measurements were taken after rebuilding the application with portrait orientation locked.
    
- The exact time until gameplay became interactive was not measured.



## Week 9 Lab A — Memory Budget and Performance Baseline

### Test Environment

|Field|Value|
|---|---|
|Device|OnePlus PHB110|
|Android Version|Android 16 (API 36)|
|Unity Version|6000.6.0f1|
|Build|Android Development Build|
|Quality Tier Override|Auto|
|Selected Quality Tier|Mid|
|High FPS|Off|
|Target FPS|60|
|Gameplay Duration|60 seconds|
|Measurement Tools|Unity Memory Profiler, ADB dumpsys meminfo|

### Memory Budget

|Category|Budget|Measured|Inside?|
|---|---|---|---|
|Textures (incl. atlases)|64 MB|28.3 MB|Yes|
|Audio (AudioClip)|8 MB|0.38 MB|Yes|
|Managed Memory|64 MB|33.0 MB|Yes|
|Total PSS|512 MiB|415.23 MiB|Yes|

### Additional Memory Measurements

|Metric|Result|
|---|---|
|AudioClip Count|6|
|AudioClip Allocated Size|387.7 KB|
|RenderTexture|67.4 MB|
|Cubemap|24.9 MB|
|Managed Objects|2.0 MB|
|Empty Managed Heap Space|2.7 MB|
|Virtual Machine|28.2 MB|
|Total Resident On Device|0.53 GB|
|Total PSS|425,195 KiB (415.23 MiB)|
|Total RSS|593,836 KiB (579.92 MiB)|

### Analysis

All measured values are within the proposed project memory budgets. Texture2D and AudioClip memory usage remain relatively low, while Total PSS uses approximately 81.1% of its budget.

No immediate memory optimization is required based on this snapshot. However, further monitoring is necessary to ensure that memory usage remains within budget during longer gameplay sessions.

### Notes and Limitations

- Memory budgets were established during Week 9 because no explicit peak-memory target was documented in Week 3.
    
- These budgets are project-specific targets rather than universal limits prescribed by the lecturer.
    
- Audio memory represents AudioClip allocated size, not the entire audio system.
    
- Managed Memory includes the virtual machine, managed objects and empty heap space.
    
- Memory Profiler allocations and Android PSS represent different measurement scopes and should not be added together.
    
- The measurements represent individual snapshots rather than peak memory usage.
    
- Historical measurements were collected on a different device and Android version, limiting direct performance comparisons.

### Performance Profiling

|Metric|Target|Measured|Status|
|---|---|---|---|
|Mean Frame Time|≤ 16.7 ms|16.63 ms|Pass|
|P99 Frame Time|< 25 ms|16.63 ms|Pass|
|Estimated Average FPS|60 FPS|~60.13 FPS|Pass|
|GC Alloc (PlayerLoop)|0 B|34 B|Above target (sample)|
|GC Alloc (Script Update)|0 B|0 B|Pass (sample)|
|SetPass Calls|Monitor|25|Recorded|
|Draw Calls|Monitor|Unverified|Profiler reported 0|
|Batches|Monitor|Not available|Unverified|
|Triangles|Monitor|~53.78k|Recorded|
|Vertices|Monitor|~103.85k|Recorded|
|Total Reserved Memory|Monitor|0.77 GB|Recorded|

### Historical Frame Time Comparison

|Stage|Mean (ms)|P99 (ms)|
|---|---|---|
|Week 3|16.57|16.53|
|Week 5|16.59|33.04|
|Week 7 (Before Thermal Soak)|16.64|16.92|
|Week 7 (After Thermal Soak)|16.58|16.53|
|Week 9|16.63|16.63|

### Performance Analysis

The Week 9 build meets both the mean frame time and P99 targets. Despite the addition of polished UI assets, background music, sound effects and additional game features, the measured frame times remain close to the previous baselines.

The sampled SetPass count decreased from 33 in CA2 to 25 in Week 9. Triangle and vertex counts were also lower in the sampled frame.

The measured memory values are within the proposed project budgets. No immediate asset optimization is required based on the available measurements.

### Measurement Limitations

- Mean and P99 frame times were obtained using the existing frame-time logging script.
    
- Rendering and GC allocation measurements represent individual sampled frames rather than averages.
    
- The sampled PlayerLoop allocation of 34 B originated from Input System updates.
    
- Draw calls and batches could not be reliably verified using the Rendering Profiler.
    
- Differences in devices, build configurations, quality settings and gameplay conditions prevent a controlled before-and-after performance comparison.
    
- Historical frame-time values are retained as originally recorded.