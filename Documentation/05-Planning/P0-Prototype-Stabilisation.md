# P0 — Prototype Stabilisation and Baseline Acceptance

**Plan:** P0 · V1.0.0 · Conditionally accepted · 2026-12-17 · Owner: Technical Architect / QA Lead · Approval: Christian Martin, EX-P0-001. Source candidate accepted; runtime evidence outstanding.  
**Baseline:** [D0 approved main](https://github.com/SquishieInc/Ashvault/commit/08637cf467b70112944b0924f7d43647afcb5d4c), Unity 6000.6.7f1, URP 17.6.0, Input System 1.20.1. Root project only; nested historical project is excluded.

## 1. Objective and authority

Stabilise the existing v4 prototype before feature expansion. D0 approval is documentation approval, not functional acceptance. Follow [DOC-14](../04-Production/Roadmap.md), [DOC-15](../04-Production/Milestone-Planning-Acceptance.md), [DOC-16](../06-Quality-Assurance/QA-Strategy.md), [DOC-04](../02-Technical/TDD.md), [DOC-07](../02-Technical/Performance.md), [DOC-08](../03-Creative/Art-Direction.md), [DOC-10](../03-Creative/Motion-Design.md), [DOC-11](../03-Creative/Audio-Design.md) and [DOC-17](../00-Project/Decision-Register.md), all V1.0.0. Use the existing [traceability matrix](../06-Quality-Assurance/Traceability-Matrix.md). AV-001, AV-002 and AV-003 are work packages, not new requirement identifiers.

## 2. Existing implementation and gaps

| System | Source-confirmed at pinned baseline | P0 gap / boundary |
|---|---|---|
| Game director and presentation | Class/episode selection, pause, defeat, victory, campaign completion, separate display camera and 426×240 point-filtered FPS render target | Destroy deferred; old pawn/map can remain active during rebuild; new eye listener can register before old/menu listener handoff; no failure rollback |
| Classes and progression | Eight classes, starter and one upgrade each; health/ammo/upgrade carry on advance, reset on restart; three sigils plus boss requirement | Preserve existing behaviour; no new inventory/save, difficulty or balance |
| Maps and entities | Nine maps, 135 authored spawns, 72 class-drop anchors, 18 polygon sectors, gates, secrets, bosses, switches, lifts, traps, lighting and decoration | Source topology is not collider/physical solvability proof; inspect actual route |
| Directional art | Reaver 8×11, other enemies 8×6, 96×144 cells, top-origin row conversion, 45° bins, upright billboard | Git LFS PNG references, no visual verification; wrong orientation or clipping blocks acceptance; no replacement artwork |
| Audio and resources | Spatial one-shots and episode ambience, generated mesh/sprite/material/RT objects | Disable owned map emitters on retirement; free generated meshes with owners, clear decal tracking, release session cache resources; test full local lifecycle |
| Project hygiene | Existing scene GUIDs and source audit; package versions pinned | No Unity runner here; LFS objects must be hydrated; no changes to root scene, settings, packages, assets or nested tree |

Existing known debt stays visible: splash damage obstruction, moving gate collider/nav parity, coarse polygon navigation and all-roof prototype, legacy IMGUI, no production saves, no controller menu, placeholder animation/art. These are later work, not silently corrected in P0. Approval of docs did not resolve DEC-003–016; DEC-017 remains deferred.

## 3. Slices, scope and ownership

| Slice | Priority / dependency | Work and deliverable | Exit |
|---|---|---|---|
| P0.1 Baseline and audit | P0 blocker; D0 | Pin parent, inventory active source, map and catalogue fingerprints, retain existing checker and approved IDs; record findings | Source inventory/fixture and review |
| P0.2 AV-001/002 | P0 blocker; P0.1 | Narrow lifecycle fixes in AshGame, AshPlayer and RetroScreen; defensive transition guard, immediate retirement, one listener and bound target, error return to menu; dispose owned procedural meshes and generated cache assets | Source review plus smoke and profiler evidence |
| P0.3 AV-003 | P0 blocker; P0.1 | Preserve art/slicing and direction formula; verify actual atlas import and visual 8-angle playback, not new poses | Editor validators; manual screenshots/video |
| P0.4 Regression | P0 blocker; P0.2 | Original checker, independent key-mask route solver, immutable source fingerprints, negative mutation fixtures, Editor-only public-command lifecycle probe | Reproducible source results + actual Unity results |
| P0.5 Baseline acceptance | P0 blocker; P0.2–4 | Manual play, warm repeated map resource samples, review evidence, owner signs acceptance and pins accepted commit | No P1 until report explicitly accepted |

Scope: repairs and diagnostics only. No new gameplay, code architecture migration/asmdefs/packages, controller menu, UI transitions, narrative, weapon roster, enemies, maps, art/audio production, geometry/skybox, saves, release changes, archive moves, or balance tuning. No new monetisation or platform decisions. Source repairs must not alter existing catalogue numbers, JSON, scene, input bindings or assets. Where a material design issue appears, log it and obtain approval before changing gameplay.

## 4. Measurable acceptance matrix

All gates are blocking unless Christian Martin records an explicit exception with impact. P0 test IDs below supplement, never replace, existing requirement/test IDs. Source and live checks are separate evidence types.

| Test ID | Existing requirements | Method / explicit pass criterion | Evidence |
|---|---|---|---|
| P0-SRC-01 | TDD-REQ-001; QA-REQ-002; PROD-REQ-002 | Original checker passes, active root GUIDs unchanged, 9 maps, 72 routes, 135 spawns; unchanged nested files/settings/content | Source logs and PR diff |
| P0-SRC-02 | QA-REQ-002; GDD-REQ-002 (baseline only); GDD-REQ-003 (baseline only) | Six unittest methods pass: 8×9×2=144 key-mask route cases (secret closed/discoverable), 72 class anchors, 18 polygons, three boss finales; pinned fingerprints; missing key, wrong class gate and secret negative controls | Source logs; Tools/p0_baseline.json |
| P0-UNI-01 | TDD-REQ-001; CODE-REQ-001; AST-REQ-002 | Git LFS pull/fsck pass; import root project with exact listed Unity version; zero compile errors/missing scripts; all three original Editor validators pass with no unexpected warnings/errors | Console export, Editor/version screenshot |
| P0-UNI-02 | TDD-REQ-002; AUD-REQ-001; PROD-REQ-002 | Editor smoke PASS: 10 class→play→pause→resume→defeat→restart→menu cycles; all eight classes, all three episodes; one active listener and display camera, single active eye/valid 426×240 target when playing, retired roots/pawns inactive immediately and destroyed after two frame boundaries; zero warnings/errors; synthetic key veto/boss/carry and episode progression | Smoke log and Console; repeat with domain reload enabled and disabled (scene reload enabled) |
| P0-UNI-03 | PERF-REQ-002; TDD-REQ-002; AUD-REQ-001 | Warm same class/map before measuring. Ten restart/return cycles; zero retired map/pawn/audio objects after two frames; no active runtime mesh owners on menu; exactly one retained RT per director and no accumulating runtime meshes, material/sprite instances or listeners; record menu object counts at 0/5/10 and Memory Profiler/Profiler snapshots. Provisional DOC-07 >5% sustained post-warm-up growth investigated, not a release hardware budget | Profiler screenshot/CSV and count table |
| P0-UNI-04 | ART-REQ-001, MOT-REQ-002 (baseline subset); TDD-REQ-002 | Reaver upright in eight 45° views (front, front-right, right, rear-right, back, rear-left, left, front-left), no flipping onto floor, no cropped cell or pink/error material; idle, walk, attack, hurt, death rows display as authored, death stays final; spot-check one legacy enemy | Eight named captures + clip of poses |
| P0-UNI-05 | GDD-REQ-002/003 (baseline subset); AUD-REQ-001; PROD-REQ-002 | Physically play E01_L01 from start to clear with keyboard/mouse: movement, melee/ranged as available, acquire all three sigils, unlock matching doors, switch, discover secret, class pickup, exit; wrong key and early exit rejected; avoid/trigger one trap and use a moving sector; no clipping, invisible obstruction or blocker; record baseline quirks. Advance with correct carry; restart clears keys and upgrade; hear cues/ambience; old sounds stop on restart/menu | Video or short annotated captures with actual route and class |
| P0-UNI-06 | GDD-REQ-002 (baseline subset); QA-REQ-002 | Enter each episode; verify finale exits require living boss defeat and three sigils, E03_L03 end reaches completion and returns safely (actual or debug-assisted path explicitly distinguished); verify underlying game not frozen after restart/menu | Console and manual route/campaign results |
| P0-GATE-01 | PROD-REQ-001/002; QA-REQ-001/002; GOV-REQ-001 | All blocking evidence reviewed, regressions preserved, no unapproved content or decisions, risks reviewed, approved commit pinned only after signed owner acceptance | Acceptance report |

P0 is not full P1–P4 requirements certification. The route solver ignores collision, stairs, dynamic hazards, combat and boss physics. Editor probe invokes public commands, not physical pickups/input. Profiler observations use same warmed scenario; avoid comparing unlike episode resource sets. No performance guarantee is inferred from source.

## 5. Procedure and evidence

Use [local acceptance checklist](../06-Quality-Assurance/Test-Evidence/P0/Local-Unity-Checklist.md). Record OS, device, Unity version, commit, import result, settings (domain & scene reload), timings, counts and exact logs. Failures: stop, reproduce from pinned candidate, record severity/repro, fix only P0 blockers, rerun original/new checks and affected smoke/manual suite. Never overwrite a prior evidence file; preserve accepted fixture hashes. Source CI is necessary, not sufficient. 
See [P0 acceptance report](../06-Quality-Assurance/Acceptance-Reports/P0-Stabilisation-Report.md). Capture source logs and separate local run files; do not commit personal device identifiers, generated Library/Temp, credentials or copyrighted media. 

## 6. Progress and approvals

- [x] D0 authorisation and baseline pin
- [x] Review active source and identify P0 gaps
- [x] Author original-preserving source regression suite and independent probes
- [x] Prepare limited lifecycle/ownership repair candidate
- [ ] Unity import/compile and original validators
- [ ] Play Mode smoke (both domain reload settings)
- [ ] Profiler and eight-direction visual checks
- [ ] Physical route, actual gameplay and finale checks
- [ ] Review defects, residual risks and acceptance evidence
- [x] Christian Martin conditional P0 approval; pin 26720da869c4275b3676644594a9654d8d435d68; P1A authorised separately. EX-P0-001 requires review of P0-UNI-01–06 before P1 acceptance; do not infer test passes.

| Version | Date | Change | Approval |
|---|---|---|---|
| V1.0.0 | 2026-12-17 | Initial P0 plan and scoped implementation candidate | In Review; gate pending |
| V1.0.0 | 2026-12-17 | Conditional owner acceptance with carried local validation (EX-P0-001) | Owner approved with exception |
