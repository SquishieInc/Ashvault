# UI/UX Design Document

| Field | Value |
|---|---|
| Document ID | DOC-09 |
| Document title | UI/UX Design Document |
| Project | Ashvault |
| Studio | SquishieInc (repository/development identity); Dreadkiln Games intended public brand, DEC-003 pending |
| Version | V1.0.0 |
| Status | Approved |
| Created | 2026-12-17 |
| Last reviewed | 2026-12-17 |
| Owner | Senior Game Designer |
| Approval | Formally approved — Christian Martin, 2026-12-17 (D0 documentation baseline only) |
| Dependencies | [DOC-02](../01-Design/GDD.md) V1.0.0 Approved; [DOC-06](../02-Technical/Save-Persistence.md) V1.0.0 Approved; [DOC-08](Art-Direction.md) V1.0.0 Approved; [DOC-10](Motion-Design.md) V1.0.0 Approved; [DOC-12](Accessibility.md) V1.0.0 Approved |
| Applicable milestones | P0–P4 |

> Approved V1.0.0 documentation baseline. Directed = explicit user instruction; Baseline = source-confirmed or documented prototype, not runtime acceptance; Proposed = recommendation requiring separate approval. Document approval does not approve unresolved decisions or certify runtime implementation. See [source reconciliation](../00-Project/Source-Register.md) and [decisions](../00-Project/Decision-Register.md).

## Flow and input
Existing RetroScreen IMGUI uses basic buttons; source has ClassSelect and episode selection, not the following complete flow. User requires animated highlighted text-only menus and controller compatibility. Proposed flow (DEC-004/005/007): Main → New Game → Class → Scenario → Difficulty → confirm → cover/load → story → gameplay. Continue only with compatible checkpoint; no-saves/loading/corrupt case visible. Return from any submenu restores focus/selection. Desktop Quit only; iOS no forced exit.

| Screen | Content and states | Interaction/acceptance |
|---|---|---|
| Main | Title, Continue, New Game, Options, Credits, Quit desktop; disabled reason | first eligible/remembered focus, one Submit; Continue error path |
| Class | eight names, HP/speed/perk summary, starter preview, selected details | D-pad/stick/list, Back retains selection; accessible description |
| Scenario | 3 thematic cards/text, description, availability and lock reason if approved | same focus model; do not imply unlock design confirmed |
| Difficulty | approved labels, plain descriptions, confirm/start | no hidden difficulty scaling; back stays on selection |
| Loading/story | chapter/class crest, objective, text, Continue/Skip if approved | unlimited reading time; gameplay disabled, accessible pagination |
| Gameplay HUD | health, equipped weapon/ammo (infinite symbol plus readable text), three sigil icons/labels, crosshair, objective and message; boss HP when present | high contrast, no overlap at safe areas; no HUD animation delays damage feedback |
| Pause | Resume, options, restart, return (confirm); optional journal | unscaled time, rebind focus/input; no fire behind menu |
| Defeat | You have fallen, Retry level/checkpoint, Main Menu | fresh submit; never automatically consume buffered attack |
| Results/ending | kills, secrets, scenario outcome/next action | exact authoritative result, ending once, no forced negative gameplay outcome |
| Settings | Master/music/SFX, gore, sensitivity/invert, reduced motion, controls, quality; other approved options | live preview without irreversible loss, persist separately, confirm reset |
| Recovery | incompatible/corrupt save, missing level, retry/back | preserve data, explicit action, never dead end |
| Credits | ownership and licensed attributions, version, privacy/support links | readable scroll and Back |

### Layout guide (wireframes; not final art)
Desktop landscape: title at upper-left/centre; vertically aligned list at left with wide invisible raycast targets, context/illustration in right panel. Controller focus rune to left; pointer hover and focus share a selected model. On tablet/phone landscape, single-column menu or proportionate split, safe area margins, touch targets at least 44×44 logical points proposed; HUD health bottom-left, weapon/ammo bottom-right, sigils top-left, objective upper centre, boss bar top centre; keep thumb controls away from hints. Gameplay touch left movement, right drag aim, contextual fire/interact/swap/pause controls; customise position/scale proposal. Avoid blocking sight centre or relying on hover.

### Input and focus contract
Proposed uGUI with one EventSystem and InputSystemUIInputModule, text labels on transparent hit areas, explicit navigation. UI Navigate (D-pad/stick/keyboard arrows), Submit (south button/Enter), Cancel (east/Escape), Point/Click; Pause Start/Menu. Gameplay separate actions Move, Look, Fire, Interact, Previous/Next or select weapon and Pause; device glyph hints update without mouse focus stealing from stationary cursor. Configurable dead zone; initial repeat ~350 ms then ~120 ms proposed; focus disabled/hidden skipped; restore last valid or first eligible on view change. Reconnect and input change retain state; suppress repeated submit/held attack, disable gameplay while UI/transition/story. No gamepad-only item requires pointer. Touch and controller both support full run through pause, retry and return. Rebind policy DEC-007; device matrix DOC-16. 
Visuals: bone text and gold focus, distinct non-colour rune and disabled label; 120–180ms focus animation 1.04× scale anchored left, no layout jump, reduced motion keeps static indicator. DOC-10 owns transitions. Text at least 4.5:1 contrast normal and 3:1 large proposed; safe-area and enlarged text tests. Accessibility docs define alternatives.

## Requirements and acceptance mapping
| Requirement ID | Classification | Milestone | Requirement | Verification / acceptance |
|---|---|---|---|---|
| UX-REQ-001 | Directed | P1–P4 | Text menu and complete controller, keyboard/mouse and touch navigation; explicit visible focus and Back on every submenu. | Full new game/death/retry/pause/options/menu path with each input. |
| UX-REQ-002 | Directed | P3 | Primary options use thematic text, animated non-colour focus indicator, distinguishable normal/pressed/disabled states; no visible rectangle buttons. | Rapid focus video, visual review, reduced-motion check. |
| UX-REQ-003 | Proposed | P1–P4 | Pause/HUD/settings/recovery/story and results reflect authoritative state; safe areas, persistent settings and loading feedback. | Screen/state matrix and save recovery test. |
| UX-REQ-004 | Directed | P1 | No buffered gameplay/submit input leakage; focus restores on Back/reconnect and transitions. | Held input, hotplug, rapid confirm and pause tests. |

Traceability: [Requirements Traceability Matrix](../06-Quality-Assurance/Traceability-Matrix.md).

## Revision history
| Version | Date | Change | Approval |
|---|---|---|---|
| V1.0.0 | 2026-12-17 | Initial Ashvault documentation baseline; reviewed existing source and roadmap; no production changes | Pending |
| V1.0.0 | 2026-12-17 | Approval recorded; reviewed content retained; individual proposals and open decisions remain subject to separate approval | Approved — Christian Martin |
