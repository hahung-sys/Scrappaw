using UnityEngine;
using UnityEngine.InputSystem;
using Scrappaw.Core;
using Scrappaw.Data;
using Scrappaw.Gameplay;
using Scrappaw.Inventory;

namespace Scrappaw.UI
{
    /// <summary>
    /// Phase 3 HUD: Includes Tactical Mini-Map for the expanded 180x180m district
    /// (districts, E1-E4 extracts, nearby loot crates & loose items, player & turtle),
    /// Floating Damage Numbers, Active-Reload Bar, Boss HP Bar, and 4-Tab Bunker/Gunsmith Menu.
    /// </summary>
    public class ScrappawHUD : MonoBehaviour
    {
        private GUIStyle _panelStyle;
        private GUIStyle _cardStyle;
        private GUIStyle _titleStyle;
        private GUIStyle _textStyle;
        private GUIStyle _smallStyle;
        private GUIStyle _tinyStyle;
        private GUIStyle _btnStyle;
        private GUIStyle _tabActiveStyle;
        private GUIStyle _popupStyle;
        private GUIStyle _btnWrapStyle;
        private Texture2D _whiteTex;
        private bool _stylesReady;

        private bool _editingSecondaryGun;
        private Vector2 _scrollShop;
        private Vector2 _scrollFieldGuns;
        private bool _confirmNewGame;
        private Vector2 _scrollStash;
        private Vector2 _scrollQuests;

        private ExtractZone[] _cachedExtracts;
        private LootCrate[] _cachedCrates;
        private GroundPickup[] _cachedPickups;
        private LockedDoor[] _cachedDoors;
        private PowerGenerator[] _cachedGenerators;
        private TurtleCompanion _cachedTurtle;
        private float _cacheRefreshTimer;

        private string _lastZoneId = "";
        private MapZoneDef _activeBannerZone;
        private float _zoneBannerTimer;
        private GUIStyle _bannerTitleStyle;
        private GUIStyle _bannerSubStyle;

        private void InitStyles()
        {
            if (_stylesReady) return;
            _whiteTex = new Texture2D(1, 1);
            _whiteTex.SetPixel(0, 0, Palette.HeroCream);
            _whiteTex.Apply();

            _panelStyle = new GUIStyle(GUI.skin.box);
            _panelStyle.normal.background = MakeTex(Palette.UiPanelDark);
            _panelStyle.padding = new RectOffset(12, 12, 10, 10);

            _cardStyle = new GUIStyle(GUI.skin.box);
            _cardStyle.normal.background = MakeTex(Palette.UiPanelCard);
            _cardStyle.padding = new RectOffset(10, 10, 8, 8);

            _titleStyle = new GUIStyle(GUI.skin.label) { fontSize = 18, fontStyle = FontStyle.Bold };
            _titleStyle.normal.textColor = Palette.UiAccent;

            _textStyle = new GUIStyle(GUI.skin.label) { fontSize = 13, wordWrap = true };
            _textStyle.normal.textColor = Palette.UiTextLight;

            _smallStyle = new GUIStyle(GUI.skin.label) { fontSize = 11, wordWrap = true };
            _smallStyle.normal.textColor = Palette.UiTextMuted;

            _tinyStyle = new GUIStyle(GUI.skin.label) { fontSize = 9, alignment = TextAnchor.MiddleCenter };
            _tinyStyle.normal.textColor = Palette.UiTextLight;

            _btnStyle = new GUIStyle(GUI.skin.button) { fontSize = 12, fontStyle = FontStyle.Bold };
            _btnStyle.normal.textColor = Palette.UiTextLight;
            _btnStyle.normal.background = MakeTex(Palette.ShadowSlate);
            _btnStyle.hover.background = MakeTex(Palette.PropAwningWarm);

            _btnWrapStyle = new GUIStyle(_btnStyle) { wordWrap = true };

            _tabActiveStyle = new GUIStyle(_btnStyle);
            _tabActiveStyle.normal.background = MakeTex(Palette.PropAwningWarm);

            _popupStyle = new GUIStyle(GUI.skin.label) { fontSize = 15, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };

            _bannerTitleStyle = new GUIStyle(GUI.skin.label) { fontSize = 17, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            _bannerTitleStyle.normal.textColor = Palette.UiAccent;

            _bannerSubStyle = new GUIStyle(GUI.skin.label) { fontSize = 11, alignment = TextAnchor.MiddleCenter };
            _bannerSubStyle.normal.textColor = Palette.UiTextLight;

            _stylesReady = true;
        }

        private Texture2D MakeTex(Color col)
        {
            var t = new Texture2D(2, 2);
            for (int i = 0; i < 4; i++) t.SetPixel(i % 2, i / 2, col);
            t.Apply();
            return t;
        }

        private void RefreshMapCache()
        {
            _cacheRefreshTimer -= Time.unscaledDeltaTime;
            if (_cacheRefreshTimer > 0f && _cachedExtracts != null) return;
            _cacheRefreshTimer = 1.5f;
            _cachedExtracts   = FindObjectsByType<ExtractZone>(FindObjectsSortMode.None);
            _cachedCrates     = FindObjectsByType<LootCrate>(FindObjectsSortMode.None);
            _cachedPickups    = FindObjectsByType<GroundPickup>(FindObjectsSortMode.None);
            _cachedDoors      = FindObjectsByType<LockedDoor>(FindObjectsSortMode.None);
            _cachedGenerators = FindObjectsByType<PowerGenerator>(FindObjectsSortMode.None);
            if (_cachedTurtle == null) _cachedTurtle = FindFirstObjectByType<TurtleCompanion>();
        }

        private void TickZoneAndPing(PlayerController p, GameManager gm)
        {
            MapZoneDef z = HemChoCuLayout.GetZoneAt(p.transform.position);
            if (z.id != _lastZoneId)
            {
                bool showBanner = !string.IsNullOrEmpty(_lastZoneId) && z.id != "street";
                _lastZoneId = z.id;
                if (showBanner)
                {
                    _activeBannerZone = z;
                    _zoneBannerTimer = 3.0f;
                }
            }
            if (_zoneBannerTimer > 0f) _zoneBannerTimer -= Time.unscaledDeltaTime;

            if (gm.HasMapPing)
            {
                Vector3 d = p.transform.position - gm.MapPingWorld;
                d.y = 0f;
                if (d.sqrMagnitude < 16f) gm.ClearMapPing();
            }
        }

        private void OnGUI()
        {
            InitStyles();
            var p = PlayerController.Instance;
            var gm = GameManager.Instance;
            var inv = InventorySystem.Instance;
            if (p == null || gm == null || inv == null) return;

            RefreshMapCache();
            TickZoneAndPing(p, gm);
            DrawWorldSpaceOverlays(p, gm);
            DrawTopLeftStatus(p, gm, inv);
            DrawMiniMapAndQuests(p, gm, inv);
            DrawZoneBanner();
            DrawBossHealthBar();
            DrawBottomHotbar(p);
            DrawToastAndPrompts(p, gm);

            if (!gm.IsUiBlocking) DrawReticle(p);
            if (gm.MapOpen) DrawFullTacticalMap(p, gm, inv);
            if (gm.InventoryOpen) DrawTabWindow(p, gm, inv);
            if (gm.phase == GamePhase.Dead) DrawEndModal("BẠN ĐÃ GỤC NGÃ", Palette.DangerCoral, "Về Căn cứ (Giữ đồ Rùa Mai Két)", gm.EnterBunkerHub);
            if (gm.ScreenFade > 0f)
            {
                GUI.color = new Color(0f, 0f, 0f, gm.ScreenFade);
                GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), Texture2D.whiteTexture);
                GUI.color = Palette.HeroCream;
            }
        }

        private void DrawMiniMapAndQuests(PlayerController p, GameManager gm, InventorySystem inv)
        {
            MapZoneDef curZone = HemChoCuLayout.GetZoneAt(p.transform.position);
            float mapSize = 162f;
            Rect mapBox = new Rect(Screen.width - mapSize - 24f, 14f, mapSize + 10f, mapSize + 24f);
            GUI.Box(mapBox, "", _panelStyle);
            GUI.Label(new Rect(mapBox.x + 8f, mapBox.y + 4f, mapSize, 16f), $"{curZone.shortLabel}  •  [M] Bản đồ lớn", _smallStyle);

            Rect mRect = new Rect(mapBox.x + 5f, mapBox.y + 21f, mapSize, mapSize);
            DrawTacticalMapCanvas(mRect, p, gm, fullDetail: false);

            // Quests Box below Mini-Map
            GUILayout.BeginArea(new Rect(Screen.width - 300f, mapBox.yMax + 8f, 286f, 142f), _panelStyle);
            GUILayout.Label("★ NHIỆM VỤ NPC ĐANG NHẬN", _smallStyle);
            int shown = 0;
            foreach (var q in inv.quests)
            {
                if (q.completed) continue;
                GUILayout.Label($"• {q.title} ({q.progress}/{q.target})", _textStyle);
                shown++;
                if (shown >= 3) break;
            }
            if (shown == 0) GUILayout.Label("★ Đã hoàn tất chuỗi nhiệm vụ Map 1!", _textStyle);
            GUILayout.Label($"Thoát mở: {gm.OpenExtractSummary()}  ", _smallStyle);
            GUILayout.EndArea();
        }

        private void DrawTacticalMapCanvas(Rect mRect, PlayerController p, GameManager gm, bool fullDetail)
        {
            GUI.color = Palette.FloorAsphalt;
            GUI.DrawTexture(mRect, _whiteTex);

            // Main road crosshairs for street orientation
            Color roadLine = Palette.WallTrim;
            roadLine.a = 0.45f;
            GUI.color = roadLine;
            float rxW = mRect.x + ((-31f + 90f) / 180f) * mRect.width;
            float rxE = mRect.x + ((31f + 90f) / 180f) * mRect.width;
            float rzN = mRect.y + (1f - (19f + 90f) / 180f) * mRect.height;
            float rzS = mRect.y + (1f - (-30f + 90f) / 180f) * mRect.height;
            GUI.DrawTexture(new Rect(rxW - 2f, mRect.y, 4f, mRect.height), _whiteTex);
            GUI.DrawTexture(new Rect(rxE - 2f, mRect.y, 4f, mRect.height), _whiteTex);
            GUI.DrawTexture(new Rect(mRect.x, rzN - 2f, mRect.width, 4f), _whiteTex);
            GUI.DrawTexture(new Rect(mRect.x, rzS - 2f, mRect.width, 4f), _whiteTex);

            // All 8 Districts from shared HemChoCuLayout
            foreach (var z in HemChoCuLayout.Zones)
                DrawMapZoneBlock(mRect, z.center.x, z.center.y, z.size.x, z.size.y, z.color, fullDetail ? z.name : z.shortLabel);

            float crateRadar = fullDetail ? 999f : 54f;
            float pickupRadar = fullDetail ? 90f : 38f;

            // Loot Crates
            if (_cachedCrates != null)
            {
                foreach (var c in _cachedCrates)
                {
                    if (c == null || c.IsEmpty) continue;
                    if (Vector3.Distance(p.transform.position, c.transform.position) > crateRadar) continue;
                    DrawMapDot(mRect, c.transform.position, fullDetail ? 6f : 3.5f, c.isLocked ? Palette.BossGold : Palette.LanternAmber);
                }
            }

            // Loose Pickups
            if (_cachedPickups != null)
            {
                foreach (var gp in _cachedPickups)
                {
                    if (gp == null || gp.IsPickedUp) continue;
                    if (Vector3.Distance(p.transform.position, gp.transform.position) > pickupRadar) continue;
                    DrawMapDot(mRect, gp.transform.position, fullDetail ? 4f : 2.5f, Palette.HeroCream);
                }
            }

            // Power Generators & Locked Doors
            if (_cachedGenerators != null)
            {
                foreach (var gen in _cachedGenerators)
                {
                    if (gen == null) continue;
                    Color gc = gen.State == PowerGenerator.GenState.Running ? Palette.ExtractGreen : Palette.ArmorBlue;
                    DrawMapDot(mRect, gen.transform.position, fullDetail ? 9f : 5f, gc);
                    if (fullDetail) DrawMapLabelAt(mRect, gen.transform.position + new Vector3(0f, 0f, 5f), "MÁY PHÁT", gc);
                }
            }
            if (_cachedDoors != null)
            {
                foreach (var door in _cachedDoors)
                {
                    if (door == null || door.IsOpen) continue;
                    DrawMapDot(mRect, door.transform.position, fullDetail ? 8f : 4.5f, Palette.BossGold);
                    if (fullDetail) DrawMapLabelAt(mRect, door.transform.position + new Vector3(0f, 0f, -4.5f), "CỬA KÉT", Palette.BossGold);
                }
            }

            // Active Airdrop Flare
            var drop = AirdropDirector.Instance;
            if (drop != null && drop.HasDrop && !drop.Looted)
            {
                float pulse = (fullDetail ? 10f : 6.5f) + Mathf.PingPong(Time.unscaledTime * 8f, 3.5f);
                DrawMapDot(mRect, drop.DropPosition, pulse, Palette.DangerCoral);
                if (fullDetail) DrawMapLabelAt(mRect, drop.DropPosition + new Vector3(0f, 0f, 6f), drop.Landed ? "TIẾP TẾ" : "ĐANG HẠ DÙ", Palette.DangerCoral);
            }

            // All 4 Extract Points (colored by live raid open/power/crowbar state!)
            if (_cachedExtracts != null)
            {
                foreach (var ez in _cachedExtracts)
                {
                    if (ez == null) continue;
                    Color ec = ez.StatusColor;
                    DrawMapDot(mRect, ez.transform.position, fullDetail ? 11f : 6.5f, ec);
                    if (fullDetail) DrawMapLabelAt(mRect, ez.transform.position + new Vector3(0f, 0f, -5.5f), ez.extractId, ec);
                }
            }

            // Custom Waypoint Ping
            if (gm.HasMapPing)
            {
                DrawMapDot(mRect, gm.MapPingWorld, fullDetail ? 10f : 6f, Palette.CatnipPurple);
                if (fullDetail) DrawMapLabelAt(mRect, gm.MapPingWorld + new Vector3(0f, 0f, 5f), "◆ ĐIỂM ĐÁNH DẤU", Palette.CatnipPurple);
            }

            // Turtle Companion & Player
            if (_cachedTurtle != null)
                DrawMapDot(mRect, _cachedTurtle.transform.position, fullDetail ? 6f : 4f, Palette.TurtleShell);

            DrawMapDot(mRect, p.transform.position, fullDetail ? 9f : 5.5f, Palette.ExtractGreen);
            DrawMapDot(mRect, p.transform.position + p.transform.forward * 5.5f, fullDetail ? 5f : 3f, Palette.HeroCream);
            GUI.color = Palette.HeroCream;
        }

        private void DrawMapLabelAt(Rect mRect, Vector3 worldPos, string text, Color col)
        {
            Vector2 n = HemChoCuLayout.WorldToMap01(worldPos);
            float px = mRect.x + n.x * mRect.width - 52f;
            float py = mRect.y + (1f - n.y) * mRect.height - 8f;
            Color prev = _tinyStyle.normal.textColor;
            _tinyStyle.normal.textColor = col;
            GUI.Label(new Rect(px, py, 104f, 16f), text, _tinyStyle);
            _tinyStyle.normal.textColor = prev;
        }

        private void DrawZoneBanner()
        {
            if (_zoneBannerTimer <= 0f || string.IsNullOrEmpty(_activeBannerZone.name)) return;
            float alpha = Mathf.Clamp01(Mathf.Min(_zoneBannerTimer * 1.4f, (3.0f - _zoneBannerTimer) * 3.5f));
            Rect box = new Rect(Screen.width * 0.5f - 190f, 58f, 380f, 48f);
            Color c = Palette.HeroCream;
            c.a = alpha;
            GUI.color = c;
            GUI.Box(box, "", _panelStyle);
            string danger = _activeBannerZone.danger switch
            {
                0 => "• KHU AN TOÀN",
                1 => "• NGUY HIỂM: ★",
                2 => "• NGUY HIỂM: ★★",
                _ => "• KHU TRÙM: ★★★"
            };
            GUI.Label(new Rect(box.x, box.y + 5f, box.width, 22f), $"{_activeBannerZone.name.ToUpper()}  {danger}", _bannerTitleStyle);
            GUI.Label(new Rect(box.x, box.y + 26f, box.width, 18f), _activeBannerZone.subtitle, _bannerSubStyle);
            GUI.color = Palette.HeroCream;
        }

        private void DrawFullTacticalMap(PlayerController p, GameManager gm, InventorySystem inv)
        {
            Rect win = new Rect(Screen.width * 0.5f - 450f, Screen.height * 0.5f - 285f, 900f, 570f);
            GUI.Box(win, "", _panelStyle);

            GUI.Label(new Rect(win.x + 16f, win.y + 10f, 640f, 26f), "BẢN ĐỒ CHIẾN THUẬT — KHU HẺM CHỢ CŨ (180 × 180m)", _titleStyle);
            if (GUI.Button(new Rect(win.xMax - 118f, win.y + 10f, 102f, 28f), "Đóng [M]", _btnStyle))
                gm.ToggleMap(false);

            Rect mRect = new Rect(win.x + 16f, win.y + 46f, 504f, 504f);
            DrawTacticalMapCanvas(mRect, p, gm, fullDetail: true);

            // Click on tactical map to place / clear custom waypoint ping
            Event ev = Event.current;
            if (ev != null && ev.type == EventType.MouseDown && mRect.Contains(ev.mousePosition))
            {
                if (ev.button == 0)
                {
                    float nx = (ev.mousePosition.x - mRect.x) / mRect.width;
                    float nz = 1f - ((ev.mousePosition.y - mRect.y) / mRect.height);
                    Vector3 wp = new Vector3(nx * 180f - 90f, 0f, nz * 180f - 90f);
                    gm.SetMapPing(wp);
                }
                else if (ev.button == 1)
                {
                    gm.ClearMapPing();
                }
                ev.Use();
            }

            // Right-hand Live Intel & Extract Status Sidebar
            Rect side = new Rect(mRect.xMax + 14f, mRect.y, win.xMax - mRect.xMax - 28f, 504f);
            GUILayout.BeginArea(side, _cardStyle);
            MapZoneDef cur = HemChoCuLayout.GetZoneAt(p.transform.position);
            GUILayout.Label($"VỊ TRÍ: {cur.name}", _textStyle);
            GUILayout.Label(cur.subtitle, _smallStyle);
            GUILayout.Space(8);

            GUILayout.Label("ĐIỂM RÚT LUI LƯỢT NÀY (E1–E4):", _textStyle);
            if (_cachedExtracts != null)
            {
                foreach (var ez in _cachedExtracts)
                {
                    if (ez == null) continue;
                    GUI.color = ez.StatusColor;
                    GUILayout.Label($"● {ez.zoneName}  →  [{ez.StatusText}]", _smallStyle);
                }
                GUI.color = Palette.HeroCream;
            }

            GUILayout.Space(8);
            GUILayout.Label("TÌNH HÌNH CHIẾN TRƯỜNG:", _textStyle);
            if (_cachedGenerators != null && _cachedGenerators.Length > 0 && _cachedGenerators[0] != null)
            {
                var g = _cachedGenerators[0];
                string gs = g.State == PowerGenerator.GenState.Running ? "ĐANG CẤP ĐIỆN CHO E4"
                    : (g.State == PowerGenerator.GenState.SpinningUp ? $"Đang khởi động {Mathf.RoundToInt(g.SpinUpProgress * 100f)}%" : "Chưa bật (Cần Cầu chì / Xăng / Ắc quy)");
                GUILayout.Label($"• Máy Phát Điện: {gs}", _smallStyle);
            }
            if (_cachedDoors != null && _cachedDoors.Length > 0 && _cachedDoors[0] != null)
            {
                var d = _cachedDoors[0];
                GUILayout.Label($"• Cửa Phòng Két VIP: {(d.IsOpen ? "Đã mở" : "Đang khóa (Chìa / Xà Beng)")}", _smallStyle);
            }
            var ad = AirdropDirector.Instance;
            if (ad != null)
            {
                string ds = !ad.HasDrop
                    ? (ad.Scheduled ? $"Dự kiến ~{Mathf.CeilToInt(ad.TimeUntilDrop)}s nữa" : "Không có")
                    : (ad.Looted ? "Đã lục xong" : (ad.Landed ? "ĐÃ CHẠM ĐẤT (Pháo sáng đỏ!)" : "Đang hạ dù xuống!"));
                GUILayout.Label($"• Tiếp tế quân sự: {ds}", _smallStyle);
            }
            GUILayout.Label($"• Địch còn hoạt động: {EnemyAI.ActiveEnemies.Count}", _smallStyle);

            GUILayout.Space(8);
            GUILayout.Label("CHÚ GIẢI & ĐÁNH DẤU:", _textStyle);
            GUILayout.Label("• Chuột trái lên bản đồ: Đặt điểm đánh dấu ◆", _smallStyle);
            GUILayout.Label("• Chuột phải lên bản đồ: Xóa đánh dấu", _smallStyle);
            if (gm.HasMapPing && GUILayout.Button("Xóa điểm đánh dấu hiện tại", _btnStyle, GUILayout.Height(24)))
                gm.ClearMapPing();

            GUILayout.FlexibleSpace();
            GUILayout.Label($"Tiến độ Nhiệm vụ Map 1: {CountCompletedQuests(inv)}/{inv.quests.Count} hoàn thành", _smallStyle);
            GUILayout.EndArea();
        }

        private static int CountCompletedQuests(InventorySystem inv)
        {
            int c = 0;
            foreach (var q in inv.quests) if (q.completed) c++;
            return c;
        }

        private void DrawMapZoneBlock(Rect mRect, float wx, float wz, float ww, float wd, Color col, string label)
        {
            const float worldSpan = 180f;
            float nx = (wx + 90f) / worldSpan;
            float nz = (wz + 90f) / worldSpan;
            float nw = (ww / worldSpan) * mRect.width;
            float nh = (wd / worldSpan) * mRect.height;
            float px = mRect.x + nx * mRect.width - nw * 0.5f;
            float py = mRect.y + (1f - nz) * mRect.height - nh * 0.5f;
            Rect r = new Rect(px, py, nw, nh);
            Color c = col;
            c.a = 0.55f;
            GUI.color = c;
            GUI.DrawTexture(r, _whiteTex);
            GUI.color = Palette.HeroCream;
            GUI.Label(r, label, _tinyStyle);
        }

        private void DrawMapDot(Rect mRect, Vector3 worldPos, float size, Color col)
        {
            float nx = Mathf.Clamp01((worldPos.x + 90f) / 180f);
            float nz = Mathf.Clamp01((worldPos.z + 90f) / 180f);
            float px = mRect.x + nx * mRect.width - size * 0.5f;
            float py = mRect.y + (1f - nz) * mRect.height - size * 0.5f;
            GUI.color = col;
            GUI.DrawTexture(new Rect(px, py, size, size), _whiteTex);
        }

        private void DrawWorldSpaceOverlays(PlayerController p, GameManager gm)
        {
            Camera cam = Camera.main;
            if (cam == null) return;

            if (gm.HasMapPing && !gm.MapOpen)
            {
                Vector3 sp = cam.WorldToScreenPoint(gm.MapPingWorld + Vector3.up * 1.4f);
                if (sp.z < 0f) { sp.x = Screen.width - sp.x; sp.y = Screen.height - sp.y; }
                float sx = Mathf.Clamp(sp.x, 48f, Screen.width - 48f);
                float sy = Mathf.Clamp(Screen.height - sp.y, 48f, Screen.height - 108f);
                float dist = Vector3.Distance(p.transform.position, gm.MapPingWorld);
                _popupStyle.normal.textColor = Palette.CatnipPurple;
                GUI.Label(new Rect(sx - 55f, sy - 12f, 110f, 24f), $"◆ {Mathf.RoundToInt(dist)}m", _popupStyle);
            }

            foreach (var e in EnemyAI.ActiveEnemies)
            {
                if (e == null || !e.IsAlive || e.archetype == EnemyArchetype.BossScar) continue;
                if (e.hp >= e.maxHp && e.state != AiState.Combat) continue;

                Vector3 sp = cam.WorldToScreenPoint(e.transform.position + Vector3.up * 2.1f);
                if (sp.z <= 0f) continue;
                Rect r = new Rect(sp.x - 26f, Screen.height - sp.y - 6f, 52f, 6f);
                GUI.color = Palette.ShadowSlate;
                GUI.DrawTexture(r, _whiteTex);
                GUI.color = e.IsRobotic ? Palette.ArmorBlue : Palette.DangerCoral;
                GUI.DrawTexture(new Rect(r.x, r.y, r.width * Mathf.Clamp01(e.hp / e.maxHp), r.height), _whiteTex);
            }

            if (p.isReloading)
            {
                Vector3 sp = cam.WorldToScreenPoint(p.transform.position + Vector3.up * 2.3f);
                if (sp.z > 0f)
                {
                    Rect r = new Rect(sp.x - 42f, Screen.height - sp.y - 8f, 84f, 10f);
                    GUI.color = Palette.ShadowSlate;
                    GUI.DrawTexture(r, _whiteTex);
                    GUI.color = Palette.UiAccent;
                    GUI.DrawTexture(new Rect(r.x + r.width * 0.45f, r.y, r.width * 0.27f, r.height), _whiteTex);
                    GUI.color = Palette.HeroCream;
                    GUI.DrawTexture(new Rect(r.x + r.width * Mathf.Clamp01(p.reloadProgress) - 2f, r.y - 2f, 4f, r.height + 4f), _whiteTex);
                }
            }

            foreach (var f in FloatingCombatText.Entries)
            {
                Vector3 sp = cam.WorldToScreenPoint(f.worldPos);
                if (sp.z <= 0f) continue;
                Color c = f.color;
                c.a = Mathf.Clamp01(f.life / f.maxLife * 1.4f);
                _popupStyle.normal.textColor = c;
                GUI.Label(new Rect(sp.x - 95f, Screen.height - sp.y - 14f, 190f, 28f), f.text, _popupStyle);
            }
            GUI.color = Palette.HeroCream;
        }

        private void DrawBossHealthBar()
        {
            var boss = EnemyAI.ActiveCombatBoss;
            if (boss == null || !boss.IsAlive) return;

            Rect area = new Rect(Screen.width * 0.5f - 210f, 58f, 420f, 46f);
            GUILayout.BeginArea(area, _panelStyle);
            DrawBar($"★ BOSS: {boss.displayName.ToUpper()}", boss.hp / boss.maxHp, Palette.DangerCoral, $"{Mathf.CeilToInt(boss.hp)}/{Mathf.CeilToInt(boss.maxHp)}");
            GUILayout.EndArea();
        }

        private void DrawTopLeftStatus(PlayerController p, GameManager gm, InventorySystem inv)
        {
            GUILayout.BeginArea(new Rect(14, 14, 295, 168), _panelStyle);
            string mode = gm.InBunker ? "CĂN CỨ AN TOÀN" : "HẺM CHỢ CŨ (180x180m)";
            int mins = Mathf.FloorToInt(gm.raidTimeRemaining / 60f);
            int secs = Mathf.FloorToInt(gm.raidTimeRemaining % 60f);
            GUILayout.Label($"SCRAPPAW  •  {mode}  {(gm.InBunker ? "" : $"[{mins:00}:{secs:00}]")}", _smallStyle);

            DrawBar("HP", p.hp / p.maxHp, Palette.ExtractGreen, $"{Mathf.CeilToInt(p.hp)}/{Mathf.CeilToInt(p.maxHp)}");
            float maxArm = (p.equippedArmor != null && p.equippedArmor.maxArmorPoints > 0f) ? p.equippedArmor.maxArmorPoints : 1f;
            float armPct = (p.equippedArmor != null && p.equippedArmor.maxArmorPoints > 0f) ? (p.armorPoints / maxArm) : 0f;
            DrawBar("GIÁP", armPct, Palette.ArmorBlue, $"{Mathf.CeilToInt(p.armorPoints)} (C{(p.equippedArmor != null ? p.equippedArmor.armorTier : 0)})");
            DrawBar("THỂ LỰC", p.stamina / p.maxStamina, Palette.UiAccent, $"{Mathf.CeilToInt(p.stamina)}");
            DrawBar("HOẢNG", p.spooked / 100f, Palette.CatnipPurple, $"{Mathf.CeilToInt(p.spooked)}%");

            string buffTxt = p.activeMeal != null ? $" • Buff món ăn: {Mathf.CeilToInt(p.mealTimer)}s" : "";
            GUILayout.Label($"Xu: {inv.cash} • Nặng: {inv.CurrentWeight:0.0}/{inv.EffectiveMaxWeight:0.0}kg • Rùa: {inv.turtleSafe.Count}/{inv.turtleCapacity}{buffTxt}", _smallStyle);
            GUILayout.EndArea();
        }

        private void DrawBar(string label, float pct, Color fill, string rightText)
        {
            Rect r = GUILayoutUtility.GetRect(265, 16);
            GUI.color = Palette.ShadowSlate;
            GUI.DrawTexture(r, _whiteTex);
            GUI.color = fill;
            GUI.DrawTexture(new Rect(r.x, r.y, r.width * Mathf.Clamp01(pct), r.height), _whiteTex);
            GUI.color = Palette.UiTextLight;
            GUI.Label(new Rect(r.x + 6, r.y - 1, r.width - 12, r.height + 2), $"{label}   {rightText}", _smallStyle);
            GUI.color = Palette.HeroCream;
        }

        private void DrawBottomHotbar(PlayerController p)
        {
            float w = 680f;
            GUILayout.BeginArea(new Rect((Screen.width - w) * 0.5f, Screen.height - 88, w, 74), _panelStyle);
            GUILayout.BeginHorizontal();
            int pMax = p.EffectiveMagSize(p.primaryGun, p.primaryMods);
            int sMax = p.EffectiveMagSize(p.secondaryGun, p.secondaryMods);
            string pSub = p.isReloading && p.activeSlot == ActiveSlotType.PrimaryGun ? "BẤM [R] VẠCH VÀNG!" : $"{p.primaryAmmo}/{pMax}";
            string sSub = p.isReloading && p.activeSlot == ActiveSlotType.SecondaryGun ? "BẤM [R] VẠCH VÀNG!" : $"{p.secondaryAmmo}/{sMax}";

            DrawSlotCard("[1] SÚNG CHÍNH", p.primaryGun.displayName, pSub, p.activeSlot == ActiveSlotType.PrimaryGun);
            DrawSlotCard("[2] SÚNG PHỤ", p.secondaryGun.displayName, sSub, p.activeSlot == ActiveSlotType.SecondaryGun);
            string mSub = p.equippedMelee.blocksBackShots ? "Đỡ đạn sau lưng!" : (p.equippedMelee.isCrowbarUtility ? "Cạy hòm / cống" : "Giữ LMB: Nặng");
            DrawSlotCard("[3/V] CẬN CHIẾN", p.equippedMelee.displayName, mSub, p.activeSlot == ActiveSlotType.Melee);
            string thrName = p.throwSlots[p.selectedThrowIndex] != null ? p.throwSlots[p.selectedThrowIndex].displayName : "Trống";
            DrawSlotCard($"[G] NÉM (Ô {p.selectedThrowIndex + 4})", thrName, $"Còn: {p.throwCounts[p.selectedThrowIndex]}", false);
            GUILayout.EndHorizontal();
            GUILayout.EndArea();
        }

        private void DrawSlotCard(string key, string name, string sub, bool active)
        {
            GUI.color = active ? Palette.UiAccent : Palette.HeroCream;
            GUILayout.BeginVertical(_cardStyle, GUILayout.Width(159), GUILayout.Height(54));
            GUI.color = Palette.HeroCream;
            GUILayout.Label(key, _smallStyle);
            GUILayout.Label(name, _textStyle);
            if (!string.IsNullOrEmpty(sub)) GUILayout.Label(sub, _smallStyle);
            GUILayout.EndVertical();
        }

        private void DrawToastAndPrompts(PlayerController p, GameManager gm)
        {
            if (!string.IsNullOrEmpty(gm.ActiveExtractName))
                GUI.Box(new Rect(Screen.width * 0.5f - 180, 112, 360, 52), $"{gm.ActiveExtractName}\nNắp cống đang mở... {gm.ActiveExtractRemaining:0.0}s", _panelStyle);
            if (!string.IsNullOrEmpty(p.currentInteractPrompt))
            {
                Rect pr = new Rect(Screen.width * 0.5f - 210, Screen.height - 140, 420, p.interactHoldProgress > 0.01f ? 46 : 34);
                GUI.Box(pr, p.currentInteractPrompt, _panelStyle);
                if (p.interactHoldProgress > 0.01f)
                {
                    Rect bar = new Rect(pr.x + 14f, pr.yMax - 12f, pr.width - 28f, 6f);
                    GUI.color = Palette.ShadowSlate;
                    GUI.DrawTexture(bar, _whiteTex);
                    GUI.color = Palette.UiAccent;
                    GUI.DrawTexture(new Rect(bar.x, bar.y, bar.width * Mathf.Clamp01(p.interactHoldProgress), bar.height), _whiteTex);
                    GUI.color = Palette.HeroCream;
                }
            }
            if (!gm.IsUiBlocking)
                GUI.Box(new Rect(Screen.width * 0.5f - 474, Screen.height - 88, 128, 74), "[B] Mở Ba lô\n[M] Bản đồ\n[H] Hồi máu", _panelStyle);
            if (!string.IsNullOrEmpty(gm.ToastMessage))
                GUI.Box(new Rect(Screen.width * 0.5f - 280, 16, 560, 36), gm.ToastMessage, _panelStyle);
        }

        private void DrawReticle(PlayerController p)
        {
            if (Mouse.current == null) return;
            Vector2 m = Mouse.current.position.ReadValue();
            float x = m.x;
            float y = Screen.height - m.y;
            float gap = 6f + p.currentSpread * 1.4f + p.reticleRecoilPulse;
            GUI.color = Palette.UiAccent;
            GUI.DrawTexture(new Rect(x - gap - 8, y - 1, 8, 2), _whiteTex);
            GUI.DrawTexture(new Rect(x + gap, y - 1, 8, 2), _whiteTex);
            GUI.DrawTexture(new Rect(x - 1, y - gap - 8, 2, 8), _whiteTex);
            GUI.DrawTexture(new Rect(x - 1, y + gap, 2, 8), _whiteTex);
            GUI.color = Palette.HeroCream;
        }

        private void DrawTabWindow(PlayerController p, GameManager gm, InventorySystem inv)
        {
            Rect rect = new Rect(Screen.width * 0.5f - 460, Screen.height * 0.5f - 280, 920, 560);
            GUILayout.BeginArea(rect, _panelStyle);

            GUILayout.BeginHorizontal();
            GUILayout.Label($"{(gm.InBunker ? "CĂN CỨ" : "TRONG TRẬN")}  •  Xu: {inv.cash}", _titleStyle, GUILayout.Width(270));
            if (GUILayout.Button("1. Ba Lô & Rùa", gm.ActiveMenuTab == 0 ? _tabActiveStyle : _btnStyle, GUILayout.Height(28))) gm.ActiveMenuTab = 0;
            if (GUILayout.Button("2. Độ Súng 3D", gm.ActiveMenuTab == 1 ? _tabActiveStyle : _btnStyle, GUILayout.Height(28))) gm.ActiveMenuTab = 1;
            if (gm.InBunker && GUILayout.Button("3. Shop Vũ Khí & Giáp", gm.ActiveMenuTab == 2 ? _tabActiveStyle : _btnStyle, GUILayout.Height(28))) gm.ActiveMenuTab = 2;
            if (GUILayout.Button(gm.InBunker ? "4. Bếp, Chế Tạo & Quest" : "3. Nhiệm Vụ", gm.ActiveMenuTab == 3 ? _tabActiveStyle : _btnStyle, GUILayout.Height(28))) gm.ActiveMenuTab = 3;
            GUILayout.Space(8);
            if (GUILayout.Button("Đóng [B]", _btnStyle, GUILayout.Width(92), GUILayout.Height(28))) gm.ToggleInventory(false);
            GUILayout.EndHorizontal();
            GUILayout.Space(8);

            switch (gm.ActiveMenuTab)
            {
                case 0: DrawTabInventory(gm, inv); break;
                case 1: DrawTabGunsmith(p, gm, inv); break;
                case 2: DrawTabShops(p, inv); break;
                case 3: DrawTabBunkerAndQuests(gm, inv); break;
            }

            GUILayout.EndArea();
        }

        private void DrawIconHeader(Texture2D icon, string text) => GUILayout.Label(new GUIContent("  " + text, icon), _textStyle);

        private void DrawTabInventory(GameManager gm, InventorySystem inv)
        {
            GUILayout.BeginHorizontal();

            GUILayout.BeginVertical(_cardStyle, GUILayout.Width(315), GUILayout.Height(485));
            GUILayout.Label($"BA LÔ ({inv.backpack.Count}/{inv.backpackCapacity}) • {inv.CurrentWeight:0.0}/{inv.EffectiveMaxWeight:0.0}kg", _textStyle);
            for (int i = 0; i < inv.backpack.Count; i++)
            {
                var st = inv.backpack[i];
                bool star = inv.IsQuestWantedItem(st.def);
                GUILayout.BeginHorizontal();
                if (GUILayout.Button(st.locked ? UiIcons.Lock : UiIcons.Unlock, st.locked ? _tabActiveStyle : _btnStyle, GUILayout.Width(28), GUILayout.Height(22))) inv.ToggleLockSlot(i);
                GUILayout.Label($"{(star ? "★ " : "")}{st.def.displayName} x{st.count}", _smallStyle, GUILayout.Width(200));
                if (GUILayout.Button("→Rùa", _btnStyle, GUILayout.Width(54))) inv.MoveBackpackToTurtle(i);
                GUILayout.EndHorizontal();
            }
            GUILayout.FlexibleSpace();
            GUILayout.Label("Bấm ổ khóa để khóa ô (nền cam = ĐANG KHÓA): không mất khi chết, không bị bán, không tự cất vào Kho sau trận.", _smallStyle);
            if (gm.InBunker)
            {
                if (GUILayout.Button("Cất hết Ba lô vào Kho", _btnStyle, GUILayout.Height(28))) inv.DepositEverythingToStash();
                if (GUILayout.Button("Bán hết Đồ Giá Trị lấy Xu", _btnStyle, GUILayout.Height(28))) inv.SellValuables();
            }
            else
            {
                GUILayout.Label("Cất kho & bán đồ: chỉ dùng được trong Căn cứ.", _smallStyle);
            }
            GUILayout.EndVertical();

            GUILayout.BeginVertical(_cardStyle, GUILayout.Width(275), GUILayout.Height(485));
            DrawIconHeader(UiIcons.Turtle, $"RÙA MAI KÉT ({inv.turtleSafe.Count}/{inv.turtleCapacity})");
            GUILayout.Label("Không tính cân nặng • Bảo toàn 100% khi chết!", _smallStyle);
            GUILayout.Space(6);
            for (int i = 0; i < inv.turtleSafe.Count; i++)
            {
                var st = inv.turtleSafe[i];
                GUILayout.BeginHorizontal();
                GUILayout.Label($"{st.def.displayName} x{st.count}", _textStyle, GUILayout.Width(185));
                if (GUILayout.Button("←Túi", _btnStyle, GUILayout.Width(58))) inv.MoveTurtleToBackpack(i);
                GUILayout.EndHorizontal();
            }
            GUILayout.FlexibleSpace();
            GUILayout.Label($"Chìa khóa / Thẻ từ đã lưu: {inv.registeredKeys.Count}", _smallStyle);
            if (gm.InBunker)
            {
                DrawSaveControls(gm);
                if (GUILayout.Button("► XUẤT KÍCH KHU CHỢ CŨ", _tabActiveStyle, GUILayout.Height(38))) gm.RedeployToRaid();
            }
            else
            {
                GUILayout.Label($"Đang trong trận — về Căn cứ bằng cách rút lui: {gm.OpenExtractSummary()} (xem Bản đồ [M]). Thoát game lúc này tính như gục ngã!", _smallStyle);
            }
            GUILayout.EndVertical();

            GUILayout.BeginVertical(_cardStyle, GUILayout.Width(288), GUILayout.Height(485));
            if (!gm.InBunker)
            {
                DrawRaidFinds(inv);
                GUILayout.EndVertical();
                GUILayout.EndHorizontal();
                return;
            }
            GUILayout.Label($"KHO CĂN CỨ ({inv.bunkerStash.Count} loại)", _textStyle);
            _scrollStash = GUILayout.BeginScrollView(_scrollStash);
            for (int i = 0; i < inv.bunkerStash.Count; i++)
            {
                var st = inv.bunkerStash[i];
                bool star = inv.IsQuestWantedItem(st.def);
                GUILayout.BeginHorizontal();
                GUILayout.Label($"• {(star ? "★ " : "")}{st.def.displayName} x{st.count}  ({st.TotalValue} Xu)", _smallStyle);
                if (GUILayout.Button("Lấy 1", _btnStyle, GUILayout.Width(46))) inv.WithdrawFromStash(i, 1);
                else if (GUILayout.Button("Hết", _btnStyle, GUILayout.Width(36))) inv.WithdrawFromStash(i, st.count);
                GUILayout.EndHorizontal();
            }
            GUILayout.EndScrollView();
            GUILayout.EndVertical();

            GUILayout.EndHorizontal();
        }

        private void DrawRaidFinds(InventorySystem inv)
        {
            GUILayout.Label($"NHẶT ĐƯỢC TRẬN NÀY ({inv.RaidFindCount} món • ≈{inv.RaidFindValue} Xu)", _textStyle);
            if (inv.raidFinds.Count == 0) GUILayout.Label("Chưa nhặt được gì. Bấm [E] cạnh hòm hoặc vật phẩm phát sáng.", _smallStyle);
            _scrollStash = GUILayout.BeginScrollView(_scrollStash);
            foreach (var st in inv.raidFinds)
                GUILayout.Label($"• {(inv.IsQuestWantedItem(st.def) ? "★ " : "")}{st.def.displayName} x{st.count}  ({st.TotalValue} Xu)", _smallStyle);
            GUILayout.EndScrollView();
        }

        private void DrawSaveControls(GameManager gm)
        {
            GUILayout.Label(SaveSystem.LastSavedAt.HasValue ? $"Tự động lưu lúc {SaveSystem.LastSavedAt.Value:HH:mm:ss}" : "Chưa lưu được tiến trình!", _smallStyle);
            if (!_confirmNewGame)
            {
                if (GUILayout.Button("Chơi lại từ đầu…", _btnStyle, GUILayout.Height(24))) _confirmNewGame = true;
            }
            else
            {
                GUILayout.Label("Xóa TOÀN BỘ tiến trình đã lưu?", _textStyle);
                GUILayout.BeginHorizontal();
                if (GUILayout.Button("Xóa hết", _btnStyle, GUILayout.Height(24))) { _confirmNewGame = false; gm.StartNewGame(); }
                if (GUILayout.Button("Không", _tabActiveStyle, GUILayout.Height(24))) _confirmNewGame = false;
                GUILayout.EndHorizontal();
            }
            GUILayout.Space(8);
        }

        private void DrawTabGunsmith(PlayerController p, GameManager gm, InventorySystem inv)
        {
            GunDef gun = _editingSecondaryGun ? p.secondaryGun : p.primaryGun;
            GunModState mods = _editingSecondaryGun ? p.secondaryMods : p.primaryMods;

            GUILayout.BeginHorizontal();
            GUILayout.BeginVertical(_cardStyle, GUILayout.Width(285), GUILayout.Height(485));
            GUILayout.Label("CHỌN SÚNG ĐỂ ĐỘ (Cập nhật 3D ngay!)", _textStyle);
            GUILayout.BeginHorizontal();
            if (GUILayout.Button($"Chính: {p.primaryGun.displayName}", !_editingSecondaryGun ? _tabActiveStyle : _btnStyle)) _editingSecondaryGun = false;
            if (GUILayout.Button($"Phụ: {p.secondaryGun.displayName}", _editingSecondaryGun ? _tabActiveStyle : _btnStyle)) _editingSecondaryGun = true;
            GUILayout.EndHorizontal();
            GUILayout.Space(12);

            float dmg = gun.damage * mods.DamageMult;
            int pen = Mathf.Clamp(gun.armorPen + mods.ArmorPenBonus, 0, 5);
            int mag = p.EffectiveMagSize(gun, mods);
            float noise = gun.noiseRadius * mods.NoiseMult;
            float range = gun.range * mods.RangeMult;
            float effRecoil = gun.recoilKick * mods.RecoilMult;
            string recoilTier = effRecoil < 0.55f ? "Rất êm" : effRecoil < 0.95f ? "Thấp" : effRecoil < 1.50f ? "Vừa phải" : "Mạnh";

            GUILayout.Label($"THÔNG SỐ — {gun.displayName}", _titleStyle);
            GUILayout.Label($"• Sát thương: {dmg:0.0} {(gun.pellets > 1 ? $"x{gun.pellets} viên" : "")}", _textStyle);
            GUILayout.Label($"• Xuyên giáp: Cấp {pen}", _textStyle);
            GUILayout.Label($"• Tốc độ bắn: {gun.rpm:0} RPM", _textStyle);
            GUILayout.Label($"• Độ giật: {effRecoil:0.00} ({recoilTier}) • Hồi tâm: {gun.recoilRecovery:0.0}", _textStyle);
            GUILayout.Label($"• Băng đạn: {mag} viên (Thay: {gun.reloadTime * mods.ReloadMult:0.00}s)", _textStyle);
            GUILayout.Label($"• Tầm hiệu quả: {range:0.0}m", _textStyle);
            GUILayout.Label($"• Bán kính tiếng ồn: {noise:0.0}m {(mods.HasSuppressor ? "(ÊM!)" : "")}", _textStyle);
            GUILayout.FlexibleSpace();
            if (!gm.InBunker) DrawFieldGunSwap(p, inv);
            else GUILayout.Label("Mẹo: Bạn cũng có thể tìm thấy Súng mới & Ống Giảm Thanh / ACOG 4x trực tiếp trong Hòm Vũ Khí Quân Dụng ngoài bản đồ!", _smallStyle);
            GUILayout.EndVertical();

            GUILayout.BeginVertical(_cardStyle, GUILayout.Width(595), GUILayout.Height(485));
            DrawAttachmentSlotRow("1. ĐẦU NÒNG (Muzzle)", AttachmentSlot.Muzzle, mods, inv, p);
            DrawAttachmentSlotRow("2. KÍNH NGẮM (Optic)", AttachmentSlot.Optic, mods, inv, p);
            DrawAttachmentSlotRow("3. ĐÈN PIN / LASER (Tactical)", AttachmentSlot.Underbarrel, mods, inv, p);
            DrawAttachmentSlotRow("4. BĂNG ĐẠN (Magazine)", AttachmentSlot.Magazine, mods, inv, p);
            DrawAttachmentSlotRow("5. ĐẠN DƯỢC (Ammo)", AttachmentSlot.AmmoType, mods, inv, p);
            GUILayout.EndVertical();
            GUILayout.EndHorizontal();
        }

        /// <summary>The shop is closed mid-raid, so guns found in crates are equipped here.</summary>
        private void DrawFieldGunSwap(PlayerController p, InventorySystem inv)
        {
            GUILayout.Label($"ĐỔI SÚNG {(_editingSecondaryGun ? "PHỤ" : "CHÍNH")} (súng đã có):", _smallStyle);
            _scrollFieldGuns = GUILayout.BeginScrollView(_scrollFieldGuns, GUILayout.Height(130));
            foreach (var g in ArsenalCatalog.Guns)
            {
                if (!inv.unlockedWeapons.Contains(g.id) || g.id == p.primaryGun.id || g.id == p.secondaryGun.id) continue;
                if (GUILayout.Button(g.displayName, _btnStyle, GUILayout.Height(24))) inv.BuyOrEquipGun(g, !_editingSecondaryGun);
            }
            GUILayout.EndScrollView();
        }

        private void DrawAttachmentSlotRow(string title, AttachmentSlot slot, GunModState mods, InventorySystem inv, PlayerController p)
        {
            AttachmentDef equipped = mods.GetSlot(slot);
            GUILayout.Label($"{title}  —  Đang gắn: {(equipped != null ? equipped.displayName : "Không")}", _textStyle);
            GUILayout.BeginHorizontal();
            foreach (var a in ArsenalCatalog.Attachments)
            {
                if (a.slot != slot) continue;
                bool isEq = equipped != null && equipped.id == a.id;
                bool owned = inv.unlockedAttachments.Contains(a.id);
                if (!owned && !GameManager.Instance.InBunker) continue;
                string label = isEq ? $"✓ {a.displayName}" : (owned ? a.displayName : $"{a.displayName} ({a.price} Xu)");
                if (GUILayout.Button(label, isEq ? _tabActiveStyle : _btnStyle, GUILayout.Height(28)))
                {
                    if (inv.BuyOrEquipAttachment(a, mods))
                    {
                        p.primaryAmmo = Mathf.Min(p.primaryAmmo, p.EffectiveMagSize(p.primaryGun, p.primaryMods));
                        p.secondaryAmmo = Mathf.Min(p.secondaryAmmo, p.EffectiveMagSize(p.secondaryGun, p.secondaryMods));
                    }
                }
            }
            GUILayout.EndHorizontal();
            if (equipped != null) GUILayout.Label($"   ↳ {equipped.summary}", _smallStyle);
            GUILayout.Space(5);
        }

        private void DrawTabShops(PlayerController p, InventorySystem inv)
        {
            _scrollShop = GUILayout.BeginScrollView(_scrollShop, GUILayout.Height(485));
            GUILayout.BeginHorizontal();

            GUILayout.BeginVertical(_cardStyle, GUILayout.Width(295));
            GUILayout.Label("KHO SÚNG THỰC TẾ (13 Khẩu)", _textStyle);
            foreach (var g in ArsenalCatalog.Guns)
            {
                bool owned = inv.unlockedWeapons.Contains(g.id);
                bool eq = p.primaryGun.id == g.id || p.secondaryGun.id == g.id;
                GUILayout.Label($"{(eq ? "★ " : "")}{g.displayName} [{g.category} • T{g.tier}]", _textStyle);
                GUILayout.BeginHorizontal();
                if (GUILayout.Button(owned ? "Cầm Chính [1]" : $"Mua ({g.price} Xu)", _btnStyle)) inv.BuyOrEquipGun(g, true);
                if (owned && GUILayout.Button("Phụ [2]", _btnStyle, GUILayout.Width(68))) inv.BuyOrEquipGun(g, false);
                GUILayout.EndHorizontal();
                GUILayout.Space(3);
            }
            GUILayout.EndVertical();

            GUILayout.BeginVertical(_cardStyle, GUILayout.Width(285));
            GUILayout.Label("CẬN CHIẾN & LỰU ĐẠN", _textStyle);
            foreach (var m in ArsenalCatalog.Melees)
            {
                bool owned = inv.unlockedWeapons.Contains(m.id);
                bool eq = p.equippedMelee.id == m.id;
                string btn = eq ? $"✓ {m.displayName}" : (owned ? $"Cầm: {m.displayName}" : $"Mua {m.displayName} ({m.price} Xu)");
                if (GUILayout.Button(btn, eq ? _tabActiveStyle : _btnStyle)) inv.BuyOrEquipMelee(m);
            }
            GUILayout.Space(10);
            GUILayout.Label("ĐỔI ĐỒ NÉM Ô [6]:", _smallStyle);
            foreach (var t in ArsenalCatalog.Throwables)
            {
                bool eq = p.throwSlots[2] != null && p.throwSlots[2].id == t.id;
                if (GUILayout.Button($"{(eq ? "✓ " : "")}{t.displayName}", eq ? _tabActiveStyle : _btnStyle))
                {
                    p.throwSlots[2] = t;
                    p.selectedThrowIndex = 2;
                    if (p.throwCounts[2] == 0) p.throwCounts[2] = 2;
                }
            }
            if (GUILayout.Button("Nạp đầy cả 3 ô Đồ Ném (70 Xu)", _btnStyle)) inv.CraftGrenadeRefill();
            GUILayout.EndVertical();

            GUILayout.BeginVertical(_cardStyle, GUILayout.Width(275));
            GUILayout.Label("ÁO GIÁP & BA LÔ QUÂN DỤNG", _textStyle);
            foreach (var arm in ItemCatalog.Armors)
            {
                bool owned = inv.unlockedArmors.Contains(arm.id);
                bool eq = p.equippedArmor != null && p.equippedArmor.id == arm.id;
                string txt = eq ? $"✓ {arm.displayName}" : (owned ? $"Mặc {arm.displayName}" : $"{arm.displayName} ({arm.price} Xu)");
                if (GUILayout.Button(txt, eq ? _tabActiveStyle : _btnStyle, GUILayout.Height(30))) inv.BuyOrEquipArmor(arm);
            }
            GUILayout.Space(12);
            GUILayout.Label($"BA LÔ HIỆN TẠI: {inv.backpackCapacity} ô", _textStyle);
            if (GUILayout.Button($"May Ba Lô Lớn Hơn ({180 + inv.backpackLevel * 160} Xu)", _btnStyle, GUILayout.Height(32))) inv.UpgradeBackpackSize();
            GUILayout.EndVertical();

            GUILayout.EndHorizontal();
            GUILayout.EndScrollView();
        }

        private void DrawTabBunkerAndQuests(GameManager gm, InventorySystem inv)
        {
            GUILayout.BeginHorizontal();
            if (gm.InBunker) DrawKitchenAndWorkbench(gm, inv);
            DrawQuestBoard(inv, gm.InBunker ? 445 : 890);
            GUILayout.EndHorizontal();
        }

        private void DrawKitchenAndWorkbench(GameManager gm, InventorySystem inv)
        {
            GUILayout.BeginVertical(_cardStyle, GUILayout.Width(435), GUILayout.Height(485));
            DrawIconHeader(UiIcons.Pot, "BẾP DÃ CHIẾN — ĐẦU BẾP 'BƠ'");
            foreach (var meal in ItemCatalog.Meals)
            {
                int have = inv.CountTotal(meal.ingredientId);
                if (GUILayout.Button($"Nấu {meal.displayName} (Có {have}) → {meal.description}", _btnWrapStyle))
                    inv.CookMeal(meal);
            }

            GUILayout.Space(12);
            DrawIconHeader(UiIcons.Wrench, "BÀN CHẾ TẠO — KỸ SƯ 'TÍ'");
            if (GUILayout.Button("Chế Túi Sơ Cứu IFAK (1 Vải bạt hoặc 1 Băng keo)", _btnWrapStyle)) inv.CraftMedkitFromScrap();
            if (GUILayout.Button("Chế Ống Giảm Thanh PBS/Osprey (2 Ốc vít/Ống thép + 1 Băng keo)", _btnWrapStyle)) inv.CraftSuppressorFromScrap();

            GUILayout.Space(12);
            DrawIconHeader(UiIcons.Dumbbell, $"PHÒNG GYM — 'TẠ' (Cấp {inv.gymLevel}/4)");
            if (GUILayout.Button($"Tập Gym Lv{inv.gymLevel + 1} ({150 + inv.gymLevel * 120} Xu): +20 HP, +5kg, +1 ô Rùa", _btnStyle, GUILayout.Height(32)))
                inv.UpgradeGym();

            GUILayout.FlexibleSpace();
            GUILayout.Label("CHẾ ĐỘ ĐỘ KHÓ AI:", _smallStyle);
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Chill (Dễ)", gm.difficulty == GameDifficulty.Chill ? _tabActiveStyle : _btnStyle)) gm.difficulty = GameDifficulty.Chill;
            if (GUILayout.Button("Tiêu chuẩn", gm.difficulty == GameDifficulty.Standard ? _tabActiveStyle : _btnStyle)) gm.difficulty = GameDifficulty.Standard;
            if (GUILayout.Button("Gắt (Hard)", gm.difficulty == GameDifficulty.Spicy ? _tabActiveStyle : _btnStyle)) gm.difficulty = GameDifficulty.Spicy;
            GUILayout.EndHorizontal();
            GUILayout.EndVertical();
        }

        private void DrawQuestBoard(InventorySystem inv, float width)
        {
            GUILayout.BeginVertical(_cardStyle, GUILayout.Width(width), GUILayout.Height(485));
            GUILayout.Label($"★ BẢNG NHIỆM VỤ CƯ DÂN BUNKER ({CountCompletedQuests(inv)}/{inv.quests.Count})", _textStyle);
            _scrollQuests = GUILayout.BeginScrollView(_scrollQuests);
            foreach (var q in inv.quests)
            {
                string status = q.completed ? "✓ ĐÃ XONG" : $"{q.progress}/{q.target}";
                GUILayout.Label($"{(q.completed ? "✓" : "★")} {q.title} [{q.npcName}] — {status} (+{q.rewardCash} Xu)", _textStyle);
                GUILayout.Label($"   {q.description}", _smallStyle);
                GUILayout.Space(3);
            }
            GUILayout.EndScrollView();
            GUILayout.EndVertical();
        }

        private void DrawEndModal(string title, Color accent, string btnLabel, System.Action onClick)
        {
            Rect r = new Rect(Screen.width * 0.5f - 210, Screen.height * 0.5f - 95, 420, 190);
            GUILayout.BeginArea(r, _panelStyle);
            GUI.color = accent;
            GUILayout.Label(title, _titleStyle);
            GUI.color = Palette.HeroCream;
            GUILayout.Space(10);
            GUILayout.Label("Mọi vật phẩm trong Rùa Mai Két, Chìa khóa/Thẻ từ đã quét & tiến độ Nhiệm vụ đều được giữ an toàn.", _textStyle);
            GUILayout.Space(16);
            if (GUILayout.Button(btnLabel, _btnStyle, GUILayout.Height(40))) onClick?.Invoke();
            GUILayout.EndArea();
        }
    }
}
