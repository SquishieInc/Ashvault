# Environmental development roadmap — E0–E10

**ENV-10 · V1.0.0 · Proposed / awaiting owner approval · 2026-12-28 · Production Manager**

[Workstream index](README.md) · [Core roadmap](../../04-Production/Roadmap.md) · [Decision register](../../00-Project/Decision-Register.md) · [QA](Environmental-QA.md).

Environmental design is a planning workstream supporting AV-010/011/012/013/018, not a replacement for the P-track, extra campaign or authorisation of new production content. No dates/schedules/staffing assumed. E milestones are distinct from episode IDs (E01_L01 etc.). DOC-15 governance remains authoritative. All production effects blocked pending approval.

| Gate / status | Scope / deliverable | Entry and dependency | Exit and evidence |
|---|---|---|---|
| E0 — source audit completed, owner review pending | Source baseline, documentation reconciliation, 30-technique assessment and open risks | DEC-019, approved D0 | ENV-QA-01 source audit; local Unity baseline outstanding and must be obtained before affected production claims |
| E1 — proposal awaiting approval | Review ten specifications, profile samples, rendering options, exclusions, initial validation plan; owner decides DEC-020–027 | E0 source audit; parallel planning only while P1A candidate awaits acceptance | Explicit owner authorisation of scope and decisions, no code |
| E2 — blocked | Material foundations and visual-only profile adapter, tangent/UV and cache/lifecycle pilot | E1, accepted P1A with EX-P0-001 reviewed; current architecture retained or DEC-008 separately resolved; P2A fixture geometry before production integration | ENV-QA-02 candidate fixture, material manifest, safe baseline fallback |
| E3 — blocked | Lighting, shadows, SSAO, cookies, flicker, HDR/retro post and colour profile, probes/indirect approximation | E2, P2A window/roof fixture for shafts and P3A authorisation; DEC-020/022/024 | ENV-QA-03, A/B and measured render path |
| E4 — blocked | Distance/height mist, particle and environment animation/wind/weather variants | E3, quality/access policy | ENV-QA-04; depth/roof occlusion, visual-only, low and reduced fallback |
| E5 — blocked / optional features | Reflection/probe, water/caustics, custom SSS/contact/parallax and projected decal experiments | E3–E4 baseline, DEC-023 approved per feature; explicit optional spike authorisation | ENV-QA-05 pilot report, accept measured benefit or defer/exclude, no requirement to ship |
| E6 — blocked | Approved Cinder Keep, Weeping Fen, Astral Citadel profiles; two dressed P2 pilots + Astral sample | E3/E4; E5 decisions disposed (accepted or deferred); P2A/B geometry/route and P3A scope as applicable | ENV-QA-06, nine documented overrides; P3A visual/device review before P4A scale |
| E7 — blocked | Modular asset/Blender workflow and export validation | E1 art/rights planning may precede; production only after E2 and approved P2 geometry/DEC-025; E6 look reviewed before final variants | ENV-QA-07 two kits + original provenance; no Blender dependency for core rendering |
| E8 — blocked | Editor-only Environmental Design Lab, quality-tier controls/validation | E2 architecture, E3–E6 profiles, optional E5 selection, E7 decisions | ENV-QA-08, no editor tooling in production build |
| E9 — blocked | Profiling, mobile/desktop budgets, settings accessibility and optimisations | E6–E8, DEC-010/007/024/026, P1B approved settings contract before UI/persistence | ENV-QA-09 and DOC-07 approved budget, physical devices, accessible off variants |
| E10 — blocked | Full environmental regression, evidence, acceptance | E9 and phase-appropriate P3A/P4 regression, no unresolved blocker | ENV-QA-10; owner acceptance exact SHA, accepted features and exclusions; scale after P3A pilot approval, P4B release hardening unchanged |

## Integration rules
- P1A: no changes to combat, directional sprites, gates, balance, source, settings, packages, maps or runtime QA. PR #4 remains independent (CHG-006). P1B remains pending. Do not merge production rendering before approval; planning PR merge alone is not approval.
- P2A/B: geometry owns aperture/roof, nav and physical paths; environment owns visual representation only. No new level layouts or schema assumptions. Creative assets can be prepared separately only with explicit approval.
- P3A: integrate E2–E8 only after relevant authorisations; maintain AV-010/011/012/013/018; existing environments/fixtures reused. AV-013 audio design remains separately controlled. Integrate accessibility and performance E9, cumulative environmental E10 before pilot sign-off; P4A expands approved profiles across existing nine maps and reruns E10 applicable content checks; P4B final device evidence.
- Every stage starts with pinned accepted reference and approved plan; close via DOC-15 with exact evidence, dispositions and owner. Optional E5 work can be declined without blocking next gate if documented and fallback verified; no automatic advancement.

## Revision history
| Version | Date | Change | Approval |
|---|---|---|---|
| V1.0.0 | 2026-12-28 | Proposed E0–E10 gates and P-track reconciliation | Pending Christian Martin |
