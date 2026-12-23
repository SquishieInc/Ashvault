#!/usr/bin/env python3
"""P0 source/data regression tests. No import, physics, rendering or Unity execution."""
from collections import deque
from hashlib import sha256
from pathlib import Path
import json
import unittest

ROOT = Path(__file__).resolve().parents[1]
ACTIVE = ROOT / "Assets/Ashvault"
FIXTURE = json.loads((ROOT / "Tools/p0_baseline.json").read_text(encoding="utf-8"))

def digest(path):
    # Normalise line endings only, not gameplay content.
    return sha256(path.read_text(encoding="utf-8").replace("\r\n", "\n").encode()).hexdigest()

def read_map(name):
    return json.loads((ACTIVE / "Resources/Maps" / (name + ".json")).read_text(encoding="utf-8"))

def reachable(data, class_id, allow_secrets):
    """State-space flood: each state holds position and exactly its acquired key mask."""
    rows = data["rows"][::-1]
    width, height = data["width"], data["height"]
    start = next((x, z) for z in range(height) for x in range(width) if rows[z][x] == "P")
    key_bits = {"b": 1, "a": 2, "c": 4}
    gate_bits = {"B": 1, "A": 2, "C": 4}
    initial = (*start, 0)
    pending = deque([initial])
    visited = {initial}
    while pending:
        x, z, mask = pending.popleft()
        for dx, dz in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            nx, nz = x + dx, z + dz
            if not (0 <= nx < width and 0 <= nz < height):
                continue
            cell = rows[nz][nx]
            if cell == "#" or (cell == "s" and not allow_secrets):
                continue
            if cell in gate_bits and not mask & gate_bits[cell]:
                continue
            if cell in "12345678" and cell != str(class_id + 1):
                continue
            if cell == "Z" and mask != 7:
                continue
            state = (nx, nz, mask | key_bits.get(cell, 0))
            if state not in visited:
                visited.add(state)
                pending.append(state)
    return visited

def has_exit(data, states):
    return any(data["rows"][data["height"] - 1 - z][x] == "X" and mask == 7
               for x, z, mask in states)

class BaselineTests(unittest.TestCase):
    def test_fixed_source_fingerprints(self):
        # Preserve the original P0 fixture and verify both historical and current
        # fingerprints for the explicitly authorised P1A source changes.
        changes_path = ROOT / "Tools/p1a_source_changes.json"
        changes = (json.loads(changes_path.read_text(encoding="utf-8"))["changed_p0_fingerprints"]
                   if changes_path.is_file() else {})
        allowed = {"Assets/Ashvault/Scripts/" + name for name in
                   ("EnemyAI.cs", "WorldObjects.cs", "AshSwitch.cs", "Projectile.cs")}
        self.assertTrue(set(changes) <= allowed, "Unexpected historical hash exception")
        self.assertTrue(set(changes) <= set(FIXTURE["sha256"]))
        for path, expected in FIXTURE["sha256"].items():
            with self.subTest(path=path):
                if path in changes:
                    change = changes[path]
                    self.assertEqual(change["p0_sha256"], expected)
                    archive = ROOT / "Tools/Baselines/P0" / (Path(path).name + ".txt")
                    self.assertEqual(change["p0_archive"], str(archive.relative_to(ROOT)))
                    self.assertEqual(digest(archive), expected)
                    self.assertEqual(digest(ROOT / path), change["candidate_sha256"])
                else:
                    self.assertEqual(digest(ROOT / path), expected)

    def test_144_class_routes_and_72_class_pickup_anchors(self):
        for name in FIXTURE["maps"]:
            data = read_map(name)
            for hero in range(8):
                drops = [d for d in data["classDrops"] if d["classId"] == hero]
                self.assertEqual(len(drops), 1, (name, hero))
                for secrets in (False, True):
                    with self.subTest(map=name, hero=hero, optional_secrets=secrets):
                        states = reachable(data, hero, secrets)
                        self.assertTrue(has_exit(data, states), "No three-sigil exit route")
                        if secrets:
                            drop = drops[0]
                            self.assertTrue(any((x, z) == (drop["x"], drop["z"]) for x, z, _ in states),
                                            "Class drop anchor inaccessible")

    def test_campaign_counts(self):
        maps = [read_map(name) for name in FIXTURE["maps"]]
        self.assertEqual(len(maps), 9)
        self.assertEqual(sum(len(d["enemies"]) for d in maps), 135)
        self.assertEqual(sum(len(d["classDrops"]) for d in maps), 72)
        self.assertEqual(sum(len(d["polygonSectors"]) for d in maps), 18)
        for data in maps:
            with self.subTest(map=data["id"]):
                self.assertEqual(sum(e["mode"] == "Boss" for e in data["enemies"]),
                                 1 if data["level"] == 3 else 0)

    def test_negative_route_missing_crimson(self):
        data = read_map("E01_L01")
        data["rows"] = [row.replace("c", "#") for row in data["rows"]]
        self.assertFalse(has_exit(data, reachable(data, 0, True)))

    def test_negative_wrong_class_gate(self):
        # Tiny isolated fixture verifies foreign locks cannot be treated as open.
        data = {"width": 10, "height": 3, "rows": ["##########", "#P1ba.cZX#",
                                                   "##########"]}
        self.assertTrue(has_exit(data, reachable(data, 0, True)))
        self.assertFalse(has_exit(data, reachable(data, 1, True)))

    def test_negative_secret_gate(self):
        data = {"width": 9, "height": 3, "rows": ["#########", "#PsabcZX#", "#########"]}
        self.assertTrue(has_exit(data, reachable(data, 0, True)))
        self.assertFalse(has_exit(data, reachable(data, 0, False)))

if __name__ == "__main__":
    unittest.main(verbosity=2)
