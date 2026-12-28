# Ashvault — Environmental Rendering and Atmospheric Design

**V1.0.0 · Proposed workstream · 2026-12-28 · E0 source audit completed; E1 owner review pending.**

Directed: audit and prepare environmental planning only; preserve P1A and no production rendering until authorised. Proposed: all new technical approaches, costs, palettes, quality tiers, features and gates below. D0 approved documentation remains unchanged in authority; DEC-019 / EX-P0-001 and P1B restrictions preserved. [Core documentation](../../README.md) · [DEC-020–027](../../00-Project/Decision-Register.md) · [Production roadmap](../../04-Production/Roadmap.md).

| Document | Scope |
|---|---|
| [ENV-00 E0 audit](E0-Repository-Audit.md) | Source evidence and current pipeline/configuration |
| [ENV-01 Art direction](Environmental-Art-Direction.md) | Retro visual identity and environmental storytelling |
| [ENV-02 Rendering and shader architecture](Rendering-Shader-Architecture.md) | All 30 techniques, compatibility, dependencies, tiers, fallbacks and acceptance |
| [ENV-03 Lighting and atmosphere](Lighting-Atmosphere.md) | Lights, fog, post-process, shadow and lifecycle |
| [ENV-04 Material library](Environmental-Material-Library.md) | PBR inputs, naming, imports and baseline material reuse |
| [ENV-05 Modular asset production](Modular-Environment-Asset-Production.md) | Proposed Blender/FBX and Unity QA pipeline |
| [ENV-06 Scenario profiles](Scenario-Atmospheric-Profiles.md) | 3 canonical scenarios, 9 level-specific briefs |
| [ENV-07 Performance](Environmental-Performance.md) | Proposed tier mapping, device and profiling metrics |
| [ENV-08 Accessibility](Environmental-Accessibility.md) | Controls, reduced effects and prioritisation |
| [ENV-09 QA](Environmental-QA.md) | Test IDs, evidence and Editor-only lab plan |
| [ENV-10 Roadmap](Environmental-Roadmap.md) | E0–E10 gates and P-track integration |

## Approval checklist
- Review E0 repository facts and outstanding local runtime baseline.
- Approve E1 scope and affected decisions (DEC-020–027 plus existing DEC-007/008/010/013/016 as applicable). Optional advanced effects are not mandatory.
- Maintain P1A draft independently; no source changes in this PR. Review EX-P0-001 before P1 acceptance. All E2–E10 production stages blocked.
- Confirm profile look, tier and budget choices using actual evidence before implementation; retain approved original game and content. No dates or release claims.

## Workstream requirements (stable IDs, proposed except clear scope exclusion)
| Requirement | Classification | Authority / gate | Verification |
|---|---|---|---|
| ENV-REQ-001 | Directed | ENV-00 + ENV-10 / E0–E1 | ENV-QA-01 docs-only scope and E0 evidence |
| ENV-REQ-002 | Proposed | ENV-02/04 / E2 | ENV-QA-02 |
| ENV-REQ-003 | Proposed | ENV-02/03 / E3 | ENV-QA-03 |
| ENV-REQ-004 | Proposed | ENV-02/03 / E4 | ENV-QA-04 |
| ENV-REQ-005 | Proposed optional | ENV-02/03 / E5 | ENV-QA-05 |
| ENV-REQ-006 | Proposed, protects ART-REQ-002 | ENV-01/06 / E6 | ENV-QA-06 |
| ENV-REQ-007 | Proposed | ENV-05 / E7 | ENV-QA-07 |
| ENV-REQ-008 | Proposed | ENV-09 / E8 | ENV-QA-08 |
| ENV-REQ-009 | Proposed, preserves PERF/ACC requirements | ENV-07/08 / E9 | ENV-QA-09 |
| ENV-REQ-010 | Directed governance, proposed new tests | ENV-09/10 / E10 | ENV-QA-10 |

V1.0.0 initial draft, 2026-12-28; owner approval pending. This index includes ten requested planning specifications plus independent audit and index (12 new files total).
