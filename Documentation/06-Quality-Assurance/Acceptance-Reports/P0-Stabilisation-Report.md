# P0 — Prototype Stabilisation and Baseline Acceptance report

**Status:** In Review / NOT ACCEPTED · 2026-12-17 · QA Lead · owner approval pending.  
**Starting baseline:** [08637cf](https://github.com/SquishieInc/Ashvault/commit/08637cf467b70112944b0924f7d43647afcb5d4c). Candidate identified by PR head; not an accepted baseline.  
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
| P0-GATE-01 | BLOCKED | All local acceptance and owner review outstanding |

## Change summary and residual risk
Limited lifecycle/ownership patch: immediate retirement of previous owned world/player; inactive eye during setup; actor/listener handoff and RT guard; scoped failure cleanup, session resource ownership, generated mesh cleanup and decal tracking. No catalogue, authored map, artwork, audio, package, scene, settings or historical tree changes. No production scope expansion. Existing source checker retained. Synthetic automation does not prove gameplay route or directional presentation. RISK-001 and DEBT-007/008 remain open pending Unity evidence; RISK-004, RISK-013 and DEC-003–016 remain unchanged. LFS payloads and real Unity compilation were not available here. No new formal decisions, no implicit approvals.

## Formal acceptance
- Candidate commit: pending final review; record exact SHA with local runs.
- Verified regression evidence: source-only; Unity/manual evidence pending.
- Exceptions: none authorised.
- Accepted reference commit: **none**.
- Owner approval: **pending Christian Martin**.
- Next: complete P0-UNI-01–06 on exact candidate, resolve blockers, review and pin P0 only after approval. P1 remains blocked.

| Version | Date | Change | Approval |
|---|---|---|---|
| V1.0.0 | 2026-12-17 | Initial candidate report with separate source/live evidence | Pending |
