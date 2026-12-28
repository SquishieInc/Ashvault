# Source and reconciliation register
**V1.0.0 · 2026-12-17 · Approved baseline · approved by Christian Martin (2026-12-17); individual design/implementation decisions remain pending**

## Evidence
- [Main baseline](https://github.com/SquishieInc/Ashvault/commit/b57c373272e696ab23e57eecf9b1b7f13e93073b); [merged PR #1](https://github.com/SquishieInc/Ashvault/pull/1). Repository tree reviewed at pinned commit: 582 entries, not truncated; root Unity project active. 10 legacy Markdown documents in nested Docs plus nested README; root README and audit. Source checks exist and PR merged; no Unity run in this initialisation. GitHub connector inspected actual files, including GameTypes/AshPlayer/AshGame/EnemyCatalog/EnemyAI/Projectile, PlayerInput, directional animator and material cache, workflow/checker, all nine active map JSONs and version/manifest.
- [Root README](../../README.md), [technical audit](../../TECHNICAL_AUDIT_2026-11-23.md), [pipeline](../../.github/workflows/ashvault-source-checks.yml), [source checker](../../Tools/check_unity_project.py).
- Legacy [game design](../../Ashvault/Docs/GAME_DESIGN.md), [map guide](../../Ashvault/Docs/CAMPAIGN_MAPS.md), [enemy roster](../../Ashvault/Docs/ENEMY_ROSTER.md), [architecture](../../Ashvault/Docs/TECHNICAL_ARCHITECTURE.md), [v4 guide](../../Ashvault/Docs/V4_ANIMATIONS_AUDIO_SECTOR_EDITOR.md), [visuals](../../Ashvault/Docs/VISUAL_SECTORS_LIGHTING.md), [QA report](../../Ashvault/Docs/QA_REPORT.md), [v3 QA](../../Ashvault/Docs/QA_VISUAL_EXPANSION_v3.md), [v4 static QA](../../Ashvault/Docs/QA_v4_static_checks.md), [GitHub setup](../../Ashvault/Docs/GITHUB_SETUP.md), [nested README](../../Ashvault/README.md). All preserved in place; no migration or deletion.
- Prior [Development Roadmap Page](https://chatgpt.com/space/page_9cf29d55ac00819183147c1a637be789) reviewed current content, source guide Ashvault_v4_Implementation_Guide.md read directly in user's saved files. Earlier roadmap inspection of Ashvault Complete Prototype Overview.png (aspirational poster); Eight-View Pixel Skeleton Warrior Sprite Sheet.png (turnaround, one pose/direction); Gothic Fantasy Pixel Art Sprite Sheet.png (12 props, single poses). These supplied references were not re-inspected as raw image bytes in D0; existing source equivalents [Reaver preview](../../Ashvault/Docs/skeleton_reaver_animation_preview.png), [Reaver turnaround](../../Ashvault/Docs/skeleton_reaver_eight_view_source.jpg), [decor source](../../Ashvault/Docs/decorations_source_sheet.png) listed; rights/asset quality TBC. No private attachment links exposed in public repository.
- Prior Create Fantasy Doom Clone discussion: original fantasy FPS, 3D maps/2D sprites, classes, secrets/key/class routes, premium no IAP/ads, Windows/macOS/Steam/iOS. User observed missing camera/listener on first test, destroyed Material on subsequent selection and horizontal walking sprite; no evidence that fixes passed Unity. Nov 24 added UI/controller/transitions, personalised stories, up to 9 weapons, themed level layout/windows/sky. December Games Banding discussion establishes intended distinct Dreadkiln branding; confirm exact legal/publisher use.
- Public market/store/legal sources in DOC-03/18/19, retrieve dates 2026-12-17. Store snapshots not commercial outcomes.

## Conflict resolution (not source changes)
| Topic | Earlier description | Latest evidence / resolution |
|---|---|---|
| Unity version | 6000.6.10f1 legacy design target | root ProjectVersion 6000.6.7f1; retain until tested upgrade |
| Root/nested | duplicate assets and old setup instructions | root authoritative; nested archive not compiled, preserve all existing files |
| Stabilisation branch | old roadmap says inspect branch before merge | main includes PR #1; source confirms camera/listener handoff and cache stale entry checks; runtime P0 pending |
| Sprite orientation | source fix reported | active animator uses top-first rect mapping, 8×6/8×11, centre pivot; no actual walking fix verified; inspect art cell orientation/pivot too |
| Secrets | v3 3/map | v4 guide fourth segment → target 4/map; physical/runtime validation pending |
| Weapons | two specs per class and one secondary cache | code confirms; future up to 9, no accepted final catalogue |
| Campaign | advances after third map to next episode and carries state | personal scenario endings requested; DEC-004 resolves cross-scenario continuation/reset |
| Difficulty | concept mentions options | source phase/class menu no difficulty system proven; DEC-011 |
| Input | keyboard/mouse and mobile prototype buttons | PlayerInput direct device polling; gamepad action maps/menu support unimplemented target |
| Geometry | poster implies complete advanced sectors | hybrid polygons with cell cutouts, not unrestricted full sector engine; real openings/sky proposed |
| Audio/decals | v4 placeholders | verify actual runtime, legal evidence and production mix |
| Damage | radial overlap applies 65% damage with dedup, no per-target obstruction check in Projectile.cs | P1 test and proposed LOS policy, not source fix claim |
| Source checks | legacy says 72 routes connected | topology only, secrets assumed discoverable; no collision/render proof |
New Documentation/ is proposed future authoritative specification after owner approval; historical Docs preserved and referenced. No legacy docs silently superseded or removed.

## Environmental source reconciliation (2026-12-28)
See [E0 audit](../09-Specialist/Environment/E0-Repository-Audit.md) at main fb4d624; [P1A draft PR #4](https://github.com/SquishieInc/Ashvault/pull/4) separate. Root URP 17.6.0 quality overrides assign 3D PC/Mobile renderers despite global pipeline null; PC SSAO active, Mobile feature list empty. Runtime-created geometry, existing ARGB32 retro RT, distance fog, dynamic lights and decals are source-confirmed, no output or device performance proved. Unity 6.6 official comparison linked in ENV-00. No additional production source approval or alternative scenarios.
