# P1A source validation evidence
2026-12-23 · Root active source reconstructed from conditionally accepted P0 merge fb4d624c6af3b68bc2fd48eeb9bccce3ae6b1795; candidate source changes applied. No Unity installation available in the selected execution environment. Actual LFS assets not imported or inspected. Note all results below source-only.

| Command | Observed outcome |
|---|---|
| python3 Tools/check_unity_project.py | PASS: root GUID and manifest checks, 9 maps, 72 routes, 135 authored spawns |
| python3 Tools/check_p0_regressions.py | PASS: 6 unittest methods, 144 secret-blocked/open key-mask route cases, 72 pickup anchors, 18 polygon sectors, 3 finales, unchanged fingerprints and independently pinned historic archives for deliberately changed files |
| python3 Tools/check_p1a_regressions.py | PASS: 5 unittest methods, 32 direction samples, 136 atlas cells, 768 gate truth-table cases, timing/source wiring, preserved fingerprints |

P0 fixture remains unchanged. Four changed source files stored as exact text in Tools/Baselines/P0 (outside Assets, not compiled). Original hash verified against Tools/p0_baseline.json; candidate hashes in Tools/p1a_source_changes.json. Existing P0 Play Mode smoke unchanged. Source reference cases are independent mathematical/source checks, not C# execution. New P1A Editor probe authored; runtime assertions remain NOT RUN. No new atlas PNG or WAV, no maps, catalogue, scenes, packages or project settings altered.
