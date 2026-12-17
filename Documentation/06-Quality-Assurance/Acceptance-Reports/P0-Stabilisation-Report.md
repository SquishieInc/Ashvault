# P0 — Prototype Stabilisation and Baseline Acceptance report

**Status:** CONDITIONALLY ACCEPTED — owner-authorised exception · 2026-12-17 · QA Lead.  
**Starting baseline:** [08637cf](https://github.com/SquishieInc/Ashvault/commit/08637cf467b70112944b0924f7d43647afcb5d4c). Owner-accepted source candidate: [26720da](https://github.com/SquishieInc/Ashvault/commit/26720da869c4275b3676644594a9654d8d435d68). Source CI passed; runtime checks remain unverified.  
[Milestone plan](../../05-Planning/P0-Prototype-Stabilisation.md) · [Source results](../Test-Evidence/P0/Source-Validation.md) · [Local checklist](../Test-Evidence/P0/Local-Unity-Checklist.md).

| Test | Outcome | Evidence |
|---|---|---|
| P0-SRC-01 | PASS (source only) | Original checker on reconstructed active source; PR diff review |
| P0-SRC-02 | PASS (source only) | Six methods, 144 class route cases, 72 anchors, 18 polygons, fixed fingerprints and negative fixtures |
| P0-UNI-01 | NOT RUN | Local Unity and LFS asset hydration required |
| P0-UNI-02 | NOT RUN | Editor-only probe authored, not compiled/executed |
| P0-UNI-03 | NOT RUN | Local warm object/memory count evidence required |
| P0-UNI-04 | NOT RUN | Local visual footage required |
| P0-UNI-05 | NOT RUN | Physical first-map playthrough required |
| P0-UNI-06 | NOT RUN | Actual/synthetic finale and completion evidence required |
| P0-GATE-01 | CONDITIONAL | Explicit owner exception EX-P0-001; P1A authorised; local evidence carried forward |

## Change summary and residual risk
Limited lifecycle/ownership patch: immediate retirement of previous owned world/player; inactive eye during setup; actor/listener handoff and RT guard; scoped failure cleanup, session resource ownership, generated mesh cleanup and decal tracking. No catalogue, authored map, artwork, audio, package, scene, settings or historical tree changes. No production scope expansion. Existing source checker retained. Synthetic automation does not prove gameplay route or directional presentation. RISK-001 and DEBT-007/008 remain open pending Unity evidence; RISK-004, RISK-013 and DEC-003–016 remain unchanged. LFS payloads and real Unity compilation were not available here. P0 repairs introduced no material design decisions; owner exception recorded in DEC-019.

## Formal acceptance
- Candidate commit: 26720da869c4275b3676644594a9654d8d435d68 (owner accepted with exception); record exact SHA with local runs.
- Verified regression evidence: source-only; Unity/manual evidence pending.
- Exception EX-P0-001: Christian Martin, 2026-12-17, explicitly authorised recording owner acceptance while carrying the unverified local checks forward for review before P1 acceptance. P0-UNI-01–06 remain NOT RUN in available evidence, not PASS. Risk: compilation/rendering, collider/route, asset hydration and resource stability remain unverified. Owner QA lead/Christian; due before P1 acceptance. Re-run P0 on accepted source and cumulative P1 candidate. Any failure is a blocker; resolve before accepting P1.
- Accepted reference commit (conditional source baseline): **26720da869c4275b3676644594a9654d8d435d68**.
- Owner approval: **Christian Martin, 2026-12-17 — “P0 has been accepted. Proceed to P1”; explicit EX-P0-001 confirmation.**
- Next: proceed only with P1A scope; P0 local evidence and blockers must be reviewed before P1 acceptance. P1B decisions remain open.

| Version | Date | Change | Approval |
|---|---|---|---|
| V1.0.0 | 2026-12-17 | Initial candidate report with separate source/live evidence | Pending |
| V1.0.0 | 2026-12-17 | Owner conditional acceptance; EX-P0-001 records deferred evidence, not test passes | Approved with exception — Christian Martin |
