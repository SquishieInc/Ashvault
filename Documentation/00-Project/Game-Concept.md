# Game Concept Document

| Field | Value |
|---|---|
| Document ID | DOC-01 |
| Document title | Game Concept Document |
| Project | Ashvault |
| Studio | SquishieInc (repository/development identity); Dreadkiln Games intended public brand, DEC-003 pending |
| Version | V1.0.0 |
| Status | Approved |
| Created | 2026-12-17 |
| Last reviewed | 2026-12-17 |
| Owner | Senior Game Designer |
| Approval | Formally approved — Christian Martin, 2026-12-17 (D0 documentation baseline only) |
| Dependencies | [DOC-02](../01-Design/GDD.md) V1.0.0 Approved; [DOC-03](Market-Research.md) V1.0.0 Approved; [DOC-17](Decision-Register.md) V1.0.0 Approved |
| Applicable milestones | P0–P4 |

> Approved V1.0.0 documentation baseline. Directed = explicit user instruction; Baseline = source-confirmed or documented prototype, not runtime acceptance; Proposed = recommendation requiring separate approval. Document approval does not approve unresolved decisions or certify runtime implementation. See [source reconciliation](Source-Register.md) and [decisions](Decision-Register.md).

## Vision and positioning
Ashvault is an original, premium, single-player dark-fantasy retro first-person action game. Swords, crossbows and magic replace modern firearms: fast exploration and combat in genuine 3D dungeons populated by directional 2D pixel-art creatures. The player's chosen class changes combat style, the weapons discovered, optional routes and personal story, not merely their appearance.

**Pitch:** enter a cursed keep, a drowned wilderness and a ruined astral citadel; master your class's arsenal, discover three sigils and secrets, and confront the keepers of each scenario. Return as another hero to discover a different journey and outcome.

| Dimension | Current direction |
|---|---|
| Product | Ashvault (working title; clearance pending) |
| Developer | SquishieInc repository/account; Dreadkiln Games intended dark-game brand, confirm attribution in DEC-003 |
| Audience hypothesis | Older teens/adults attracted to retro FPS, fantasy action and exploration; rating and demographic claims TBD |
| Platforms | Windows and macOS (Steam distribution), iOS/iPadOS; additional platforms deferred |
| Engine | Existing Unity 6000.6.7f1, C#, URP; not a greenfield rewrite |
| Commercial | One-time premium purchase; no IAP, adverts, live-service monetisation or required account |
| Experience | Responsive, legible combat; deliberate differences between hero classes; rewarding secrets; atmosphere and concise dark-fantasy narrative |
| Scope | Existing eight heroes, three episodes, nine maps and fifteen enemy archetypes including three bosses are the working content baseline, not accepted production completion. |

## Design pillars
1. **Readable speed:** movement and attack feedback remain immediate; fair telegraphs, not unavoidable damage.
2. **Meaningful mastery:** up to nine class-exclusive weapons, one starter, discovered through authored class-dependent locations; earlier weapons retain useful niches.
3. **Exploration with purpose:** scenario-specific layouts, real windows, open sky where appropriate, optional secrets and class paths, three mandatory sigils.
4. **Personal stakes:** short class/scenario/level story beats, discoveries and distinct outcomes; never interrupt combat with long exposition.
5. **Original, accessible fantasy:** pixel sprites, Gothic text menus, controller/touch support and explicit feedback; no imitation of proprietary maps, names or art.

## Loop and commercial goals
Choose hero/scenario/difficulty (difficulty design pending), read objective, explore, fight, locate keys/weapon finds, unlock gates, defeat finale boss, read outcome, continue or replay. A player may enjoy a single scenario without committing to every class. Success measures proposed: pilot testers can finish without external instructions, identify meaningful class differences, describe their current goal and navigate without a mouse. Commercial targets and launch date remain TBD; use market research and pilot completion rather than unsupported revenue promises.

## Scope boundaries
No multiplayer, procedural campaigns, crafting, monetisation loops, cloud accounts, branching conversations, licensed rulesets or new platform commitments. These are not release requirements. Demo and optional post-launch levels require approval. See Project Scope, GDD and Roadmap. Original genre inspiration does not authorise copying any existing title's content.

## Requirements and acceptance mapping
| Requirement ID | Classification | Milestone | Requirement | Verification / acceptance |
|---|---|---|---|---|
| CON-REQ-001 | Directed | P0–P4 | Original premium offline-oriented fantasy FPS; no adverts or IAP. | Inspect scope, monetisation/SDK inventory; offline campaign smoke test. |
| CON-REQ-002 | Directed | P4 | Retain class-driven replay and three thematically distinct scenarios. | Class/scenario route review and complete campaign evidence. |

Traceability: [Requirements Traceability Matrix](../06-Quality-Assurance/Traceability-Matrix.md).

## Revision history
| Version | Date | Change | Approval |
|---|---|---|---|
| V1.0.0 | 2026-12-17 | Initial Ashvault documentation baseline; reviewed existing source and roadmap; no production changes | Pending |
| V1.0.0 | 2026-12-17 | Approval recorded; reviewed content retained; individual proposals and open decisions remain subject to separate approval | Approved — Christian Martin |
