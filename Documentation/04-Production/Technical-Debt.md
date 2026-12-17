# Technical debt
Approved baseline · V1.0.0 · 2026-12-17 · approved by Christian Martin; open decisions remain pending
| ID | Evidence / debt | Impact | Proposed resolution |
|---|---|---|---|
| DEBT-001 | redundant nested project and outdated guides | misleading source | separate approved cleanup, no D0 move |
| DEBT-002 | monolithic Unity scripts, direct device polling and IMGUI | testability/controller | incremental boundaries P1 |
| DEBT-003 | two mutable WeaponSpecs, carry only, repeated ammo replenish | arsenal/resource/save | P1 data+save |
| DEBT-004 | coarse BFS/grid/pit cutout, no aperture policy | geometry/nav bugs | P2 fixtures |
| DEBT-005 | derived/placeholder pose atlases, centre pivot | animation clarity | P0 verify P1 art pilot |
| DEBT-006 | v4 synthesised SFX + no verified mixer | quality/mute | P3 |
| DEBT-007 | dynamic meshes/lights and cache lifetime unprofiled | device stability | P0/3 |
| DEBT-008 | source checker only topology; no Unity acceptance | false confidence | P0 and test strategy |
| DEBT-009 | projectile blast lacks obstruction checks | fair combat | P1 test and approved fix |
| DEBT-010 | DefaultCompany and provisional platform settings per audit | release identity | P4 after brand decision |
Do not treat debt item as authorisation to implement independently. Record requirement, owner, evidence, decision and milestone scope.
