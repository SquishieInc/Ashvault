# P0 source validation evidence

Date: 2026-12-17. Baseline source commit 08637cf467b70112944b0924f7d43647afcb5d4c. Source-only verification on a locally reconstructed subset of root files fetched from the repository, with candidate changes applied. No full Unity checkout, actual PNG/WAV payload, Unity compilation, runtime rendering, collisions or playthrough. The remote workflow is configured to rerun these exact commands against the repository.

```text
$ python3 Tools/check_unity_project.py
OK: Editor version, URP/Input System packages and prototype scene GUIDs
OK: 9 maps, 72 static class routes, 135 enemy spawns
NOTE: static route checks do not model Unity colliders, stairs or live sectors
OK: no GetInstanceID calls in active Ashvault runtime scripts
PASS: Ashvault source-only repository audit

$ python3 Tools/check_p0_regressions.py
test_144_class_routes_and_72_class_pickup_anchors ... ok
test_campaign_counts ... ok
test_fixed_source_fingerprints ... ok
test_negative_route_missing_crimson ... ok
test_negative_secret_gate ... ok
test_negative_wrong_class_gate ... ok
Ran 6 tests
OK
```

Immutable fixture hashes pin game class/enemy catalogue, original JSONs, selected gameplay source, editor version, scene and configuration. Route BFS state is (x, z, acquired-key bitmask) with separate secret-blocked/open cases, not an approximation that retrospectively unlocks all doors during one traversal. Foreign class-only gates stay blocked. Class-drop anchors are checked with discoverable secrets; final exits must also be reachable with secrets blocked. Counts: 9 maps × 8 classes × 2 secret policies = 144; 9 × 8 = 72 class drop anchors; 135 spawns; 18 polygon sectors; 3 boss finales. Six test methods include many subcases, not 144 Unity tests. Negative synthetic fixtures demonstrate rejection of missing sigils, wrong class gate and inaccessible secret route. No existing map or catalogue modified.

LFS: Reaver atlas Git pointer source-confirmed; visual dimensions in validator are expected import size 768×1584 (8×11 cells of 96×144). Existing 8×6 atlases expected 768×864. Hydrate on local checkout, run all three existing Unity editor validators before visual acceptance. Existing source checks retained. Unity smoke authored but not executed. No formal acceptance.
