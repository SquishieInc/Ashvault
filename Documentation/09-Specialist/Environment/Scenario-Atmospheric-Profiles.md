# Scenario atmospheric profile catalogue

**ENV-06 · V1.0.0 · Proposed / awaiting owner approval · 2026-12-28 · Owner role: Environmental Artist / Game Designer**

Planning only; no production implementation or runtime acceptance. [Workstream index](README.md) · [Decisions](../../00-Project/Decision-Register.md) · [Roadmap](../../04-Production/Roadmap.md).

Canonical names only from [DOC-08](../../03-Creative/Art-Direction.md) and [Level Design](../Level-Design.md). Proposed values based on existing palettes, not final lore, layouts, numerical settings or expanded episodes. Profile base IDs ENV-CINDER, ENV-FEN, ENV-ASTRAL; level overrides do not alter maps or gate logic. For each profile maintain colour palette, key/fill shadow, fog height/density, materials, props/particles, sky/roof/weather, post-process, animation/audio reference, accessibility and QA fixture.

| Profile | Palette (candidate) | Lighting / fog / atmosphere | Material / sky / sound / cues |
|---|---|---|---|
| ENV-CINDER | Coal #151016, bone #D7C5A1, ember #E36B32, gold #FFC76A | Warm torch points, cool exterior directional; existing exp² .012 baseline; selective dust/embers and shafts at approved openings, restrained bloom | Brick, timber, iron; ruined mountain/courtyard sky; ambient_cinder, torch_crackle; sigil shapes and visible enemies; static torches/distance fog fallback |
| ENV-FEN | Moss #416849, mire #9FE0A0, coal #151016, bone #D7C5A1 | Diffuse green/cool sky fill; exp² .017 baseline; ground mist/spores, low contrast limited caustics only at wet zones | Damp stone, roots, moss, wetland water; canopy/open horizon, ambient_fen/water_drip; distinguish wisps, traps and water boundaries; static fog/water fallback |
| ENV-ASTRAL | Midnight #272344, aether #B6A2F1, gold #FFC76A, bone #D7C5A1 | Cool purple light with readable neutral fill, exp² .017 baseline; controlled rune glow, dust, no full-screen pulses | Angular stone, crystals, armillary; original cosmic skyline and broken domes, ambient_astral; visible bridges/edges and adept tells; painted lights/static sky fallback |

All exposure, fog height, light intensity and weather parameters are tuning TBD under DEC-023, not numerical acceptance. Low tier retains ambient palette and distance fog; optional atmospheric layers disabled. Audio references are existing assets, hydration/rights and audio integration not verified. No new audio generation.

| Level (existing ID) | Proposed environmental beat | Specific acceptance |
|---|---|---|
| E01_L01 | Gatehouse/courtyard; gold/ember landmark, window shafts | Mandatory keys, Reaver/Cultist and gate readable, real apertures after P2A |
| E01_L02 | Reliquary/cloister; candles, darker service halls | Ambush visibility, no reveal of optional secret |
| E01_L03 | Throne/great hall; ruined roof and warm boss light | Exit/boss tell, dodge path visible |
| E02_L01 | Woodland paths; low mist and roots, diffuse sky | Trail landmarks, wisps read against foliage |
| E02_L02 | Drowned shrine; wet material and optional caustic | Causeway/trap clarity, static water fallback |
| E02_L03 | Fen basin; open marsh horizon | Boss tell, bridges/island edges distinguishable |
| E03_L01 | Observatory; cool dome shafts and crystal highlights | Adept LOS and corridors unaffected |
| E03_L02 | Chapel; restrained emissive runes, dark nave | Sentinel tell and gates distinct from decorative glow |
| E03_L03 | Citadel crown; cosmic horizon, concentrated arena light | Radial arena edges and finale gate readable |

E6: capture two dressed P2A-approved fixtures (castle and natural), plus Astral profile sample; P4A scale all nine after acceptance. Before/after pairs with same camera, seed, position and exposure; compare reduced-motion/low as well as premium visuals. Final story/geometry remain subject to DEC-015/016, not this proposal.

## Revision history
| Version | Date | Change | Approval |
|---|---|---|---|
| V1.0.0 | 2026-12-28 | Initial environmental workstream proposal | Pending Christian Martin |
