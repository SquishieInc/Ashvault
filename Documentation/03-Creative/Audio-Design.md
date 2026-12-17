# Audio Design Document

| Field | Value |
|---|---|
| Document ID | DOC-11 |
| Document title | Audio Design Document |
| Project | Ashvault |
| Studio | SquishieInc (repository/development identity); Dreadkiln Games intended public brand, DEC-003 pending |
| Version | V1.0.0 |
| Status | Approved |
| Created | 2026-12-17 |
| Last reviewed | 2026-12-17 |
| Owner | Art Director |
| Approval | Formally approved — Christian Martin, 2026-12-17 (D0 documentation baseline only) |
| Dependencies | [DOC-02](../01-Design/GDD.md) V1.0.0 Approved; [DOC-04](../02-Technical/TDD.md) V1.0.0 Approved; [DOC-07](../02-Technical/Performance.md) V1.0.0 Approved; [DOC-09](UI-UX.md) V1.0.0 Approved; [DOC-12](Accessibility.md) V1.0.0 Approved; [DOC-19](../07-Publishing/Legal-Privacy-Licensing.md) V1.0.0 Approved |
| Applicable milestones | P0–P4 |

> Approved V1.0.0 documentation baseline. Directed = explicit user instruction; Baseline = source-confirmed or documented prototype, not runtime acceptance; Proposed = recommendation requiring separate approval. Document approval does not approve unresolved decisions or certify runtime implementation. See [source reconciliation](../00-Project/Source-Register.md) and [decisions](../00-Project/Decision-Register.md).

## Audio direction and evidence
Current twenty generated mono 22.05kHz 16-bit WAVs and three episode drones are functional placeholders per guide; one spatial AshAudio.OneShot route. Not professionally mixed or device validated. A menu listener and gameplay listener handoff exists in source; check actual active count. Original dark fantasy sound identity: iron and ember crackle, wet decay and whispers, astral resonance; do not imitate soundtrack or sample commercial sounds.

| Event/bus | Purpose |
|---|---|
| Music | original menu theme, per-scenario exploration tracks and boss intensity if approved; no compulsory streaming |
| Ambience | Cinder forge/torch, fen insects/wind/water, astral hum; zone crossfade; no masking combat |
| Combat SFX | swing/cast, projectile, hit, hurt/death, enemy tell per archetype, boss phases; emitted once by event |
| World SFX | lock denied/door/switch, lifts, crusher windup, hazard, pickup/key and secret discover |
| UI SFX | focus/submit/back/disabled, transition and defeat/results stinger; avoid fatigue or repeated noise |
| Voice | no committed VO or narration; text first, future licensed voice/localisation DEC-015 |

Proposed mixer Master → Music, SFX (combat/world/UI) and Ambience subgroups; master/music/SFX independently persisted; ambient routing within SFX or separate control DEC-007. Volume normalized v 0..1; v=0 mute, else dB=20 log10(v), floor −80 dB; 0.5 ≈−6.02 dB; not loudness guarantee. No forced volume; peak digital mix target ≤−1 dBFS, avoid clipping incl worst combat, tune perceived loudness on speakers/headphones. Use spatial 3D for enemy, doors and effects; UI/music 2D; rolloff calibrated to metres, priority combat tells > critical feedback > ambience > decorative. Proposed 32 active voices desktop/16 mobile; recycle oldest low-priority ones, never drop critical tells without visual alternative. Mono local SFX, stereo ambience/music where useful, source masters 44.1/48kHz 24-bit WAV proposed; import/compression reviewed for latency/memory, keep 22.05kHz placeholders only if acceptable.
Crossfade episode ambience and menu during actual transition, pause/suspend music and ambient appropriately; stop stale emitters on restart, only one listener (P0). Audio event ID ties to authoritative event; no duplicate from animator plus damage. Device audio interruption, mute and route changes tested. Captions/visual cues for critical alerts, lock denial and hazard; no dependence on sound for completion. 
Acceptance: event-to-clip matrix lists asset ID/rights, bus, spatial, priority and fallback. At least one actual clip for each required event; all mix sliders/mute and settings persist, mute doesn't hide hazard cues, no clipping/voice leaks, speaker and headphones on Windows/Mac/iPhone/iPad, background/foreground and calls/interruption.

## Requirements and acceptance mapping
| Requirement ID | Classification | Milestone | Requirement | Verification / acceptance |
|---|---|---|---|---|
| AUD-REQ-001 | Directed | P0–P3 | Exactly one listener; event sound triggers once with appropriate spatial behaviour and no stale emitters. | Audio count/event log and handoff tests. |
| AUD-REQ-002 | Directed | P3 | Independent master/music/SFX controls, persisted, legible event feedback and thematic ambience. | Volume/mute, device interruption, clipping/voice stress tests. |
| AUD-REQ-003 | Proposed | P3–P4 | Original or verified commercial-licensed production audio, defined event matrix and visual equivalence for essential cues. | Licensing register and listening QA. |

Traceability: [Requirements Traceability Matrix](../06-Quality-Assurance/Traceability-Matrix.md).

## Revision history
| Version | Date | Change | Approval |
|---|---|---|---|
| V1.0.0 | 2026-12-17 | Initial Ashvault documentation baseline; reviewed existing source and roadmap; no production changes | Pending |
| V1.0.0 | 2026-12-17 | Approval recorded; reviewed content retained; individual proposals and open decisions remain subject to separate approval | Approved — Christian Martin |
