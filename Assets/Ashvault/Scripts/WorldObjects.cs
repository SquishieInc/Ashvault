using UnityEngine;

namespace Ashvault
{
    public interface IUsable { void Use(AshPlayer actor); }

    public sealed class KeyPickup : MonoBehaviour
    {
        public SigilKey Kind;
        private void OnTriggerEnter(Collider other)
        {
            var player = other.GetComponent<AshPlayer>();
            if (player == null) return;
            player.Owner.AcquireKey(Kind);
            Destroy(gameObject);
        }
    }

    public sealed class WeaponPickup : MonoBehaviour
    {
        public HeroClass ClassRequired;
        private void OnTriggerEnter(Collider other)
        {
            var player = other.GetComponent<AshPlayer>();
            if (player == null || player.Kind != ClassRequired) return;
            player.UnlockWeapon();
            Destroy(gameObject);
        }
    }

    public sealed class HealthPickup : MonoBehaviour
    {
        public int Amount = 35;
        private void OnTriggerEnter(Collider other)
        {
            var player = other.GetComponent<AshPlayer>();
            if (player == null || player.Health >= player.MaxHealth) return;
            player.Heal(Amount);
            Destroy(gameObject);
        }
    }

    // Visual child moves; original collider remains at the authored cell.
    internal static class GateVisual
    {
        public static Transform Create(GameObject barrier)
        {
            var original = barrier.GetComponent<MeshRenderer>();
            var filter = barrier.GetComponent<MeshFilter>();
            var panel = new GameObject("MOVING / SEAL VISUAL");
            panel.transform.SetParent(barrier.transform, false);
            panel.AddComponent<MeshFilter>().sharedMesh = filter.sharedMesh;
            var renderer = panel.AddComponent<MeshRenderer>();
            renderer.sharedMaterials = original.sharedMaterials;
            renderer.shadowCastingMode = original.shadowCastingMode;
            renderer.receiveShadows = original.receiveShadows;
            original.enabled = false;
            return panel.transform;
        }
    }

    public sealed class LockedDoor : MonoBehaviour, IUsable
    {
        private AshGame owner;
        private DungeonMap map;
        private int x, z;
        private char symbol;
        private bool opening, opened;
        private float started;
        private Collider barrier;
        private Transform movingVisual;
        private float openedAmount;
        public float OpenAmount => openedAmount;
        public bool IsOpening => opening;
        public bool IsOpen => opened;
        public char Symbol => symbol;
        private const float TileSlide = DungeonMap.Tile*1.25f;
        public bool Matches(int cellX,int cellZ) => x==cellX && z==cellZ;

        public void Configure(AshGame game, DungeonMap level, int cellX, int cellZ, char gate)
        {
            owner = game; map = level; x = cellX; z = cellZ; symbol = gate;
            barrier = GetComponent<Collider>();
            if (symbol != 'A') movingVisual = GateVisual.Create(gameObject);
        }

        public void Use(AshPlayer actor) => TryOpen(actor);

        public bool TryOpen(AshPlayer actor)
        {
            if (!PilotCombatRules.CurrentActor(owner, actor) || owner.Map != map ||
                !gameObject.activeInHierarchy) return false;
            int keys = PilotCombatRules.KeyMask(owner.Bronze, owner.Azure, owner.Crimson);
            if (!PilotCombatRules.GateAllowed(symbol, keys, actor.Kind))
            {
                string needed = symbol == 'B' ? "BRONZE" : symbol == 'A' ? "AZURE" :
                    symbol == 'C' ? "CRIMSON" : "ALL THREE";
                if (symbol >= '1' && symbol <= '8')
                    owner.Notify("SEALED: " + GameCatalog.Title((HeroClass)(symbol - '1')) + " PATH");
                else owner.Notify("SEALED: " + needed + " SIGIL REQUIRED");
                AshAudio.OneShot("door_locked",transform.position,.42f);
                return false;
            }
            if (opening || opened) return true;
            opening = true;
            started = Time.time;
            owner.Notify("THE STONE SEAL RISES");
            AshAudio.OneShot("door_open",transform.position,.9f);
            return true;
        }

        private void Update()
        {
            if (!opening || owner == null || owner.Phase != GamePhase.Playing || owner.Map != map) return;
            float percent = Mathf.Clamp01((Time.time - started) / PilotCombatRules.GateDuration);
            openedAmount = Mathf.SmoothStep(0f, 1f, percent);
            // Azure wings are animated by SplitDoorFacade; all colliders stay put.
            if (movingVisual != null)
            {
                Vector3 displacement = symbol == 'C' ? Vector3.right * (TileSlide * openedAmount) :
                    Vector3.up * (5.25f * openedAmount);
                movingVisual.localPosition = transform.InverseTransformVector(displacement);
            }
            if (percent < 1f) return;
            barrier.enabled = false;
            map.Unseal(x, z);
            opened = true; opening = false;
            enabled = false;
        }
    }

    public sealed class SecretWall : MonoBehaviour, IUsable
    {
        private DungeonMap map;
        private int x, z;
        private bool opening;
        private float started;
        private Collider barrier;
        private Transform movingVisual;
        private AshGame owner;

        public void Configure(DungeonMap grid, int cellX, int cellZ)
        {
            map = grid; x = cellX; z = cellZ;
            owner = AshGame.Instance;
            barrier = GetComponent<Collider>();
            movingVisual = GateVisual.Create(gameObject);
        }
        public void Use(AshPlayer actor)
        {
            if (opening || !PilotCombatRules.CurrentActor(owner, actor) || owner.Map != map) return;
            opening = true;
            started = Time.time;
            owner.CollectSecret();
            AshAudio.OneShot("secret_reveal",transform.position,.82f);
        }
        private void Update()
        {
            if (!opening || owner == null || owner.Phase != GamePhase.Playing || owner.Map != map) return;
            float percent = Mathf.Clamp01((Time.time - started) / .9f);
            movingVisual.localPosition = transform.InverseTransformVector(Vector3.up * (5.8f * percent));
            if (percent < 1f) return;
            barrier.enabled = false;
            map.Unseal(x, z);
            enabled = false;
        }
    }

    public sealed class ExitSeal : MonoBehaviour
    {
        private void OnTriggerEnter(Collider other)
        {
            var player = other.GetComponent<AshPlayer>();
            if (player != null) player.Owner.FinishLevel();
        }
        // If the player reaches the portal before killing the boss, standing
        // inside should still complete the level once the boss is defeated.
        private void OnTriggerStay(Collider other)
        {
            var player = other.GetComponent<AshPlayer>();
            if (player == null || player.Owner.Phase != GamePhase.Playing) return;
            var game = player.Owner;
            if (game.Bronze && game.Azure && game.Crimson &&
                (game.CurrentBoss == null || game.CurrentBoss.Health <= 0)) game.FinishLevel();
        }
    }

    public sealed class PickupSpin : MonoBehaviour
    {
        private float y;
        private void Start() { y = transform.position.y; }
        private void Update()
        {
            transform.Rotate(0, Time.deltaTime * 45f, 0, Space.World);
            var p = transform.position;
            p.y = y + Mathf.Sin(Time.time * 2.2f) * .09f;
            transform.position = p;
        }
    }
}
