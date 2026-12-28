# Environmental performance and optimisation specification

**ENV-07 · V1.0.0 · Proposed / awaiting owner approval · 2026-12-28 · Owner role: Performance Engineer**

Planning only; no production implementation or runtime acceptance. [Workstream index](README.md) · [Decisions](../../00-Project/Decision-Register.md) · [Roadmap](../../04-Production/Roadmap.md).

Authority: [DOC-07](../../02-Technical/Performance.md), [Devices](../../06-Quality-Assurance/Device-Compatibility.md), DEC-010/024. Its pending targets remain controlling, not revised: desktop/mobile 60 fps (16.67 ms p95), mobile 30 fallback (33.33 ms p95), 1% low ≥45/25 fps, peak resident ≤1.5 GiB/600 MiB, draws ≤300/150, visible lights/shadow casters ≤8/2 desktop and ≤4/1 mobile, texture memory ≤128 MiB mobile, warm load p95 ≤3/5 s, ≤1 KiB/frame steady combat GC, no sustained >5% growth after ten warm cycles. All provisional; no measured device minima. Baseline current decal caps/lifetimes 64/28s desktop, 20/12s mobile; preserve.

| Proposed tier | Intended features | Constraints |
|---|---|---|
| Low | Baked colour/AO, distance fog, static shadows/emissive cue, point upscale | No SSAO, costly projected decals/reflect/pass/particles; preserve signals |
| Medium | Selected normal/masks, bounded lights, restrained bloom if validated, minimal height mist/particles | Mobile candidate; no planar/raymarch; depth/opaque texture off unless measured |
| High | PC SSAO, softer shadows, cookies, colour grade, limited shafts/probe/caustic | Desktop candidate, mobile only measured supported subset |
| Ultra | Optional one planar pilot/custom fog/parallax only if demonstrably within budget | No guaranteed mobile access; automatically fall back if unsupported |
| Custom | User selects supported visual controls; tier and access caps constrain | Never turn off critical cues, invalid/unsupported selection falls back |

Keep existing Mobile/PC Unity quality indices until separately approved. Proposed logical tiers map to asset/capability configurations, not new enum values now. Resolve DungeonBuilder index >1 predicate when designing approved tier adapter. Test render scale 0.8 vs 1 with retro RT, profile output resolution and format.
  
E0 baseline runbook: pin commit, hardware/OS/GPU/API/Unity version, LFS status, resolution and quality, power mode, build stable. Profile warm 3×60s fixed path and worst encounter (boss/adds/props/projectiles/shadows/open sky), same camera/player route across A/B, no loading. Measure CPU/GPU separately, p50/p95/max and 1% low method, SetPass/drawcalls, texture/RT memory, shader variants/load/compile, transparent fill/overdraw, shadow maps, particle count, light counts, per-camera costs, GC allocations, warmed/cold load and exceptions. Development build/Frame Debugger for diagnostics plus release-like timing; physical Apple Silicon Mac, Windows representative GPU, approved lower/upper iPhone and iPad; no device models presumed. 30 min mobile soak with last-10-min p95, temperature/throttling/battery delta, fixed brightness, unplugged. 10 cycle memory/camera/material/mesh/RT counts. Re-run reduced-motion/low, pause/death/retry/background/foreground.
  
Candidate incremental effect-budget review: measure each effect on/off independently; reject or downgrade effects that push above DOC-07 overall budget; establish measured per-effect allocation only once baseline available. Render feature dependency and build-stripping checks, package upgrade prohibited without approval. No performance guarantees until DEC-010 and device acceptance.

## Revision history
| Version | Date | Change | Approval |
|---|---|---|---|
| V1.0.0 | 2026-12-28 | Initial environmental workstream proposal | Pending Christian Martin |
