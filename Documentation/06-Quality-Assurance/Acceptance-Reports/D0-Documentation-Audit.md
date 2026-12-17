# D0 — Documentation Initialisation Review

**2026-12-17 · V1.0.0 · Approved · Owner: QA/Production Manager · Approval: Christian Martin, 2026-12-17**

## Scope and baseline
Repository SquishieInc/Ashvault, target main, pinned pre-documentation commit b57c373272e696ab23e57eecf9b1b7f13e93073b. Reviewed active code/manifest and all nine map JSONs, legacy design/audit/QA documents, v4 guide, current Space roadmap and prior project/brand discussion. Public market, platform and privacy sources registered with dates. Historical assets and docs remain in place. This report validates documentation **structure and arithmetic**; not Unity compile or production gameplay acceptance.

| Check | Result |
|---|---|
| All 20 core DOC-01 through DOC-20 in requested folders, V1.0.0 formally approved | PASS (20/20) |
| Core metadata fields and revision history | PASS (20/20) |
| Unique requirement IDs and register/test mappings | PASS (57/57; 0 missing) |
| Relative links in new documentation, including references to existing tree | PASS (see audit method; no unresolved targets) |
| Legacy preservation | PASS: reviewed candidate verified 54 new Markdown files only; original 542 blobs unchanged. |
| Specialist scope | PASS: combat, weapons, bestiary, level, narrative, world/lore; no irrelevant specs |
| Dependencies | PASS review: D0→P0→P1A→P1B→P2A→P2B→P3A/B→P4A/B; cross-references may be circular reading links, not phase cycles |
| Existing vs proposed | Reviewed, explicit statuses and conflicts in Source Register; 18 decisions registered incl 2 retained baseline/user directions, 14 open, 1 deferred and DEC-018 formally approved; two retained baseline/user directions |
| Source route check | PASS static: 9/9 JSONs, 72/72 routes with secrets eligible, 72/72 without secret tiles |
| Licensing/legal/rating | OPEN — actual clearance, SDK review and rating not performed |
| Market research | Public snapshots sourced; iOS audience/prices/demographics/revenue not verified; open research gate |
| Unity compilation/PlayMode/physical devices | NOT RUN; P0 and later gates |
| Formal approval | PASS — explicit documentation approval only; no production implementation or runtime acceptance |

## Independent static map check
Read all nine active JSONs from pinned tree; independent four-neighbour traversal repeatedly collects accessible Bronze/Azure/Crimson then revisits unlocked gates; requires correct class gate and all three keys plus exit. Tested each of 8 class IDs against 9 maps, with secret tile s both passable and blocked, 72 of 72 each. Actual geometry/height, switch events, polygon/wall segment crossings, enemies, boss locks, collider and runtime are not simulated. Recount: 27 sigil markers, 72 class drops, 135 enemy anchors (incl three finale bosses as documented), 27 grid secrets + 9 wall segments, 18 polygons, 9 stairs, 27 switches, 27 animated surfaces. This does not execute repository CI or original Python checker. P0 must run actual validators.

## Arithmetic and boundaries
| Expression / input | Independently computed result |
|---|---|
| 8×3×3 intro + 8×3 endings | 72 + 24 = 96 records |
| 8×9 weapons, subtract 8 starters | 72 max; 64 nonstarters |
| 8×3×8 max primary finds | 192 placements, not extra ammo/alternate anchors |
| 8×9 maps | 72 static route cases |
| Sword 42/.44; Hammer 86/.80 | 95.45 and 107.50 ideal DPS |
| 85 HP target; sword vs hammer | 3 vs 1 hits (2×42 = 84) |
| Crossbow 29/.36; Repeater 18/.12 | 80.56 and 150 DPS |
| Berserker 170 max HP: 85 vs 84 | exactly half neutral, below half boosted; 54×1.30 rounded 70 |
| Knight incoming 20×.85 | 17 |
| Cleric 123+9, cap 125 | 125 |
| Proposed affinity 40×.5 / 40×1.5 | 20 / 60 |
| Volume 20 log10(.5) | −6.02 dB; 0 mute special case |
| 60/30 fps frame interval | 16.67 / 33.33ms |
| sRGB WCAG contrast bone on coal, gold on coal, disabled on coal | 11.09:1, 12.20:1, 7.11:1; final backgrounds still require tests |
| hypothetical £10×1000×.95×.70 | £6,650 before costs/tax, not forecast |
Other boundary cases specified for zero cooldown/cost rejection, immunity flag and midpoint-even damage tests, finite caps, duplicate transactions, future schema, negative/invalid data, room traversal and story flags; runtime code and final formulas not accepted. No broad probabilistic or economy calculations required.

## Audit method
Generated list of authoritative paths/metadata, scanned new Markdown relative file links against proposed tree + existing Git tree, checked uniqueness of requirement IDs and matching RTM/test register references, reviewed conflicts and phase dependencies. Relative file targets checked; external source availability only checked during research, no external availability guarantee. No final content assets or scene plans created. Existing root/nested docs kept in place; no migration. This is not exhaustive code analysis or visual validation; prior image inspection came via historical roadmap, not fresh raw image processing. 
## Recommendations and remaining gates
DEC-018 governance accepted. Resolve near-term DEC-003/004/005/006/007/008/010/011 before affected implementation; D0 acceptance is separate. P0: open actual root Prototype scene at Unity 6000.6.7f1, run source/project + Editor validators, reproduce and confirm camera/listener/material lifetime, Reaver upright all angles, 10 transitions and one complete map; record actual commit/Unity/OS/Console, screenshots and test evidence. No new production systems until P0 accepted.
## Formal acceptance record
**D0: ACCEPTED — 17 December 2026.** Christian Martin stated: “I have reviewed and approved the documents”. Approval applies to the full V1.0.0 suite at reviewed commit [65796db](https://github.com/SquishieInc/Ashvault/commit/65796db29f8488c2fe3b0488ce302a30e1dc48c5), including 20 core documents and supporting/specialist specifications. No individual unapproved design choice is deemed accepted; no Unity tests, device tests, licences or production implementation have been approved. The approved documentation candidate is pinned in Git history; subsequent metadata updates record the owner's decision. **Next milestone P0** — scoped plan and actual runtime verification; no feature expansion.
