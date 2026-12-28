# Development Roadmap

| Field | Value |
|---|---|
| Document ID | DOC-14 |
| Document title | Development Roadmap |
| Project | Ashvault |
| Studio | SquishieInc (repository/development identity); Dreadkiln Games intended public brand, DEC-003 pending |
| Version | V1.0.0 |
| Status | Approved |
| Created | 2026-12-17 |
| Last reviewed | 2026-12-17 |
| Owner | Production Manager |
| Approval | Formally approved — Christian Martin, 2026-12-17 (D0 documentation baseline only) |
| Dependencies | [DOC-02](../01-Design/GDD.md) V1.0.0 Approved; [DOC-04](../02-Technical/TDD.md) V1.0.0 Approved; [DOC-15](Milestone-Planning-Acceptance.md) V1.0.0 Approved; [DOC-16](../06-Quality-Assurance/QA-Strategy.md) V1.0.0 Approved; [DOC-17](../00-Project/Decision-Register.md) V1.0.0 Approved |
| Applicable milestones | P0–P4 |

> Approved V1.0.0 documentation baseline. Directed = explicit user instruction; Baseline = source-confirmed or documented prototype, not runtime acceptance; Proposed = recommendation requiring separate approval. Document approval does not approve unresolved decisions or certify runtime implementation. See [source reconciliation](../00-Project/Source-Register.md) and [decisions](../00-Project/Decision-Register.md).

## Baseline and gate
Existing project is a v4 integration prototype. PR #1 merged stabilisation, main b57c373…; source-level camera/listener/range corrections and project checks are not Unity acceptance. The Space roadmap is the historical working plan; this document consolidates it without moving/deleting the old records. AV identifiers preserved (work packages, not requirement IDs). Documentation initialisation is a separate gate D0, formally accepted by Christian Martin on 2026-12-17; no production changes here. P0 is conditionally accepted by Christian Martin (2026-12-17), EX-P0-001; [plan](../05-Planning/P0-Prototype-Stabilisation.md), [candidate report](../06-Quality-Assurance/Acceptance-Reports/P0-Stabilisation-Report.md). Source checks passed; all P0 Unity/manual checks remain unverified and carried forward for review before P1 acceptance. P1A authorised with existing architecture and balance; P1B decisions remain open.

| Phase | Slices and AV packages | Dependency / exit deliverable |
|---|---|---|
| D0 | documentation review; decision register; owner approval | All 20 docs, no code change; formal documentation acceptance before P0 development |
| P0 | AV-001/002 lifecycle, AV-003 source orientation verification; pin baseline, existing validators | D0; 10 cycles, console clean, all 8 classes enter, Reaver 8 angles and first playable map; no new content |
| P1A | AV-003/004 atlas and two enemy pilots; AV-005/006 AI/combat; AV-007 doors/switches | P0; one complete melee/ranged encounter and three key gates, shared events and data |
| P1B | AV-015A menu/focus/input, AV-016A narrative data, AV-017A inventory; checkpoint/settings design | P0 and event contract P1A; controller loop, story and weapon pilot (two classes × three weapons), save/retry tests; DEC-004–008 approval |
| P2A | AV-008 sector geometry/nav; AV-009 moving machinery/traps; AV-018A/B greybox/roof/window | P1 core; castle and natural terrain fixture, physical path/LOS/pit/stairs/window proofs |
| P2B | AV-017B class pickup anchors, scenario layouts, narrative/encounter route lock | P2A and inventory; reliable planned pickups and routes, all class gates optional |
| P3A | AV-010 lighting, AV-011 decorations, AV-012 impact/animation effects, AV-013 sound, AV-018C three environment profiles | P1 events/P2 geometry; dressed castle + natural pilot, performance/device captures |
| P3B | AV-015B/C text menu/transitions; AV-016B three-level story pilot; AV-017C damage/resource tuning | P1B/P2B/P3A; end-to-end polished Cinder Keep scenario, compare two classes; theme and controls |
| P4A | AV-014 roster/bosses and AV-016C/017D/018D all nine maps, story and weapon expansion | P3 pilot approval; full content matrix and regression, budget/licence review |
| P4B | release hardening & store submissions, accessibility/save/physical devices | P4A, DOC-18/19; release candidate evidence, store compliance, owner sign-off |

P1A/B design and specification may overlap but shared state contracts precede integration; no phase accepted solely by commits. Preserve original maps as fixtures, never run authoring generators over handmade content without explicit intent. P3 art/audio preparation may start earlier but runtime integration follows dependencies. 
Content workload: 8 × 3 = 24 class/scenario routes; 8 × 3 × 3 = 72 level introductions + 24 endings = 96 required narrative records if baseline roster retained; 8 × 9 = 72 maximum weapons incl 8 starters, 64 maximum non-starters; 8 × 3 × 8 = 192 maximum primary discovery assignments if every weapon available per scenario (DEC-006). Do not assume all 72 weapons mandatory; user says up to nine. 72 class/map topology cases; difficulty/input/device dimensions additive per test strategy not automatically all Cartesian products.
Priority P0 blocker; P1–P2 core; P3 cohesive pilot; P4 scale; project user ranked lower priority than small educational titles previously, no release commitments. No schedule or staffing invented. Decision locks before relevant milestone; risk register owns mitigations. 
## Environmental rendering and atmosphere addendum (proposed, 2026-12-28)
[Workstream index](../09-Specialist/Environment/README.md) · [E0–E10 dependency roadmap](../09-Specialist/Environment/Environmental-Roadmap.md) · DEC-020–027 / CHG-007. E0 repository source audit complete, owner review pending; E1 documentation proposal awaits approval. E2–E10 blocked until approval. Environmental planning can overlap P1A but no production renderer/material/scene/asset changes in P1A; draft [PR #4](https://github.com/SquishieInc/Ashvault/pull/4) retained independently. EX-P0-001 evidence due before P1 acceptance; no P1B authorisation. E2 foundations after P1A acceptance; production integration depends on P2A/B geometry and authorised P3A AV-010/011/012/013/018. E6 two dressed pilots + three canonical profiles, E7 optional asset pipeline, E8 Editor tooling, E9 performance/access and E10 acceptance before P4A expansion; optional E5 effects may be deferred by owner. No new scenarios or dates. Existing P0–P4 gates unchanged.

## Progress checklist
- [x] D0 formal owner approval (2026-12-17); approved documentation baseline only.
- [ ] Resolve open decisions before their affected implementation; no approval inferred.
- [x] P0 owner conditional acceptance; source checks passed. EX-P0-001: Unity compile, validators, 10 transitions, camera/listener/materials, upright Reaver and playable map 1 evidence outstanding before P1 acceptance.
- [ ] P1 direction frame mapping, melee/ranged AI/impact and switches; pilot inventory, controller focus, checkpoint/story data.
- [ ] P2 greyboxes, polygon nav/traps/lifts, real apertures/open sky, anchored pickups, route evidence.
- [ ] P3 three sky profiles, props/lights/SFX, text menus/transitions, narrative and arsenal tuning; desktop/mobile pilot.
- [ ] P4 full roster and stories, nine maps complete, all routes, device/save/accessibility/license/store evidence.
- [ ] Release authorised by Christian Martin.
D0 and conditional P0 owner acceptance are checked based on explicit owner approval; no unverified gameplay tests marked passed. Deferred: full branching narrative, true 3D flight, online, procedural maps, cloud saves, voice, achievements, new distribution/monetisation, duplicate-folder cleanup.

## Requirements and acceptance mapping
| Requirement ID | Classification | Milestone | Requirement | Verification / acceptance |
|---|---|---|---|---|
| PROD-REQ-001 | Directed | D0–P4 | Follow dependency-ordered AV packages, no expansion before verified P0 and pilot acceptance. | Planning/acceptance records and gate status. |
| PROD-REQ-002 | Directed | P0–P4 | Preserve prior accepted baselines and explicit exclusion scope; no completion from commit alone. | Traceability and formal evidence review. |

Traceability: [Requirements Traceability Matrix](../06-Quality-Assurance/Traceability-Matrix.md).

## Revision history
| Version | Date | Change | Approval |
|---|---|---|---|
| V1.0.0 | 2026-12-17 | Initial Ashvault documentation baseline; reviewed existing source and roadmap; no production changes | Pending |
| V1.0.0 | 2026-12-17 | Approval recorded; reviewed content retained; individual proposals and open decisions remain subject to separate approval | Approved — Christian Martin |
| V1.0.0 | 2026-12-17 | P0 progress annotation and evidence links only; requirements and scope unchanged | D0 approval preserved; P0 acceptance pending |
| V1.0.0 | 2026-12-17 | P0 owner conditional acceptance EX-P0-001; P1A authorised only; requirements unchanged | Owner accepted exception; P1 pending |
| V1.0.0 | 2026-12-28 | Proposed environmental planning addendum; no changes to P1A scope or prior approval | E1 pending |
