# Environmental material library specification

**ENV-04 · V1.0.0 · Proposed / awaiting owner approval · 2026-12-28 · Owner role: Technical Artist**

Planning only; no production implementation or runtime acceptance. [Workstream index](README.md) · [Decisions](../../00-Project/Decision-Register.md) · [Roadmap](../../04-Production/Roadmap.md).

Authority: [DOC-13](../../03-Creative/Asset-Production.md), [DOC-08](../../03-Creative/Art-Direction.md). Proposed authoring taxonomy: MAT_ENV_<scenario>_<surface>_<variant>, TEX_ENV_<scenario>_<surface>_<channel>; BASE (sRGB), NRM (Unity normal import), AO and roughness/metallic (linear), EM (mask linear or colour sRGB as appropriate). Use packed channels only after checking exact URP Lit shader inputs; smoothness = 1−roughness. Maintain a manifest of material ID, UV density, original source, licence, colour space, channel packing, tiling, shader variant, normal strength, alpha mode, quality fallback and Unity import flags. Existing paths and textures remain authoritative until migration approved.

| Material family | Candidate layers / variation | Fallback |
|---|---|---|
| Cinder masonry, floor, ceiling | Coarse irregular brick; dry/burnt/damp variants; cracks + AO and subtle low-frequency normal | Existing wall_bricks/floor_tiles/ceiling_tiles tinted |
| Cinder timber & iron | Grain, banding, oxidised matte/metallic accent, carved door glyph | Painted specular, existing door_runes |
| Fen soil/roots/moss | Vertex blend or authored patches, broad colour noise, wetness mask | UV tiles and sprites |
| Fen water | Scrolling texture baseline, fresnel and optional caustic/probe | Static/moving existing env_mire texture, no reflection |
| Astral stone/crystal | Angular pattern, selective emissive rune and tinted reflection | Existing crystal strip / painted glow |
| Lava/aether | Existing scrolling liquid, restrained emission and colour variation | Static texture / off bloom |
| Props and enemy sprites | Retain alpha clip, directional frame alignment, existing tint and point filter; material adapters only if approved | Original VisualFactory path |

Proposed pilot: one wall, floor, timber/iron prop, Fen wet stone/water and Astral crystal/rune sample each. 128–512 tile starting candidates; no blanket resolution increase, cross-check DOC-07 2048 atlas cap and ≤128 MiB mobile textures (proposed). UV texel density and repeats measured before atlas packing. Verify tile seams, normal orientation, compression/alpha clipping on Metal and desktop, no overbright highlights or dark silhouettes. Runtime-generated geometry needs tangents for conventional normal maps; validate before enabling. Material cache keys include profile and texture/channel variants; share immutable materials, per-instance property overrides only if batching measured; dispose runtime clones and generated sprites. Keep existing impact decal ownership and resource paths. Record source files and original textures; no asset generated or imported in E0/E1.

## Revision history
| Version | Date | Change | Approval |
|---|---|---|---|
| V1.0.0 | 2026-12-28 | Initial environmental workstream proposal | Pending Christian Martin |
