# Milestone Planning and Acceptance Standard

| Field | Value |
|---|---|
| Document ID | DOC-15 |
| Document title | Milestone Planning and Acceptance Standard |
| Project | Ashvault |
| Studio | SquishieInc (repository/development identity); Dreadkiln Games intended public brand, DEC-003 pending |
| Version | V1.0.0 |
| Status | Approved |
| Created | 2026-12-17 |
| Last reviewed | 2026-12-17 |
| Owner | Production Manager |
| Approval | Formally approved — Christian Martin, 2026-12-17 (D0 documentation baseline only) |
| Dependencies | [DOC-14](Roadmap.md) V1.0.0 Approved; [DOC-16](../06-Quality-Assurance/QA-Strategy.md) V1.0.0 Approved; [DOC-17](../00-Project/Decision-Register.md) V1.0.0 Approved |
| Applicable milestones | P0–P4 |

> Approved V1.0.0 documentation baseline. Directed = explicit user instruction; Baseline = source-confirmed or documented prototype, not runtime acceptance; Proposed = recommendation requiring separate approval. Document approval does not approve unresolved decisions or certify runtime implementation. See [source reconciliation](../00-Project/Source-Register.md) and [decisions](../00-Project/Decision-Register.md).

## Standard
Every slice begins with approved documents and source baseline; plan in Documentation/05-Planning/, use reusable templates below. Existing source check and all Accepted tests preserved. Scope may be batched only with explicit exception recorded; pending manual validation never called pass. 
1. Identify approved versions/decisions and feature requirements; pin branch/commit/environment.
2. Write milestone plan including slices, objective, in-scope/out, architecture/creative dependencies, hazards, decisions and test matrix.
3. Review plan and resolve material decisions with owner. No code outside scope.
4. Implement in feature branch with requirement IDs, asset provenance, docs/test updates. Preserve prior working baseline.
5. Execute automatic source/editor/test suites; collect exact command, version, count, results, failures and logs. Add manual/device verification for rendering, playability, input and performance.
6. Compare baseline count/hashes where relevant; investigate regressions, never remove failing tests just to pass. Fixed domain fixture results are stable; Unity physics not claimed bit-exact cross-device.
7. Produce acceptance report (template), evidence paths and risk/debt dispositions. Classify Verified PASS, FAIL, BLOCKED, NOT RUN, Conditional (only explicit owner exception), not applicable with reason. Source CI is not runtime.
8. Owner accepts/rejects in writing with date and commit, requirement IDs and exceptions. Only then update index/roadmap statuses; pin accepted reference commit/tag as approved and retain reports.
9. Update affected docs/revision history/change register and links in same milestone; request approval for deviations, not silently align docs to faulty code.

## Gate conditions
D0 documentation only, V1.0.0 accepted 2026-12-17 by Christian Martin. Open decisions still require explicit disposition before affected implementation. P0 includes clean Editor compile, source checks, repeat cycles camera/listener/material, Reaver and map 1 baseline. Any new feature depends on P0 accepted. 
Quality gates: all mandatory criteria have evidence, no unresolved blockers, no hidden regression, performance and device evidence at relevant phase; conditional deferral lists exact risk, owner, due phase and exclusion; no inferred approval from silence/PR merge. 
Use [milestone template](../05-Planning/Templates/Milestone-Template.md), [feature template](../05-Planning/Templates/Feature-Specification-Template.md), [acceptance report template](../06-Quality-Assurance/Acceptance-Reports/Acceptance-Report-Template.md) and Definition of Done.

## Requirements and acceptance mapping
| Requirement ID | Classification | Milestone | Requirement | Verification / acceptance |
|---|---|---|---|---|
| QA-REQ-001 | Directed | D0–P4 | Each phase has plan, scoped requirements, automated/manual evidence, acceptance review and baseline preservation; no auto approval. | Plan/acceptance template completeness and owner record. |

Traceability: [Requirements Traceability Matrix](../06-Quality-Assurance/Traceability-Matrix.md).

## Revision history
| Version | Date | Change | Approval |
|---|---|---|---|
| V1.0.0 | 2026-12-17 | Initial Ashvault documentation baseline; reviewed existing source and roadmap; no production changes | Pending |
| V1.0.0 | 2026-12-17 | Approval recorded; reviewed content retained; individual proposals and open decisions remain subject to separate approval | Approved — Christian Martin |
