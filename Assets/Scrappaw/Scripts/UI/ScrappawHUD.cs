using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using Scrappaw.Core;
using Scrappaw.Data;
using Scrappaw.Gameplay;
using Scrappaw.Inventory;

namespace Scrappaw.UI
{
    /// <summary>
    /// Everything drawn over the game: status, hotbar, prompts, messages and world markers live here, the bag and
    /// bunker screens in ScrappawHUD.Menu.cs and both maps in ScrappawHUD.Map.cs. Items are always shown as pictures.
    /// </summary>
    public partial class ScrappawHUD : MonoBehaviour
    {
        private ExtractZone[] _cachedExtracts;
        private LootCrate[] _cachedCrates;
        private GroundPickup[] _cachedPickups;
        private LockedDoor[] _cachedDoors;
        private PowerGenerator[] _cachedGenerators;
        private DigSpot[] _cachedDigSpots;
        private CrackedWall[] _cachedCrackedWalls;
        private LoreNote[] _cachedNotes;
        private OneWayGate[] _cachedGates;
        private TurtleCompanion _cachedTurtle;
        private float _cacheRefreshTimer;

        private string _lastZoneId = "";
        private MapZoneDef _bannerZone;
        private float _bannerTimer;
        private const float BannerTime = 3.2f;

        private void Awake() => useGUILayout = false; // every rectangle is placed by hand

        private void OnDisable() => Cursor.visible = true;

        private void Update()
        {
            var p = PlayerController.Instance;
            var gm = GameManager.Instance;
            if (p == null || gm == null) return;
            Cursor.visible = gm.IsUiBlocking; // while playing the crosshair takes its place
            RefreshMapCache();
            TickTitle(gm);
            TickZoneAndPing(p, gm);
        }

        private void RefreshMapCache()
        {
            _cacheRefreshTimer -= Time.unscaledDeltaTime;
            if (_cacheRefreshTimer > 0f && _cachedExtracts != null) return;
            _cacheRefreshTimer = 1.5f;
            _cachedExtracts   = FindObjectsByType<ExtractZone>(FindObjectsSortMode.None);
            System.Array.Sort(_cachedExtracts, (a, b) => string.CompareOrdinal(a.extractId, b.extractId));
            _cachedCrates     = FindObjectsByType<LootCrate>(FindObjectsSortMode.None);
            _cachedPickups    = FindObjectsByType<GroundPickup>(FindObjectsSortMode.None);
            _cachedDoors      = FindObjectsByType<LockedDoor>(FindObjectsSortMode.None);
            System.Array.Sort(_cachedDoors, (a, b) => string.CompareOrdinal(a.requiredKeyId, b.requiredKeyId));
            _cachedGenerators = FindObjectsByType<PowerGenerator>(FindObjectsSortMode.None);
            _cachedDigSpots = FindObjectsByType<DigSpot>(FindObjectsSortMode.None);
            _cachedCrackedWalls = FindObjectsByType<CrackedWall>(FindObjectsSortMode.None);
            _cachedNotes = FindObjectsByType<LoreNote>(FindObjectsSortMode.None);
            _cachedGates = FindObjectsByType<OneWayGate>(FindObjectsSortMode.None);
            if (_cachedTurtle == null) _cachedTurtle = FindFirstObjectByType<TurtleCompanion>();
        }

        private void TickZoneAndPing(PlayerController p, GameManager gm)
        {
            // The wings lie outside the bunker on the map, but walking back from one is not an arrival
            MapZoneDef z = gm.InBunker ? HemChoCuLayout.Bunker : RaidMaps.Here.GetZoneAt(p.transform.position);
            if (z.id != _lastZoneId)
            {
                bool show = !string.IsNullOrEmpty(_lastZoneId) && z.id != RaidMaps.Here.openZone.id;
                _lastZoneId = z.id;
                if (show)
                {
                    _bannerZone = z;
                    _bannerTimer = BannerTime;
                }
                else if (_bannerZone.id == HemChoCuLayout.Bunker.id) _bannerTimer = 0f; // gone from home before it faded
            }
            if (_bannerTimer > 0f) _bannerTimer -= Time.unscaledDeltaTime;

            if (gm.HasMapPing)
            {
                Vector3 d = p.transform.position - gm.MapPingWorld;
                d.y = 0f;
                if (d.sqrMagnitude < 16f) gm.ClearMapPing();
            }
        }

        private void OnGUI()
        {
            var p = PlayerController.Instance;
            var gm = GameManager.Instance;
            var inv = InventorySystem.Instance;
            if (p == null || gm == null || inv == null || _cachedExtracts == null) return;

            Ui.Begin();
            Ui.TipsEnabled = gm.IsUiBlocking;
            float title = TopDownCameraRig.Instance != null ? TopDownCameraRig.Instance.TitleView : 0f;
            if (gm.phase == GamePhase.Title || title > 0f)
            {
                DrawTitle(p, gm, inv, title);
                Ui.DrawTip();
                if (gm.ScreenFade > 0f) Ui.Fill(new Rect(0f, 0f, Ui.W, Ui.H), new Color(0f, 0f, 0f, gm.ScreenFade));
                return;
            }
            if (!gm.InventoryOpen) { _unlockCard = null; _settingsOpen = false; } // cards on top of the bag close with it
            bool window = gm.MapOpen || gm.InventoryOpen || gm.DeployOpen || gm.OpenStationId != StationId.None || gm.Trading != null || gm.phase == GamePhase.Dead;

            DrawAir(p);
            DrawHurtVignette(p);
            if (!window)
            {
                DrawWorldMarkers(p, gm);
                DrawStatus(p, inv);
                DrawMask(p);
                if (!gm.InBunker) DrawMiniMap(p, gm);
                DrawQuestTracker(inv, gm.InBunker ? 12f : MiniMapBottom + 8f);
                DrawHotbar(p, inv);
                DrawNote();
                DrawPrompt(p);
                DrawLootFeed();
                if (!gm.IsUiBlocking) DrawReticle(p);
                DrawTopCenter(p, gm);
            }
            else
            {
                Ui.Fill(new Rect(0f, 0f, Ui.W, Ui.H), Ui.Fade(Palette.UiInk, 0.55f));
                if (gm.MapOpen) DrawFullMap(p, gm, inv);
                if (gm.DeployOpen) DrawDeploy(gm);
                if (gm.OpenStationId != StationId.None) DrawStation(gm, inv);
                if (gm.Trading != null) DrawTrade(gm, inv);
                if (gm.InventoryOpen) DrawMenu(p, gm, inv);
                if (gm.phase == GamePhase.Dead) DrawDeathScreen(gm, inv);
                DrawToast(gm, 8f);
            }
            Ui.DrawTip();
            if (gm.ScreenFade > 0f) Ui.Fill(new Rect(0f, 0f, Ui.W, Ui.H), new Color(0f, 0f, 0f, gm.ScreenFade));
        }

        // ---------------------------------------------------------------- top left: how the cat is doing
        private static void DrawHurtVignette(PlayerController p)
        {
            float hurt = Mathf.InverseLerp(0.4f, 0.05f, p.hp / Mathf.Max(1f, p.maxHp));
            if (hurt > 0f) Ui.Vignette(Ui.Fade(Palette.DangerCoral, hurt * (0.45f + 0.2f * Mathf.Sin(Time.unscaledTime * 4.5f))));
        }

        private static void DrawStatus(PlayerController p, InventorySystem inv)
        {
            var r = new Rect(14f, 12f, 272f, 112f);
            Ui.Panel(r);
            float hp = p.hp / Mathf.Max(1f, p.maxHp);
            StatusBar(new Rect(r.x + 12f, r.y + 11f, 248f, 20f), Glyph.Heart, hp, hp < 0.35f ? Palette.DangerCoral : Palette.UiGood, $"{Mathf.CeilToInt(p.hp)}", 15f);
            float maxArmor = p.equippedArmor != null ? p.equippedArmor.maxArmorPoints : 0f;
            StatusBar(new Rect(r.x + 12f, r.y + 36f, 248f, 14f), Glyph.Shield, maxArmor > 0f ? p.armorPoints / maxArmor : 0f, Palette.ArmorBlue, $"{Mathf.CeilToInt(p.armorPoints)}", 12f);
            StatusBar(new Rect(r.x + 12f, r.y + 56f, 118f, 10f), Glyph.Lightning, p.stamina / Mathf.Max(1f, p.maxStamina), Palette.UiAccent, null, 0f);
            StatusBar(new Rect(r.x + 142f, r.y + 56f, 118f, 10f), Glyph.Ghost, p.spooked / 100f, Palette.CatnipPurple, null, 0f);

            float y = r.y + 79f;
            Ui.Icon(new Rect(r.x + 10f, y, 22f, 22f), "ui_cash");
            Ui.Text(new Rect(r.x + 35f, y, 60f, 22f), inv.cash.ToString(), 15f, Palette.UiAccent, UiFont.Title);
            float load = inv.CurrentWeight / Mathf.Max(1f, inv.EffectiveMaxWeight);
            Color loadColor = load > 1f ? Palette.UiBad : load > 0.72f ? Palette.UiAccent : Palette.UiTextLight;
            Ui.Glyph(new Rect(r.x + 100f, y + 2f, 18f, 18f), Glyph.Barbell, Palette.UiTextMuted);
            Ui.Text(new Rect(r.x + 122f, y, 70f, 22f), $"{inv.CurrentWeight:0.#}/{inv.EffectiveMaxWeight:0}", 13f, loadColor, UiFont.Bold);
            Ui.Icon(new Rect(r.x + 196f, y - 1f, 26f, 24f), "ui_turtle");
            Ui.Text(new Rect(r.x + 226f, y, 40f, 22f), $"{inv.turtleSafe.Count}/{inv.turtleCapacity}", 13f, Palette.UiTextLight, UiFont.Bold);

            if (p.activeMeal == null) return;
            var m = new Rect(r.x, r.yMax + 6f, 104f, 34f);
            Ui.Panel(m, 10f);
            Ui.Icon(new Rect(m.x + 6f, m.y + 3f, 28f, 28f), p.activeMeal.id);
            Ui.Text(new Rect(m.x + 40f, m.y, 60f, m.height), Clock(p.mealTimer), 14f, Palette.UiGood, UiFont.Bold);
        }

        private static void StatusBar(Rect r, Glyph glyph, float value, Color c, string text, float textSize)
        {
            Ui.Glyph(new Rect(r.x, r.center.y - 9f, 18f, 18f), glyph, c);
            var bar = new Rect(r.x + 24f, r.y, r.width - 24f - (text != null ? 40f : 0f), r.height);
            Ui.Bar(bar, value, c);
            if (text != null) Ui.Text(new Rect(bar.xMax, r.center.y - 11f, 40f, 22f), text, textSize, Palette.UiTextLight, UiFont.Title, TextAnchor.MiddleRight);
        }

        private static string Clock(float seconds)
        {
            int s = Mathf.CeilToInt(Mathf.Max(0f, seconds));
            return $"{s / 60:00}:{s % 60:00}";
        }

        // ---------------------------------------------------------------- top centre: a stack that never overlaps
        private static bool NearBrokenBridge(PlayerController p) =>
            p != null && BrokenBridge.All.Exists(b => !b.IsMended && (b.transform.position - p.transform.position).sqrMagnitude < 20f * 20f);

        private void DrawTopCenter(PlayerController p, GameManager gm)
        {
            string place = gm.InBunker ? "CĂN CỨ AN TOÀN" : RaidMaps.Here.GetZoneAt(p.transform.position).shortLabel;
            string time = gm.InBunker ? "" : Clock(gm.raidTimeRemaining);
            bool late = !gm.InBunker && gm.raidTimeRemaining < 120f;
            float placeW = Ui.TextWidth(place, 13f, UiFont.Bold), timeW = gm.InBunker ? 0f : 62f;
            var r = new Rect(Ui.W * 0.5f - (placeW + timeW + 52f) * 0.5f, 12f, placeW + timeW + 52f, 32f);
            Ui.Panel(r, 10f);
            Ui.Glyph(new Rect(r.x + 10f, r.y + 7f, 18f, 18f), gm.InBunker ? Glyph.House : Glyph.Clock, late ? Palette.UiBad : Palette.UiAccent);
            if (!gm.InBunker) Ui.Text(new Rect(r.x + 34f, r.y, 60f, r.height), time, 18f, late ? Palette.UiBad : Palette.UiTextLight, UiFont.Title);
            Ui.Text(new Rect(r.x + 36f + timeW, r.y, placeW + 6f, r.height), place, 13f, Palette.UiTextMuted, UiFont.Bold);

            float y = r.yMax + 8f;
            y = DrawToast(gm, y);
            y = DrawBossBar(y);
            y = DrawExtractProgress(gm, y);
            if (!gm.InBunker && ExtractZone.DrainRouteBlocked && NearBrokenBridge(PlayerController.Instance)) // the map tells it everywhere else
            {
                float w = Ui.TextWidth(ExtractZone.DrainBlockedText, 13f, UiFont.Bold) + 54f;
                var notice = new Rect((Ui.W - w) * 0.5f, y, w, 32f);
                Ui.Panel(notice, 10f);
                Ui.Glyph(new Rect(notice.x + 10f, notice.y + 7f, 18f, 18f), Glyph.Hammer, Palette.UiBad);
                Ui.Text(new Rect(notice.x + 36f, notice.y, w - 46f, notice.height), ExtractZone.DrainBlockedText, 13f, Palette.UiTextLight, UiFont.Bold);
                y = notice.yMax + 8f;
            }
            DrawZoneBanner(y);
        }

        /// <summary>Draws the current message and returns where the next element may start.</summary>
        private static float DrawToast(GameManager gm, float y)
        {
            if (string.IsNullOrEmpty(gm.ToastMessage)) return y;
            string[] icons = gm.ToastIcons;
            const float h = 40f, icon = 34f, size = 14f;
            float iconsW = icons.Length * (icon + 4f), limit = Mathf.Min(760f, Ui.W - 640f);
            float textW = Mathf.Min(Ui.TextWidth(gm.ToastMessage, size, UiFont.Bold), limit);
            var r = new Rect(Ui.W * 0.5f - (textW + iconsW + 28f) * 0.5f, y, textW + iconsW + 28f, h);
            Ui.Panel(r, 10f);
            Ui.Fill(new Rect(r.x + 5f, r.y + 9f, 3f, h - 18f), Palette.UiAccent, 1.5f);
            Ui.FitText(new Rect(r.x + 14f, r.y, textW + 1f, h), gm.ToastMessage, size, Palette.UiTextLight, UiFont.Bold);
            for (int i = 0; i < icons.Length; i++)
                Ui.Badge(new Rect(r.x + 18f + textW + i * (icon + 4f), r.y + 3f, icon, icon), icons[i]);
            return r.yMax + 8f;
        }

        private static float DrawBossBar(float y)
        {
            var boss = EnemyAI.ActiveCombatBoss;
            if (boss == null || !boss.IsAlive) return y;
            var r = new Rect(Ui.W * 0.5f - 220f, y, 440f, 52f);
            Ui.Panel(r);
            Ui.Glyph(new Rect(r.x + 10f, r.y + 10f, 32f, 32f), Glyph.Skull, Palette.UiBad);
            Ui.Text(new Rect(r.x + 52f, r.y + 5f, 260f, 22f), boss.displayName.ToUpper(), 16f, Palette.UiTextLight, UiFont.Title);
            Ui.Text(new Rect(r.xMax - 132f, r.y + 5f, 120f, 22f), $"{Mathf.CeilToInt(boss.hp)} / {Mathf.CeilToInt(boss.maxHp)}", 13f, Palette.UiTextMuted, UiFont.Bold, TextAnchor.MiddleRight);
            Ui.Bar(new Rect(r.x + 52f, r.y + 29f, r.width - 64f, 13f), boss.hp / boss.maxHp, Palette.DangerCoral);
            return r.yMax + 8f;
        }

        private static float DrawExtractProgress(GameManager gm, float y)
        {
            if (string.IsNullOrEmpty(gm.ActiveExtractName)) return y;
            var r = new Rect(Ui.W * 0.5f - 170f, y, 340f, 50f);
            Ui.Panel(r);
            Ui.Border(r, Palette.UiGood, 2f, 12f);
            Ui.Glyph(new Rect(r.x + 10f, r.y + 10f, 30f, 30f), Glyph.Exit, Palette.UiGood);
            Ui.FitText(new Rect(r.x + 50f, r.y + 6f, 220f, 20f), gm.ActiveExtractName, 13f, Palette.UiTextLight, UiFont.Bold);
            Ui.FitText(new Rect(r.x + 50f, r.y + 25f, 220f, 18f), "Nắp cống đang mở…", 12f, Palette.UiTextMuted);
            Ui.Text(new Rect(r.xMax - 74f, r.y, 62f, r.height), $"{gm.ActiveExtractRemaining:0.0}", 24f, Palette.UiGood, UiFont.Title, TextAnchor.MiddleRight);
            return r.yMax + 8f;
        }

        private void DrawZoneBanner(float y)
        {
            if (_bannerTimer <= 0f || string.IsNullOrEmpty(_bannerZone.name)) return;
            string title = _bannerZone.name.ToUpper();
            float w = Mathf.Max(Ui.TextWidth(title, 22f, UiFont.Title), Ui.TextWidth(_bannerZone.subtitle, 12f)) + 60f;
            var r = new Rect(Ui.W * 0.5f - w * 0.5f, y, w, 76f);
            Ui.Alpha = Mathf.Clamp01(Mathf.Min(_bannerTimer * 1.4f, (BannerTime - _bannerTimer) * 3.5f));
            Ui.Panel(r);
            Ui.Text(new Rect(r.x, r.y + 6f, r.width, 28f), title, 22f, Palette.UiAccent, UiFont.Title, TextAnchor.MiddleCenter);
            Ui.Text(new Rect(r.x, r.y + 33f, r.width, 18f), _bannerZone.subtitle, 12f, Palette.UiTextLight, UiFont.Text, TextAnchor.MiddleCenter);
            string danger = _bannerZone.danger switch { 0 => "KHU AN TOÀN", 3 => "KHU TRÙM", _ => "NGUY HIỂM" };
            Color dc = _bannerZone.danger == 0 ? Palette.UiGood : _bannerZone.danger == 1 ? Palette.UiAccent : Palette.UiBad;
            float dw = Ui.TextWidth(danger, 11f, UiFont.Bold), x = r.center.x - (dw + _bannerZone.danger * 16f + 4f) * 0.5f;
            Ui.Text(new Rect(x, r.y + 52f, dw + 4f, 16f), danger, 11f, dc, UiFont.Bold);
            for (int i = 0; i < _bannerZone.danger; i++) Ui.Glyph(new Rect(x + dw + 5f + i * 16f, r.y + 53f, 14f, 14f), Glyph.Skull, dc);
            Ui.Alpha = 1f;
        }

        // ---------------------------------------------------------------- right: running quests
        private static Rect _questRect; // boards over the targets keep clear of it

        private static void DrawQuestTracker(InventorySystem inv, float y)
        {
            var open = new List<QuestState>();
            foreach (var q in inv.OfferedQuests) if (!q.completed && open.Count < 3) open.Add(q);
            float x = Ui.W - 14f - 232f;
            var r = new Rect(x, y, 232f, open.Count == 0 ? 40f : 14f + open.Count * 46f);
            Ui.Panel(r, 10f);
            _questRect = r;
            if (open.Count == 0)
            {
                Ui.Glyph(new Rect(x + 10f, y + 11f, 18f, 18f), Glyph.Star, Palette.UiAccent);
                Ui.Text(new Rect(x + 36f, y, 190f, 40f), "Đã xong mọi nhiệm vụ!", 13f, Palette.UiTextLight, UiFont.Bold);
                return;
            }
            for (int i = 0; i < open.Count; i++)
            {
                QuestState q = open[i];
                float ry = y + 7f + i * 46f;
                float icons = Mathf.Min(q.itemIds.Length, 3) * 20f;
                Ui.FitText(new Rect(x + 12f, ry + 3f, 208f - icons, 20f), q.title, 13f, Palette.UiTextLight, UiFont.Bold);
                for (int k = 0; k < Mathf.Min(q.itemIds.Length, 3); k++) Ui.Icon(new Rect(r.xMax - 12f - icons + k * 20f, ry + 1f, 23f, 23f), q.itemIds[k]);
                Ui.Bar(new Rect(x + 12f, ry + 29f, 166f, 8f), q.progress / (float)Mathf.Max(1, q.target), Palette.UiAccent);
                Ui.Text(new Rect(x + 180f, ry + 23f, 40f, 20f), $"{q.progress}/{q.target}", 12f, Palette.UiTextMuted, UiFont.Bold, TextAnchor.MiddleRight);
            }
        }

        // ---------------------------------------------------------------- bottom: hands and pockets
        private const float HotbarHeight = 74f;

        private static void DrawHotbar(PlayerController p, InventorySystem inv)
        {
            const float gap = 6f;
            float[] widths = { 56f, 56f, 172f, 136f, 88f, 62f, 62f, 62f, 66f };
            float total = -gap;
            foreach (float w in widths) total += w + gap;
            float x = Ui.W * 0.5f - total * 0.5f, y = Ui.H - HotbarHeight - 12f;
            var cells = new Rect[widths.Length];
            for (int i = 0; i < widths.Length; i++) { cells[i] = new Rect(x, y, widths[i], HotbarHeight); x += widths[i] + gap; }

            HotCell(cells[0], "B", false);
            Ui.Icon(new Rect(cells[0].x + 9f, y + 16f, 38f, 38f), "ui_backpack");
            bool full = inv.backpack.Count >= inv.backpackCapacity;
            Ui.Text(new Rect(cells[0].x, y + 53f, 56f, 18f), $"{inv.backpack.Count}/{inv.backpackCapacity}", 12f, full ? Palette.UiBad : Palette.UiTextMuted, UiFont.Bold, TextAnchor.MiddleCenter);
            HotCell(cells[1], "M", false);
            Ui.Glyph(new Rect(cells[1].x + 12f, y + 24f, 32f, 32f), Glyph.Map, Palette.WallCream);

            GunCell(cells[2], "1", p.primaryGun, p.primaryMods, p.primaryAmmo, p.EffectiveMagSize(p.primaryGun, p.primaryMods), p.activeSlot == ActiveSlotType.PrimaryGun, p);
            GunCell(cells[3], "2", p.secondaryGun, p.secondaryMods, p.secondaryAmmo, p.EffectiveMagSize(p.secondaryGun, p.secondaryMods), p.activeSlot == ActiveSlotType.SecondaryGun, p);
            HotCell(cells[4], "3", p.activeSlot == ActiveSlotType.Melee);
            Ui.Icon(Ui.Inset(cells[4], 8f), p.equippedMelee.id);

            for (int i = 0; i < 3; i++)
            {
                Rect c = cells[5 + i];
                bool ready = p.throwCounts[i] > 0 && p.throwSlots[i] != null;
                HotCell(c, (i + 4).ToString(), false);
                if (i == p.selectedThrowIndex) Ui.Border(c, Ui.Fade(Palette.UiAccent, 0.8f), 1.5f, 10f);
                if (p.throwSlots[i] != null) Ui.Icon(new Rect(c.x + 8f, y + 16f, 46f, 46f), p.throwSlots[i].id, ready ? 1f : 0.35f);
                Ui.Outlined(new Rect(c.x, y + 52f, c.width - 6f, 20f), p.throwCounts[i].ToString(), 15f, ready ? Palette.UiTextLight : Palette.UiBad, UiFont.Title, TextAnchor.MiddleRight);
                if (i == p.selectedThrowIndex) Ui.Keycap(new Rect(c.xMax - 22f, y + 5f, 17f, 17f), "G");
            }

            HotCell(cells[8], "H", false);
            int heal = inv.NextHealingSlot();
            if (heal >= 0)
            {
                Ui.Icon(new Rect(cells[8].x + 9f, y + 16f, 48f, 48f), inv.backpack[heal].def.id);
                Ui.Outlined(new Rect(cells[8].x, y + 52f, 60f, 20f), inv.backpack[heal].count.ToString(), 15f, Palette.UiTextLight, UiFont.Title, TextAnchor.MiddleRight);
            }
            else Ui.Glyph(new Rect(cells[8].x + 18f, y + 26f, 30f, 30f), Glyph.FirstAid, Ui.Fade(Palette.UiLine, 0.8f));
        }

        private static void HotCell(Rect r, string key, bool active)
        {
            Ui.Panel(r, 10f);
            if (active)
            {
                Ui.Gradient(Ui.Inset(r, 2f), Ui.Fade(Palette.UiAccent, 0.30f), 8f, fromBottom: true);
                Ui.Border(r, Palette.UiAccent, 2.5f, 10f);
            }
            Ui.Keycap(new Rect(r.x + 5f, r.y + 5f, 17f, 17f), key);
        }

        private static void GunCell(Rect r, string key, GunDef gun, GunModState mods, int ammo, int max, bool active, PlayerController p)
        {
            HotCell(r, key, active);
            Ui.Icon(new Rect(r.x + 16f, r.y + 5f, r.width - 24f, 48f), gun.id, active ? 1f : 0.8f);
            int reserve = p.ReserveAmmo(gun);
            bool reloading = active && p.isReloading;
            Ui.Icon(new Rect(r.x + 6f, r.y + 47f, 24f, 24f), gun.AmmoId, reserve > 0 ? 1f : 0.45f);
            if (!reloading) Ui.Outlined(new Rect(r.x + 31f, r.y + 48f, 40f, 22f), reserve.ToString(), 14f, reserve > 0 ? Palette.UiAccent : Palette.UiBad, UiFont.Title);
            if (active && !reloading && ammo < max && (reserve > 0 || GameManager.Instance.InBunker)) Ui.Keycap(new Rect(r.xMax - 22f, r.y + 5f, 17f, 17f), "R");
            Color c = ammo <= max * 0.25f ? Palette.UiBad : Palette.UiTextLight;
            string left = ammo.ToString(), cap = $"/{max}";
            float capW = Ui.TextWidth(cap, 12f, UiFont.Bold);
            Ui.Text(new Rect(r.x, r.y + 48f, r.width - 9f, 24f), cap, 12f, Palette.UiTextMuted, UiFont.Bold, TextAnchor.MiddleRight);
            Ui.Outlined(new Rect(r.x, r.y + 46f, r.width - 11f - capW, 24f), left, 20f, c, UiFont.Title, TextAnchor.MiddleRight);
            if (reloading) Ui.Bar(new Rect(r.x + 34f, r.y + 57f, r.width - 84f - capW, 7f), p.reloadProgress, Palette.UiAccent);
        }

        // ---------------------------------------------------------------- prompt above the hotbar
        /// <summary>
        /// Prompts start with a tag: "[E] …" press, "[Giữ E] …" hold, "[Khóa] …" not possible yet. The tag becomes a
        /// key cap or a lock, and the items involved follow as pictures.
        /// </summary>
        private static void DrawPrompt(PlayerController p)
        {
            string text = p.currentInteractPrompt;
            if (string.IsNullOrEmpty(text)) return;
            string tag = "";
            int end = text.StartsWith("[") ? text.IndexOf(']') : -1;
            if (end > 0) { tag = text.Substring(1, end - 1); text = text.Substring(end + 1).Trim(); }
            bool hold = tag.StartsWith("Giữ"), locked = tag == "Khóa", press = tag == "E" || hold;
            string key = hold && tag.Length > 4 ? tag.Substring(4) : "E";

            ItemDef item = p.currentInteractItem;
            string[] icons = item != null ? new[] { item.id } : p.currentInteractIcons;
            int count = icons != null ? icons.Length : 0;
            float h = count > 0 ? 58f : 44f, icon = h - 14f;
            float holdW = hold ? Ui.TextWidth("GIỮ", 11f, UiFont.Bold) + 6f : 0f;
            float lead = press ? 40f + holdW : locked ? 34f : 8f;
            float textW = Mathf.Min(Ui.TextWidth(text, 15f, UiFont.Bold), 420f);
            float worth = item != null ? 66f : 0f;
            float w = lead + textW + count * (icon + 6f) + worth + 26f;
            var r = new Rect(Ui.W * 0.5f - w * 0.5f, Ui.H - HotbarHeight - 24f - h, w, h);
            Ui.Panel(r, 11f);
            float x = r.x + 10f;
            if (hold) { Ui.Text(new Rect(x, r.y, holdW, h), "GIỮ", 11f, Palette.UiAccent, UiFont.Bold); x += holdW; }
            if (press) { Ui.Keycap(new Rect(x, r.center.y - 14f, 28f, 28f), key); x += 38f; }
            else if (locked) { Ui.Glyph(new Rect(x, r.center.y - 12f, 24f, 24f), Glyph.Lock, Palette.UiBad); x += 32f; }
            Ui.FitText(new Rect(x, r.y, textW + 1f, h), text, 15f, Palette.UiTextLight, UiFont.Bold);
            x += textW + 10f;
            for (int i = 0; i < count; i++) { Ui.Badge(new Rect(x, r.y + 7f, icon, icon), icons[i]); x += icon + 6f; }
            if (item != null)
            {
                Ui.Icon(new Rect(x + 2f, r.y + 10f, 17f, 17f), "ui_cash");
                Ui.Text(new Rect(x + 22f, r.y + 8f, 50f, 20f), item.value.ToString(), 14f, Palette.UiAccent, UiFont.Bold);
                Ui.Glyph(new Rect(x + 3f, r.y + 32f, 15f, 15f), Glyph.Barbell, Palette.UiTextMuted);
                Ui.Text(new Rect(x + 22f, r.y + 29f, 50f, 20f), $"{item.weight:0.##}", 13f, Palette.UiTextMuted, UiFont.Bold);
            }
            if (p.interactHoldProgress > 0.01f) Ui.Bar(new Rect(r.x + 8f, r.yMax - 8f, w - 16f, 5f), p.interactHoldProgress, Palette.UiAccent);
        }

        // ---------------------------------------------------------------- bottom left: what just went into the bags
        private static void DrawLootFeed()
        {
            LootFeed.Prune();
            float y = Ui.H - 60f;
            for (int i = LootFeed.Entries.Count - 1; i >= 0; i--)
            {
                var e = LootFeed.Entries[i];
                float age = Time.unscaledTime - e.touchedAt, born = Time.unscaledTime - e.bornAt;
                Ui.Alpha = Mathf.Clamp01((LootFeed.Lifetime - age) * 2f);
                float slide = Mathf.Pow(1f - Mathf.Clamp01(born * 5f), 2f) * -70f;
                ItemInfo info = ItemInfo.Of(e.def.id);
                var r = new Rect(14f + slide, y, 142f, 46f);
                Ui.Panel(r, 9f);
                Ui.Fill(new Rect(r.x + 1f, r.y + 8f, 3f, 30f), info.color, 1.5f);
                Ui.Icon(new Rect(r.x + 9f, r.y + 3f, 40f, 40f), e.def.id);
                Ui.Text(new Rect(r.x + 54f, r.y, 40f, 46f), $"+{e.count}", 18f, info.color, UiFont.Title);
                Ui.Icon(new Rect(r.x + 88f, r.y + 15f, 16f, 16f), "ui_cash");
                Ui.Text(new Rect(r.x + 107f, r.y, 34f, 46f), (e.def.value * e.count).ToString(), 12f, Palette.UiTextMuted, UiFont.Bold);
                y -= 50f;
            }
            Ui.Alpha = 1f;
        }

        // ---------------------------------------------------------------- things pinned to the world
        private static bool ToScreen(Camera cam, Vector3 world, out Vector2 at)
        {
            Vector3 sp = cam.WorldToScreenPoint(world);
            at = new Vector2(sp.x, Screen.height - sp.y) / Ui.Scale;
            return sp.z > 0f;
        }

        private static void DrawWorldMarkers(PlayerController p, GameManager gm)
        {
            Camera cam = Camera.main;
            if (cam == null) return;

            if (gm.HasMapPing)
            {
                if (!ToScreen(cam, gm.MapPingWorld + Vector3.up * 1.4f, out Vector2 at)) at = new Vector2(Ui.W - at.x, Ui.H - at.y);
                at = new Vector2(Mathf.Clamp(at.x, 48f, Ui.W - 48f), Mathf.Clamp(at.y, 60f, Ui.H - 130f));
                Ui.Glyph(new Rect(at.x - 13f, at.y - 26f, 26f, 26f), Glyph.Pin, Palette.CatnipPurple);
                Ui.Outlined(new Rect(at.x - 50f, at.y, 100f, 20f), $"{Mathf.RoundToInt(Vector3.Distance(p.transform.position, gm.MapPingWorld))} m", 14f, Palette.UiTextLight);
            }

            foreach (var e in EnemyAI.ActiveEnemies)
            {
                if (e == null || !e.IsAlive || e.IsBoss) continue;
                if (e.hp >= e.maxHp && e.state != AiState.Combat) continue;
                if (ToScreen(cam, e.transform.position + Vector3.up * 2.1f, out Vector2 at))
                    Ui.Bar(new Rect(at.x - 28f, at.y - 6f, 56f, 8f), e.hp / e.maxHp, e.IsRobotic ? Palette.ArmorBlue : Palette.DangerCoral);
            }

            if (!p.isReloading && p.activeSlot != ActiveSlotType.Melee && p.ActiveGun != null && p.ReserveAmmo(p.ActiveGun) > 0
                && p.ActiveAmmo <= p.EffectiveMagSize(p.ActiveGun, p.ActiveMods) * 0.25f && ToScreen(cam, p.transform.position + Vector3.up * 3.1f, out Vector2 low))
            {
                float w = Ui.TextWidth("Nạp đạn", 13f, UiFont.Bold);
                Ui.Keycap(new Rect(low.x - w * 0.5f - 13f, low.y - 12f, 20f, 20f), "R");
                Ui.Outlined(new Rect(low.x - w * 0.5f + 12f, low.y - 12f, w + 6f, 20f), "Nạp đạn", 13f, Palette.UiAccent, UiFont.Bold);
            }

            if (p.isReloading && ToScreen(cam, p.transform.position + Vector3.up * 2.3f, out Vector2 over))
            {
                var r = new Rect(over.x - 50f, over.y - 12f, 100f, 12f);
                Ui.Fill(r, Ui.Fade(Palette.UiInk, 0.85f), 5f);
                Ui.Fill(new Rect(r.x + r.width * 0.45f, r.y + 2f, r.width * 0.27f, r.height - 4f), Palette.UiAccent, 3f); // press R again in here
                Ui.Fill(new Rect(r.x + r.width * Mathf.Clamp01(p.reloadProgress) - 2f, r.y - 3f, 4f, r.height + 6f), Palette.UiTextLight, 2f);
                Ui.Keycap(new Rect(r.xMax + 6f, r.y - 4f, 20f, 20f), "R");
            }

            if (gm.InBunker) DrawPracticeTotals(cam);
            foreach (var f in FloatingCombatText.Entries)
            {
                if (!ToScreen(cam, f.worldPos, out Vector2 at)) continue;
                Color c = f.color;
                c.a = Mathf.Clamp01(f.life / f.maxLife * 1.6f);
                float shift = 0f;
                if (f.iconId != null)
                {
                    shift = 19f;
                    Ui.Icon(new Rect(at.x - 36f, at.y - 20f, 40f, 40f), f.iconId, c.a);
                }
                Ui.Outlined(new Rect(at.x - 95f + shift, at.y - 14f, 190f, 28f), f.text, 18f, c, UiFont.Title);
            }
        }

        private static void DrawReticle(PlayerController p)
        {
            if (Mouse.current == null || !Ui.Repainting) return;
            Vector2 m = p.CrosshairScreenPoint(Mouse.current);
            float x = m.x / Ui.Scale, y = (Screen.height - m.y) / Ui.Scale;
            float gap = 5f + p.currentSpread * 1.4f + p.reticleRecoilPulse;
            const float len = 9f, thick = 2.5f;
            Tick(new Rect(x - gap - len, y - thick * 0.5f, len, thick));
            Tick(new Rect(x + gap, y - thick * 0.5f, len, thick));
            Tick(new Rect(x - thick * 0.5f, y - gap - len, thick, len));
            Tick(new Rect(x - thick * 0.5f, y + gap, thick, len));
            Tick(new Rect(x - 1.5f, y - 1.5f, 3f, 3f));
        }

        private static void Tick(Rect r)
        {
            Ui.Fill(Ui.Inset(r, -1f), Ui.Fade(Palette.UiInk, 0.75f), 1.5f);
            Ui.Fill(r, Palette.UiAccent);
        }

        // ---------------------------------------------------------------- death
        private static void DrawDeathScreen(GameManager gm, InventorySystem inv)
        {
            Ui.Vignette(Ui.Fade(Palette.DangerCoral, 0.6f));
            var r = new Rect(Ui.W * 0.5f - 250f, Ui.H * 0.5f - 165f, 500f, 330f);
            Ui.Panel(r, 16f);
            Ui.Glyph(new Rect(r.center.x - 34f, r.y + 16f, 68f, 68f), Glyph.Skull, Palette.UiBad);
            Ui.Text(new Rect(r.x, r.y + 86f, r.width, 40f), "BẠN ĐÃ GỤC NGÃ", 30f, Palette.UiBad, UiFont.Title, TextAnchor.MiddleCenter);
            Ui.Stitches(r.x + 40f, r.y + 134f, r.width - 80f, Ui.Fade(Palette.UiAccent, 0.6f));
            Ui.Text(new Rect(r.x, r.y + 144f, r.width, 20f), gm.difficulty == GameDifficulty.Chill
                ? "Độ khó Dễ: ba lô, Rùa Mai Két, chìa khóa và nhiệm vụ đều còn nguyên"
                : "Mất đồ chưa khóa trong ba lô. Còn nguyên: Rùa Mai Két, chìa khóa, nhiệm vụ", 13f, Palette.UiTextLight, UiFont.Text, TextAnchor.MiddleCenter);
            int n = inv.turtleSafe.Count;
            const float cell = 54f;
            float x = r.center.x - ((n + 1) * (cell + 6f) - 6f) * 0.5f;
            Ui.Icon(new Rect(x, r.y + 174f, cell, cell), "ui_turtle");
            for (int i = 0; i < n; i++) Ui.Slot(new Rect(x + (i + 1) * (cell + 6f), r.y + 174f, cell, cell), inv.turtleSafe[i].def.id, inv.turtleSafe[i].count);
            if (Ui.Button(new Rect(r.center.x - 120f, r.yMax - 70f, 240f, 48f), "Về Căn cứ", Glyph.House, UiButton.Primary, true, 17f)) gm.EnterBunkerHub();
        }
    }
}
