# Asset Production Guide

| Field | Value |
|---|---|
| Document ID | DOC-13 |
| Document title | Asset Production Guide |
| Project | Ashvault |
| Studio | SquishieInc (repository/development identity); Dreadkiln Games intended public brand, DEC-003 pending |
| Version | V1.0.0 |
| Status | Approved |
| Created | 2026-12-17 |
| Last reviewed | 2026-12-17 |
| Owner | Art Director |
| Approval | Formally approved — Christian Martin, 2026-12-17 (D0 documentation baseline only) |
| Dependencies | [DOC-07](../02-Technical/Performance.md) V1.0.0 Approved; [DOC-08](Art-Direction.md) V1.0.0 Approved; [DOC-10](Motion-Design.md) V1.0.0 Approved; [DOC-11](Audio-Design.md) V1.0.0 Approved; [DOC-19](../07-Publishing/Legal-Privacy-Licensing.md) V1.0.0 Approved |
| Applicable milestones | P0–P4 |

> Approved V1.0.0 documentation baseline. Directed = explicit user instruction; Baseline = source-confirmed or documented prototype, not runtime acceptance; Proposed = recommendation requiring separate approval. Document approval does not approve unresolved decisions or certify runtime implementation. See [source reconciliation](../00-Project/Source-Register.md) and [decisions](../00-Project/Decision-Register.md).

## Production workflow
Only active Assets/Ashvault is runtime authority; legacy Docs retained for historical art references. Proposed folders within active source after approval: Art/Source (external art masters kept separately if large), Textures/Directional, Animated, Props, Weapons, UI, VFX, Environment; Resources retained until an ADR justifies migration; Audio/SFX, Music and Ambience; data/catalogues stable. Do not move/import assets in this documentation PR. Include Unity .meta on asset commits. Asset ID lower_snake_case, e.g. enemy_skeleton_reaver_walk, weapon_knight_oathbreaker_pickup, prop_fen_shroom, sfx_gate_bronze_open, ui_focus_rune, env_keep_sky. Stable ID independent of filename; use version in source art review, not runtime ID.

| Inventory | Baseline evidence | Production gap |
|---|---|---|
| Reaver | 768×1584, 8×11, 96×144 cells; eight actual views, derived poses | authored locomotion/attacks/death, pivot/UV review |
| 14 other archetypes incl bosses | 8×6 768×864 placeholder atlas each | pilot ranged then full directional state production |
| Decoration | twelve concepts, 4×3 sprite sheet; legacy crops 144×160; 4 animated strips 512×128 | alpha/anchor/occlusion validation, original theme kits |
| Decals | four blood/scorch/crack/rune transparent images | alpha and gore-option QA, pool budget |
| Weapons | existing two specs per hero; art names reused by variants | up to 72 exclusive designs, pickup/world/HUD/first-person frames |
| Level/environment | nine JSON maps, 27 animated patches | nine redesigned layouts, three sky/scenic kits, roof/windows/editor |
| Audio | 20 mono WAV placeholders, episode ambience | production SFX/music/ambience and rights |
| UI | basic IMGUI | type, crest, arrow/rune, text menu, transition art |
| Branding/reference | prototype overview, eight-view skeleton, Gothic sheet; Dreadkiln package referenced in prior discussion | source rights, source/master references, confirm brand |

### Import and acceptance
PNG RGBA transparent, no baked checkerboard, clean edges and padded atlas cells (proposed ≥2px extruded where appropriate). Preserve pixel grid and consistent scale; point filter, clamp for atlases, mipmaps off by default for sprite layers, platform compression selected after alpha/performance review. Direction top-origin row/Unity bottom-origin rect explicit. Pivot feet (bottom-centre based on approved ground line), consistent PPU and scale per actor, no crop changing anchor. Source master layered file + exported atlas + mapping manifest (direction/state/frame rect/duration/pivot/hit marker), validate dimensions, non-overlap, bounds, frame count and missing state. Asymmetric sprites not auto-mirrored unless artist approves. 
Environment tiles seamless, avoid blur, appropriate UV scale per wall/floor; material variants and sky geometry quality tiers; verify seams/openings and hitbox not derived from decoration. Non-colliding scenery by default; physical cover explicitly classified. Audio use lossless source masters and event table, import per DOC-11, compression and loop seams auditioned; fonts documented licence and glyph set. 
Production flow: brief/ID and requirements → thumbnail or sound sketch → approve art reference → source master/rights → export/import in feature branch → Editor validator and device preview → review screenshot/audio → catalogue reference and licence record → formal acceptance. Rights and review status are separate; no commercial release while provenance unknown. Art inventory update with path, author/source, licence, dimensions, import/profile, dependencies, milestone, review evidence. Existing supplied sheets inspected in earlier roadmap (not runtime proof); no assets modified or recopied here.

## Requirements and acceptance mapping
| Requirement ID | Classification | Milestone | Requirement | Verification / acceptance |
|---|---|---|---|---|
| AST-REQ-001 | Directed | P1–P4 | Validate direction/state mappings, alpha, pivots, bounded atlas frames and pixel import on target platforms. | Asset validator and actual Unity turntable. |
| AST-REQ-002 | Proposed | P0–P4 | Trace each production asset to stable ID/source/licence/review and platform import budget. | Asset and licensing inventories before merge/release. |

Traceability: [Requirements Traceability Matrix](../06-Quality-Assurance/Traceability-Matrix.md).

## Revision history
| Version | Date | Change | Approval |
|---|---|---|---|
| V1.0.0 | 2026-12-17 | Initial Ashvault documentation baseline; reviewed existing source and roadmap; no production changes | Pending |
| V1.0.0 | 2026-12-17 | Approval recorded; reviewed content retained; individual proposals and open decisions remain subject to separate approval | Approved — Christian Martin |
