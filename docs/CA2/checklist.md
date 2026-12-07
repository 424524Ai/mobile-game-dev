# CA2 Release Checklist

## Build and Functional Testing

- [x] Release-signed APK installs without ADB on the test device.
- [x] Pause and resume tested ten times without a soft lock.

## Performance

## Performance

- [ ] Baseline Sheet includes frame time, GC allocations, memory, draw calls, thermal soak, cold start and APK size.
  - All metrics are documented, but draw calls and batches could not be reliably verified.
  - Week 9 mean and P99 frame times: 16.63 ms.
  - Week 9 signed Release APK size: 40.3 MiB.

- [ ] At least one performance bottleneck has been addressed with before-and-after measurements.
  - Object pooling, non-allocating physics queries and score text optimizations were implemented in Week 5.
  - Both TrackGenerator.GenerateNextTrack and RunnerMovement.Update recorded 0 B GC Alloc after optimization.
  - Evidence: w05-spawner.data.
  - Equivalent pre-optimization measurements were not retained.

## Telemetry

- [x] Telemetry events fire at the appropriate points.
- [x] Telemetry event map is documented.

## Documentation

- [x] README includes build instructions, controls and target devices.
- [x] Known Issues are accurately documented.
- [x] Reflective journal contains 1,000–1,500 words and is structured and evidence-based.

## Gameplay Capture

- [x] A 3–5 minute gameplay video has been recorded, covering boot, menu, gameplay, pause and resume, and relaunch.