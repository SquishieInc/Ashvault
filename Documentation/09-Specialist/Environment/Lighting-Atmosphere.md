# Lighting and atmospheric design specification

**ENV-03 · V1.0.0 · Proposed / awaiting owner approval · 2026-12-28 · Owner role: Lighting Artist / Rendering Engineer**

Planning only; no production implementation or runtime acceptance. [Workstream index](README.md) · [Decisions](../../00-Project/Decision-Register.md) · [Roadmap](../../04-Production/Roadmap.md).

Authority: [Art](../../03-Creative/Art-Direction.md), [Motion](../../03-Creative/Motion-Design.md), [Audio](../../03-Creative/Audio-Design.md), [Level](../Level-Design.md). Reuse Atmosphere.Configure and existing torch/prop lights, with profiles gradually externalising values only after DEC-020/022/023 approval. Retain existing per-episode ambient/fog as initial reference, not final settings.

- Key light(s) motivated by visible fixtures or sky apertures; no arbitrary lights through walls. Ambient fill preserves legibility; shadow contrast measures enemy feet, doors, levers, glyphs and trap warnings in combat. Point light fixture shadow intent is subordinate to per-tier cap. Prioritise gameplay signal, then primary scene landmarks, then cosmetic lamps. Stable selection with hysteresis; never change perceived critical state due to quality selection.
- Establish fixed baseline exposure, no aggressive adaptation; compare Neutral/ACES only after HDR/order validation at E3. Emission masks for flame, crystals and portals; avoid blooming the entire texture. Use point-sampled final render and keep HUD separate. Bloom and exposure are adjustable, not vital indicators.
- Fog: retain exp² distance fog; add height mist to Fen and local shafts in castle only after depth/geometry validation. Preserve readable close/mid-range distance at all enemy ranges; fog not AI LOS. Low tier distance fog only; custom local volume optional desktop experiment. Use occluder bounds/depth fade so shafts do not pierce solid roofs. No true volumetric requirement.
- Flicker: existing modulation is cosmetic; allow static lighting with same average intensity. No rapid high-contrast pulses. Reduced motion static sky, water, foliage, no particle drift where distracting. Emissive signs retain silhouette/icon/text when bloom off. No screen distortion by default.
- Reflections/caustics: optional Fen wetland shrine fixture only, no new scenario. Probe/painted rim fallback. No additional audio listeners or camera tags; avoid secret geometry and recursive rendering. Moving liquids visual only unless existing gameplay explicitly defines hazards.
- Audio interface: scenario ambient cues already named Cinder/Fen/Astral; link approved DOC-11 ambience and location-based fixture sounds; do not alter audio assets/mixer or create new music in this workstream. Visual equivalent for critical audio cues; mute tests.
- Scene lifecycle: capture and restore fog/ambient/skybox/volume stack after owned world retirement, interrupted transitions and errors. Weather and lighting drivers stop while paused if distracting; never affect simulation or shared clock. Verify menu/game/death/retry x10.
- E3 gate: compare screenshots with matched fixed exposure/positions for both existing pilot enemies, key/switch/gate and shadow test; E4 gate: mist/particles/shafts with lower/off variants plus no collider/AI impact; E5 gate: optional effects only if GPU budget and fallback pass.

## Revision history
| Version | Date | Change | Approval |
|---|---|---|---|
| V1.0.0 | 2026-12-28 | Initial environmental workstream proposal | Pending Christian Martin |
