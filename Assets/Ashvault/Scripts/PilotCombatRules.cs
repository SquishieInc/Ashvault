using System;
using UnityEngine;

namespace Ashvault
{
    // P1A rules in the existing runtime assembly; no new dependencies.
    public sealed class PilotAttackClock
    {
        public bool Pending { get; private set; }
        public float DueAt { get; private set; }
        public bool TryBegin(float now, float delay)
        {
            if (Pending || float.IsNaN(now) || float.IsInfinity(now) ||
                float.IsNaN(delay) || float.IsInfinity(delay) || delay <= 0f) return false;
            float due = now + delay;
            if (float.IsInfinity(due) || due <= now) return false;
            DueAt = due;
            Pending = true;
            return true;
        }
        public bool TryConsume(float now)
        {
            if (!Pending || float.IsNaN(now) || float.IsInfinity(now) || now < DueAt) return false;
            Pending = false;
            return true;
        }
        public void Cancel() => Pending = false;
    }

    public static class PilotCombatRules
    {
        public const float NormalImpactDelay = .20f;
        public const float BossImpactDelay = .34f;
        public const float GateDuration = 1.05f;
        public const int Directions = 8, CellWidth = 96, CellHeight = 144;

        public static int DirectionIndex(Vector3 localDirection) =>
            (Mathf.RoundToInt(Mathf.Atan2(localDirection.x, localDirection.z) * Mathf.Rad2Deg / 45f) + 8) % 8;

        public static Rect FrameRect(int rows, int row, int direction)
        {
            if ((rows != 6 && rows != 11) || row < 0 || row >= rows ||
                direction < 0 || direction >= Directions) throw new ArgumentOutOfRangeException();
            return new Rect(direction * CellWidth, (rows - row - 1) * CellHeight, CellWidth, CellHeight);
        }

        // A pending strike cannot recover before its authoritative resolution.
        public static int AttackRow(int rows, float elapsed, float impactDelay, float sinceResolved)
        {
            if (rows != 6 && rows != 11) throw new ArgumentOutOfRangeException(nameof(rows));
            if (rows == 6) return sinceResolved < 0f || sinceResolved < .12f ? 3 : -1;
            if (sinceResolved < 0f) return elapsed < impactDelay - .09f ? 3 : 4;
            if (sinceResolved < .04f) return 4;
            return sinceResolved < .18f ? 5 : -1;
        }

        public static int KeyMask(bool bronze, bool azure, bool crimson) =>
            (bronze ? 1 : 0) | (azure ? 2 : 0) | (crimson ? 4 : 0);

        public static bool GateAllowed(char symbol, int keys, HeroClass hero)
        {
            if (symbol == 'B') return (keys & 1) != 0;
            if (symbol == 'A') return (keys & 2) != 0;
            if (symbol == 'C') return (keys & 4) != 0;
            if (symbol == 'Z') return (keys & 7) == 7;
            return symbol >= '1' && symbol <= '8' && (int)hero == symbol - '1';
        }

        public static bool CurrentActor(AshGame game, AshPlayer actor) =>
            game != null && actor != null && game.Phase == GamePhase.Playing &&
            game.Player == actor && actor.Owner == game && actor.Health > 0 && actor.isActiveAndEnabled;

        // Accept an unobstructed segment or first hit on the intended target.
        public static bool ClearLine(Vector3 origin, Vector3 target, Transform targetRoot)
        {
            Vector3 delta = target - origin;
            if (delta.sqrMagnitude < .000001f) return true;
            if (!Physics.Raycast(origin, delta.normalized, out RaycastHit hit, delta.magnitude,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)) return true;
            return targetRoot != null &&
                (hit.collider.transform == targetRoot || hit.collider.transform.IsChildOf(targetRoot));
        }

        // Muzzle clearance must ignore only the owner, not any wall behind
        // its own collider. This is short segment query performed per shot.
        public static bool ClearMuzzle(Vector3 origin, Vector3 target, Transform owner)
        {
            Vector3 delta = target - origin;
            if (delta.sqrMagnitude < .000001f) return true;
            foreach (RaycastHit hit in Physics.SphereCastAll(origin, .15f, delta.normalized, delta.magnitude,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
                if (hit.collider.transform != owner && !hit.collider.transform.IsChildOf(owner)) return false;
            return true;
        }

        // Solid architecture blocks splash; another actor does not count as
        // architecture, and each target is deduplicated by the projectile.
        public static bool ClearBlastLine(Vector3 origin, Vector3 target)
        {
            Vector3 delta = target - origin;
            if (delta.sqrMagnitude < .000001f) return true;
            foreach (RaycastHit hit in Physics.RaycastAll(origin, delta.normalized, delta.magnitude,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
                if (hit.collider.GetComponentInParent<EnemyAI>() == null &&
                    hit.collider.GetComponentInParent<AshPlayer>() == null) return false;
            return true;
        }
    }
}
