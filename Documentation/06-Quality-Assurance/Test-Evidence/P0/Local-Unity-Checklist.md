# P0 local Unity acceptance runbook

**Status:** NOT RUN, pending local Unity execution; 2026-12-17. Use the P0 PR head, not the historical nested Unity folder. [Plan](../../../05-Planning/P0-Prototype-Stabilisation.md) · [Report](../../Acceptance-Reports/P0-Stabilisation-Report.md).

## Preparation (P0-UNI-01)
1. In your existing clean clone, fetch the P0 branch and check it out (commit any unrelated local changes separately beforehand): `git fetch origin`, `git switch p0/prototype-stabilisation` (or `git switch --track origin/p0/prototype-stabilisation` if not yet local). Record `git rev-parse HEAD`.
2. From repository root: `git lfs pull`, `git lfs fsck`. Confirm assets are real PNG/WAV, not pointer text. Do not open nested Ashvault/Assets. Run `python3 Tools/check_unity_project.py` and `python3 Tools/check_p0_regressions.py`.
3. Open repository root using Unity Hub, Editor 6000.6.7f1. Wait for import and compile. Open Assets/Ashvault/Scenes/Prototype.unity. Do not run generation menus or modify project settings permanently. Clear Console after logging import results; zero warnings/errors attributable to Ashvault.
4. Run these existing Editor menu commands, outside Play Mode, one at a time:
   - Tools > Ashvault > Validate All Nine Campaign Maps
   - Tools > Ashvault > Validate Visuals, Lighting and Machinery
   - Tools > Ashvault > Validate V4 Art, Sectors and Audio
   Copy each result, with exact counts and any warnings.

## Automated smoke (P0-UNI-02)
Enter Play Mode, wait for the class menu, open Tools > Ashvault > Run P0 Play Mode Smoke. Do not press keys/click Game view while running. It runs ten cycles across classes and episodes and then a synthetic Cinder Keep progression sequence; expect a P0 SMOKE PASS result with assertion count. Any warning/error or timeout is a failure. Capture Console and note no actual traversal has been simulated. Stop Play Mode. Repeat with domain reload disabled, scene reload enabled (Project Settings > Editor > Enter Play Mode Settings); restore previous setting and do not commit local setting changes. Report each run separately. If smoke fails, retain error, stack trace and commit. Do not use generated logs as proof of visual fidelity.

## Warm resource loop (P0-UNI-03)
Use same map and class (Knight, E01_L01); enter/return twice to warm caches, then run ten identical cycles. Wait at least two frames after return. Capture Profiler Memory view & object counts at cycle 0, 5, 10; note render texture, meshes, materials, sprites, loaded total memory, active listeners, player/root and audio emitter counts. Resources cached across maps are intentionally retained until session teardown; distinguish cache warmup from sustained growth. No retired active objects, no increasing per-cycle mesh/RT/listener population. Investigate sustained >5% memory increase (DOC-07 provisional); document measurement variance. Confirm return to class menu and stop/re-enter Play Mode without pink materials or missing references.

| Sample | Map/root/pawn retired count | Active listeners | Runtime RT | Mesh/material/sprite counts | Memory MiB |
|---|---:|---:|---:|---|---:|
| Warm 0 | pending | pending | pending | pending | pending |
| Cycle 5 | pending | pending | pending | pending | pending |
| Cycle 10 | pending | pending | pending | pending | pending |

## Manual visual and gameplay (P0-UNI-04–06)
- [ ] Reaver eight distinct directions upright and facing correct relative angle; screenshot each direction. Record idle, walk, attack windup/impact/recover, hurt and death; spot-check legacy atlas animation. All point-filtered, no pink material, incorrect atlas strips, black game view or floor-facing sprite.
- [ ] Class menu and gameplay visible; pause/resume restores input and time; kill/restart/return transitions; audio exactly one listener. Check no stale shots, ambience or enemies.
- [ ] Walk actual E01_L01 route using keyboard/mouse. Record selected class, movement/aim/use, combat hits taken/dealt, wrong-key gate rejection, collect bronze/azure/crimson, open matching locked doors, switch activation, secret, class pickup and actual exit; record one existing trap and moving sector. Confirm upgrade swap, ammo expend where finite, health capped. Carry on advance, reset on restart. No new content or debug assisted route credited as live proof.
- [ ] Enter E02 and E03, inspect existing lighting, ambiance, props and hazards. For each finale, verify living boss exit veto, boss kill and all-three-sigil exit. Advance from E03_L03 to CampaignComplete then menu. If assisted by Editor-only commands, label as synthetic and include actual route limitation.
- [ ] Check Console for unexpected warnings/errors; attach version, commit, platform/OS, hardware, capture paths, test duration, settings and reproduction for failures.

Report PASS/FAIL/BLOCKED/NOT RUN per test, not just overall. Attach evidence to this directory in a new dated folder. Do not claim P0 accepted; owner reviews and signs [report](../../Acceptance-Reports/P0-Stabilisation-Report.md).
