using UnityEngine;
using Scrappaw.Core;
using Scrappaw.Data;
using Scrappaw.Inventory;

namespace Scrappaw.Gameplay
{
    /// <summary>
    /// A bear trap that the cat has put down. It snaps shut on the first enemy that steps into it, holds it to the spot
    /// for a while and is spent. Bosses tear loose almost at once. Until then the cat can take it back.
    /// </summary>
    public class LaidTrap : MapInteractable
    {
        public const string ItemId = "bear_trap";
        public const float HoldSeconds = 4.5f;
        private const float Reach = 0.8f, Damage = 14f, NoiseRadius = 9f;

        private GameObject _open, _shut;
        private float _gone;
        public bool IsArmed { get; private set; } = true;

        public static LaidTrap Lay(Vector3 at, float yaw)
        {
            var go = new GameObject("LaidTrap");
            go.transform.SetPositionAndRotation(at, Quaternion.Euler(0f, yaw, 0f));
            go.AddComponent<RaidSpawned>();
            var reach = go.AddComponent<SphereCollider>();
            reach.isTrigger = true;
            reach.radius = 0.6f;
            var trap = go.AddComponent<LaidTrap>();
            trap._open = Look(go.transform, false);
            trap._shut = Look(go.transform, true);
            trap._shut.SetActive(false);
            return trap;
        }

        private void Update()
        {
            if (!IsArmed)
            {
                _gone -= Time.deltaTime;
                if (_gone <= 0f) Destroy(gameObject);
                return;
            }
            foreach (EnemyAI e in EnemyAI.ActiveEnemies)
            {
                if (e == null || !e.IsAlive || Mathf.Abs(e.FloorY - transform.position.y) > 0.4f) continue;
                Vector3 d = e.transform.position - transform.position;
                if (d.x * d.x + d.z * d.z > Reach * Reach) continue;
                Snap(e);
                return;
            }
        }

        private void Snap(EnemyAI e)
        {
            IsArmed = false;
            _open.SetActive(false);
            _shut.SetActive(true);
            _gone = HoldSeconds + 2f;
            var p = PlayerController.Instance;
            GameObject owner = p != null ? p.gameObject : gameObject;
            AudioSynth.PlayAt("trap", transform.position, 0.9f);
            NoiseSystem.Emit(transform.position, NoiseRadius, owner, true, soft: true);
            FloatingCombatText.Spawn(e.transform.position, "SẬP BẪY!", Palette.UiAccent, 1.2f);
            e.Snare(HoldSeconds);
            DamageSource.Deal(new DamageSource(null, false, transform.position), e, Damage, 5, transform.position, Vector3.zero, 0f, owner);
        }

        public override string GetPrompt(PlayerController p) => IsArmed ? "[Giữ E] Cất bẫy của mình" : "";
        public override bool CanInteract(PlayerController p) => IsArmed;
        public override float GetHoldDuration(PlayerController p) => 0.9f;

        public override void Interact(PlayerController p)
        {
            if (!IsArmed || InventorySystem.Instance == null) return;
            ItemDef item = ItemCatalog.Get(ItemId);
            if (InventorySystem.Instance.TakeBack(item, 1, 0) < 1) { GameManager.Instance?.PushToast("Ba lô đầy! Mở [B] để dọn chỗ."); return; }
            IsArmed = false;
            AudioSynth.PlayAt("clink", transform.position, 0.6f);
            Destroy(gameObject);
        }

        /// <summary>Toothed ring with a plate and a red rag, so that the cat knows its own from the others.</summary>
        private static GameObject Look(Transform parent, bool shut)
        {
            var root = new GameObject(shut ? "Shut" : "Open").transform;
            root.SetParent(parent, false);
            Material steel = Palette.MakeToyMaterial(Palette.TurtleMetal, 0.55f, 0.6f), dark = Palette.MakeToyMaterial(Palette.BossBlack, 0.35f, 0.3f), rag = Palette.MakeToyMaterial(Palette.PropGasRed, 0.2f, 0f);
            CatModelBuilder.MakePart(PrimitiveType.Cylinder, "Plate", root, dark, new Vector3(0f, 0.03f, 0f), new Vector3(0.34f, 0.02f, 0.34f), Quaternion.identity);
            CatModelBuilder.MakePart(PrimitiveType.Cube, "Base", root, dark, new Vector3(0f, 0.025f, 0f), new Vector3(1.06f, 0.035f, 0.1f), Quaternion.identity);
            const int teeth = 6;
            for (int side = -1; side <= 1; side += 2)
                for (int i = 0; i <= teeth; i++)
                {
                    float a = Mathf.PI * i / teeth; // half a ring, lying open or standing up
                    float x = Mathf.Cos(a) * 0.46f, out_ = Mathf.Sin(a) * 0.46f;
                    Vector3 at = shut ? new Vector3(x, 0.05f + out_ * 0.92f, side * 0.05f) : new Vector3(x, 0.06f + out_ * 0.12f, side * out_);
                    Quaternion turn = shut ? Quaternion.Euler(0f, 0f, 90f - a * Mathf.Rad2Deg) : Quaternion.Euler(0f, side * (a * Mathf.Rad2Deg - 90f), 0f);
                    CatModelBuilder.MakePart(PrimitiveType.Cube, "Jaw", root, steel, at, shut ? new Vector3(0.07f, 0.27f, 0.05f) : new Vector3(0.27f, 0.05f, 0.07f), shut ? Quaternion.Euler(0f, 0f, a * Mathf.Rad2Deg) : turn);
                    if (i == 0 || i == teeth) continue;
                    Vector3 tooth = shut ? at + new Vector3(0f, 0f, -side * 0.05f) : at + Vector3.up * 0.07f;
                    CatModelBuilder.MakePart(PrimitiveType.Cube, "Tooth", root, steel, tooth, new Vector3(0.05f, 0.13f, 0.05f), shut ? Quaternion.Euler(90f, 45f, 0f) : Quaternion.Euler(0f, 45f, 0f));
                }
            CatModelBuilder.MakePart(PrimitiveType.Cube, "Rag", root, rag, new Vector3(0.6f, 0.05f, 0.05f), new Vector3(0.24f, 0.03f, 0.16f), Quaternion.Euler(8f, 24f, 0f));
            return root.gameObject;
        }
    }
}
