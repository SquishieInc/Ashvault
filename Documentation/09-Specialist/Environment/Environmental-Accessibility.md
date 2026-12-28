# Environmental accessibility specification

**ENV-08 · V1.0.0 · Proposed / awaiting owner approval · 2026-12-28 · Owner role: Accessibility Consultant / UX Designer**

Planning only; no production implementation or runtime acceptance. [Workstream index](README.md) · [Decisions](../../00-Project/Decision-Register.md) · [Roadmap](../../04-Production/Roadmap.md).

Authority: [DOC-12](../../03-Creative/Accessibility.md), [DOC-09](../../03-Creative/UI-UX.md), DEC-007 and DEC-026. Proposed controls are settings design, not implemented UI or changes to saved data. Use readable labels, preview, reset to tier defaults, persistent options only through approved settings design; do not change gameplay save schema or block P1A.
  
| Option | Proposed behaviour / safe fallback | Verification |
|---|---|---|
| Reduce atmospheric effects | Reduced mist, particle and weather opacity/density while retain fog palette and hazards | Same route/encounter across default and reduced |
| Reduce motion | Freeze discretionary wind/sky/liquids/particles, remove heat distortion and optional camera bob; preserve attack/door animation | No damage/trigger/timing change, still identify threat |
| Reduce flashing/flicker | Static average fixture intensity, no high-contrast pulses; avoid strobe by default | Record worst-case chained spell/torch effects |
| Bloom intensity / off | Scale optional glow only; emissive glyph still distinguishable by texture and shape | All keys, gates and hazards readable at zero |
| Fog intensity | Clamp cosmetic fog to approved minimum/maximum; no removal of progression mechanics | Close/mid-range enemy, navigation and boundary test |
| Brightness / gamma | Calibration chart and bounded exposure/display equivalent, preserve blacks and whites | No crushed shadow/white clipping on approved displays |
| Screen distortion / camera effects | Off independently, no chromatic aberration or heavy blur required | Readable stable crosshair and menus |
| Colour/contrast | Non-colour-only cues, fixed HUD and high-visibility interaction states | Protan/deutan/tritan simulations plus user review; normal text ≥4.5:1, large ≥3:1 inherited targets |

Precedence accessibility > device caps > quality > level overrides > base profile. Critical combat animation/telegraph, class gates, keys, exit, objective text, traps and secret concealment unaffected; no information revealed by disabling fog/decals. Test keyboard/mouse, controller and touch menus as appropriate after P1B UI approval. Audio mute still conveys critical cues. No assertion of formal accessibility compliance. Include photosensitive review, comfort feedback and E9 regression with all options and combined reduced preset.

## Revision history
| Version | Date | Change | Approval |
|---|---|---|---|
| V1.0.0 | 2026-12-28 | Initial environmental workstream proposal | Pending Christian Martin |
