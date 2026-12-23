# P1A — Combat, directional animation and gate pilot acceptance
**Status: In Review / NOT ACCEPTED** · 2026-12-23 · QA Lead · Owner approval pending.  
**Starting reference:** [fb4d624](https://github.com/SquishieInc/Ashvault/commit/fb4d624c6af3b68bc2fd48eeb9bccce3ae6b1795). P0 owner-accepted conditionally under EX-P0-001; carried local verification remains unverified.
[Plan](../../05-Planning/P1A-Combat-Directional-Gates.md) · [Source evidence](../Test-Evidence/P1A/Source-Validation.md) · [Local runbook](../Test-Evidence/P1A/Local-Unity-Checklist.md).

| Test | Outcome | Evidence |
|---|---|---|
| P1A-SRC-01 | PASS source only | Original checker, 6 P0 tests and pin preservation |
| P1A-SRC-02 | PASS source only | 5 P1A tests: 32 directions, 136 cells, 768 gate combinations, source wiring |
| P1A-UNI-01 | AUTHORED / NOT RUN | P0 and new P1A Play Mode probe |
| P1A-UNI-02 | AUTHORED / NOT RUN | B/A/C gate probe and manual gate/secret/class/exit check |
| P1A-UNI-03 | NOT RUN | Actual imported direction/pose/impact captures |
| P1A-UNI-04 | NOT RUN | Physical combat/obstruction/charge/boss/near-muzzle tests |
| P1A-UNI-05 | NOT RUN | Local P0 baseline and manual E01_L01 |
| P1A-GATE-01 | BLOCKED | Local evidence and owner decision outstanding |

No Unity compile or runtime test verified in this environment. Shared rule changes affect existing roster, but the pilot specifically uses Reaver and Hex Cultist, existing atlases only. The legacy atlas cannot show separate attack poses; no new production animation art approved. Existing enemy/weapon/class statistics and content unchanged. Blast now checks solid geometry; damage formula unchanged; muzzle handling prevents skipping solid geometry, and requires actual physics regression. Source changes isolated to existing runtime assembly. Inherited risks RISK-001/004/013 and DEBT-007/008/009 remain open pending verification and profiling. No approval of DEC-003–016 or P1B inferred.

Owner acceptance: pending. Candidate reference: record exact PR head with local results. No accepted P1A reference. EX-P0-001 review due before P1 acceptance; no additional exception approved. P1B remains blocked pending explicit separate approval.
