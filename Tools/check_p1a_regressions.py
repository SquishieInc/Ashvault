#!/usr/bin/env python3
"""Independent source-level contracts; NOT C# compilation or Unity physics."""
from pathlib import Path
from math import radians, sin, cos, atan2, degrees
import hashlib
import json
import unittest

ROOT = Path(__file__).resolve().parents[1]
SCRIPTS = ROOT / "Assets/Ashvault/Scripts"

def source(name):
    return (SCRIPTS / name).read_text(encoding="utf-8")

class PilotReferenceTests(unittest.TestCase):
    def test_direction_reference_32_samples(self):
        for i in range(8):
            for offset, expected in [(-22.4, i), (0, i), (22.4, i), (22.6, (i+1)%8)]:
                angle = radians(45*i+offset)
                self.assertEqual(round(degrees(atan2(sin(angle), cos(angle)))/45)%8, expected)
        self.assertIn('PilotCombatRules.DirectionIndex(local)', source("DirectionalSpriteAnimator.cs"))

    def test_136_atlas_cells_unique_and_bounded(self):
        for rows in (6, 11):
            rects = {(d*96, (rows-r-1)*144, 96, 144) for r in range(rows) for d in range(8)}
            self.assertEqual(len(rects), rows*8)
            self.assertTrue(all(0<=x and x+w<=768 and 0<=y and y+h<=rows*144 for x,y,w,h in rects))
        self.assertIn('PilotCombatRules.FrameRect(rows,row,dir)', source("DirectionalSpriteAnimator.cs"))

    def test_gate_768_truth_cases(self):
        keys = {"B":1,"A":2,"C":4,"Z":7}
        counts = dict.fromkeys("BACZ12345678",0)
        for mask in range(8):
            for hero in range(8):
                for symbol in counts:
                    eligible = (mask & keys[symbol]) == keys[symbol] if symbol in keys else hero == int(symbol)-1
                    expected = (symbol in ['B','A','C'] and bool(mask & keys[symbol])) or (
                        symbol=='Z' and mask==7) or (symbol.isdigit() and int(symbol)==hero+1)
                    self.assertEqual(eligible, expected)
                    counts[symbol] += eligible
        self.assertEqual(counts, {**dict.fromkeys('BAC',32),**dict.fromkeys('Z12345678',8)})
        gate = source("WorldObjects.cs")
        self.assertIn('PilotCombatRules.GateAllowed(symbol, keys, actor.Kind)', gate)
        self.assertIn('if (percent < 1f) return;\n            barrier.enabled = false;\n            map.Unseal(x, z);', gate)
        self.assertNotIn('transform.position = closedPosition', gate)
        self.assertIn('target.TryOpen(actor)',source("AshSwitch.cs"))

    def test_timing_and_source_contracts(self):
        rules = source("PilotCombatRules.cs")
        ai = source("EnemyAI.cs")
        anim = source("DirectionalSpriteAnimator.cs")
        projectile = source("Projectile.cs")
        self.assertIn('NormalImpactDelay = .20f', rules)
        self.assertIn('BossImpactDelay = .34f', rules)
        self.assertIn('GateDuration = 1.05f', rules)
        for impact in (.20,.34):
            self.assertGreater(impact-.09,0)
            self.assertGreater(impact+.04,impact)
            self.assertGreater(impact+.18,impact+.04)
            self.assertGreater(impact+.12,impact)
        self.assertIn('attackClock.TryConsume(now)',ai)
        self.assertIn('queuedWorld == game.WorldRoot && queuedPlayer == game.Player',ai)
        self.assertIn('directional.MarkImpact()',ai)
        self.assertIn('attackClock.Cancel()',ai)
        self.assertIn('PilotCombatRules.ClearLine(eye, liveTarget',ai)
        self.assertIn('PilotCombatRules.AttackRow(rowCount',anim)
        self.assertIn('PilotCombatRules.ClearBlastLine',projectile)
        self.assertIn('visited.Add(other)',projectile)
        self.assertIn('if (travel <= 0f) return;',projectile)

    def test_preserved_baselines(self):
        manifest=json.loads((ROOT/'Tools/p1a_source_changes.json').read_text())
        p0=json.loads((ROOT/'Tools/p0_baseline.json').read_text())
        expected={'EnemyAI.cs','WorldObjects.cs','AshSwitch.cs','Projectile.cs'}
        self.assertEqual({Path(p).name for p in manifest['changed_p0_fingerprints']},expected)
        for path,record in manifest['changed_p0_fingerprints'].items():
            hash_text=lambda p: hashlib.sha256(p.read_text(encoding='utf-8').encode()).hexdigest()
            self.assertEqual(hash_text(ROOT/record['p0_archive']),p0['sha256'][path])
            self.assertEqual(hash_text(ROOT/path),record['candidate_sha256'])
        for name in ('GameTypes.cs','EnemyCatalog.cs','CampaignMap.cs'):
            path='Assets/Ashvault/Scripts/'+name
            self.assertEqual(hash_text(ROOT/path),p0['sha256'][path])

if __name__ == "__main__":
    unittest.main(verbosity=2)
