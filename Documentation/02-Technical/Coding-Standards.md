# Coding Standards

| Field | Value |
|---|---|
| Document ID | DOC-05 |
| Document title | Coding Standards |
| Project | Ashvault |
| Studio | SquishieInc (repository/development identity); Dreadkiln Games intended public brand, DEC-003 pending |
| Version | V1.0.0 |
| Status | Approved |
| Created | 2026-12-17 |
| Last reviewed | 2026-12-17 |
| Owner | Technical Architect |
| Approval | Formally approved — Christian Martin, 2026-12-17 (D0 documentation baseline only) |
| Dependencies | [DOC-04](TDD.md) V1.0.0 Approved; [DOC-15](../04-Production/Milestone-Planning-Acceptance.md) V1.0.0 Approved; [DOC-16](../06-Quality-Assurance/QA-Strategy.md) V1.0.0 Approved |
| Applicable milestones | P0–P4 |

> Approved V1.0.0 documentation baseline. Directed = explicit user instruction; Baseline = source-confirmed or documented prototype, not runtime acceptance; Proposed = recommendation requiring separate approval. Document approval does not approve unresolved decisions or certify runtime implementation. See [source reconciliation](../00-Project/Source-Register.md) and [decisions](../00-Project/Decision-Register.md).

## Coding and organisation standard (pending adoption)
Use C# supported by recorded Unity editor; namespace Ashvault and proposed subnamespaces Domain/Application/Infrastructure/Presentation/Editor/Tests. PascalCase types/methods/public properties, camelCase locals/parameters, consistent private field convention (existing lower camel; retain when touching a file). Filename matches main public type, serialized fields private with SerializeField and notes about migration. Prefer explicit dependencies over singleton proliferation; use existing AshGame as transitional root. Keep methods cohesive; avoid mutating catalogue values, magic IDs or hidden mutable static caches. No global Find in hot loops. Unity fake-null and destroyed objects must be treated explicitly; own/dispose handles and runtime-created materials, pool only after correctness.

### Data and correctness
Stable IDs, no renumbering enums without migration; validate build content and input; clamp finite values with explicit units (seconds, Unity units, HP integer). Document rounding rules in authoritative balance spec, avoid frame-rate-dependent damage, signed sentinel only where conversion is explicit. Single writer for accepted inventory, damage, progression and save transactions. Prefer event payloads containing source/target and id rather than passing mutable GameObjects across layers. Keep default behaviour if new JSON fields absent; tests for migrated assets and missing data.

### Tests and logging
Pure EditMode cases for damage, tier rules, inventory, schema and state; PlayMode for collision, frame order, UI, actual scene handoff and listener. Name tests Behaviour_Condition_Expected; AAA, fixed seeds when used, no arbitrary sleeps; assert event counts and state. Logs include subsystem, map/id and actionable context, no identifiers belonging to real customers. Errors not silently swallowed; catch expected IO/validation exceptions with recoverable result; never broadly catch and continue invalid state.
Use comments for intent, units, invariants and ownership, not restating code. Keep README and requirement IDs in planning/test evidence. No production package dependency without licence, platform and version review.

### Git
Pull main, small branch, focused commits and review PR; include Unity .meta for asset changes; do not commit Library/Temp/builds/signing keys or generated local state. Preserve root/nested source separation, no asset regeneration or scene rebuild without explicit intent, no force push or destructive migrations. Run existing source validation and relevant tests; CI green is necessary but insufficient. Review diff and baseline before merge. Documentation-only changes under Documentation/.

## Requirements and acceptance mapping
| Requirement ID | Classification | Milestone | Requirement | Verification / acceptance |
|---|---|---|---|---|
| CODE-REQ-001 | Directed | P0–P4 | Preserve source and identifiers, separate docs-only changes, use reviewed branches and regression evidence. | PR diff and review checklist. |
| CODE-REQ-002 | Proposed | P1 | Enforce validation, lifetime ownership and dependency/assembly boundaries; no new runtime package without decision. | Static review and architecture tests. |

Traceability: [Requirements Traceability Matrix](../06-Quality-Assurance/Traceability-Matrix.md).

## Revision history
| Version | Date | Change | Approval |
|---|---|---|---|
| V1.0.0 | 2026-12-17 | Initial Ashvault documentation baseline; reviewed existing source and roadmap; no production changes | Pending |
| V1.0.0 | 2026-12-17 | Approval recorded; reviewed content retained; individual proposals and open decisions remain subject to separate approval | Approved — Christian Martin |
