# Decision and Change Register

| Field | Value |
|---|---|
| Document ID | DOC-17 |
| Document title | Decision and Change Register |
| Project | Ashvault |
| Studio | SquishieInc (repository/development identity); Dreadkiln Games intended public brand, DEC-003 pending |
| Version | V1.0.0 |
| Status | Approved |
| Created | 2026-12-17 |
| Last reviewed | 2026-12-17 |
| Owner | Production Manager |
| Approval | Formally approved — Christian Martin, 2026-12-17 (D0 documentation baseline only) |
| Dependencies | [DOC-01](Game-Concept.md) V1.0.0 Approved; [DOC-02](../01-Design/GDD.md) V1.0.0 Approved; [DOC-04](../02-Technical/TDD.md) V1.0.0 Approved; [DOC-14](../04-Production/Roadmap.md) V1.0.0 Approved |
| Applicable milestones | P0–P4 |

> Approved V1.0.0 documentation baseline. Directed = explicit user instruction; Baseline = source-confirmed or documented prototype, not runtime acceptance; Proposed = recommendation requiring separate approval. Document approval does not approve unresolved decisions or certify runtime implementation. See [source reconciliation](Source-Register.md) and [decisions](Decision-Register.md).

## Decision authority
This register records evidence, recommendations, alternatives, implications and approval records. "User-directed" preserves explicit project intent; formal D0 sign-off does not resolve separate open design decisions; "source confirmed" describes the repository, not gameplay acceptance. Open decisions must be approved by Christian Martin before affected implementation; no approval by silence or merge. Keep IDs stable; never remove rejected/superseded decisions, append revised record and affected requirement IDs.

| ID | Topic | Status | Recommendation | Alternatives | Implications | Dependencies | Approval record |
|---|---|---|---|---|---|---|---|
| DEC-001 | Core concept/platform/premium model | User-directed; documentation approved | Original single-player fantasy retro FPS; Windows/macOS Steam and iOS/iPadOS, premium no ads/IAP | Online/live service or ads rejected by existing direction | Keeps offline scope and platform QA | DOC-01/18/20 | User request 23 Nov; retain, no new approval claimed |
| DEC-002 | Engine/source authority | Source confirmed; documentation approved | Keep root Unity 6000.6.7f1, URP 17.6.0/Input System 1.20.1; leave nested copy untouched | Upgrade patch after validation; separate cleanup PR | Avoids untracked serialization regression | P0, DOC-04 | main/readme + merged PR #1; no production acceptance |
| DEC-003 | Brand/legal identity | Open | Use Dreadkiln Games public-facing brand; SquishieInc repository/developer until legal owner confirmed | SquishieInc branding; alternative legal trading name | Store/company attribution, rights and support; no asset move | DOC-01/08/19/20 | Prior brand assets approved generally; Ashvault-specific attribution pending |
| DEC-004 | Campaign progression | Open | Independent three-map class/scenario adventures with distinct endings; offer next scenario explicitly, no silent carry until approved | Retain current sequential episode advance/carry; allow both via campaign mode | Story, inventory reset, unlock and save rules change; 24 routes remain | P1B, DOC-02/06/09, narrative | Prototype sequential source vs requested scenario endings; Christian approval pending |
| DEC-005 | Save/continue/retry | Open | One local level-entry checkpoint plus settings, atomic saves and explicit retry | Full mid-level save or multiple slots | Checkpoint reduces complexity; communicated loss of within-level progress; migration | P1B, DOC-06/09 | Pending |
| DEC-006 | Weapon size/tiers/resources | Open (user-directed cap and discovery) | Pilot two classes × three weapons; scale up to 9 per class, tiered finds, caps, viable fallback, enemy affinity matrix | Smaller final roster within cap; different tier/placement allocation or shared ammo | Art and balance budget, placement workload, softlock risks | P1B/P2/P3, DOC-02; Weapon Bible | Cap, class exclusivity and escalating finds user-directed; exact numbers pending |
| DEC-007 | UI/input/settings/access options | Open (user-directed controller/text focus/transitions) | uGUI + InputSystemUIInputModule; explicit navigation, touch, rebind/sensitivity, reduced motion, gore/volume, no mandatory cursor | UI Toolkit or retain IMGUI for QA only; alternate touch layouts | Focus complexity, device matrix, licensing/fonts, settings | P1B, DOC-09/12 | User direction accepted as scope; precise bindings/options pending |
| DEC-008 | Architecture extraction and data | Open | Incremental Domain/Application/Infrastructure/Presentation/Editor/testing split with stable IDs and resource adapters | Keep current monolith longer; ScriptableObject authoring vs JSON DTOs | Migration risk/scope, simpler tests, no new packages | P1, DOC-04/05/06 | Pending; ADR-001 proposal |
| DEC-009 | Sector navigation | Open | Hybrid graph with validated geometry and explicit portals/windows; retain BFS baseline until profiled | NavMesh with tested dynamic links; conservative grid only | Authoring freedom, performance, moving machinery and save compatibility | P2, DOC-04; Level Design | Pending; ADR-002 proposal |
| DEC-010 | Runtime budgets/device minimum | Open | Use DOC-07 proposed targets pending P0 measurement, benchmark one low/high tier per platform | 30 fps mobile baseline; narrower device support | Visual budget and hardware certification; no unsupported promises | P0/P3/P4 DOC-07/18 | Pending |
| DEC-011 | Difficulty and numeric balance | Open | Three descriptive presets initially; tune through pilot and finite ammo/hazard tests; retain current stats until signed off | Four presets as prior concept; adaptive assist with explicit approval | Changes route test matrix and combat feel; no hidden scaling | P1/P3, DOC-02/12 | Pending; current source has no difficulty selection |
| DEC-012 | Commercial release plan/price | Open | Test desktop £9.99/14.99/19.99, mobile £4.99/7.99/9.99, staged desktop then mobile if needed | Simultaneous release or price parity; demo after slice | Revenue uncertain; store work and parity; no launch date | P3/P4 DOC-03/18/20 | Pending |
| DEC-013 | Licences/name/ratings | Open | Rights evidence for every source, title/trademark clearance, actual content survey, no assumed rating | Replace unverified assets, rename title, adjust content | Release blocker; legal/professional review as needed | DOC-13/19 | Pending |
| DEC-014 | Privacy/SDKs | Open | Local-only gameplay and settings, no telemetry/account/cloud by default; audit package/API usage | Optional opt-in analytics/cloud separately approved | Legal/store disclosures, security and support workload | DOC-06/19 | No data harvesting in legacy design; exact SDK behaviour pending |
| DEC-015 | Narrative/creative extension | Open | 24 quest outlines, 96 core story beats, text-only intermissions, original fonts/music; distinct authored endings not branching | Voice/localisations or branching in future; smaller approved roster | Asset/translation workload/ratings; preserve user narrative requirement | P1B/P3/P4 DOC-08–13; Narrative Bible | Text and unique stories user-directed; final canon/ratings/access choices pending |
| DEC-016 | Geometry and art production detail | Open (user-directed thematic layouts/open sky) | Solid/OpenSky/PartialRoof and real apertures with explicit collision/LOS rule; three profiles, 2 pilot maps | Restrict openings to windows/outdoors only; alternative mesh compiler | Renderer/nav/editor compatibility, performance | P2A/P3A, Level and Art Design | User scope retained; schema and art budget pending |
| DEC-017 | Legacy archive cleanup | Deferred | Preserve all existing nested documentation/source; future standalone migration/cleanup PR with links and explicit approval | Keep permanently read-only or archive after audit | No destructive changes; two source trees confusion | Post P0, DOC-04 | Not authorised now |
| DEC-018 | Documentation governance | Approved | Accept V1.0.0 suite; preserve AV IDs and permanent requirement IDs. Resolve open decisions before their affected implementation. | Approve with explicit exceptions or request revision | D0 accepted; P0 planning/validation is next; does not accept gameplay or unresolved decisions | DOC-14/15/16 | Christian Martin, 2026-12-17: “I have reviewed and approved the documents”; reviewed candidate 65796db29f8488c2fe3b0488ce302a30e1dc48c5 |

| DEC-019 | P0 conditional acceptance / P1A scope | Approved with exception | Record owner P0 acceptance, carry P0-UNI-01–06 unverified local evidence forward before P1 acceptance; authorise P1A with current stats and architecture; leave P1B and DEC-003–016 open | Wait for local evidence before P1; or explicitly approve different architecture/balance | No verified runtime passes inferred; P1 acceptance blocked until exception reviewed; no new stats or architectural migration | EX-P0-001, DOC-14/15/16, P0 report | Christian Martin, 2026-12-17: P0 accepted, proceed to P1; selected explicit carry-forward exception and P1A first |

## Environmental workstream decisions (proposed addendum, 2026-12-28)

Baseline V1.0.0 and DEC-001–019 unchanged. DEC-020–027 are open; Christian Martin must approve before affected work. DEC-010/007/008/013/016 remain controlling where relevant. [E0 audit](../09-Specialist/Environment/E0-Repository-Audit.md) and [E0–E10 plan](../09-Specialist/Environment/Environmental-Roadmap.md).

| ID | Topic | Status | Recommendation | Alternatives | Implications | Dependencies | Approval record |
|---|---|---|---|---|---|---|---|
| DEC-020 | Rendering scope and architecture | Open | Retain Unity/URP 3D; incremental visual-only adapter, existing factories/ownership; no HDRP | Prototype single scene first; maintain existing hardcoded configuration | Avoid pipeline migration and P1A interference; custom feature compatibility must be verified | DEC-002/008, E1/E2 | Pending |
| DEC-021 | HDR/retro presentation and materials | Open | Keep 426×240 point upscale/HUD separation; compare HDR intermediate then LDR output, restrained PBR maps | Keep ARGB32 and painted glow, adjust resolution only if approved | Memory, colour clipping, shader variants, alpha/depth contract | DOC-07/08, E2/E3 | Pending |
| DEC-022 | Lighting/SSAO/colour standard | Open | Reuse point lights, cap shadows, evaluate existing PC SSAO vs baked AO; per-scenario neutral/ACES comparison | Baked-only AO, Neutral/None, hard shadows | Preserve readable cues; additional lighting cost | DEC-010/016, E3 | Pending |
| DEC-023 | Advanced atmospheric rendering | Open | Distance/height mist first; optional scoped SSS/planar/caustic/parallax/local fog spike only after profiling | Static/baked/probe fallbacks; defer any high-cost effect | Custom passes, depth/opaque textures, overdraw, reflection privacy of secrets and GPU cap | DEC-010/016, E4/E5/E6 | Pending per feature |
| DEC-024 | Quality tiers/performance targets | Open | Logical Low/Medium/High/Ultra/Custom mapped to current Mobile/PC assets initially, benchmark caps | Keep two tiers; narrower feature/device matrix | Existing shadow index predicate, tier mapping and UI interplay; no performance claims until DEC-010 | DEC-007/010, E3/E8/E9 | Pending |
| DEC-025 | Asset workflow and Blender | Open | Modular original assets, UV/normal/AO baking, explicit colliders, FBX and rights manifest; optional local Blender/MCP | Native Unity/manual art or authorised tooling | Scale/tangent/UV consistency, LFS and provenance, no external accounts/packages implied | DEC-013/016, E7 | Pending |
| DEC-026 | Atmospheric accessibility and lab | Open | Reduced motion/flicker/fog/bloom/distortion, calibration, editor-only reversible preview, preserve cues | Basic reduced-effect toggle and offline fixture, no live custom sliders | Settings depends on P1B; no gameplay save modification; consent for custom UI | DEC-007, E8/E9 | Pending |
| DEC-027 | Profile and rollout scope | Open | Only canonical Cinder Keep, Weeping Fen, Astral Citadel, 2 pilot maps and 9 existing level briefs; E10 before scaling | One environment pilot initially; defer optional effects | No new episodes; dependency on P2 and P3A, budgets and approval | DEC-015/016, E6/E10 | Pending |

## Environmental change history addendum

| Change | Date | Scope and impact | Status/approval |
|---|---|---|---|
| CHG-007 | 2026-12-28 | User-directed docs-only environmental audit/workstream ENV-00–10, RT-01–30, E0–E10. No changes to prior decisions, maps, gameplay/rendering or tests. CHG-006 reserved by P1A draft PR #4; reconcile shared docs before merge. | Planning requested; all new implementation decisions and E1 authorisation pending |

## Change history
| Change | Date | Scope and impact | Status/approval |
|---|---|---|---|
| CHG-001 | 2026-11-23 | v4 integration guide extends directional sprites, doors/switches, environment/audio and polygons; prior v3 docs remain historical | Historical prototype, not formal QA |
| CHG-002 | 2026-11-24 | User added animated thematic text UI/controller/scene transitions (AV-015), class stories (AV-016), up to nine weapons (AV-017), themed layouts/windows/sky (AV-018) | Prior user-directed scope; precise design pending |
| CHG-003 | 2026-12-17 | D0 initial documentation suite; no source migration or implementation; reconciliation notes in Source Register | Reviewed and approved 2026-12-17 |
| CHG-004 | 2026-12-17 | Formal D0 approval recorded; V1.0.0 content retained, approval metadata/index/roadmap updated; DEC-003–016 remain open, DEC-017 deferred; no gameplay work | Approved — Christian Martin (documentation only) |
| CHG-005 | 2026-12-17 | P0 owner acceptance recorded with EX-P0-001; baseline commit 26720da869c4275b3676644594a9654d8d435d68; P1A first with existing stats and architecture; no other decisions approved | Approved with exception — Christian Martin |
Future changes record ID, proposer, date, reason, old/new requirement text, related decisions/ADRs, affected documents/versions, migration, tests/baseline, cost/risk, owner decision/time and implementation/evidence link. If rejected, retain status and do not implement.

## Requirements and acceptance mapping
| Requirement ID | Classification | Milestone | Requirement | Verification / acceptance |
|---|---|---|---|---|
| GOV-REQ-001 | Directed | D0–P4 | No unapproved decision represented as approved; maintain decision, change/approval history and impact before material deviations. | Owner review and change register audit. |

Traceability: [Requirements Traceability Matrix](../06-Quality-Assurance/Traceability-Matrix.md).

## Revision history
| Version | Date | Change | Approval |
|---|---|---|---|
| V1.0.0 | 2026-12-17 | Initial Ashvault documentation baseline; reviewed existing source and roadmap; no production changes | Pending |
| V1.0.0 | 2026-12-17 | Approval recorded; reviewed content retained; individual proposals and open decisions remain subject to separate approval | Approved — Christian Martin |
| V1.0.0 | 2026-12-17 | Record DEC-019 and CHG-005 without revising earlier decisions or requirements | Owner approved |
| V1.0.0 | 2026-12-28 | Environmental addendum DEC-020–027 / CHG-007 proposed; existing approved history preserved | Implementation pending |
