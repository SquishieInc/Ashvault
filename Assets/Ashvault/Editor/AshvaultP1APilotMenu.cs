#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Ashvault.EditorTools
{
    // Editor-only, in Play Mode from the class menu. No assets are modified.
    public static class AshvaultP1APilotMenu
    {
        private const string Menu = "Tools/Ashvault/Run P1A Pilot QA";
        private static IEnumerator steps;
        private static int assertions, lastFrame, errors;
        private static double deadline;

        [MenuItem(Menu, true)]
        private static bool CanRun() => EditorApplication.isPlaying && !EditorApplication.isPaused &&
            steps == null && AshGame.Instance != null && AshGame.Instance.Phase == GamePhase.ClassSelect;

        [MenuItem(Menu)]
        private static void Run()
        {
            assertions = errors = 0; lastFrame = -1;
            deadline = EditorApplication.timeSinceStartup + 180;
            steps = Execute(AshGame.Instance);
            Application.logMessageReceived += Capture;
            EditorApplication.update += Tick;
            EditorApplication.playModeStateChanged += OnPlayModeChanged;
            Debug.Log("P1A QA started. Do not provide input; synthetic arena/gates will be retired.");
        }

        private static void Capture(string message, string stack, LogType type)
        {
            if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert ||
                type == LogType.Warning) errors++;
        }

        private static void OnPlayModeChanged(PlayModeStateChange state)
        {
            if (state == PlayModeStateChange.ExitingPlayMode) Stop("ABORTED: exited Play Mode");
        }

        private static void Tick()
        {
            if (EditorApplication.timeSinceStartup > deadline) { Stop("FAIL: timeout"); return; }
            if (lastFrame == Time.frameCount) return;
            lastFrame = Time.frameCount;
            try { if (!steps.MoveNext()) Stop(errors == 0 ? null : "FAIL: Console warnings/errors: " + errors); }
            catch (Exception e) { Stop("FAIL: " + e.Message); }
        }

        private static void Stop(string failure)
        {
            EditorApplication.update -= Tick;
            EditorApplication.playModeStateChanged -= OnPlayModeChanged;
            Application.logMessageReceived -= Capture;
            (steps as IDisposable)?.Dispose(); steps = null;
            if (EditorApplication.isPlaying && AshGame.Instance != null) AshGame.Instance.ReturnToClasses();
            if (failure == null) Debug.Log("P1A PILOT QA PASS: " + assertions + " assertions; synthetic arena and gates.");
            else Debug.LogError("P1A PILOT QA " + failure + " (" + assertions + " assertions before stop)");
        }

        private static void Require(bool condition, string test)
        {
            if (!condition) throw new InvalidOperationException(test);
            assertions++;
        }

        private static void Rules()
        {
            for (int i = 0; i < 8; i++)
            {
                foreach (float offset in new[] { -22.4f, 0f, 22.4f })
                    Require(PilotCombatRules.DirectionIndex(Quaternion.Euler(0f, i * 45f + offset, 0f)
                        * Vector3.forward) == i, "Eight direction sectors");
                Require(PilotCombatRules.DirectionIndex(Quaternion.Euler(0f, i * 45f + 22.6f, 0f)
                    * Vector3.forward) == (i + 1) % 8, "Direction boundary");
            }
            foreach (int rows in new[] { 6, 11 })
            {
                var rects = new HashSet<Rect>();
                for (int row = 0; row < rows; row++)
                for (int direction = 0; direction < 8; direction++)
                {
                    Rect rect = PilotCombatRules.FrameRect(rows, row, direction);
                    Require(rect == new Rect(96 * direction, 144 * (rows - 1 - row), 96, 144) &&
                        rects.Add(rect), "Atlas top-origin unique cell");
                }
            }
            for (int keys = 0; keys < 8; keys++)
            {
                Require(PilotCombatRules.KeyMask((keys & 1) != 0, (keys & 2) != 0, (keys & 4) != 0) == keys,
                    "Key mask");
                for (int hero = 0; hero < 8; hero++)
                foreach (char gate in "BACZ12345678")
                {
                    bool expected = gate == 'B' ? (keys % 2 == 1) : gate == 'A' ? (keys / 2 % 2 == 1) :
                        gate == 'C' ? keys >= 4 : gate == 'Z' ? keys == 7 : gate == '1' + hero;
                    Require(PilotCombatRules.GateAllowed(gate, keys, (HeroClass)hero) == expected, "Gate truth table");
                }
            }
            Require(!PilotCombatRules.GateAllowed('?', 7, HeroClass.Knight), "Unknown gate rejected");
            foreach (float delay in new[] { PilotCombatRules.NormalImpactDelay, PilotCombatRules.BossImpactDelay })
            {
                var clock = new PilotAttackClock();
                Require(clock.TryBegin(10f, delay), "Begin clock");
                Require(!clock.TryBegin(10f, delay), "Duplicate begin rejected");
                Require(!clock.TryConsume(clock.DueAt - .001f), "Before impact rejected");
                Require(clock.TryConsume(clock.DueAt) && !clock.TryConsume(clock.DueAt + 1f), "One impact only");
                Require(clock.TryBegin(20f, delay), "Next attack allowed");
                clock.Cancel();
                Require(!clock.TryConsume(30f), "Cancelled impact rejected");
                Require(PilotCombatRules.AttackRow(11, 0f, delay, -1f) == 3, "Windup");
                Require(PilotCombatRules.AttackRow(11, delay, delay, 0f) == 4, "Impact strike");
                Require(PilotCombatRules.AttackRow(11, delay + 1f, delay, -1f) == 4, "Late frame cannot skip strike");
                Require(PilotCombatRules.AttackRow(11, delay + .05f, delay, .05f) == 5, "Recovery");
                Require(PilotCombatRules.AttackRow(11, delay + .18f, delay, .18f) == -1, "Return to idle");
                Require(PilotCombatRules.AttackRow(6, delay, delay, 0f) == 3 &&
                    PilotCombatRules.AttackRow(6, delay + .12f, delay, .12f) == -1, "Legacy strike includes impact");
            }
            Require(!new PilotAttackClock().TryBegin(0f, 0f) &&
                !new PilotAttackClock().TryBegin(float.NaN, .2f), "Invalid clock inputs");
        }

        private static GameObject Cube(Transform root, string label, Vector3 position, Vector3 scale)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = "P1A QA ONLY / " + label;
            go.transform.SetParent(root, true); go.transform.position = position; go.transform.localScale = scale;
            return go;
        }

        private static IEnumerable WaitUntil(Func<bool> condition, string label)
        {
            float limit = Time.realtimeSinceStartup + 8f;
            while (!condition())
            {
                if (Time.realtimeSinceStartup > limit) throw new InvalidOperationException("Timed out: " + label);
                yield return null;
            }
        }
        private static IEnumerable WaitSeconds(float duration)
        {
            float until = Time.time + duration;
            while (Time.time < until) yield return null;
        }

        private static EnemyAI PlaceEnemy(AshGame game, EnemyArchetype kind, Vector3 position)
        {
            EnemyAI enemy = EnemyFactory.Spawn(game, kind, game.Map.Locate('P'), false, true);
            Require(enemy != null, "Runtime enemy factory");
            var controller = enemy.GetComponent<CharacterController>();
            controller.enabled = false;
            enemy.transform.position = position;
            enemy.transform.rotation = Quaternion.LookRotation(Vector3.forward);
            controller.enabled = true;
            Physics.SyncTransforms();
            return enemy;
        }

        private static void MovePlayer(AshGame game, Vector3 pos)
        {
            var motor = game.Player.GetComponent<CharacterController>();
            motor.enabled = false; game.Player.transform.position = pos; motor.enabled = true;
            Physics.SyncTransforms();
        }

        private static IEnumerator Execute(AshGame game)
        {
            Rules();
            game.ChooseEpisode(1); game.StartRun(HeroClass.Knight);
            Require(game.Phase == GamePhase.Playing && game.WorldRoot != null, "Pilot map loaded");
            // Isolate the synthetic player from uncontrolled map encounters.
            Vector3 origin = new Vector3(1000f, 0f, 1000f);
            Cube(game.WorldRoot.transform, "floor", origin + Vector3.down * .25f, new Vector3(50f,.5f,50f));
            MovePlayer(game, origin + new Vector3(0f,.15f,1.7f));
            foreach (char symbol in "BAC")
            {
                var coords = game.Map.Locate(symbol);
                var door = game.WorldRoot.GetComponentsInChildren<LockedDoor>().Single(d => d.Symbol == symbol);
                var lever = game.WorldRoot.GetComponentsInChildren<AshSwitch>().FirstOrDefault(s => s.Target == door);
                Require(lever != null, "Authored switch " + symbol);
                var barrier = door.GetComponent<Collider>();
                Vector3 anchor = door.transform.position;
                Require(barrier.enabled && !game.Map.IsOpen(coords.x, coords.y), "Initially sealed " + symbol);
                lever.Use(game.Player);
                Require(!lever.IsPressed && !door.IsOpening && !door.IsOpen, "Rejected switch without sigil");
                game.AcquireKey(symbol == 'B' ? SigilKey.Bronze : symbol == 'A' ? SigilKey.Azure : SigilKey.Crimson);
                lever.Use(game.Player);
                Require(lever.IsPressed && door.IsOpening && barrier.enabled, "Eligible switch accepted");
                Require(door.TryOpen(game.Player), "Idempotent duplicate opening");
                foreach (var step in WaitUntil(() => door.OpenAmount > .15f, "gate motion")) yield return step;
                Require(door.OpenAmount < 1f && door.transform.position == anchor && barrier.enabled &&
                    !game.Map.IsOpen(coords.x, coords.y), "Stationary collision and nav during motion");
                game.SetPaused(true);
                float paused = door.OpenAmount;
                yield return null; yield return null;
                Require(door.OpenAmount == paused && barrier.enabled, "Gate animation paused");
                game.SetPaused(false);
                foreach (var step in WaitUntil(() => door.IsOpen, "gate opens")) yield return step;
                Require(!door.IsOpening && door.OpenAmount == 1f && !barrier.enabled &&
                    game.Map.IsOpen(coords.x, coords.y), "Atomic gate release " + symbol);
                Require(door.TryOpen(game.Player) && door.IsOpen && door.OpenAmount == 1f, "Re-use stays open");
            }

            // Actual EnemyAI, controller and physics on temporary floor.
            MovePlayer(game, origin + new Vector3(0f,.15f,1.7f));
            var enemy = PlaceEnemy(game, EnemyArchetype.SkeletonReaver, origin + Vector3.up * .1f);
            int hp = game.Player.Health;
            foreach (var step in WaitUntil(() => enemy.AttackPending, "Reaver windup")) yield return step;
            game.SetPaused(true);
            yield return null; yield return null;
            Require(enemy.AttackPending && game.Player.Health == hp, "Pause freezes pending impact");
            game.SetPaused(false);
            foreach (var step in WaitUntil(() => enemy.ResolvedAttackCount == 1, "Reaver impact")) yield return step;
            int expected = Mathf.Max(1, Mathf.RoundToInt(enemy.Spec.Damage * GameCatalog.IncomingMultiplier(game.Player.Kind)));
            Require(game.Player.Health == hp - expected, "One correct melee damage event");
            enemy.gameObject.SetActive(false);

            MovePlayer(game, origin + new Vector3(0f,.15f,1.7f));
            enemy = PlaceEnemy(game, EnemyArchetype.SkeletonReaver, origin + Vector3.up * .1f);
            hp = game.Player.Health;
            foreach (var step in WaitUntil(() => enemy.AttackPending, "retreat windup")) yield return step;
            MovePlayer(game, origin + new Vector3(0f,.15f,10f));
            foreach (var step in WaitUntil(() => enemy.ResolvedAttackCount == 1, "retreat resolution")) yield return step;
            Require(game.Player.Health == hp, "Retreat prevents damage");
            enemy.gameObject.SetActive(false);

            MovePlayer(game, origin + new Vector3(0f,.15f,1.7f));
            enemy = PlaceEnemy(game, EnemyArchetype.SkeletonReaver, origin + Vector3.up * .1f);
            foreach (var step in WaitUntil(() => enemy.AttackPending, "death windup")) yield return step;
            hp = game.Player.Health;
            enemy.TakeDamage(10000);
            Require(!enemy.AttackPending, "Dead attacker cancels queued impact");
            foreach (var step in WaitSeconds(.35f)) yield return step;
            Require(game.Player.Health == hp, "No strike after death");

            MovePlayer(game, origin + new Vector3(0f,.15f,8f));
            enemy = PlaceEnemy(game, EnemyArchetype.HexCultist, origin + Vector3.up * .1f);
            foreach (var step in WaitUntil(() => enemy.AttackPending, "Cultist windup")) yield return step;
            var wall = Cube(game.WorldRoot.transform, "cover", origin + new Vector3(0f,2f,4f), new Vector3(12f,4f,.5f));
            Physics.SyncTransforms();
            Require(!PilotCombatRules.ClearLine(enemy.transform.position + Vector3.up,
                game.Player.transform.position + Vector3.up, game.Player.transform), "Solid cover blocks line");
            Require(!PilotCombatRules.ClearBlastLine(origin + Vector3.up, origin + new Vector3(0f,1f,8f)),
                "Solid cover blocks splash");
            Require(!PilotCombatRules.ClearMuzzle(origin + Vector3.up, origin + new Vector3(0f,1f,8f),
                enemy.transform), "Muzzle query rejects intervening architecture");
            hp = game.Player.Health;
            int projectiles = game.WorldRoot.GetComponentsInChildren<Projectile>().Length;
            foreach (var step in WaitUntil(() => enemy.ResolvedAttackCount == 1, "Cultist blocked impact")) yield return step;
            Require(game.Player.Health == hp && game.WorldRoot.GetComponentsInChildren<Projectile>().Length == projectiles,
                "Blocked ranged impact cannot launch a bolt");
            wall.SetActive(false); Physics.SyncTransforms();
            Require(PilotCombatRules.ClearLine(enemy.transform.position + Vector3.up,
                game.Player.transform.position + Vector3.up, game.Player.transform), "Line clear with cover removed");
            Require(PilotCombatRules.ClearBlastLine(origin + Vector3.up, origin + new Vector3(0f,1f,8f)),
                "Clear splash line when architecture removed");
            foreach (var step in WaitUntil(() => enemy.ResolvedAttackCount == 2, "Cultist clear impact")) yield return step;
            Require(game.WorldRoot.GetComponentsInChildren<Projectile>().Length == projectiles + 1,
                "Clear ranged impact launches exactly one bolt");
            game.ReturnToClasses();
            yield return null; yield return null;
            Require(game.Phase == GamePhase.ClassSelect && game.WorldRoot == null, "QA arena retired");
        }
    }
}
#endif
