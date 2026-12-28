# Risk register
Approved baseline V1.0.0 · 2026-12-17 · approved by Christian Martin; open decisions remain pending. Rated qualitative likelihood/impact (H/M/L) proposals, not statistics. Review every milestone.
| ID | Risk | L/I | Owner | Mitigation / trigger | Gate |
|---|---|---|---|---|---|
| RISK-001 | Runtime black screen/listener/missing materials or horizontal sprite | H/H | Architect | 10 cycle and eight-angle P0 proof; stop expansion on failure | P0 |
| RISK-002 | Nested archive copied into active Unity project | M/H | Architect | root authority and docs-only cleanup deferral | all |
| RISK-003 | Class weapons × narratives × maps balloon asset workload | H/H | Producer | two-class pilot, cap rather than mandatory 72 weapons, reuse motifs not mechanics | P1/P3 |
| RISK-004 | Tile/polygon collision/nav mismatch, unreachable pickup | H/H | Designer | two greyboxes, actual apertures, graph/collider checks | P2 |
| RISK-005 | Touch/controller usability or iOS GPU/thermal limits | H/H | QA | early action maps, physical low tier profile, preserve HUD | P1/P3 |
| RISK-006 | Save corruption/duplication at new progression transition | M/H | Architect | approved checkpoint semantics, atomic recovery and retry tests | P1 |
| RISK-007 | Unlicensed art/audio/fonts or title conflict | M/H | Publisher | provenance before art import, legal/title clearance | P4 |
| RISK-008 | Weak premium market/mobile demand, price mismatch | M/H | Publisher | dated research, pilot/demo/value feedback; no paid promise | P3 |
| RISK-009 | Schedule/capacity overload across other studio projects | H/M | Producer | no artificial deadlines; dependency-driven scope and pilot | all |
| RISK-010 | Difficulty and scenario carry ambiguity | M/H | Designer | DEC-004/011 before P1B | P1 |
| RISK-011 | Accessibility cues lost with low quality/gore/mute | M/H | QA | accessible multimodal cues and visual checks | P3 |
| RISK-012 | Toolchain/store requirements changes | M/H | Publisher | recheck Unity/Xcode/store rules before RC; backup and compatibility | P4 |
| RISK-013 | Splash damage through walls or unbounded ammo/summon exploit | M/H | Designer | LOS, cap/duplicate tests and balance harness | P1 |
| RISK-014 | Public repo accidentally exposes private data/assets/signing | M/H | Publisher | docs-only diff, no attachment URLs or credentials, rights review | all |
| RISK-015 | HDR/post order or render-scale mismatch blurs retro world/HUD or clips colour | M/H | Rendering Engineer | E3 A/B actual camera/RT path, point upscale, ARGB32 fallback | E3 |
| RISK-016 | Dynamic lights, fog, reflection passes cause mobile thermal/GPU regression | H/H | Performance Engineer | Device cap, fallback, baseline profiling, optional effects rejected if over budget | E3–E9 |
| RISK-017 | Atmosphere obscures tells, hazards, gates or reveals secret areas | M/H | QA | Matched visibility captures, low/reduced settings, no gameplay/LOS change | E3–E10 |
| RISK-018 | Runtime-generated mesh/tangent/bake or shader variants incompatible with new materials | M/H | Technical Artist | E2 fixture normal/UV/shader validation; original material fallback | E2 |
| RISK-019 | Additional camera, Volume, global fog or RT leaks on transitions/Editor preview | M/H | Architect | Ownership, restore and ten-cycle tests, no recursive reflection/listener | E3–E10 |
| RISK-020 | Parallel environmental PR and P1A conflict / unapproved scope | M/H | Producer | Separate branch, reserve CHG-006, reconcile shared docs, no rendering code | E0–E2 |
Proposed environmental risks added 2026-12-28, not accepted; existing RISK-001–014 unchanged.
No risk accepted by silence; record residual risk, owner and signed exception in acceptance report.
