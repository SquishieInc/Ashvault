# Device and input compatibility
Approved baseline V1.0.0 · 2026-12-17 · approved by Christian Martin; open decisions remain pending; actual supported hardware TBD DEC-010.
| Tier | Device/OS to record | Input | Checks | Result |
|---|---|---|---|---|
| Windows | reference min + recommended GPU, OS TBD | KB/mouse Xbox/PS-style | build install/render/route/60fps profile/controller reconnect | Not run |
| macOS | Apple Silicon and optional Intel if approved | KB/mouse Xbox/PS | native signed install, window/retina, GPU/audio | Not run |
| Steam | approved Windows/macOS client builds | controller + KB/mouse | private depot/install/update/offline behaviour | Not run |
| iPhone | lower and upper approved device/OS tiers | touch + supported controller | notches, landscape, 30/60fps, memory/soak, suspend/resume, input | Not run |
| iPad | approved tier/OS/aspect | touch/controller | safe area, scaled HUD, interruption, restore | Not run |
For each record exact model, OS, controller firmware/type, commit, build flavour, resolution, quality, session length, test IDs, screenshots/logs, result and deviations. No minimum specs implied. See [performance](../02-Technical/Performance.md) and [platform guide](../07-Publishing/Platform-Release-Guide.md).
