# Technical Design Document

| Field | Value |
|---|---|
| Document ID | DOC-04 |
| Document title | Technical Design Document |
| Project | Ashvault |
| Studio | SquishieInc (repository/development identity); Dreadkiln Games intended public brand, DEC-003 pending |
| Version | V1.0.0 |
| Status | Approved |
| Created | 2026-12-17 |
| Last reviewed | 2026-12-17 |
| Owner | Technical Architect |
| Approval | Formally approved — Christian Martin, 2026-12-17 (D0 documentation baseline only) |
| Dependencies | [DOC-02](../01-Design/GDD.md) V1.0.0 Approved; [DOC-05](Coding-Standards.md) V1.0.0 Approved; [DOC-06](Save-Persistence.md) V1.0.0 Approved; [DOC-07](Performance.md) V1.0.0 Approved; [DOC-17](../00-Project/Decision-Register.md) V1.0.0 Approved |
| Applicable milestones | P0–P4 |

> Approved V1.0.0 documentation baseline. Directed = explicit user instruction; Baseline = source-confirmed or documented prototype, not runtime acceptance; Proposed = recommendation requiring separate approval. Document approval does not approve unresolved decisions or certify runtime implementation. See [source reconciliation](../00-Project/Source-Register.md) and [decisions](../00-Project/Decision-Register.md).

## Existing source architecture (repository root)
Pinned evidence: main b57c373272e696ab23e57eecf9b1b7f13e93073b; merged stabilisation PR #1. Unity 6000.6.7f1, URP 17.6.0, Input System 1.20.1, uGUI 2.6.0; input handling Both per audit. Prototype.unity is enabled; don't rebuild automatically. Nested Ashvault/Assets is historical and not compiled. Existing scripts have no project-specific asmdefs in reviewed tree. Avoid engine/package upgrades now.

| Current component | Responsibility / limitation |
|---|---|
| AshGame / AshvaultBoot | singleton, lifecycle, episode selection, map build, keys, boss/counters, transitions; source camera/listener handoff exists, runtime pending |
| CampaignMap | JSON via Resources, DungeonMap grid, four-neighbour BFS, dynamic seal changes; no full polygon navigation |
| DungeonBuilder / PolygonWorld / SectorMachinery / AshSwitch / WorldObjects | meshes, cells, polygons, stairs, gates/traps, interactables; collision/runtime pending |
| GameTypes / AshPlayer / PlayerInput | eight classes/two weapons, CharacterController, carry, shot, interact; current inventory not generalised |
| EnemyCatalog / EnemyAI / Projectile | fifteen stable archetypes, AI, hit routing; source fix for melee range at impact; needs tests |
| VisualFactory / DirectionalSpriteAnimator / RetroScreen | material cache, upright billboard, UV row mapping, 426×240 world rendering plus IMGUI HUD |
| AshAudio / EnvironmentalAnimation / LightingAndDecoration / ImpactDecal / CombatFeedback | effects, temporary audio, decals, ambient profile |
| Editor menus / Tools/check_unity_project.py | source and authoring validation, not Player compile proof |

## Proposed incremental architecture (DEC-008)
Keep current components as adapters while extracting pure domain logic; no wholesale rewrite or new package required. Proposed assemblies: Ashvault.Domain (stable IDs, rule reducers, damage, inventory, immutable snapshots; no Unity), Ashvault.Application (use cases, session/transition and ports; depends Domain), Ashvault.Infrastructure (Unity data/resource/save adapters, physics queries; Domain/App), Ashvault.Presentation (MonoBehaviour input/actor/HUD/render/audio adapter; App/Domain, no direct persistence), Ashvault.Editor (map/sprite/balance/QA authoring, Editor-only; uses published adapters), Ashvault.Tests.EditMode / PlayMode. One composition root creates adapters; no reverse Domain dependencies, cyclic refs or Editor code in players. Confirm this approach in ADR-001; avoid creating asmdefs during documentation.
Data ownership: authored catalogues immutable at runtime; per-run state owned by session, mutable ammo never in shared definitions. DTOs with stable string IDs (explicit mapping from prototype enums; never reorder existing saved IDs), schemaVersion, contentVersion. Level JSON existing fields preserved; optional schema additions for polygon roof/window/pickup/hazard anchors validated before use. No silent conversion. Separate stable physics coordinates (metres/Unity units) from pixel atlas geometry; legacy row 0 highest Z, 3 units/cell. Use one door state/graph source for collider and navigation. Keep domain event payloads immutable with run/level/instance IDs and monotonically increasing sequence where transactions demand it.

## Lifecycle and event contracts
Proposed state flow Boot → Menu → Select class/scenario/difficulty → Cover/Load → Story → Ready/Play → Pause or Defeat/Victory → Retry/Advance/Return → Reveal. At most one session/scene load; reject repeated commands and invalid transitions. Presentation owns focus and audio/visual feedback, not rules. On leave: block inputs, cancel scheduled attacks, unbind RT, disable obsolete listeners/cameras immediately, destroy owned runtime instances once, clear ownership caches. Never destroy shared project materials. Camera renders RT; presentation camera on Display 1; exactly one active AudioListener. Wait for ready first rendered frame before uncovering; failed load returns recoverable menu. 
Ports proposed: ILevelRepository, IWeaponCatalogue, ICombatQuery (LOS/physics), ISaveStore, IInputRouter, IAudioSink, IClock; use monotonic simulation time for combat, unscaled time for menus/transitions. DamageResolved, GateOpened, PickupCollected, EnemyKilled, LevelCompleted, StoryAcknowledged and SettingsChanged; one authoritative event after accepted transition, subscriptions disposed per session. Never apply damage from animator callbacks; presentation reacts. Pause freezes simulation/timers, not focus. Determinism required for isolated state and checkpoints, not bit-identical cross-device Unity physics.

## Persistence, failures and security
DOC-06 defines proposed safe local saves and migration. Reject unknown/malformed IDs, non-finite stats, out-of-bounds anchors, contradictory flags. Fail authoring validation for missing assets; runtime fallback may use a generic readable sprite/objective but report release blocker. Log structured category, map/run ID, error, no personal data. Handle missing level, unsupported render profile, save corruption and incomplete load; preserve old saves and display actionable fallback. No network/SDK integration without decision. 
Scale navigation only after P2 fixture benchmarks: current BFS as baseline; compare cached adjacency/portal graph against optional NavMesh; avoid new dependencies until measured. Profile renderer and pooled transient objects per DOC-07.

## Requirements and acceptance mapping
| Requirement ID | Classification | Milestone | Requirement | Verification / acceptance |
|---|---|---|---|---|
| TDD-REQ-001 | Baseline | P0 | Root is authoritative; pin Unity/package versions; preserve nested history and current project configuration during initialisation. | Tree/manifest and docs-only diff verification. |
| TDD-REQ-002 | Directed | P0 | Repeatable transitions with correct display camera, exactly one active listener and no destroyed material access. | 10 cycles in Unity, Console and frame capture. |
| TDD-REQ-003 | Proposed | P1 | One authoritative session and isolated catalogue/run state; dependency direction and immutable event contracts. | Assembly graph, duplicate event tests, play regression. |
| TDD-REQ-004 | Proposed | P2 | Backward-compatible validated sector/anchor schema; matching colliders, LOS and nav state. | Old/new JSON round trip and live geometry fixtures. |
| TDD-REQ-005 | Directed | P1–P4 | Use separate UI and gameplay input contexts; gate commands during handoff/pause. | Rapid submit, stale callbacks, paused time and input leak tests. |

Traceability: [Requirements Traceability Matrix](../06-Quality-Assurance/Traceability-Matrix.md).

## Revision history
| Version | Date | Change | Approval |
|---|---|---|---|
| V1.0.0 | 2026-12-17 | Initial Ashvault documentation baseline; reviewed existing source and roadmap; no production changes | Pending |
| V1.0.0 | 2026-12-17 | Approval recorded; reviewed content retained; individual proposals and open decisions remain subject to separate approval | Approved — Christian Martin |
