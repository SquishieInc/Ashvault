# P1A — Combat, directional animation and gate pilot

**Plan:** P1A · V1.0.0 · In Review · 2026-12-23 · Owner: Technical Architect / Senior Game Designer / QA Lead.  
**Authorisation:** Christian Martin confirmed P1A first with source balance/architecture unchanged; DEC-019. P0 owner-accepted conditionally; EX-P0-001 remains due for review before P1 acceptance. P1B not authorised.  
**Starting reference:** [conditionally accepted P0 source merge](https://github.com/SquishieInc/Ashvault/commit/fb4d624c6af3b68bc2fd48eeb9bccce3ae6b1795), source candidate [26720da](https://github.com/SquishieInc/Ashvault/commit/26720da869c4275b3676644594a9654d8d435d68). Root project only; Unity 6000.6.7f1.

## Authority and constraints

[DOC-02](../01-Design/GDD.md), [DOC-04](../02-Technical/TDD.md), [DOC-08](../03-Creative/Art-Direction.md), [DOC-10](../03-Creative/Motion-Design.md), [DOC-14](../04-Production/Roadmap.md), [DOC-15](../04-Production/Milestone-Planning-Acceptance.md), [DOC-16](../06-Quality-Assurance/QA-Strategy.md), [DOC-17](../00-Project/Decision-Register.md), [Combat](../09-Specialist/Combat-Design.md) and [Bestiary](../09-Specialist/Enemy-Bestiary.md), V1.0.0. AV-003/004/005/006/007. No new packages, assembly migration, catalogue/stats, maps, input, weapons, saves, campaign policy, menus, story, sector schema, art or audio assets. Existing Reaver 8×11 and Hex Cultist 8×6 prototype atlases used; no new artwork or production art acceptance inferred. DEC-003–016 remain open; defer DEC-017 cleanup. Changes to existing attack eligibility and gate collision implement directed GDD-REQ-005/GDD-REQ-002 without numerical balance changes. Walls block splash (existing Combat recommendation reconciled with directed obstruction); no stun rule, friendly fire, new damage coefficients or rebalancing introduced.

## Sequential slices
| Slice | Deliverable | Dependencies |
|---|---|---|
| P1A.1 | Pure clock, atlas frame/direction and gate eligibility helpers in existing runtime assembly, shared by existing components | P0, DEC-019 |
| P1A.2 | Reaver melee / Hex Cultist ranged pilot: authoritative scheduled impact, one resolution, actor/world validity, live LOS and range, attack visual timeline, dead/pause cancellation and obstruction | P1A.1 |
| P1A.3 | Bronze rise, Azure split, Crimson slide, exit/class doors and secret walls: stationary collider until motion ends, map/nav release with collider; switches use same eligibility authority | P1A.1 |
| P1A.4 | Cumulative P0 source regression including pinned historical fingerprints, dedicated P1A source and Editor-only regression, manual two-enemy pilot and gates, evidence | P1A.2/3 |
| P1A.5 | Owner review, acceptance evidence and regression; no P1B implementation without separate decisions and scope approval | P1A.4 |

## Design and implementation contracts

- Eight directions retain front, front-right, right, rear-right, back, rear-left, left, front-left; use existing nearest 45° bin and centre pivot. Atlas cell 96×144, bottom-origin rect (96d, 144(rows−1−r), 96, 144); 88+48=136 pilot cells. Visual strike remains at actual resolution even under long frame; Reaver windup until impact−.09s, strike until actual impact+.04s, recovery until actual impact+.18s. Legacy atlas attack row through actual impact+.12s; legacy rows cannot represent separate windup/recovery. Preserve existing death stages, walking and hurt pose for non-attacking actors; red tint during active strike, death overrides and cancels. No damage from presentation.
- Normal impact delay .20s; boss .34s. One pending clock per enemy; duplicate scheduling rejected; capture current player/world at start, validate at consumption, no dead/stale or paused impact. Check current distance against catalogue range (+.2m melee tolerance retained) and physical LOS; ranged retains aimed-at-start direction (dodge available), but a blocked attack cannot launch a projectile. Charge contact requires current LOS. Already-launched projectiles remain physical until collision/range/session end; pending boss ground burst cancels on source death. Splash retains .65 multiplier and distinct enemy deduplication, ray from struck side to target, no through-wall damage. Ray/sweep behaviour must be proven in Unity; no new numerical coefficients besides small collision query surface offset.
- Gate masks 1 bronze, 2 azure, 4 crimson; B/A/C matching bit, Z mask 7, 1–8 exact class. Shared eligibility for direct use and switch. 1.05s existing smoothstep; original root collider remains stationary and enabled until completion; visuals move independently; navigation cell unseals with collider disable. Secret wall keeps .9s animation and discovery counter, with stationary collision. Repeat use never resets motion or replays opening. Paused time freezes gate and attacks. Keep existing audio, switch feedback and visuals.
- Maintain original map JSON, class/enemy catalogues, scene, packages/configuration and nested historical project unchanged. Preserve P0 baseline JSON; for intentionally changed runtime files archive their exact P0 source copies outside Assets with original SHA256, verify original and current fingerprints as separate checks; no old accepted source test removed. Existing P0 smoke retained byte-identical. This is a controlled baseline evolution rather than silent renumbering/rebaselining.

## Acceptance and traceability
| Test | Requirement | Criterion/evidence |
|---|---|---|
| P1A-SRC-01 | QA-REQ-002, PROD-REQ-002, TDD-REQ-001 | Original source audit passes; unchanged 9 maps, 72 routes, 135 spawns; P0 six methods, 144 secret-blocked/open route cases, 72 anchors, 18 polygons and 3 finales; original plus candidate hashes verified; no unrelated changes |
| P1A-SRC-02 | ART-REQ-001, MOT-REQ-002, GDD-REQ-002/005 | Independent reference checks: 136 atlas cells, 32 direction samples, 768 gate cases; clock, strike and collision release source wiring inspected; source only |
| P1A-UNI-01 | GDD-REQ-005, MOT-REQ-002 | Existing P0 smoke plus new Editor-only pilot: actual rule helper checks, Reaver in-range attack damage once, pause freezes pending impact, retreat and death cancel damage, Cultist cover prevents launch, clear launch one bolt; no console warnings/errors |
| P1A-UNI-02 | GDD-REQ-002, AUD-REQ-001 | Actual B/A/C switch rejects without sigil, accepts matching sigil, motion blocked and nav closed at partial, paused motion unchanged, collider and nav release once at complete. Verify direct use, class/exit locks and secrets physically, no bypass or duplicate cue |
| P1A-UNI-03 | ART-REQ-001, MOT-REQ-002 | Reaver and Cultist all eight views, stable upright orientation, correct rows, attack frame on authoritative impact including boss legacy .34s cue; hurt/death priority. Record frame captures/video and no pink materials; legacy atlas limits declared |
| P1A-UNI-04 | GDD-REQ-005 | Manual actual encounter with walls/retreat, ranged dodge, swept collision/max range, blast clear vs blocked (including multi-collider), charge once, boss death cancels pending ground burst; no damage/projection from stale map after restart |
| P1A-UNI-05 | GDD-REQ-002, PROD-REQ-002, QA-REQ-002 | Physical E01_L01 playthrough and existing P0 baseline acceptance runbook; all classes and episodes smoke; EX-P0-001 P0-UNI-01–06 reviewed before accepting P1 |
| P1A-GATE-01 | QA-REQ-001/002, PROD-REQ-001/002, GOV-REQ-001 | P1A test evidence complete, defects reviewed, owner specifically accepts candidate SHA; P1B decisions separate |

## Evidence and approval
[Local runbook](../06-Quality-Assurance/Test-Evidence/P1A/Local-Unity-Checklist.md) · [Acceptance report](../06-Quality-Assurance/Acceptance-Reports/P1A-Pilot-Report.md). Source proof is not Unity compiler, physics, art or gameplay proof. Owner accepted P0 exception only, not P1A. All local checks must be recorded (PASS/FAIL/BLOCKED/NOT RUN); stop on any blocker including inherited P0. 
