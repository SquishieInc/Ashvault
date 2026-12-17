# Quality Assurance and Testing Strategy

| Field | Value |
|---|---|
| Document ID | DOC-16 |
| Document title | Quality Assurance and Testing Strategy |
| Project | Ashvault |
| Studio | SquishieInc (repository/development identity); Dreadkiln Games intended public brand, DEC-003 pending |
| Version | V1.0.0 |
| Status | Approved |
| Created | 2026-12-17 |
| Last reviewed | 2026-12-17 |
| Owner | Quality Assurance Lead |
| Approval | Formally approved — Christian Martin, 2026-12-17 (D0 documentation baseline only) |
| Dependencies | [DOC-04](../02-Technical/TDD.md) V1.0.0 Approved; [DOC-06](../02-Technical/Save-Persistence.md) V1.0.0 Approved; [DOC-07](../02-Technical/Performance.md) V1.0.0 Approved; [DOC-12](../03-Creative/Accessibility.md) V1.0.0 Approved; [DOC-15](../04-Production/Milestone-Planning-Acceptance.md) V1.0.0 Approved |
| Applicable milestones | P0–P4 |

> Approved V1.0.0 documentation baseline. Directed = explicit user instruction; Baseline = source-confirmed or documented prototype, not runtime acceptance; Proposed = recommendation requiring separate approval. Document approval does not approve unresolved decisions or certify runtime implementation. See [source reconciliation](../00-Project/Source-Register.md) and [decisions](../00-Project/Decision-Register.md).

## Strategy and current evidence
Reviewed main source baseline b57c373… and legacy QA reports; repository Tools/check_unity_project.py and .github workflow check structure, nine maps and 72 class routes, spawn validity and obsolete API use. Legacy source-v4 report lists 18 polygons, 9 stairs, 27 switches and 27 surface overlays, atlases/audio formats. These are source/data claims, not verified play. D0 independently parsed all nine active JSONs and verified 72/72 static class routes both with and without secret tiles; see D0 Documentation Audit. Unity compile/runtime/device results not available at D0. 
### Test levels
- Source schema and asset validators on every PR; existing Python checker from root; legacy authoring/validators in nested archive only against intended inputs (never overwrite content).
- EditMode pure rules: class owner IDs, ammo bounds, damage rounding/cooldowns, phase transitions, route graph, catalogue coverage, canonical save/migration, invalid geometry/IDs, narrative lookup. Stable seeded reference inputs and expected output hashes where useful.
- PlayMode: actual scene, directional UV/pivots and camera/listener/material; doors/switches collision/nav, melee out-of-range/LOS, dead attacks, boss phase/add limits, projectiles, lift rider/trap, renderer/sky/window and UI focus. Do not assert on arbitrary frames; await events with timeout.
- Manual functional: full scenario with each hero and required difficulty tier; every map's keys/secrets and class anchor accessibility; trace narrative intro/ending, weapon find and progression; independent inputs. Story negative outcome does not change verified victory. Repeat death/retry/continue.
- Performance/device: DOC-07 target budget, release-like profiling and 30-minute mobile soak; device screen/safe-area, controller models, route/battery; audio interrupts/pause and save corruption/background process kill. 
- Accessibility review DOC-12; original content/licence and marketing claims release checklist.
Proposed Editor QA sandbox: menu-only diagnostics for 8 angles/pose row, attack impact marker/time, class/weapon pickup anchor graph, actual polygon/window render and LOS/nav overlay, boss health/phase, story coverage, save round-trip/failure injection, route and performance capture; Editor-only assembly, never in production build or mutate accepted assets by default. 
## Coverage and evidence
Use 72 class/map scenarios (eight × nine); repeat 24 whole class/scenario routes, three narrative intros plus ending each; if four difficulties become approved, 96 route+difficulty combinations (not assumed four currently), use risk-based automated cross-product and selected physical manual tests plus every required class/scenario route at reference difficulty. Include first boss, worst enemy mix, low resources, shortcut/secret optional, loss/retry and malformed saves. Use deterministic fixture seeds only for pure rules; avoid claiming bitwise deterministic Unity rendering. 
Traceability Matrix generated from authoritative requirement table: stable ID, status, milestone, implementation location/plan, verification case/evidence, owner. New QA test IDs match requirement suffix via T-<requirement ID>; test register defines intent, no test code claimed. Existing AV IDs link via roadmap. Record pass/fail/not run, command/device/editor versions, commit, failure reproduction, logs/screenshots, evidence relative path. Test freeze on accepted milestones. Blocking severity: P0 crashes/softlock/data loss/certification no-go; P1 incorrect core progression/controller inability; P2 visual/polish; P3 low impact. Triage, owner and disposition; no release with blockers. 
Milestone sign-off under DOC-15; documentation audit is structural only, not runtime validation.

## Requirements and acceptance mapping
| Requirement ID | Classification | Milestone | Requirement | Verification / acceptance |
|---|---|---|---|---|
| QA-REQ-002 | Directed | P0–P4 | Preserve existing source validation and all accepted tests; record actual test outcomes, not source-only pass claims. | Source workflow, baseline and evidence review. |
| QA-REQ-003 | Proposed | P1–P4 | Establish requirement-to-test matrix and Editor-only diagnostics, deterministic pure reference tests. | Traceability coverage and sandbox review. |
| QA-REQ-004 | Directed | P4 | Validate content matrix and desktop/mobile compatibility, accessibility, saving and performance with recorded evidence. | Completed route/device/evidence matrix and owner sign-off. |

Traceability: [Requirements Traceability Matrix](Traceability-Matrix.md).

## Revision history
| Version | Date | Change | Approval |
|---|---|---|---|
| V1.0.0 | 2026-12-17 | Initial Ashvault documentation baseline; reviewed existing source and roadmap; no production changes | Pending |
| V1.0.0 | 2026-12-17 | Approval recorded; reviewed content retained; individual proposals and open decisions remain subject to separate approval | Approved — Christian Martin |
