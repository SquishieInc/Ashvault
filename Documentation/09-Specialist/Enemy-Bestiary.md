# Enemy and bestiary design
**SPEC-03 · V1.0.0 · Approved baseline · 2026-12-17 · Designer · approved by Christian Martin (2026-12-17); individual design/implementation decisions remain pending**
[Source roster](../../Ashvault/Docs/ENEMY_ROSTER.md) and active EnemyCatalog.cs. Values are first-pass source baseline, not accepted balancing; 15 total includes 3 bosses. Use stable enum IDs; display strings may change only with approval.
| ID / display | HP / speed | Damage / cooldown | Role |
|---|---|---|---|
| SkeletonReaver / Crypt Reaver | 85 / 3.25 | 13 / 1.25 | melee grunt |
| BoneRunner / Bone Runner | 57 / 5.3 | 9 / .82 | skirmisher |
| HexCultist / Hex Cultist | 70 / 2.6 | 12 / 1.72 | ranged |
| IronWarden / Iron Warden | 220 / 2.1 | 26 / 3.1 | charge brute |
| GraveHound / Grave Hound | 76 / 5.6 | 12 / .95 | skirmisher |
| FenWisp / Fen Wisp | 60 / 3.9 | 9 / 2.2 | hovering volley |
| PlagueShaman / Plague Shaman | 110 / 2.0 | 10 / 2.6 | summoner |
| MossGolem / Moss Golem | 270 / 1.8 | 32 / 3.3 | charge brute |
| VoidStalker / Void Stalker | 105 / 5.0 | 18 / 1.05 | skirmisher |
| AstralAdept / Astral Adept | 96 / 2.9 | 12 / 2.2 | ranged fan |
| StarSentinel / Star Sentinel | 320 / 2.0 | 34 / 3.5 | brute |
| RiftSummoner / Rift Summoner | 145 / 2.4 | 17 / 2.3 | summoned stalkers |
| EmberLord / The Ember King | 850 / 2.55 | 25 / 2.15 | Cinder finale |
| FenMatriarch / Mother of the Mire | 1050 / 2.25 | 27 / 2.3 | Fen finale |
| AstralLich / The Starless Lich | 1250 / 3.0 | 31 / 1.85 | astral finale |
## Behaviour and tuning
Legacy 135 authored anchors inclusive of three boss spawns per roster doc, actual source validation required. Perception distance+raycast, memory 9s ordinary/25s boss, sound alert radius 20 prototype, patrol/guard/ambush; no omniscient pursuit. Repath with door/polygon state, keep enemy radius/headroom; ranged retreat/strafe cannot clip, hover cosmetic not true flight. Use shared data + attack timing in Combat Design. Boss phase baseline source cooldown modifiers .82/.65, legacy thresholds around 66/34% and spawn/hazard patterns; verify exact implementation threshold and phase jump before formal tuning. Proposed unique tells/art and distinct theme-specific mechanics only after pilot; add limits, no dead boss adds, actual exit check and clear phase transitions. Do not promise teleport/revival merely from poster.
## Asset contract
Reaver atlas 8×11 96×144 cells source; 14 legacy 8×6. Direction front, front-right, right, rear-right, rear, rear-left, left, front-left; top-origin rows converted to bottom-origin UV. Reaver idle/walk A/B/windup/strike/recover/hurt/death start/fall/collapse/corpse. Source uses centre pivot; proposed stable feet pivot and authored additional walk frames. Avoid flipping asymmetric shield/weapon. Reaver first; Hex Cultist ranged pilot; then rest of roster, boss bespoke longer .34s strike visual. Each enemy accept all angles at different camera heights, upright and readable, foot grounding, no clipping, health/tell/cooldown/death, LOS/path and audio cues. Asset IDs and rights from DOC-13/19. 
Map roles per Level Design; affinity/resistance and exact difficulty TBD DEC-006/011; do not infer final damage/HP from poster.
