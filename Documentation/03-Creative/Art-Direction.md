# Art Direction Document

| Field | Value |
|---|---|
| Document ID | DOC-08 |
| Document title | Art Direction Document |
| Project | Ashvault |
| Studio | SquishieInc (repository/development identity); Dreadkiln Games intended public brand, DEC-003 pending |
| Version | V1.0.0 |
| Status | Approved |
| Created | 2026-12-17 |
| Last reviewed | 2026-12-17 |
| Owner | Art Director |
| Approval | Formally approved — Christian Martin, 2026-12-17 (D0 documentation baseline only) |
| Dependencies | [DOC-02](../01-Design/GDD.md) V1.0.0 Approved; [DOC-07](../02-Technical/Performance.md) V1.0.0 Approved; [DOC-09](UI-UX.md) V1.0.0 Approved; [DOC-13](Asset-Production.md) V1.0.0 Approved; [DOC-19](../07-Publishing/Legal-Privacy-Licensing.md) V1.0.0 Approved |
| Applicable milestones | P1–P4 |

> Approved V1.0.0 documentation baseline. Directed = explicit user instruction; Baseline = source-confirmed or documented prototype, not runtime acceptance; Proposed = recommendation requiring separate approval. Document approval does not approve unresolved decisions or certify runtime implementation. See [source reconciliation](../00-Project/Source-Register.md) and [decisions](../00-Project/Decision-Register.md).

## Art direction
Ashvault's identity is an original hand-crafted Gothic fantasy world, deep stone and ruined architecture, readable silhouettes and layered pixel textures. Authentic retro feel through 2D directional sprites within 3D maps, nearest sampling and low-resolution world render; do not turn HUD text into low-resolution illegible bitmap. Dreadkiln Games intended brand (DEC-003); use approved original brand packages only after rights/attribution check. No third-party game art, exact lookalike monsters, levels, music or trademarks.

| Role | Proposed HEX | Usage |
|---|---|---|
| Coal | #151016 | backdrop, empty space |
| Bone | #D7C5A1 | primary type, skeletal accents |
| Gold | #FFC76A | focus and relic highlights |
| Ember | #E36B32 | Cinder Keep flame/attack cue |
| Crimson | #A43242 | danger accents; paired with icon/text |
| Fen moss | #416849 | vegetation/diffuse |
| Mire glow | #9FE0A0 | nature magic |
| Astral midnight | #272344 | celestial stone and night |
| Aether | #B6A2F1 | celestial glow and rune |
| Disabled stone | #A59E98 | readable disabled label |
Palette is starting proposal; contrast tested on final backgrounds. Avoid using colour alone for locks, danger or selection. Primary menu text bone, selected gold plus animated rune/arrow, pure text not filled rectangle. Heading: licensed Gothic serif/pixel display font TBD; body legible licensed face with full glyph coverage. No unlicensed font bundling.

## Scenario visual grammar
Cinder Keep: fortress plan, gatehouse, hall, reliquary, cloister, armoury, throne; block stone, ironwork, banners, ember light; windows look onto ruined mountains/sky and an open courtyard. Weeping Fen: winding natural trails, exaggerated shapes, roots, shallow water, shrine ruins, openings and canopy silhouettes; moss, mushrooms, fog/horizon, muted green; retain contrast for wisps. Astral Citadel: radial observatory, chapel, bridges and broken domes, angular violet stones, armillary and crystal, starless/cosmic horizon. Distinct skyline, floor, wall, door and landmark kits; scenic backdrops are not navigable unless authored. Ceiling/roof geometry per Level Design. Shadow/fog budgets per DOC-07; light never conceals gameplay-critical tells.
### Characters and weapons
15 enemy archetypes including 3 bosses; 8 heroes' first-person weapon art and optional portrait silhouettes, not bodies requiring 3D animation. Preserve weapon hand orientation, scale and feet across eight views; separate true front/back/side and avoid mirrored asymmetry. Reaver is one direction showcase; other atlases placeholder. Boss silhouette larger/recognisable, telegraphs visible from legal camera positions, minions distinguishable. Class-exclusive weapons differ in hand pose, shape, hue, sound and attack rhythm, not recolour alone. Pickup, HUD icon and weapon view share identity.

## Art inventory evidence
See Asset Production. Existing v4 guide describes Reaver atlas (768×1584), fourteen legacy 768×864, four 512×128 animated prop strips, four impact decals, twelve prop types and 162 decoration placements from v3. Prior supplied eight-view skeleton sheet is turnaround only; Gothic sheet is 4×3 concepts, not full animations; prototype poster is aspiration, not proof. Sources referenced in Source Register. Need original authored walk/attack/hurt/death for all approved enemies; class weapon sprites, world pickups, menu typography/crest/frame, nine map kits, three skys and ambient VFX. Asset reuse/mirroring only when silhouette and handedness permit.
Art review: 8-angle turntable and 4–6 proposed walking frames, grounded feet, no stretched/cropped weapon, readable attack/death at target render size; screenshot test at 426×240 and low/high quality; frame alignment and alpha tested; no visible sky seams, shadow flicker or sprite edges bleeding. Validate UI typography contrast and safe areas. Store reference, source rights and approval record before game import.

## Requirements and acceptance mapping
| Requirement ID | Classification | Milestone | Requirement | Verification / acceptance |
|---|---|---|---|---|
| ART-REQ-001 | Directed | P1–P4 | Original eight-direction enemy sprites visually correct upright with readable states and stable pivots. | 8-angle capture, animation and atlas review. |
| ART-REQ-002 | Directed | P2–P4 | Castle, fen and astral environments visually distinct; thematic skies, windows, scenic horizon and props support layout. | Annotated screenshots of two pilot maps and all profiles. |
| ART-REQ-003 | Proposed | P3–P4 | Thematic palette, original weapon silhouettes and licensed fonts; verify readability and provenance. | Palette contrast, comparative weapon screenshots and licence review. |

Traceability: [Requirements Traceability Matrix](../06-Quality-Assurance/Traceability-Matrix.md).

## Revision history
| Version | Date | Change | Approval |
|---|---|---|---|
| V1.0.0 | 2026-12-17 | Initial Ashvault documentation baseline; reviewed existing source and roadmap; no production changes | Pending |
| V1.0.0 | 2026-12-17 | Approval recorded; reviewed content retained; individual proposals and open decisions remain subject to separate approval | Approved — Christian Martin |
