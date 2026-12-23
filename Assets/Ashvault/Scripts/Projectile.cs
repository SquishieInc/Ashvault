using System.Collections.Generic;
using UnityEngine;

namespace Ashvault
{
    public sealed class Projectile : MonoBehaviour
    {
        private Vector3 direction;
        private float speed, remainingRange, blastRadius;
        private int damage;
        private bool hostile;
        private AshPlayer shooter;
        private Transform launchOwner;

        public static void Create(Vector3 position, Vector3 direction, WeaponSpec weapon, AshPlayer owner)
        {
            // Do not skip through a wall during the camera-to-muzzle offset.
            if (!PilotCombatRules.ClearMuzzle(owner.View.transform.position, position, owner.transform))
                position = owner.View.transform.position;
            var go = VisualFactory.Billboard(weapon.ProjectileSprite, position,
                weapon.BlastRadius > 0f ? new Vector2(1.2f, 1.2f) : new Vector2(.65f, .65f),
                "PLAYER PROJECTILE / " + weapon.Name);
            go.transform.SetParent(owner.Owner.WorldRoot.transform);
            VisualFactory.SetSpriteTint(go.GetComponent<SpriteRenderer>(), weapon.Tint);
            var projectile = go.AddComponent<Projectile>();
            projectile.direction = direction.normalized;
            projectile.speed = weapon.ProjectileSpeed;
            projectile.remainingRange = weapon.Range;
            projectile.damage = owner.AttackDamage(weapon.Damage);
            projectile.blastRadius = weapon.BlastRadius;
            projectile.shooter = owner;
            projectile.launchOwner = owner.transform;
        }

        public static void CreateEnemy(Vector3 position, Vector3 direction, int damage,
            float projectileSpeed, Color tint, EnemyAI source)
        {
            var go = VisualFactory.Billboard("projectile_orb", position,
                new Vector2(.70f, .70f), "ENEMY / SPELL BOLT");
            VisualFactory.SetSpriteTint(go.GetComponent<SpriteRenderer>(), tint);
            if (AshGame.Instance != null && AshGame.Instance.WorldRoot != null)
                go.transform.SetParent(AshGame.Instance.WorldRoot.transform);
            var projectile = go.AddComponent<Projectile>();
            projectile.direction = direction.normalized;
            projectile.speed = projectileSpeed;
            projectile.remainingRange = 45f;
            projectile.damage = damage;
            projectile.hostile = true;
            projectile.launchOwner = source == null ? null : source.transform;
        }

        private bool IsLaunchOwner(Collider collider) => launchOwner != null &&
            (collider.transform == launchOwner || collider.transform.IsChildOf(launchOwner));

        private bool TrySweptHit(float travel, out RaycastHit nearest)
        {
            if (!Physics.SphereCast(transform.position, .15f, direction, out nearest,
                travel, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)) return false;
            if (!IsLaunchOwner(nearest.collider)) return true;
            // Rare near-muzzle fallback: skip only the owner, not other actors
            // or walls. Preserve nearest obstruction without a per-frame allocation.
            bool found = false;
            foreach (RaycastHit hit in Physics.SphereCastAll(transform.position, .15f, direction,
                travel, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            {
                if (IsLaunchOwner(hit.collider)) continue;
                if (!found || hit.distance < nearest.distance) { nearest = hit; found = true; }
            }
            return found;
        }

        private void Update()
        {
            if (AshGame.Instance == null || AshGame.Instance.Phase != GamePhase.Playing) return;
            if (remainingRange <= 0f) { Destroy(gameObject); return; }
            float travel = Mathf.Min(speed * Time.deltaTime, remainingRange);
            if (travel <= 0f) return; // Paused/resume boundary does not consume the bolt.
            if (TrySweptHit(travel, out RaycastHit hit))
            {
                if (hostile)
                {
                    var victim = hit.collider.GetComponentInParent<AshPlayer>();
                    if (victim != null) victim.TakeDamage(damage);
                }
                else
                {
                    if (shooter != null) shooter.Owner.AlertEnemies(hit.point, 11f);
                    var struck = hit.collider.GetComponentInParent<EnemyAI>();
                    if (struck != null) struck.TakeDamage(damage, shooter);
                    if (blastRadius > 0f)
                    {
                        var visited = new HashSet<EnemyAI>();
                        if (struck != null) visited.Add(struck);
                        foreach (var collider in Physics.OverlapSphere(hit.point, blastRadius,
                            Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
                        {
                            var other = collider.GetComponentInParent<EnemyAI>();
                            if (other == null || visited.Contains(other)) continue;
                            // Start on the struck side of the surface, not inside it.
                            Vector3 origin = hit.point + hit.normal * .025f;
                            if (!PilotCombatRules.ClearBlastLine(origin, collider.ClosestPoint(origin))) continue;
                            visited.Add(other);
                            other.TakeDamage(Mathf.RoundToInt(damage * .65f), shooter);
                        }
                    }
                }
                AshAudio.OneShot("weapon_impact", hit.point, .43f);
                if (hit.collider.GetComponentInParent<EnemyAI>() == null &&
                    hit.collider.GetComponentInParent<AshPlayer>() == null)
                    ImpactDecal.Place(hostile ? "rune_impact" : "scorch",hit.point,hit.normal,.45f);
                Destroy(gameObject);
                return;
            }
            transform.position += direction * travel;
            remainingRange -= travel;
        }
    }
}
