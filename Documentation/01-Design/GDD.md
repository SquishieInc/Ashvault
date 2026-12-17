# Game Design Document

| Field | Value |
|---|---|
| Document ID | DOC-02 |
| Document title | Game Design Document |
| Project | Ashvault |
| Studio | SquishieInc (repository/development identity); Dreadkiln Games intended public brand, DEC-003 pending |
| Version | V1.0.0 |
| Status | Approved |
| Created | 2026-12-17 |
| Last reviewed | 2026-12-17 |
| Owner | Senior Game Designer |
| Approval | Formally approved — Christian Martin, 2026-12-17 (D0 documentation baseline only) |
| Dependencies | [DOC-01](../00-Project/Game-Concept.md) V1.0.0 Approved; [DOC-04](../02-Technical/TDD.md) V1.0.0 Approved; [DOC-09](../03-Creative/UI-UX.md) V1.0.0 Approved; [DOC-12](../03-Creative/Accessibility.md) V1.0.0 Approved; [DOC-17](../00-Project/Decision-Register.md) V1.0.0 Approved |
| Applicable milestones | P0–P4 |

> Approved V1.0.0 documentation baseline. Directed = explicit user instruction; Baseline = source-confirmed or documented prototype, not runtime acceptance; Proposed = recommendation requiring separate approval. Document approval does not approve unresolved decisions or certify runtime implementation. See [source reconciliation](../00-Project/Source-Register.md) and [decisions](../00-Project/Decision-Register.md).

## Evidence and intended product rules
The active code is in Assets/Ashvault; the legacy GAME_DESIGN file and v4 guide describe prototype behaviour only. Source inspection confirms class catalogue, two weapon specifications per hero, in-memory carry, key locks, boss check and six runtime phases. The prototype advances into subsequent episodes; the roadmap's independent personal scenario endings introduce a decision (DEC-004). The following design is a target, not shipped or formally approved.

## Hero baseline (code values, not final balance)
| Class ID | Display name | HP | Speed (units/s) | Starter | Existing secondary | Passive |
|---|---|---:|---:|---|---|---|
| Knight | Iron Knight | 150 | 7.4 | Oathbreaker Sword | Warhammer | incoming ×0.85 |
| Ranger | Wildranger | 105 | 9.0 | Hunter Crossbow | Storm Repeater | fast ranged |
| Arcanist | Arcanist | 85 | 8.0 | Runewand | Ember Sceptre | unlimited basic bolts |
| Shadowblade | Shadowblade | 90 | 10.3 | Dual Fangs | Venom Throwers | +3 HP on kill |
| Cleric | Dawn Cleric | 125 | 7.8 | Dawnmace | Judgement Orb | +9 HP on kill |
| Berserker | Berserker | 170 | 8.3 | Rage Cleaver | Siege Axe | ×1.30 damage strictly below half HP |
| Druid | Thorn Druid | 110 | 8.8 | Thorn Staff | Wild Bloom | area magic |
| Warlock | Void Warlock | 95 | 8.1 | Hex Grimoire | Soul Nova | +6 HP on kill |

Class selection persists through a run. Only its starter is available initially. User-directed target: up to nine unique weapons per class; find additional weapons at class-dependent physical locations and unlock stronger options progressively; balance by enemy matchup, range, resource and risk. Exact roster, ammo and tier allocation pending DEC-006. No mandatory exit requires an optional class route or secret. Include class-gated shortcuts, weapon caches and healing; no XP/skill tree assumed.

## Map and progression
| Scenario | Map 1 | Map 2 | Map 3 |
|---|---|---|---|
| The Cinder Keep | E01_L01 Ashen Threshold | E01_L02 The Iron Reliquary | E01_L03 Throne of the Ember King |
| The Weeping Fen | E02_L01 Mirewatch Crossing | E02_L02 Rotwater Sanctuary | E02_L03 Heart of the Mire |
| The Astral Citadel | E03_L01 Broken Observatory | E03_L02 The Starless Chapel | E03_L03 Crown of the Void |

Three sigils (Bronze/Azure/Crimson) unlock matching doors; switches cannot bypass locks; final gate needs all three and living boss blocks finale completion. Source v4 introduces fourth secret on each map; old v3 counts of three are historical. Class gates 1–8 are optional. Preserve health and weapon carry between maps subject to save policy; death/retry must not grant additional rewards. Proposed checkpoint policy in DOC-06. At each scenario start/level entry present class-specific objective story; unique outcome after boss. Difficulty labels/coefficients are TBD, not inherited from illustration. Prefer difficulty scaling enemy damage, density and resources with fair tells, never alter necessary key routes. No difficulty achievements or leaderboards committed.

## Combat and movement
First-person movement/aim, interact, fire, cycle/select weapon, pause; 3D collision and limited step height, directional sprite billboards upright. Melee cast/ranged projectile with real obstruction, health floor zero, one damage event per legitimate strike, no dead attacker impact. Design separates AI perception, movement, attack scheduling and animation. Bosses use three phases with helpers/hazard telegraphs; phase rates from prototype are baseline not final. Doors are physically blocked until fully open. Lifts, platforms, crushers, rune traps require collision and navigation consistency. Visual lava/mire/aether overlays are not damage sources unless a hazard is explicitly authored. Actual ceiling openings and skybox visible through meaningful architecture.

## Rules and calculation ownership
Current player attack damage = max(1, RoundToInt(base × class multiplier)); incoming similarly uses class mitigation. HP capped at class maximum; heal-on-kill credits once. Source finite ammunition decrements per shot; -1 means unlimited. Current upgrade re-collection replenishes 35 units (unbounded potential) and only two weapons are represented. See Game Balance and Weapon Bible for proposed bounded replacement and DPS/TTK tests. No final resistance/difficulty coefficients approved. Do not retro-fit new formula to source baseline.

## Player state and outcomes
Prototype ClassSelect, Playing, Paused, Defeat, Victory and CampaignComplete. Target menu/loading/story states and focus rules in DOC-09; UI cannot author damage or completion. Completion requires authoritative valid exit, then one completion event and saved carry. Defeat/restart is distinct from advancement; negative narrative endings do not erase legitimate victory. Results: kills/total (summons may affect total), secrets/total, scenario completion and continuation. Avoid claims about unimplemented progression, unlocks, score or time limits.

## Requirements and acceptance mapping
| Requirement ID | Classification | Milestone | Requirement | Verification / acceptance |
|---|---|---|---|---|
| GDD-REQ-001 | Directed | P1–P4 | Eight baseline class IDs retain differentiated gameplay; one usable starter and up to nine exclusive weapons; wrong-class pickups cannot be granted. | Inventory matrix, starter/ammo test and class pickup integration. |
| GDD-REQ-002 | Baseline + directed | P1–P4 | All mandatory key/exit/boss paths reachable for every class; class gates/secrets optional; switches cannot bypass seal eligibility. | 72 class/map path tests; live gate and finale tests. |
| GDD-REQ-003 | Directed | P1–P4 | Class-dependent authored weapon find locations, broad late-tier escalation and meaningful enemy matchups. | Anchor validator and playtest with range/resource counters. |
| GDD-REQ-004 | Directed | P1–P4 | Distinct class/scenario/level story introductions and scenario endings describing motivation, discovery, goal and consequences. | Coverage validator and pilot story/retry/completion test. |
| GDD-REQ-005 | Directed | P1 | Enemy impact scheduled once; living/LOS/range/obstruction checked at appropriate impact; no strikes from dead actors. | Clock, retreat, wall, death-before-impact and projectile tests. |
| GDD-REQ-006 | Directed | P2–P4 | Scenario-specific layouts with mixed roof/open-air space, real windows, visible thematic sky and safe traversal. | Greybox and aperture collision/LOS/sky acceptance across maps. |
| GDD-REQ-007 | Directed | P2 | Hazards have authoritative damage rules, warning, safe routes and consistent collision; decorative overlays never implicitly damage. | Trap timing, lift/crusher, safe escape and damage volume tests. |
| GDD-REQ-008 | Proposed | P1–P4 | Difficulty presets and results/retry semantics defined before expansion; no unfair mandatory resource softlock. | Decision approval, boundary and full route playtests. |

Traceability: [Requirements Traceability Matrix](../06-Quality-Assurance/Traceability-Matrix.md).

## Revision history
| Version | Date | Change | Approval |
|---|---|---|---|
| V1.0.0 | 2026-12-17 | Initial Ashvault documentation baseline; reviewed existing source and roadmap; no production changes | Pending |
| V1.0.0 | 2026-12-17 | Approval recorded; reviewed content retained; individual proposals and open decisions remain subject to separate approval | Approved — Christian Martin |
