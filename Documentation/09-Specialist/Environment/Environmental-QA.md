# Environmental QA and acceptance strategy

**ENV-09 · V1.0.0 · Proposed / awaiting owner approval · 2026-12-28 · Owner role: QA Lead**

Planning only; no production implementation or runtime acceptance. [Workstream index](README.md) · [Decisions](../../00-Project/Decision-Register.md) · [Roadmap](../../04-Production/Roadmap.md).

Authority: [DOC-15](../../04-Production/Milestone-Planning-Acceptance.md), [DOC-16](../../06-Quality-Assurance/QA-Strategy.md), [P0 report](../../06-Quality-Assurance/Acceptance-Reports/P0-Stabilisation-Report.md), [P1A draft PR](https://github.com/SquishieInc/Ashvault/pull/4). Environmental test IDs separate from existing tests, no removal or modification. Current state: all environment runtime tests NOT RUN; ENV-QA-01 repository review source-only complete, owner pending. E0 requires no new Unity feature. EX-P0-001 and P1A runtime remain carry-forward blockers.

| Test | Requirements / gate | Verification / exit evidence | Status |
|---|---|---|---|
| ENV-QA-01 | ENV-REQ-001 / E0–E1 | Pinned SHA, evidence inventory/settings/GUID, decisions, docs links and docs-only diff; verify local renderer/LFS later | Source review complete, runtime NOT RUN |
| ENV-QA-02 | ENV-REQ-002 / E2 | RT-01/02/03/09/16/17/18/29; material reference manifest, import/pixel/UV/tangent and shader compile, no pink/alpha bleed; A/B screenshot | NOT RUN |
| ENV-QA-03 | ENV-REQ-003 / E3 | RT-04/05/11/12/13/14/15/23/24/25; camera render order, HDR support, SSAO A/B, shadow count, brightness/HUD and enemy/gate tells | NOT RUN |
| ENV-QA-04 | ENV-REQ-004 / E4 | RT-10/20/21/22/27; height mist/shafts weather occlusion, cap/overdraw, off fallback, pause and no geometry/AI change | NOT RUN |
| ENV-QA-05 | ENV-REQ-005 / E5 | RT-06/07/08/16/19/28; optional technique lab proof or documented rejection; one-reflection camera cap, no recursion/listener/leaks, reduced mode | NOT RUN |
| ENV-QA-06 | ENV-REQ-006 / E6 | RT-26 and profile catalogue; pair same views two dressed pilots + Astral sample; all nine briefs; no window/roof/nav alteration outside P2 | NOT RUN |
| ENV-QA-07 | ENV-REQ-007 / E7 | Source asset licence/manifest, dimensions, tri counts, UV, FBX import, prefab and collider review, LFS | NOT RUN |
| ENV-QA-08 | ENV-REQ-008 / E8 | Lab profile preview/rollback, invalid asset/quality/fallback validation; Editor-only assembly/dependency/build exclusion | NOT RUN |
| ENV-QA-09 | ENV-REQ-009 / E9 | RT-30 profiling; device matrix, A/B per-effect timing, 30-min soak, all access variants, no cues lost | NOT RUN |
| ENV-QA-10 | ENV-REQ-010 / E10 | Cumulative source + Unity regression, P0/P1A exception disposition, 10-cycle lifecycle counts, camera/RT/Volume ownership, visual review, all routes as phase appropriate, no scope regressions | NOT RUN |

Use existing check_unity_project.py, check_p0_regressions.py and P1A tests once merged; preserve exact existing route/atlas/gate results, run all existing accepted tests and new environment tests; P0/P1A reports never change to PASS without evidence. Unit/Edit Mode: profile ID/default precedence, clamping, unsupported effect fallback, no simulation dependence, asset validation (maps unchanged), ownership and repeat apply/restore; Play Mode: fixtures, camera count and one listener, menu/retry/death, scene transitions, cancellation and resource cleanup. Manual captures fixed position/angle and build/resolution/light settings, same baseline and variant, both tiers and reduced combo; note errors separately. Device profiler screenshots/log paths in Documentation/06-Quality-Assurance/Test-Evidence/Environment/ (create when evidence exists, not fabricated). Record SHA, Unity/API/device, LFS hydration, command/test counts, timestamps, failures, evidence and test status. Use acceptance report template and Christian's explicit approval; optional technique rejection with rationale and fallback acceptable if approved. No conditional deferral without listed owner, risk and due gate.
  
## Environmental Design Lab (E8 proposed)
Editor-only window or isolated fixture with selectors for scenario, material, quality, fog/light/bloom/sky, split view and baseline toggle; use scratch scene or disposable preview objects, no direct production asset writes, no changes to map JSON. Deterministic camera preset and screenshots, shader compatibility/missing asset/GPU budget diagnostics, profile validation and export of draft values only to explicit path with Undo/confirmation. Reuse existing environment validator and sector editor where applicable. Snapshot/restore global RenderSettings and temporary RT/Volume on close/domain reload/exceptions, no player build dependency. Lab visuals not accepted as device performance. Test preview repeat and no dirty scene/project after cancel.

## Revision history
| Version | Date | Change | Approval |
|---|---|---|---|
| V1.0.0 | 2026-12-28 | Initial environmental workstream proposal | Pending Christian Martin |
