# Narrative design
**SPEC-05 · V1.0.0 · Approved baseline · 2026-12-17 · owner Senior Game Designer · approved by Christian Martin (2026-12-17); individual design/implementation decisions remain pending**
AV-016 / GDD-REQ-004. The user requests unique class-specific quest context each scenario/level, motivation, discoveries, goal and outcome positive or negative. Shared physical maps; narrative does not imply branching missions or unimplemented events. 
## Content and schema
IDs classId/scenarioId/mapId/beatId (intro/ending), title/localisationKey/body/objective, optional asset, guaranteed discovery flag and outcomeTone. 8 classes ×3 scenarios ×3 levels =72 distinct intros, 24 endings; 96 core records plus 8 bios and 3 summaries proposed. 30–65 words each intro, 50–100 ending; first begins motive/goal, second guaranteed event/finding, third revelation and confrontation, ending shows consequence. Distinct voice, concise, no optional secret stated as found without flag. No mandatory slow typewriter, unlimited reading, explicit Continue, Skip/replay proposed. 
## Quest outline matrix (original proposals; not canon or authored final copy)
| Class | Cinder Keep: motive → outcome | Weeping Fen | Astral Citadel |
|---|---|---|---|
| Iron Knight | oath to lost guard → redemption with cost | rescue pilgrims → protect survivors | defend realm → oath renewed or lonely vigil |
| Wildranger | track missing scouts → find evidence | hunt corruption source → wilds regain hope | trace fallen star → choose knowledge over trophy |
| Arcanist | forbidden reliquary → truth burns a certainty | study rot → discovery demands restraint | uncover starless mystery → knowledge scars |
| Shadowblade | stolen relic contract → discover betrayal | trail a missing courier → abandon payment or duty | secret patron → reclaim agency |
| Dawn Cleric | purify desecration → save sanctity, mourn losses | heal ruined shrine → accept sacrifice | restore beacon → faith tested |
| Berserker | avenge kin → victory cannot undo loss | track ravager → learn mercy/restraint | face ancient foe → discover cost of rage |
| Thorn Druid | halt fire corrupting wilds → ashes feed renewal | heal fen → sacrifice restores balance | mend cosmic rupture → preserve cycle |
| Void Warlock | seek ember power → power exacts cost | bargain with decay → resist or be marked | seek forbidden void → triumph with burden |
These are conceptual arcs, not promise of choice branching, gameplay changes or specific hidden quest objects. 
Pilot Iron Knight/Cinder Keep:
1 Ashen Threshold — "I return to the keep beneath a broken banner. The order I served lies scattered, and the path beyond the gate has fallen silent. I will gather the three sigils, pass the ruined defences and learn what became of those who held this fortress."
2 The Iron Reliquary — "The outer gate lies open, but the keep offers no welcome. Within its reliquary I seek the meaning of the seals and the source of the corruption that binds these halls. I must reach the deeper passage and endure what guards it."
3 Throne of the Ember King — "The final gate stands before me. Whatever turned this fortress against its own people remains beyond it. I carry the oath of those who never made it this far; the keeper must fall before I can leave these ruins behind."
Ending after verified boss and exit — "The throne is silent. I have kept my oath, though victory has not brought back the fallen. The sigils no longer bar the way, and I leave the keep carrying their memory rather than its crown. Perhaps an oath is fulfilled not by what we recover, but by what we choose to protect next."
Text proposed, review against actual map and approved lore. No story claims of finding optional objects.
## Integration and acceptance
Run context carries stable selected class/scenario/map; resolve intro before enable input, acknowledged flags saved per entry, death/retry never advances, final exit resolves ending once, next adventure DEC-004. Missing entry safe objective fallback + diagnostic but fails coverage. Validate 96 required keys (if roster retained), duplicates, valid IDs, word/readability, flag references, required content and safe fallback; full pilot with controller, skip/replay/interrupt save, all 24 routes before release. Story endings don't alter reward by undisclosed rules. Reuse DOC-09/10 visual and reduced motion. Full final authored narrative deferred to approved P4 content, not fabricated as baseline.
