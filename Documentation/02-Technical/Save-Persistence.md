# Save and Persistence Specification

| Field | Value |
|---|---|
| Document ID | DOC-06 |
| Document title | Save and Persistence Specification |
| Project | Ashvault |
| Studio | SquishieInc (repository/development identity); Dreadkiln Games intended public brand, DEC-003 pending |
| Version | V1.0.0 |
| Status | Approved |
| Created | 2026-12-17 |
| Last reviewed | 2026-12-17 |
| Owner | Technical Architect |
| Approval | Formally approved — Christian Martin, 2026-12-17 (D0 documentation baseline only) |
| Dependencies | [DOC-02](../01-Design/GDD.md) V1.0.0 Approved; [DOC-04](TDD.md) V1.0.0 Approved; [DOC-09](../03-Creative/UI-UX.md) V1.0.0 Approved; [DOC-16](../06-Quality-Assurance/QA-Strategy.md) V1.0.0 Approved; [DOC-17](../00-Project/Decision-Register.md) V1.0.0 Approved |
| Applicable milestones | P0–P4 |

> Approved V1.0.0 documentation baseline. Directed = explicit user instruction; Baseline = source-confirmed or documented prototype, not runtime acceptance; Proposed = recommendation requiring separate approval. Document approval does not approve unresolved decisions or certify runtime implementation. See [source reconciliation](../00-Project/Source-Register.md) and [decisions](../00-Project/Decision-Register.md).

## Current versus proposed
AshPlayer.HeroCarry contains Health, PrimaryAmmo, SecondaryAmmo, HasUpgrade and UsingUpgrade. AshGame carries this in memory on AdvanceLevel; RestartMap loads null (fresh starter), and resets keys/counters on load. No persistent run save is established. Save granularity and cross-scenario carry are DEC-004/005; do not implement an unapproved mid-level quicksave promise.

## Recommended first production boundary (pending DEC-005)
Level-entry checkpoint + separate settings file. Continue resumes the exact committed level-entry run/class/scenario/difficulty and inventory, not an approximation of the player's mid-fight location. Display clear "Restart current level" semantics; a new level's transaction atomically commits victory, next checkpoint and pending story/ending. On death retry restores entry health, inventory and resources with fresh map keys/gates/enemies; no duplicate achievements/rewards or story advancement. Mid-level save later only if serialising *all* relevant geometry, actors, timers, projectiles, RNG and event state becomes feasible. Explicit new-game confirmation before replacing a run. Single run slot recommended; slot count TBD.

## Proposed schema V1
Envelope: magic AshvaultSave, schemaVersion integer, contentVersion, saveSequence uint64, runId, checkpointId, canonical payload UTF-8, SHA-256 of canonical payload bytes (integrity not authentication), build metadata. Payload: classId, selectedScenarioId, mapId, difficultyId, health, owned weapon IDs/ammo/equipped weapon ID, entry progress (completed map ID set, completion IDs), acknowledged narrative IDs, pending ending/intro, run outcome. Reference stable authored IDs; no Unity object IDs or scene handles. Settings separate: volume levels, input bindings/sensitivity/invert, gore, reduced motion, display quality and other approved accessibility options; never include in gameplay fingerprint. If exact mid-level persistence approved, add versioned world snapshots keyed by authored instance ID, door/secret, collected pickup, hazard/actor state and simulation time; migration is not implicit.

### Validation and writes
Strict schema parse (known version, no duplicate fields, bounded size, reject malformed types/non-finite, unknown classes/maps/weapon IDs, invalid owners, ammo range, invalid HP/phase, inconsistent completion, unknown narrative IDs). Canonical order of fields and sorted sets, invariant decimal/UTF-8, no timestamps in gameplay hash. Reject stale/duplicate completion using runId + map/attempt + transaction key; sequence monotonic within run; duplicate command produces no mutation. Only publish accepted state after durable checkpoint success; IO failure remains recoverable victory/transition screen with retry, no double grant.
Write temp in same directory under Unity Application.persistentDataPath, flush file and verify parse/hash; preserve validated previous primary as backup; atomic replace where supported, otherwise platform-tested rename protocol with recovery. Never treat partially written temp as accepted unless explicit deterministic recovery policy proves committed. On launch validate primary, then last-known-good backup; if both invalid offer repair/new game with explicit consent and preserve corrupted bytes. Future version opens read-only/incompatible notice; no auto overwrite, downgrade or destructive reset. Migrate known older versions via pure functions to new validated copy; preserve original backup, test fixtures and idempotence. Disk full, permission denied, interrupted writes, background/pause and kill mid-write handled. No cloud sync or cross-device entitlement assumptions.
Platform-specific: Windows/macOS per-user writable sandbox, iOS persistent app container; verify actual path on device, reinstall/backup behaviour, suspend lifecycle; never write to Resources or source project. Store no PII/account credentials. Test device restore; no claim of cross-device Unity simulation determinism.

## Verification
Round-trip exact canonical checkpoint/hash, settings independent, malicious/malformed values rejected, wrong-class weapon rejected, attempt retry deterministic, final completion once even duplicate event or relaunch, partial/truncated/hash corrupt fallback, future schema not overwritten, out-of-space and interrupted save preserve valid backup. Simulate write failures at each step and physically terminate iOS during transition. Record fixture hash, versions, commit and evidence in QA.

## Requirements and acceptance mapping
| Requirement ID | Classification | Milestone | Requirement | Verification / acceptance |
|---|---|---|---|---|
| SAV-REQ-001 | Proposed | P1 | Approved checkpoint boundary restores exact committed run inventory/health/progression/story; retry never advances or duplicates rewards. | Round-trip and death/retry/duplicate completion tests. |
| SAV-REQ-002 | Proposed | P1 | Versioned strict schema, canonical payload and integrity check; validate known IDs, bounds and compatible ownership. | Corrupt/invalid/future-schema fixture tests. |
| SAV-REQ-003 | Proposed | P1–P4 | Local atomic write, last-known-good backup, migration and non-destructive recovery; verify on each platform. | Interrupted write matrix including disk/permission failure and device kill. |
| SAV-REQ-004 | Directed | P1–P4 | Persist approved settings separately; save compatibility shown before Continue; no silent destructive reset. | Settings restart and corrupt/absent save UI tests. |

Traceability: [Requirements Traceability Matrix](../06-Quality-Assurance/Traceability-Matrix.md).

## Revision history
| Version | Date | Change | Approval |
|---|---|---|---|
| V1.0.0 | 2026-12-17 | Initial Ashvault documentation baseline; reviewed existing source and roadmap; no production changes | Pending |
| V1.0.0 | 2026-12-17 | Approval recorded; reviewed content retained; individual proposals and open decisions remain subject to separate approval | Approved — Christian Martin |
