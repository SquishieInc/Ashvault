# Motion Design Document

| Field | Value |
|---|---|
| Document ID | DOC-10 |
| Document title | Motion Design Document |
| Project | Ashvault |
| Studio | SquishieInc (repository/development identity); Dreadkiln Games intended public brand, DEC-003 pending |
| Version | V1.0.0 |
| Status | Approved |
| Created | 2026-12-17 |
| Last reviewed | 2026-12-17 |
| Owner | Art Director |
| Approval | Formally approved — Christian Martin, 2026-12-17 (D0 documentation baseline only) |
| Dependencies | [DOC-02](../01-Design/GDD.md) V1.0.0 Approved; [DOC-07](../02-Technical/Performance.md) V1.0.0 Approved; [DOC-08](Art-Direction.md) V1.0.0 Approved; [DOC-09](UI-UX.md) V1.0.0 Approved; [DOC-12](Accessibility.md) V1.0.0 Approved |
| Applicable milestones | P1–P4 |

> Approved V1.0.0 documentation baseline. Directed = explicit user instruction; Baseline = source-confirmed or documented prototype, not runtime acceptance; Proposed = recommendation requiring separate approval. Document approval does not approve unresolved decisions or certify runtime implementation. See [source reconciliation](../00-Project/Source-Register.md) and [decisions](../00-Project/Decision-Register.md).

## Motion principles and timings
Motion clarifies state; prioritise damage/telegraph/state transition over decorative motion. Use unscaled UI clock, simulation clock for attacks, deterministic scheduling of impacts, cancellation on death/session change. Existing Reaver timing (normal visual windup 0–.11 s, strike .11–.24, recovery .24–.38, normal impact .20s; boss .34s requires longer bespoke visible strike; hurt .24s, death stages .14/.36/.69s). Gate opens 1.05s before collision/nav release. Art must match physics; never trust animation as damage authority.

| Motion | Proposed duration/ease | Reduced motion alternative |
|---|---|---|
| Focus | 120–180ms ease-out, 1.04× scale/colour, subtle rune pulse | static rune and contrast, zero pulse |
| Submit | 80–120ms brief acknowledgement, no flicker | static change/SFX optional |
| Panel/pause | 120–200ms crossfade, unscaled | immediate or simple fade |
| Menu → gameplay, retry, return | 350–550ms cover, wait readiness, 350–550ms reveal | simple fade, no particles |
| Death | 400–800ms vignette/desaturate, then choices | dark/static overlay |
| Story/ending | short fade; optional instantly revealable text | full text immediate |
| Pickup/secret/exit | short glow/icon and message, no blocking celebration | static notification |
| Enemy hurt/death | source timing unless tuned and signed off; stable feet | retain readable hit/telegraph; no gratuitous shake |

Ease in/out smoothstep f(t)=t²(3−2t) over clamped 0..1 for covers; tests endpoints 0/1, monotonic, no overshoot. UIFocus uses cancelled tween on new selection; anchor prevents adjacent rows moving. Transition coordinator Cover → Covered/Loading → Ready → Reveal → Idle, actual first rendered frame and listener readiness; ≤1.2 s cover+reveal excluding load proposed; error/timeout returns usable menu. Never depend on scaled time while paused. Limit flicker, camera bob/shake and particles; optional intensity settings; no fullscreen rapid flash, suppress blood effects with gore setting without losing hit feedback.
Enemy sprites: explicit atlas direction and state/frame rects, idle/walk cycle, strike, stagger and death priorities (dead > hurt/strike as rules define > locomotion > idle). Corpse grounded; no forced mirrored asymmetric view. Props subtle 4-frame loops, no asset animation tied to physics. Low quality drops decorative particles before tells. Record frame-step video and attack event sequence, test slow load, interrupted/reversed focus, rapid submit and mid-transition suspend.

## Requirements and acceptance mapping
| Requirement ID | Classification | Milestone | Requirement | Verification / acceptance |
|---|---|---|---|---|
| MOT-REQ-001 | Directed | P3 | Thematic transitions menu→play, death→restart and gameplay→menu, coordinated with readiness not fixed delay. | 10 full cycles and slow/failure/reentrant tests. |
| MOT-REQ-002 | Directed | P1 | Visual strikes match authoritative hit time, death overrides pending hit and sprite states remain upright. | Frame/event timeline at all angles incl boss. |
| MOT-REQ-003 | Proposed | P3 | Reduced motion preserves focus, threat cues and feedback without looping pulse/shake/particles. | Side-by-side accessibility and rapid navigation review. |

Traceability: [Requirements Traceability Matrix](../06-Quality-Assurance/Traceability-Matrix.md).

## Revision history
| Version | Date | Change | Approval |
|---|---|---|---|
| V1.0.0 | 2026-12-17 | Initial Ashvault documentation baseline; reviewed existing source and roadmap; no production changes | Pending |
| V1.0.0 | 2026-12-17 | Approval recorded; reviewed content retained; individual proposals and open decisions remain subject to separate approval | Approved — Christian Martin |
