# Weapon design bible
**SPEC-02 · V1.0.0 · Approved baseline · 2026-12-17 · owner Senior Game Designer · approved by Christian Martin (2026-12-17); individual design/implementation decisions remain pending**
Authority [GDD](../01-Design/GDD.md), [balance](../01-Design/Game-Balance.md), [progression](../01-Design/Progression.md); GDD-REQ-001/003; AV-017A–D.
### Source values (not production approved)
Each cell shows name; damage/cooldown seconds; ammo capacity at spawn (−1 unlimited in source); range metres.
| Class | Starter | Secondary |
|---|---|---|
| Knight | Oathbreaker Sword 42/.44; −1; 3.2 | Warhammer 86/.80; −1; 3.1 |
| Ranger | Hunter Crossbow 29/.36; 85; 30 | Storm Repeater 18/.12; 210; 34 |
| Arcanist | Runewand 23/.32; −1; 30 | Ember Sceptre 46/.60; 65; 30 |
| Shadowblade | Dual Fangs 19/.19; −1; 2.4 | Venom Throwers 27/.18; 135; 25 |
| Cleric | Dawnmace 37/.48; −1; 3.2 | Judgement Orb 45/.62; 80; 28 |
| Berserker | Rage Cleaver 54/.63; −1; 3.4 | Siege Axe 103/.90; −1; 3.7 |
| Druid | Thorn Staff 22/.31; −1; 27 | Wild Bloom 36/.45; 80; 28 |
| Warlock | Hex Grimoire 26/.37; −1; 29 | Soul Nova 52/.65; 85; 30 |
Prototype only supports primary/secondary, no full inventory. Ranger has finite starter so ensure guaranteed fallback/resource supply.
### Proposed design space, not approved names or mechanics
Slots 1 starter; 2–3 early alternatives, 4–6 mid specialised, 7–9 late options (maximum, not mandatory). Each class has distinct mechanically differentiated concepts:
| Class | Proposed arsenal roles beyond existing pair (up to seven additional) |
|---|---|
| Knight | reach spear; shield bash tool; armoured-target pick; short cleave greatsword; throwing axe; radiant lance; late heavy relic |
| Ranger | rapid bow; piercing longbow; snare bolt; scattered shot; armour bolt; elemental bolt; heavy precision crossbow |
| Arcanist | frost ray; lightning arc; force burst; piercing lance; ward breaker; chained orb; late meteor catalyst |
| Shadowblade | long dagger; bleed-free quick strike variant; smoke-themed projectile; precision dart; fan knives; piercing blade; late shadow chakram |
| Cleric | radiant staff; seal-breaker; sacred spear; crowd pulse; single-target holy bolt; guard hammer; late relic beam |
| Berserker | fast hatchet; reach poleaxe; cleave; throwing hammer; stagger maul; armour splitter; late inferno axe |
| Druid | thorn whip; seed volley; sap bolt; root snare; spore cloud; briar lance; late ancient bloom |
| Warlock | curse needle; draining tether; void shard; echo burst; rift lance; shadow fan; late abyss seal |
Every idea a proposal; no new status/active skills accepted. Choose only within class identity and production budget. Pilot Knight and Arcanist recommended (melee vs ranged), each starter + existing upgraded + one new approved candidate. 
### Data and discovery
Stable weaponId/classId; display and asset IDs, attack executor (melee/projectile/AOE), damage/cooldown/range/speed/radius, explicit ammo model and cap/cost, affinity/profile, tier, telegraph/animation/audio/pickup, unlock conditions. Immutable definition separate from run amounts. Exactly one starter owned; reject wrong-class ownership, unknown ID, duplicate grant. Pickup anchorId, mapId/classId/weaponId/tier, position, required sigil/optional secret flag, intentional guarantee vs optional; class-specific physical locations and distinct placement sets, not just same mesh recolour. Class-gated pickups never required for universal exit. Author tier availability per scenario: at least one viable early option and capstone before final boss if chosen; avoid lock behind boss itself. 
Max eight found/hero × 8 heroes × 3 scenarios = 192 primary placements if all eight offered per scenario (additional ammo/alternate placements not counted). Validate every agreed anchor reachable by owning class, floor/headroom/hazards, no duplicate keys or cross-class spawns; all classes get comparable viable paths, not identical. Save uses IDs, collected pickups in approved checkpoint semantics, no farming on restart. 
### Balance and acceptance
Formula authority Game Balance. For each item compare damage/cooldown, resource cost, range/accuracy, enemy affinity (e.g. fast swarm vs slow tank; no arbitrary immunity), projectile LOS and AOE. Higher tiers offer stronger general options but early weapons remain effective in at least one niche, finite resources and encounter safety matter. Exact resistance matrix, power limits, caps and slot count DEC-006/011. Make every weapon visually/audibly distinct and test switching via keyboard/controller/touch and HUD. Full roster only after pilot gate; no exact final 72 obligation. Test class ownership, finite ammo bounds, wrong pickup, duplicate events, retry/load, all tier/anchor routes and full pilot playthrough.
