# Accessibility Design Document

| Field | Value |
|---|---|
| Document ID | DOC-12 |
| Document title | Accessibility Design Document |
| Project | Ashvault |
| Studio | SquishieInc (repository/development identity); Dreadkiln Games intended public brand, DEC-003 pending |
| Version | V1.0.0 |
| Status | Approved |
| Created | 2026-12-17 |
| Last reviewed | 2026-12-17 |
| Owner | Quality Assurance Lead |
| Approval | Formally approved — Christian Martin, 2026-12-17 (D0 documentation baseline only) |
| Dependencies | [DOC-02](../01-Design/GDD.md) V1.0.0 Approved; [DOC-09](UI-UX.md) V1.0.0 Approved; [DOC-10](Motion-Design.md) V1.0.0 Approved; [DOC-11](Audio-Design.md) V1.0.0 Approved; [DOC-16](../06-Quality-Assurance/QA-Strategy.md) V1.0.0 Approved |
| Applicable milestones | P0–P4 |

> Approved V1.0.0 documentation baseline. Directed = explicit user instruction; Baseline = source-confirmed or documented prototype, not runtime acceptance; Proposed = recommendation requiring separate approval. Document approval does not approve unresolved decisions or certify runtime implementation. See [source reconciliation](../00-Project/Source-Register.md) and [decisions](../00-Project/Decision-Register.md).

## Accessibility priorities
A fast FPS can be demanding: make controls, reading, threat cues and menu navigation accessible without promising universal accessibility or unsupported features. User specifically requires controller compatibility and thematic focus; existing accessibility implementation is not verified. Proposed minimum targets pending owner review (DEC-007/015).

| Area | Target and acceptance |
|---|---|
| Input | Complete all menus, gameplay, pause/death/retry/return using supported controller, keyboard/mouse and touch independently; visible focus no trap; reconnect gracefully. |
| Controls | Configurable look sensitivity/invert, dead zone and bindings/touch layout where feasible; no required simultaneous button chord without alternative; confirm/cancel consistent. |
| Colour/vision | Gold rune focus plus text/icon; sigils named with distinct shapes; hazard telegraph shape/contrast not hue alone; test protan/deutan/tritan simulation and real user feedback. |
| Contrast/type | Normal text ≥4.5:1, large ≥3:1 starting measurable criteria; HUD full resolution; text enlargement 125%/150% proposed without clipping, selectable lists scroll; readable at supported phone/tablet/720p. |
| Motion | reduced-motion removes pulsing selection, camera shake/optional bob, large particles; simple fades; no rapid flashing. Critical combat animation/tell remains. |
| Audio | Master/music/SFX controls; captions or visual equivalent for critical cues; no mandatory narration. |
| Narrative | unlimited story reading time; readable body, skip/replay proposed, no timed text-only tasks; VO if later added requires subtitles/transcript. |
| Difficulty | proposed easy-to-understand presets with predictable damage/resource accommodations; no mandatory route changes, no shaming labels. |
| Gore | option reduces blood/decals without impact ambiguity; not claim rating lowered. |
| Safe areas | 44×44 logical point starting hit area; thumb zones, notches and system overlays; test on chosen physical devices. |

No colour-only state, no sound-only required cue, no accidental irreversible action. WCAG contrast formula (Llighter+.05)/(Ldarker+.05), luminance from linearised sRGB, test actual backgrounds/foreground and states; not a claim of formal WCAG certification for game. Proposed text palette bone on coal and gold on coal verified mathematically in Documentation audit; real artwork overlays still require review.
QA: controller only, keyboard only, touch, reduced motion/gore, sound muted, colour simulations, enlarged fonts, safe areas, paused menu, hotplug, long translated strings if localisation approved. Record actual supported devices and sample user feedback; no unsupported screen reader, haptics, voice control or localisation promises. Reassess accessibility at each feature plan, document exceptions and approval.

## Requirements and acceptance mapping
| Requirement ID | Classification | Milestone | Requirement | Verification / acceptance |
|---|---|---|---|---|
| ACC-REQ-001 | Directed | P1–P4 | Controller and other supported inputs navigate every required screen and gameplay; focus visible without colour alone. | Device/input matrix and reconnect tests. |
| ACC-REQ-002 | Proposed | P3–P4 | Meet approved contrast, type, target size/safe-area and colour-independent cues on all supported views. | Contrast calculations, screenshot and device review. |
| ACC-REQ-003 | Directed | P3–P4 | Reduced-motion, gore/audio options preserve critical combat and story information; no mandatory audio cue. | Settings persistence and muted/reduced mode route test. |
| ACC-REQ-004 | Proposed | P3–P4 | Unlimited readable narrative and intelligible difficulty/access accommodations. | Long text, skip/replay if approved, representative player test. |

Traceability: [Requirements Traceability Matrix](../06-Quality-Assurance/Traceability-Matrix.md).

## Revision history
| Version | Date | Change | Approval |
|---|---|---|---|
| V1.0.0 | 2026-12-17 | Initial Ashvault documentation baseline; reviewed existing source and roadmap; no production changes | Pending |
| V1.0.0 | 2026-12-17 | Approval recorded; reviewed content retained; individual proposals and open decisions remain subject to separate approval | Approved — Christian Martin |
