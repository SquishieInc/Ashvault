using System;
using System.Collections;
using System.Linq;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Ashvault.EditorTools
{
    // Editor-only synthetic lifecycle probe. It deliberately invokes public commands;
    // it is not a physical route, input, sprite visual or performance acceptance test.
    public static class AshvaultP0SmokeMenu
    {
        private const string Menu = "Tools/Ashvault/Run P0 Play Mode Smoke";
        private static IEnumerator steps;
        private static int lastFrame, checks, errors;
        private static double deadline;

        [MenuItem(Menu, true)]
        private static bool CanRun() => EditorApplication.isPlaying &&
            !EditorApplication.isPaused && steps == null && AshGame.Instance != null &&
            AshGame.Instance.Phase == GamePhase.ClassSelect;

        [MenuItem(Menu)]
        private static void Run()
        {
            checks = errors = 0;
            lastFrame = -1;
            deadline = EditorApplication.timeSinceStartup + 180;
            steps = Execute(AshGame.Instance);
            Application.logMessageReceived += Capture;
            EditorApplication.update += Tick;
            EditorApplication.playModeStateChanged += PlayModeChanged;
            Debug.Log("P0 smoke started. Do not provide keyboard, mouse or controller input.");
        }

        private static void Capture(string message, string stack, LogType type)
        {
            if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert ||
                type == LogType.Warning) errors++;
        }

        private static void PlayModeChanged(PlayModeStateChange state)
        {
            if (state == PlayModeStateChange.ExitingPlayMode) Stop("ABORTED: left Play Mode");
        }

        private static void Tick()
        {
            if (EditorApplication.timeSinceStartup > deadline)
            {
                Stop("FAIL: timeout"); return;
            }
            if (lastFrame == Time.frameCount) return;
            lastFrame = Time.frameCount;
            try
            {
                if (!steps.MoveNext())
                    Stop(errors == 0 ? null : "FAIL: " + errors + " Console warnings/errors during smoke");
            }
            catch (Exception e) { Stop("FAIL: " + e.Message); }
        }

        private static void Stop(string error)
        {
            EditorApplication.update -= Tick;
            EditorApplication.playModeStateChanged -= PlayModeChanged;
            Application.logMessageReceived -= Capture;
            steps = null;
            if (EditorApplication.isPlaying && AshGame.Instance != null)
                AshGame.Instance.ReturnToClasses();
            if (error == null) Debug.Log("P0 SMOKE PASS: " + checks + " assertions; 10 cycles; synthetic commands only.");
            else Debug.LogError("P0 SMOKE " + error + " (" + checks + " assertions before stop)");
        }

        private static void Require(bool condition, string description)
        {
            if (!condition) throw new InvalidOperationException(description);
            checks++;
        }

        private static void CheckState(AshGame game, bool inMap)
        {
            var listeners = Object.FindObjectsByType<AudioListener>(FindObjectsSortMode.None);
            Require(listeners.Count(x => x.isActiveAndEnabled) == 1, "Exactly one active audio listener");
            var cameras = Object.FindObjectsByType<Camera>(FindObjectsSortMode.None);
            Require(cameras.Count(x => x.isActiveAndEnabled && x.targetTexture == null && x.targetDisplay == 0) == 1,
                "Exactly one active presentation camera");
            if (inMap)
            {
                Require(game.Phase == GamePhase.Playing && game.Player != null && game.WorldRoot != null,
                    "Playing with a live player and map");
                Camera eye = game.PlayerCamera;
                Require(eye != null && eye.isActiveAndEnabled && eye.CompareTag("MainCamera"), "Active FPS camera");
                Require(eye.GetComponent<AudioListener>().isActiveAndEnabled, "Listener belongs to eye");
                RenderTexture rt = eye.targetTexture;
                Require(rt != null && rt.IsCreated() && rt.width == 426 && rt.height == 240,
                    "Valid 426x240 render target");
            }
            else
            {
                Require(game.Phase == GamePhase.ClassSelect && game.Player == null && game.WorldRoot == null &&
                    game.PlayerCamera == null, "Clean class menu");
                Require(Time.timeScale == 1f, "Time scale restored");
                Require(cameras.Count(x => x.isActiveAndEnabled && x.targetTexture != null) == 0, "No active FPS camera");
            }
        }

        private static IEnumerator Execute(AshGame game)
        {
            // Each cycle includes a restart and return; all 8 classes and 3 episodes appear.
            CheckState(game, false);
            RenderTexture stableTarget = null;
            for (int i = 0; i < 10; i++)
            {
                var hero = (HeroClass)(i % GameCatalog.ClassCount);
                game.ChooseEpisode(i % CampaignCatalog.Episodes + 1);
                game.StartRun(hero);
                CheckState(game, true);
                Require(game.Player.Kind == hero && game.CurrentEpisode == i % CampaignCatalog.Episodes + 1 &&
                    game.CurrentMapNumber == 1, "Correct class/episode/map");
                Require(game.Player.Health == GameCatalog.MaxHealth(hero) && !game.Player.HasUpgrade, "Fresh class start");
                if (stableTarget == null) stableTarget = game.PlayerCamera.targetTexture;
                Require(game.PlayerCamera.targetTexture == stableTarget, "Reused render target");
                yield return null;
                game.SetPaused(true);
                Require(game.Phase == GamePhase.Paused && Time.timeScale == 0f, "Pause");
                game.SetPaused(false);
                Require(game.Phase == GamePhase.Playing && Time.timeScale == 1f, "Resume");
                game.Player.TakeDamage(10000);
                Require(game.Phase == GamePhase.Defeat && game.Player.Health == 0, "Defeat");
                var oldRoot = game.WorldRoot;
                var oldPawn = game.Player.gameObject;
                var oldCamera = game.PlayerCamera;
                game.RestartMap();
                CheckState(game, true);
                Require(!oldRoot.activeInHierarchy && !oldPawn.activeInHierarchy && oldCamera.targetTexture == null,
                    "Old hierarchy immediately inactive and detached");
                Require(game.WorldRoot != oldRoot && game.Player.gameObject != oldPawn && !game.Bronze && !game.Azure &&
                    !game.Crimson && game.Kills == 0 && game.SecretsFound == 0, "Fresh restart state");
                Require(game.PlayerCamera.targetTexture == stableTarget, "Same RT after restart");
                yield return null;
                yield return null;
                Require(oldRoot == null && oldPawn == null && oldCamera == null, "Deferred destruction completed");
                oldRoot = game.WorldRoot;
                oldPawn = game.Player.gameObject;
                game.ReturnToClasses();
                CheckState(game, false);
                Require(!oldRoot.activeInHierarchy && !oldPawn.activeInHierarchy, "Retired map inactive at return");
                yield return null;
                yield return null;
                Require(oldRoot == null && oldPawn == null, "Retired map destroyed");
                Require(Object.FindObjectsByType<OwnedRuntimeMesh>(FindObjectsSortMode.None).Length == 0,
                    "No active generated mesh owners in menu");
            }
            // Synthetic command verification: not evidence of real key pickup, traversal or boss combat.
            game.ChooseEpisode(1);
            game.StartRun(HeroClass.Knight);
            CheckState(game, true);
            game.FinishLevel();
            Require(game.Phase == GamePhase.Playing, "Exit rejected without sigils");
            game.Player.UnlockWeapon();
            game.Player.TakeDamage(10);
            HeroCarry carry = game.Player.SaveCarry();
            for (int map = 1; map <= 3; map++)
            {
                game.AcquireKey(SigilKey.Bronze);
                game.AcquireKey(SigilKey.Azure);
                game.AcquireKey(SigilKey.Crimson);
                if (map == 3)
                {
                    Require(game.CurrentBoss != null && game.CurrentBoss.Health > 0, "Finale boss exists");
                    game.FinishLevel();
                    Require(game.Phase == GamePhase.Playing, "Living boss vetoes exit");
                    game.CurrentBoss.TakeDamage(10000);
                    Require(game.CurrentBoss == null, "Killed boss untracked");
                }
                game.FinishLevel();
                Require(game.Phase == GamePhase.Victory, "Victory after requirements");
                game.AdvanceLevel();
                CheckState(game, true);
                var restored = game.Player.SaveCarry();
                Require(restored.Health == carry.Health && restored.PrimaryAmmo == carry.PrimaryAmmo &&
                    restored.SecondaryAmmo == carry.SecondaryAmmo && restored.HasUpgrade == carry.HasUpgrade &&
                    restored.UsingUpgrade == carry.UsingUpgrade, "Carry restored exactly");
                Require(!game.Bronze && !game.Azure && !game.Crimson, "Sigils reset per map");
                Require(game.CurrentEpisode == (map == 3 ? 2 : 1) &&
                    game.CurrentMapNumber == (map == 3 ? 1 : map + 1), "Map/episode advance");
                yield return null;
            }
            game.ReturnToClasses();
            yield return null;
            yield return null;
            CheckState(game, false);
        }
    }
}
