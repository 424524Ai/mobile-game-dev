# Forward – Final Performance Report

**Game:** Forward  
**Engine:** Unity 6000.6.0f1  
**Device:** OnePlus PHB110  
**Android Version:** Android 16 (API 36)  
**Package:** `com.ai.forward`  
**Final Version:** 1.0.0 (Version Code 9)  
**Target Frame Rate:** 60 FPS

## 1. Test Environment and Methodology

Final performance profiling was conducted on a physical Android device using a Development Build. The test tools included Unity Profiler, a custom FrameTimeSampler and Android Debug Bridge (ADB).

Frame timing was collected during gameplay using five consecutive 600-frame sampling windows. Memory was measured using `adb shell dumpsys meminfo`, while CPU usage, garbage collection allocations and rendering statistics were inspected in Unity Profiler.

Thermal behaviour was observed during approximately ten minutes of gameplay. Startup measurements and final functional QA were performed separately using the signed Release APK.

Development Build profiling results and Release Build startup measurements are reported separately because the two configurations may behave differently.

## 2. Frame Time and Frame Rate

|Metric|Target|Final Result|
|---|---|---|
|Average Frame Time|≤16.7 ms|16.64 ms|
|P99 Frame Time|<25 ms|16.63 ms in each sampling window|
|Estimated Frame Rate|60 FPS|Approximately 60.09 FPS|

The average frame time was calculated from five equally sized sampling windows. The recorded values were approximately 16.69 ms in the first window and 16.63 ms in the remaining four windows.

The results indicate that gameplay frame pacing remained close to the 60 FPS target during the sampled period.

The P99 values describe individual sampling windows rather than a separately calculated global P99 for the entire test. These measurements do not rule out occasional frame spikes outside the sampled period.

## 3. CPU, GC and Rendering

The following values represent one sampled Unity Profiler frame, not averages across the entire gameplay session.

|Metric|Final Measurement|
|---|---|
|Main Thread CPU Time|14.67 ms|
|PlayerLoop GC Alloc|51 B|
|Script Update GC Alloc|0 B|
|Physics FixedUpdate GC Alloc|0 B|
|SetPass Calls|25|
|Triangles|Approximately 64.13k|
|Vertices|Approximately 123.65k|
|GPU Frame Time|Not available|
|Draw Calls / Batches|Not reliably verified|

The sampled script update phase produced 0 B of GC allocations, supporting the goal of minimizing allocations during normal gameplay.

However, PlayerLoop still allocated 51 B in the sampled frame, exceeding the project's ideal 0 B steady-state allocation target.

GPU frame time and reliable draw-call counts were unavailable, so no definitive conclusion about CPU-bound or GPU-bound behaviour can be made.

## 4. Memory Footprint

Memory was measured using Android Debug Bridge during gameplay.

|Metric|Final Measurement|
|---|---|
|Total PSS|377,245 KiB (368.40 MiB)|
|Total RSS|543,960 KiB (531.21 MiB)|
|Total Swap PSS|16 KiB|
|Project PSS Budget|512 MiB|
|PSS Budget Utilisation|Approximately 71.95%|
|Remaining PSS Budget|Approximately 143.60 MiB|

The final Development Build remained within the project-specific 512 MiB Total PSS budget.

Total PSS is used as the primary Android memory footprint measurement. RSS and Unity memory categories are different accounting measures and should not be added together.

The result represents one memory snapshot, not peak memory consumption or proof that no memory leak exists.

## 5. Thermal Testing

A gameplay soak of approximately ten minutes was completed.

|Metric|Result|
|---|---|
|Initial Battery Temperature|34.4°C|
|Final Battery Temperature|34.9°C|
|Temperature Change|+0.5°C|
|Initial Android Thermal Status|0|
|Final Android Thermal Status|0|
|Severe Gameplay Slowdown|Not observed|

The battery temperature increased by approximately 0.5°C during the test.

Android reported thermal status 0 at the beginning and end of testing. No severe gameplay slowdown was observed.

The test did not continuously capture CPU/GPU frequency or thermal throttling throughout the session, so it cannot establish that throttling never occurred.

## 6. Startup Performance – Final Release Build

The following measurements were obtained using the signed Release APK and `adb shell am start -W`.

|Metric|Cold Start|Hot Start|
|---|---|---|
|Status|OK|OK|
|LaunchState|COLD|HOT|
|TotalTime|256 ms|101 ms|
|WaitTime|261 ms|106 ms|

The Cold Start was measured after force-stopping the application.

The Hot Start was measured after returning from the background while the existing Activity remained available.

These are individual measurements, not medians. `TotalTime` represents Android Activity launch timing rather than complete Unity Main Menu time-to-interactive.

A separate Warm Start was not measured.

## 7. Historical Performance Comparison

### Week 9 and Final Development Build

Both sets of measurements were collected on OnePlus PHB110, although gameplay conditions and build configurations were not established as fully controlled.

|Metric|Week 9|Final|Change|
|---|---|---|---|
|Mean Frame Time|16.63 ms|16.64 ms|+0.01 ms|
|P99 Frame Time|16.63 ms|16.63 ms|No recorded change|
|Total PSS|415.23 MiB|368.40 MiB|−46.83 MiB (−11.28%)|
|PlayerLoop GC Alloc (sample)|34 B|51 B|+17 B|
|Script Update GC Alloc (sample)|0 B|0 B|No recorded change|
|SetPass Calls (sample)|25|25|No recorded change|

The final memory snapshot showed a lower Total PSS than Week 9, while frame time remained close to the previous baseline.

These are observational comparisons, not evidence that a specific final-stage code change caused the memory reduction.

### Earlier Optimisation Work

During Week 5, TrackPool and CornerPool were introduced with object prewarming. Collision detection was changed to use `Physics.OverlapBoxNonAlloc`, and score text updates were optimised to avoid unnecessary allocations.

Subsequent Unity Profiler samples showed 0 B GC allocations in `TrackGenerator.GenerateNextTrack` and `RunnerMovement.Update`.

Equivalent measurements from before these changes were not retained, so an exact allocation reduction cannot be calculated.

## 8. APK Size

|Metric|Value|
|---|---|
|Final APK|`Forward-1.0.0-arm64.apk`|
|Build Type|Signed Release|
|Scripting Backend|IL2CPP|
|Architecture|ARM64|
|Reported File Size|Approximately 40.3 MB|

The APK size was reported from the file properties display. Exact byte size was not recorded for the final APK.

## 9. Limitations and Conclusion

The final Development Build achieved an average measured frame time close to 16.7 ms and remained within the project's memory budget.

The sampled script update phase maintained 0 B GC allocation, although the full PlayerLoop still allocated a small amount of memory.

No severe gameplay slowdown was observed during the thermal soak, and both final Release startup tests succeeded.

The principal limitations are single-frame Profiler measurements, individual memory snapshots, limited thermal monitoring, unavailable GPU timings, unverified draw-call counts and the absence of a controlled optimisation experiment.

Overall, the available evidence supports stable performance on the tested device, but does not establish identical performance across other devices or gameplay conditions.