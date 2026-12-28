# Modular environment asset production guide

**ENV-05 · V1.0.0 · Proposed / awaiting owner approval · 2026-12-28 · Owner role: Art Director / Asset Technical Artist**

Planning only; no production implementation or runtime acceptance. [Workstream index](README.md) · [Decisions](../../00-Project/Decision-Register.md) · [Roadmap](../../04-Production/Roadmap.md).

Authority: [Asset Production](../../03-Creative/Asset-Production.md), [Level Design](../Level-Design.md), [licensing](../../07-Publishing/Legal-Privacy-Licensing.md). Blender workflow optional, not a dependency for E2–E6; installed version, MCP availability/permissions and licences unverified. No connection to local Mac attempted.

1. Brief: scenario/map/sector ID, collision intent, shape/footprint, 3 m grid alignment and existing Unity scale (metres), roof/portal aperture specification, material IDs, art budget and rights source. E7 only after approved art and P2 geometry; no authored map overwrite.
2. Model: original modular wall/arch/pillar/window/door surround/stairs, separate scenic mesh vs explicit collider design. Fen roots, rocks and shrine modules; Astral arches/crystal structures. Modular snap pivots, apply transforms, outward normals, avoid nonmanifold unintended edges, consistent orientation; verify FBX axes by one-metre test cube. Do not infer gameplay collision from scenery.
3. UV/texture: consistent texel density, nonoverlapping bake islands where required; tiled materials use intentional repeat. Bake tangent normal and AO at approved scales, inspect seam padding, clean alpha; original source blend file and texture manifest.
4. Budget proposal for pilot, not final: simple props 100–500 tris, modular walls/arches 100–1500, hero landmark 1–5k, only retain LOD if measured benefit; pixel art may favour simplified silhouettes rather than high-detail meshes. Review DEC-010/016/025. Avoid unnecessary transparent overdraw and material slots; one to two shared materials where practical. Colliders simplified and tested separately.
5. Blender execution: authorised local workspace and disposable scene/backup, deterministic Python or MCP when available; do not allow remote open port or execute unreviewed scripts; verify generated script and provenance before applying. Record Blender version, script revision, file hashes, transforms, dimensions, triangle/vertex counts, UVs, warnings and screenshot. No additional external mesh generator/account without approval.
6. Export FBX (mesh/transform; applied scale), PNG maps, optional original .blend in designated source-art folder after size/LFS rules. Unity import root Assets/Ashvault only, meta files alongside assets, named prefab and documented materials; no automatic colliders on scenic meshes. Confirm import scale, snap edges, pivot, draw count, light/shadow, collision/LOS and build compatibility. Do not include Blender source in player build unless justified; no nested archive changes.
7. Acceptance: original/licensed asset, correct scale/pivot/orientation/UV/normals, preview at 426×240 and selected quality, collider/nav checks, file manifest, source/FBX/texture rights; two reusable kits accepted before nine-map expansion. No asset production or budget signoff implied.

## Revision history
| Version | Date | Change | Approval |
|---|---|---|---|
| V1.0.0 | 2026-12-28 | Initial environmental workstream proposal | Pending Christian Martin |
