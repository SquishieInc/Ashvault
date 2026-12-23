# P1A local Unity acceptance runbook
**Status:** NOT RUN · 2026-12-23 · [Plan](../../../05-Planning/P1A-Combat-Directional-Gates.md) · [P1A report](../../Acceptance-Reports/P1A-Pilot-Report.md).
EX-P0-001: P0 is conditionally owner-accepted. The P0-UNI-01–06 checks remain unverified; review those results before P1 acceptance.

## Preparation and inherited checks
1. From a clean clone of SquishieInc/Ashvault, fetch and switch to `p1a/combat-directional-gates` (track origin if needed). Record exact `git rev-parse HEAD`, OS, Unity version, GPU/CPU and Play Mode reload settings.
2. `git lfs pull`; `git lfs fsck`. Confirm actual binary art/audio assets. Run `python3 Tools/check_unity_project.py`, `python3 Tools/check_p0_regressions.py`, `python3 Tools/check_p1a_regressions.py`.
3. Open root project in Unity 6000.6.7f1, not nested history. Zero errors/warnings attributable to Ashvault. Open Prototype scene. Run all three existing validators as in [P0 checklist](../P0/Local-Unity-Checklist.md).
4. In Play Mode at class menu choose Tools > Ashvault > Run P0 Play Mode Smoke; let it finish. Repeat domain reload enabled and disabled with scene reload enabled. Run remaining P0 manual/resource/visual acceptance checks; record actual outcomes. Restore local settings afterwards.
5. At class menu choose **Tools > Ashvault > Run P1A Pilot QA**. Do not give any player input. It runs actual helper methods, synthetic switch commands, temporary physical arena and actual EnemyAI. Expected Console result P1A PILOT QA PASS: N assertions; no warnings/errors. Record actual assertion count. If failure, capture first failure and full Console, commit and repro. No claim of success based on menu presence. The temporary arena is not an authored level and cannot substitute for an actual playthrough.

## Manual P1A acceptance
| Test | Procedure and expected outcome | Actual |
|---|---|---|
| P1A-UNI-02a | E01_L01 bronze/azure/crimson: attempt direct/use remotely without matching sigil; rejected. Find matching sigil, press switch, watch motion; cannot walk or shoot through partial opening; after fully open both traversal and enemy route are available; press again no restart or repeated open cue. Verify class locks, Z exit and secret wall. | NOT RUN |
| P1A-UNI-03a | Reaver and Cultist from all eight relative views; capture idle/walk, windup/strike/recovery (Reaver) or single attack row (Cultist), hurt/death; inspect grounded stable height and readable poses/pixel filtering at 426×240. No upside-down/incorrect direction/pink material. | NOT RUN |
| P1A-UNI-03b | Frame-step or record attack/health/projectile sequence: .20s normal and .34s boss delay subject to frame granularity; strike frame visible at actual resolution; never damage from animation; death overrides. Hurt during attack conveyed by tint, not stun. | NOT RUN |
| P1A-UNI-04a | Reaver melee in range, retreat beyond range, line-of-sight break, lethal strike before windup ends; exactly one damage event when valid and none when invalid. Pause/resume with pending attack. | NOT RUN |
| P1A-UNI-04b | Cultist ranged: block LOS after windup; no projectile; clear LOS allows one shot, dodge original aim; no projectile passes through wall/range limit or starts across a wall. Confirm already-launched bolts may persist until collision/range/session ends. | NOT RUN |
| P1A-UNI-04c | Blast-capable existing secondary: clear target within radius receives .65 × original damage rounded as baseline; solid wall blocks target on far side; direct target not double hit; multi-collider target credited once. At near wall, muzzle fallback must not self-hit or bypass wall. | NOT RUN |
| P1A-UNI-04d | Charge brute contact once and no damage through geometry; boss telegraphed ground burst cancels when boss dies before damage; one actual finale veto until boss dead and all three keys. | NOT RUN |
| P1A-UNI-05 | Physical E01_L01 clear with original weapon progression, sigils, switches, exit, secret, trap and moving sector, pause, defeat/restart, map-to-map carry and menu. All prior P0 checks and ten-cycle resource observations. | NOT RUN |

Observe CPU/GC when many projectiles and splash effects are active (extra short muzzle/splash physics queries); record measured values, no hardware budget approval assumed. Test same warmed map. Preserve source and local evidence separately, with screenshots/video, Console exports, exact SHA, platform/reload mode and failures. Do not merge P1A until Christian reviews evidence and accepts the candidate. P1B remains outside scope.
