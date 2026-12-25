using UnityEngine;
using UnityEngine.InputSystem;
using Scrappaw.Core;
using Scrappaw.Data;
using Scrappaw.Inventory;

namespace Scrappaw.Gameplay
{
    // What the cat does with field gear out of its backpack: laying a bear trap, breathing through a mask.
    public partial class PlayerController
    {
        private const float LaySeconds = 2.2f;
        private float _layHold;
        private bool _laying;
        private static readonly string[] TrapIcon = { LaidTrap.ItemId };

        /// <summary>Traps in the bags that could be laid now.</summary>
        public int TrapsCarried => InventorySystem.Instance != null ? InventorySystem.Instance.CountInRaidBags(LaidTrap.ItemId) : 0;

        /// <summary>True while [T] is held to lay a trap: the cat kneels, steps or a roll break it off.</summary>
        private bool LayTrap(Keyboard kb)
        {
            bool ready = GameManager.Instance.IsRaidActive && !IsDodging && !kb.wKey.isPressed && !kb.aKey.isPressed && !kb.sKey.isPressed && !kb.dKey.isPressed;
            if (kb.tKey.wasPressedThisFrame && GameManager.Instance.IsRaidActive)
            {
                bool has = TrapsCarried > 0;
                _laying = has && ready;
                _layHold = 0f;
                if (_laying) AudioSynth.Play("reload", 0.4f, 0.2f);
                else if (!has) GameManager.Instance.PushToast("Không có bẫy trong ba lô. Gỡ bẫy kẹp trong rừng để lấy.", LaidTrap.ItemId);
            }
            if (!_laying) return false;
            if (!kb.tKey.isPressed || !ready)
            {
                _laying = false;
                LetGo();
                return false;
            }
            _layHold += Time.deltaTime;
            float time = LaySeconds * (1f - InventorySystem.Skill(SkillId.Hands));
            currentInteractPrompt = "[Giữ T] Đặt bẫy";
            currentInteractIcons = TrapIcon;
            interactHoldProgress = Mathf.Clamp01(_layHold / time);
            if (_layHold < time) return true;
            _laying = false;
            LetGo();
            PutTrap();
            return true;
        }

        /// <summary>One step ahead, or under the cat when a wall or a ledge is there.</summary>
        public bool PutTrap()
        {
            var feet = new Vector3(transform.position.x, FloorY, transform.position.z);
            Vector3 spot = feet + transform.forward * 0.95f, chest = feet + Vector3.up * 0.5f;
            RaidMapDef map = RaidMaps.Here;
            if (Physics.Raycast(chest, transform.forward, 1.35f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore) || Mathf.Abs(map.GroundBelow(spot) - feet.y) > 0.12f) spot = feet;
            spot.y = map.GroundBelow(spot) + 0.02f;
            if (!InventorySystem.Instance.ConsumeFromRaidBags(LaidTrap.ItemId, 1)) return false;
            LaidTrap.Lay(spot, transform.eulerAngles.y);
            AudioSynth.PlayAt("clink", spot, 0.6f);
            GameManager.Instance.PushToast("Đã đặt bẫy. Kẻ địch đầu tiên giẫm vào sẽ bị giữ chân.");
            return true;
        }

        // ---------------------------------------------------------------- bad air
        private const float MaskBreath = 0.6f; // less air through the filter
        private const float GasTick = 0.5f;
        private GameObject _mask;
        private float _gasTime, _gasWarned;

        public bool MaskOn { get; private set; }
        public bool InGas { get; private set; }
        public bool CarriesMask => InventorySystem.Instance != null && InventorySystem.Instance.CountInRaidBags(ItemCatalog.GasMask) > 0;

        public void ToggleMask()
        {
            if (GameManager.Instance == null || !GameManager.Instance.IsRaidActive) return;
            if (!MaskOn && !CarriesMask)
            {
                GameManager.Instance?.PushToast("Không có mặt nạ trong ba lô. Tìm ở Kho Quân Nhu hoặc mua dưới hầm.", ItemCatalog.GasMask);
                return;
            }
            WearMask(!MaskOn);
            AudioSynth.Play("reload", 0.5f, 0.1f);
        }

        private void WearMask(bool on)
        {
            MaskOn = on;
            if (on && _mask == null && _rig != null && _rig.head != null) _mask = ForestFoeModels2.BuildGasMask(_rig.head);
            if (_mask != null) _mask.SetActive(on);
        }

        /// <summary>Runs also while a window is open: the gas does not wait.</summary>
        private void TickAir()
        {
            var gm = GameManager.Instance;
            bool raiding = gm != null && gm.IsRaidActive && IsAlive;
            if (MaskOn && (!CarriesMask || !raiding)) WearMask(false); // dropped, lost or home
            if (!raiding)
            {
                InGas = false;
                _gasTime = _gasWarned = 0f;
                return;
            }
            InGas = ToxicZone.At(transform.position);
            _gasWarned -= Time.deltaTime;
            if (!MaskOn && _gasWarned <= 0f && ToxicZone.Near(transform.position))
            {
                _gasWarned = 9f;
                AudioSynth.Play("alert", 0.3f, 0.1f);
                gm.PushToast(CarriesMask ? "Khí độc phía trước! Bấm [X] đeo mặt nạ." : "Khí độc phía trước! Không có mặt nạ sẽ mất máu.", ItemCatalog.GasMask);
            }
            if (!InGas || MaskOn) { _gasTime = 0f; return; }
            float before = Mathf.Max(_gasTime, ToxicZone.Grace - GasTick * 0.5f); // the first breath costs nothing, however long the frame
            _gasTime += Time.deltaTime;
            float ticks = Mathf.Floor((_gasTime - ToxicZone.Grace) / GasTick) - Mathf.Floor((before - ToxicZone.Grace) / GasTick);
            if (_gasTime < ToxicZone.Grace || ticks < 1f) return;
            float hurt = ToxicZone.PerSecond * GasTick * ticks * gm.GetEnemyDamageMultiplier();
            _unhurt = 0f;
            hp -= hurt;
            FloatingCombatText.Spawn(transform.position, $"-{Mathf.Max(1, Mathf.RoundToInt(hurt))}", Palette.ExtractGreen, 0.7f);
            TopDownCameraRig.Shake(0.07f, 0.1f);
            if (hp > 0f) return;
            hp = 0f;
            gm.OnPlayerDied();
        }
    }
}
