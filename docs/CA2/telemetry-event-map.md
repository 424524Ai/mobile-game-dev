# Forward — Telemetry Event Map

## Overview

Forward uses a local telemetry system to record application sessions, gameplay attempts, gameplay failures and upgrade purchases.

Events are recorded through `Telemetry.cs` and written to both the Unity console and a persistent local log file (`telemetry.log`).

## Event Map

|Event|Trigger|Parameters|Source|
|---|---|---|---|
|`session_start`|Application startup|app_version, device_model, android, tier|Bootstrap.cs|
|`level_start`|Start of a new gameplay attempt|level_id, attempt, coins|GameManager.cs|
|`level_fail`|Player enters the Lost state|level_id, time_s, cause, coins_earned|GameManager.cs|
|`upgrade_purchased`|Successful upgrade purchase|upgrade_id, level, cost, coins_left|Wallet.cs|

## Common Event Data

Each telemetry entry includes:

- Time elapsed since application startup.
    
- A unique eight-character session identifier.
    
- Event name.
    
- Event-specific parameters.
    

## Logging and Storage

- Console prefix: `[telemetry]`
    
- Local file: `Application.persistentDataPath/telemetry.log`
    
- Storage method: Append-only local text file.
    

## Design Notes

- The attempt counter increases whenever a new gameplay attempt begins.
    
- Gameplay duration excludes time spent paused.
    
- Coins earned during gameplay are tracked separately from upgrade spending.
    
- Failed upgrade purchases do not trigger `upgrade_purchased`.
    
- The selected quality tier is included in `session_start`.
    

## Not Applicable Events

The `level_complete` event is retained from the original implementation but is not applicable to Forward's endless runner gameplay, as there is no predefined level completion condition.

## Verification

Runtime verification of the current Release build on OnePlus PHB110 (Android 16, API 36) is pending.