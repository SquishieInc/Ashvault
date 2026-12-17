# Performance and Optimisation Specification

| Field | Value |
|---|---|
| Document ID | DOC-07 |
| Document title | Performance and Optimisation Specification |
| Project | Ashvault |
| Studio | SquishieInc (repository/development identity); Dreadkiln Games intended public brand, DEC-003 pending |
| Version | V1.0.0 |
| Status | Approved |
| Created | 2026-12-17 |
| Last reviewed | 2026-12-17 |
| Owner | Technical Architect |
| Approval | Formally approved — Christian Martin, 2026-12-17 (D0 documentation baseline only) |
| Dependencies | [DOC-04](TDD.md) V1.0.0 Approved; [DOC-08](../03-Creative/Art-Direction.md) V1.0.0 Approved; [DOC-13](../03-Creative/Asset-Production.md) V1.0.0 Approved; [DOC-16](../06-Quality-Assurance/QA-Strategy.md) V1.0.0 Approved; [DOC-18](../07-Publishing/Platform-Release-Guide.md) V1.0.0 Approved |
| Applicable milestones | P0–P4 |

> Approved V1.0.0 documentation baseline. Directed = explicit user instruction; Baseline = source-confirmed or documented prototype, not runtime acceptance; Proposed = recommendation requiring separate approval. Document approval does not approve unresolved decisions or certify runtime implementation. See [source reconciliation](../00-Project/Source-Register.md) and [decisions](../00-Project/Decision-Register.md).

## Baseline and targets (proposed budgets, DEC-010)
Existing low-resolution render target 426×240 and decals (64 desktop/20 mobile, expire 28/12 s); dynamic lighting, numerous meshes and BFS allocations need profiling. No measured runtime baseline exists. All numeric targets below are engineering proposal, not minimum supported specs or guarantees.

| Metric | Representative desktop (Windows/Mac) | Representative iPhone/iPad mobile |
|---|---:|---:|
| Frame target | 60 fps, 16.67 ms | 60 fps target; selectable 30 fps fallback (33.33 ms) |
| 95th percentile frame time | ≤16.67 ms at target | ≤16.67 ms / ≤33.33 ms for selected tier |
| 1% low | ≥45 fps at 60 | ≥45 fps / ≥25 fps at 30 |
| Peak resident memory (provisional) | ≤1.5 GiB | ≤600 MiB; revise after physical testing |
| Warm level load p95 | ≤3 s | ≤5 s |
| Menu-to-menu repeated loop | no sustained growth >5% after warmup, 10 cycles | same |
| Steady combat GC allocation | ≤1 KiB/frame after warmup, investigate any spikes | same |
| Draw calls worst-case target | ≤300 | ≤150 |
| Visible realtime lights/shadow casters (starting cap) | 8 / 2 | 4 / 1 |
| Decal pool limit/lifetime (baseline) | 64 / 28 s | 20 / 12 s |

CPU/GPU frame time report separately; actual max of overlapped stages matters, not their sum. No scene loading on frame-budget measurement. Device tier selection pending: baseline Mac Apple Silicon and modest Windows GPU; Intel macOS and low-end mobile support TBD. Test at least an approved lower/upper mobile tier and an iPad; 30-min combat/route session with temperature/thermal throttling, battery % delta, brightness fixed and no charging. Proposed sustained p95 frame target for final 10 min; battery/no thermal shutdown and compare measured consumption rather than false universal mAh. Record OS/GPU/RAM, resolution and quality, power mode, build type, commit.
Rendering: retain nearest-neighbour pixel art; selectable world internal resolution; full-res HUD. Measure shadow/fill light, atlas batching, camera RT releases, alpha overdraw. Scenario skybox and scenic geometry low-budget and no parallax leaks. Merge static geometry only if colliders/UVs remain correct; pool projectiles, decals, audio voices and burst effects with caps; prefer cached nav graph and staggered updates after profiling. Never remove gameplay tells when reducing quality. 
Asset starting proposals: directional frames 96×144 reference Reaver, atlases padded and platform compressor tested; max atlas dimension 2048 initially, split large atlases and inspect alpha; props 144×160 or 128×128 strips; peak textures ≤128 MiB mobile as part of memory budget. SFX memory and voice caps in Audio. Size target ≤1 GiB installed mobile, ≤2 GiB desktop (not measured). 
Profile on release-like non-development build for timing plus Development build with Profiler/Memory Profiler and Frame Debugger for diagnosis. Worst case: boss + maximum spawned adds, effects, lights, open sky, multiple hazards and controller reconnect; rapid 10-cycle handoff, death/retry, paused UI, background/foreground. Record p50/p95/max, 1% low definition (mean frame rate of slowest 1% frame times, report method), allocation/reclaimed memory, cold/warm loading and visual quality. Acceptance budget revisions require DEC-010; do not mark performance verified from source checks.

## Requirements and acceptance mapping
| Requirement ID | Classification | Milestone | Requirement | Verification / acceptance |
|---|---|---|---|---|
| PERF-REQ-001 | Proposed | P3–P4 | Measure selected desktop/mobile FPS, p95 frame time, memory and loading against approved numeric tier budgets. | Profiler capture for worst-case scenario and device matrix. |
| PERF-REQ-002 | Proposed | P0–P4 | No unbounded object/material/listener/RT growth across repeated sessions; caps for pooled effects. | 10-cycle snapshot deltas and object count logs. |
| PERF-REQ-003 | Proposed | P3–P4 | Physical mobile thermal and battery soak; reduced quality preserves threat cues and readability. | 30-min profile, temperatures where available and battery delta. |

Traceability: [Requirements Traceability Matrix](../06-Quality-Assurance/Traceability-Matrix.md).

## Revision history
| Version | Date | Change | Approval |
|---|---|---|---|
| V1.0.0 | 2026-12-17 | Initial Ashvault documentation baseline; reviewed existing source and roadmap; no production changes | Pending |
| V1.0.0 | 2026-12-17 | Approval recorded; reviewed content retained; individual proposals and open decisions remain subject to separate approval | Approved — Christian Martin |
