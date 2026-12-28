# Ashvault — universal core game development documentation

**Documentation framework V1.0.0 · 17 December 2026 · Approved — Christian Martin, 17 December 2026**

Original premium class-based Gothic fantasy retro FPS. Developer/repository SquishieInc; intended dark-game brand Dreadkiln Games (DEC-003). Target Windows and macOS / Steam, iOS and iPadOS. Active Unity version 6000.6.7f1, URP 17.6.0, Input System 1.20.1. This is documentation-only initialisation, not a new approved game build. Historical main baseline [b57c373](https://github.com/SquishieInc/Ashvault/commit/b57c373272e696ab23e57eecf9b1b7f13e93073b), root is authoritative; old nested content preserved.

**D0 — accepted, 17 December 2026. Current gate P1A — authorised; P0 conditionally accepted (EX-P0-001).** See the [P0 milestone plan](05-Planning/P0-Prototype-Stabilisation.md), [candidate acceptance report](06-Quality-Assurance/Acceptance-Reports/P0-Stabilisation-Report.md) and [local Unity checklist](06-Quality-Assurance/Test-Evidence/P0/Local-Unity-Checklist.md). Source checks pass; P0 Unity and manual verification remain unverified and must be reviewed before P1 acceptance. P1A only; P1B decisions pending. All 20 core documents V1.0.0 formally approved by Christian Martin; the supporting and specialist suite is accepted as a baseline. Individual open design decisions remain pending, and no Unity/runtime milestone is accepted. Reviewed candidate: [65796db](https://github.com/SquishieInc/Ashvault/commit/65796db29f8488c2fe3b0488ce302a30e1dc48c5).

## Mandatory authoritative core documents
| Document ID | Official document | Version | Status / approval |
|---|---|---|---|
| DOC-01 | [Game Concept Document](00-Project/Game-Concept.md) | V1.0.0 | Approved — 2026-12-17 |
| DOC-02 | [Game Design Document](01-Design/GDD.md) | V1.0.0 | Approved — 2026-12-17 |
| DOC-03 | [Market Research Document](00-Project/Market-Research.md) | V1.0.0 | Approved — 2026-12-17 |
| DOC-04 | [Technical Design Document](02-Technical/TDD.md) | V1.0.0 | Approved — 2026-12-17 |
| DOC-05 | [Coding Standards](02-Technical/Coding-Standards.md) | V1.0.0 | Approved — 2026-12-17 |
| DOC-06 | [Save and Persistence Specification](02-Technical/Save-Persistence.md) | V1.0.0 | Approved — 2026-12-17 |
| DOC-07 | [Performance and Optimisation Specification](02-Technical/Performance.md) | V1.0.0 | Approved — 2026-12-17 |
| DOC-08 | [Art Direction Document](03-Creative/Art-Direction.md) | V1.0.0 | Approved — 2026-12-17 |
| DOC-09 | [UI/UX Design Document](03-Creative/UI-UX.md) | V1.0.0 | Approved — 2026-12-17 |
| DOC-10 | [Motion Design Document](03-Creative/Motion-Design.md) | V1.0.0 | Approved — 2026-12-17 |
| DOC-11 | [Audio Design Document](03-Creative/Audio-Design.md) | V1.0.0 | Approved — 2026-12-17 |
| DOC-12 | [Accessibility Design Document](03-Creative/Accessibility.md) | V1.0.0 | Approved — 2026-12-17 |
| DOC-13 | [Asset Production Guide](03-Creative/Asset-Production.md) | V1.0.0 | Approved — 2026-12-17 |
| DOC-14 | [Development Roadmap](04-Production/Roadmap.md) | V1.0.0 | Approved — 2026-12-17 |
| DOC-15 | [Milestone Planning and Acceptance Standard](04-Production/Milestone-Planning-Acceptance.md) | V1.0.0 | Approved — 2026-12-17 |
| DOC-16 | [Quality Assurance and Testing Strategy](06-Quality-Assurance/QA-Strategy.md) | V1.0.0 | Approved — 2026-12-17 |
| DOC-17 | [Decision and Change Register](00-Project/Decision-Register.md) | V1.0.0 | Approved — 2026-12-17 |
| DOC-18 | [Platform and Release Guide](07-Publishing/Platform-Release-Guide.md) | V1.0.0 | Approved — 2026-12-17 |
| DOC-19 | [Legal, Privacy and Licensing Register](07-Publishing/Legal-Privacy-Licensing.md) | V1.0.0 | Approved — 2026-12-17 |
| DOC-20 | [Marketing and Post-Launch Strategy](07-Publishing/Marketing-Strategy.md) | V1.0.0 | Approved — 2026-12-17 |

## Supporting and specialist documents
- [Project Scope](00-Project/Project-Scope.md), [Source Register](00-Project/Source-Register.md), [Core Loops](01-Design/Core-Gameplay-Loops.md), [Progression](01-Design/Progression.md), [Balance](01-Design/Game-Balance.md), [ADRs](02-Technical/Architecture-Decisions/README.md).
- [Risk Register](04-Production/Risk-Register.md), [Technical Debt](04-Production/Technical-Debt.md), [Definition of Done](04-Production/Definition-of-Done.md), [Planning](05-Planning/README.md), [Milestone template](05-Planning/Templates/Milestone-Template.md), [Feature template](05-Planning/Templates/Feature-Specification-Template.md).
- [RTM](06-Quality-Assurance/Traceability-Matrix.md), [Test Register](06-Quality-Assurance/Test-Register.md), [Devices](06-Quality-Assurance/Device-Compatibility.md), [Acceptance reports](06-Quality-Assurance/Acceptance-Reports/README.md), [Test evidence](06-Quality-Assurance/Test-Evidence/README.md), [D0 Documentation Audit](06-Quality-Assurance/Acceptance-Reports/D0-Documentation-Audit.md).
- [Release checklist](07-Publishing/Release-Checklist.md), [Licensing Register](07-Publishing/Licensing-Register.md), [Privacy Compliance](07-Publishing/Privacy-Compliance.md), [Maintenance](08-Post-Launch/Maintenance-Plan.md), [Content roadmap](08-Post-Launch/Content-Roadmap.md), [Changelog](08-Post-Launch/Changelog.md), [Archive policy](99-Archive/README.md).
- [Specialist index](09-Specialist/README.md): [Combat](09-Specialist/Combat-Design.md), [Weapon Bible](09-Specialist/Weapon-Design-Bible.md), [Bestiary](09-Specialist/Enemy-Bestiary.md), [Level Design](09-Specialist/Level-Design.md), [Narrative](09-Specialist/Narrative-Design.md), [World/Lore](09-Specialist/World-Lore-Bible.md).

## Environmental workstream (proposed)
[Environmental Rendering and Atmospheric Design](09-Specialist/Environment/README.md) — E0 source audit, ten specifications and E0–E10 roadmap; date 2026-12-28. Pending E1 approval; DEC-020–027, CHG-007. Concurrent P1A draft PR #4 preserved independently. No production changes and no additional acceptance inferred.

## Dependency overview
Concept + market + decision register → GDD / specialist rules → TDD, coding, save/performance → creative direction and UX/motion/audio/access/assets → roadmap, milestone plans and QA/RTM → publishing/legal/release/post-launch. Cross-references may be bidirectional; implementation dependencies follow DOC-14's acyclic gate order. Decisions/approval control everything. No production feature may bypass P0 evidence.

## Decisions and outstanding work
DEC-003 brand/identity; DEC-004 scenario flow; DEC-005 checkpoint; DEC-006 weapon tier/size/balance; DEC-007 UI/input/access; DEC-008 architecture; DEC-009/016 sectors; DEC-010 hardware/budgets; DEC-011 difficulty; DEC-012 price/launch; DEC-013 rights/ratings; DEC-014 data; DEC-015 canon/creative; DEC-018 documentation governance accepted. DEC-017 archive cleanup deferred. See [register](00-Project/Decision-Register.md) for alternatives and impacts. Production weapon catalogue and placements, full narrative text, actual greybox floorplans, fonts/licences, release hardware/prices, proof of runtime and device performance remain to be decided/produced at gated phases; approved baseline contains proposed requirements/plans, not finished game content.

## Maintenance
Before any milestone, review document versions, approved decisions, requirement IDs and scope, write plan; implementation and test changes update authoritative documents and RTM in same PR. Do not renumber IDs, delete history or mark NOT RUN as PASS. Log material deviations and request approval; maintain revision history and evidence. Formal acceptance requires Christian Martin's decision and pinned commit/baseline; merge alone is not sign-off. Preserve earlier source/Docs, root README and audit. Source Register explains reconciled historical conflicts. Avoid private file links or credentials in public repository.
