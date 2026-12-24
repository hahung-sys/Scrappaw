using UnityEngine;
using Scrappaw.Core;
using Scrappaw.Gameplay;
using Scrappaw.Inventory;

namespace Scrappaw.UI
{
    /// <summary>Mini map and the big tactical map with extracts, loot, machines and the player's own marker.</summary>
    public partial class ScrappawHUD
    {
        private const float MiniMapSize = 172f;
        private const float MiniMapBottom = 12f + MiniMapSize + 40f;

        private void DrawMiniMap(PlayerController p, GameManager gm)
        {
            var r = new Rect(Ui.W - 14f - MiniMapSize - 12f, 12f, MiniMapSize + 12f, MiniMapSize + 40f);
            Ui.Panel(r);
            DrawMapCanvas(new Rect(r.x + 6f, r.y + 6f, MiniMapSize, MiniMapSize), p, gm, false);
            float w = MiniMapSize / 4f;
            for (int i = 0; i < _cachedExtracts.Length; i++)
            {
                ExtractZone ez = _cachedExtracts[i];
                if (ez != null) ExtractPill(new Rect(r.x + 7f + i * w, r.yMax - 27f, w - 3f, 21f), ez, 12f);
            }
        }

        /// <summary>Extract name on its state colour: green open, amber needs a tool, blue needs power, red shut.</summary>
        private static void ExtractPill(Rect r, ExtractZone ez, float size)
        {
            Ui.Fill(r, Ui.Fade(ez.StatusColor, ez.isOpenThisRaid ? 0.95f : 0.45f), r.height * 0.3f);
            Ui.Text(r, ez.extractId, size, ez.isOpenThisRaid ? Palette.UiInk : Palette.UiTextLight, UiFont.Bold, TextAnchor.MiddleCenter);
        }

        private static readonly string[] CrowbarIcons = { "melee_crowbar", "melee_axe" };
        private static readonly string[] FuelIcons = { "fuse", "fuel_can", "car_battery" };

        private static Vector2 MapPoint(Rect map, Vector3 world)
        {
            Vector2 n = RaidMaps.Here.WorldToMap01(world);
            return new Vector2(map.x + Mathf.Clamp01(n.x) * map.width, map.y + (1f - Mathf.Clamp01(n.y)) * map.height);
        }

        private static void MapDot(Rect map, Vector3 world, float size, Color c)
        {
            Vector2 at = MapPoint(map, world);
            var r = new Rect(at.x - size * 0.5f, at.y - size * 0.5f, size, size);
            Ui.Fill(Ui.Inset(r, -1f), Palette.UiInk, size);
            Ui.Fill(r, c, size * 0.5f);
        }

        /// <summary>Symbol in a dark disc, with a readable label below on the big map.</summary>
        private static void MapSymbol(Rect map, Vector3 world, float size, Glyph glyph, Color c, string label = null)
        {
            Vector2 at = MapPoint(map, world);
            var r = new Rect(at.x - size * 0.5f, at.y - size * 0.5f, size, size);
            Ui.Fill(r, Palette.UiInk, size * 0.5f);
            Ui.Border(r, c, 1.5f, size * 0.5f);
            Ui.Glyph(Ui.Inset(r, size * 0.2f), glyph, c);
            if (label != null) Ui.Outlined(new Rect(at.x - 70f, r.yMax - 1f, 140f, 15f), label, 10.5f, Color.Lerp(c, Palette.UiTextLight, 0.45f));
        }

        private void DrawMapCanvas(Rect map, PlayerController p, GameManager gm, bool big)
        {
            if (!Ui.Repainting) return;
            Ui.Fill(map, Color.Lerp(Palette.FloorAsphalt, Palette.UiInk, 0.55f));
            Color road = Color.Lerp(Palette.FloorAsphalt, Palette.UiInk, 0.15f);
            RaidMapDef here = RaidMaps.Here;
            float unit = map.width / here.Span;
            foreach (float x in here.roadsX) Ui.Fill(new Rect(MapPoint(map, new Vector3(x, 0f, 0f)).x - 3.5f * unit, map.y, 7f * unit, map.height), road);
            foreach (float z in here.roadsZ) Ui.Fill(new Rect(map.x, MapPoint(map, new Vector3(0f, 0f, z)).y - 3.5f * unit, map.width, 7f * unit), road);

            DrawGround(map, here, unit);
            foreach (var z in here.zones)
            {
                Vector2 at = MapPoint(map, new Vector3(z.center.x, 0f, z.center.y));
                var r = new Rect(at.x - z.size.x * unit * 0.5f, at.y - z.size.y * unit * 0.5f, z.size.x * unit, z.size.y * unit);
                Ui.Fill(r, Ui.Fade(z.color, 0.62f), big ? 6f : 3f);
                Ui.Border(r, Ui.Fade(Color.Lerp(z.color, Palette.UiTextLight, 0.35f), 0.7f), 1f, big ? 6f : 3f);
                if (!big) continue;
                for (int i = 0; i < z.danger; i++) Ui.Glyph(new Rect(r.center.x - z.danger * 7f + i * 14f, r.y + 20f, 13f, 13f), Glyph.Skull, Ui.Fade(Palette.UiTextLight, 0.75f));
            }

            Vector3 me = p.transform.position;
            foreach (var c in _cachedCrates)
                if (c != null && !c.IsEmpty && (big || Vector3.Distance(me, c.transform.position) < 54f))
                    MapDot(map, c.transform.position, big ? 7f : 4f, c.isLocked ? Palette.CatnipPurple : Palette.LanternAmber);
            foreach (var g in _cachedPickups)
                if (g != null && !g.IsPickedUp && Vector3.Distance(me, g.transform.position) < (big ? 90f : 38f))
                    MapDot(map, g.transform.position, big ? 5f : 3f, Palette.HeroCream);

            if (big)
                foreach (var z in here.zones)
                {
                    Vector2 at = MapPoint(map, new Vector3(z.center.x, 0f, z.center.y));
                    float w = z.size.x * unit - 6f, size = 12.5f;
                    while (size > 8.5f && Ui.TextWidth(z.name, size, UiFont.Bold) > w) size -= 0.5f;
                    Ui.Outlined(new Rect(at.x - w * 0.5f, at.y - z.size.y * unit * 0.5f + 3f, w, 17f), z.name, size, Palette.UiTextLight);
                }

            foreach (var gen in _cachedGenerators)
                if (gen != null) MapSymbol(map, gen.transform.position, big ? 24f : 13f, Glyph.Lightning, gen.State == PowerGenerator.GenState.Running ? Palette.UiGood : Palette.ArmorBlue, big ? "Máy phát" : null);
            foreach (var door in _cachedDoors)
                if (door != null && !door.IsOpen) MapSymbol(map, door.transform.position, big ? 24f : 13f, Glyph.Vault, Palette.BossGold, big ? "Cửa két" : null);

            var drop = AirdropDirector.Instance;
            if (drop != null && drop.HasDrop && !drop.Looted)
                MapSymbol(map, drop.DropPosition, (big ? 26f : 14f) + Mathf.PingPong(Time.unscaledTime * 8f, 4f), Glyph.Parachute, Palette.UiBad, big ? (drop.Landed ? "Tiếp tế" : "Đang hạ dù") : null);

            foreach (var ez in _cachedExtracts)
            {
                if (ez == null) continue;
                Vector2 at = MapPoint(map, ez.transform.position);
                float w = big ? 34f : 19f, h = big ? 22f : 13f;
                var pill = new Rect(at.x - w * 0.5f, at.y - h * 0.5f, w, h);
                Ui.Fill(Ui.Inset(pill, -1.5f), Palette.UiInk, h * 0.4f);
                ExtractPill(pill, ez, big ? 14f : 9.5f);
            }

            if (gm.HasMapPing)
            {
                Vector2 at = MapPoint(map, gm.MapPingWorld);
                float s = big ? 30f : 16f;
                Ui.Glyph(new Rect(at.x - s * 0.5f + 1f, at.y - s + 2f, s, s), Glyph.Pin, Palette.UiInk);
                Ui.Glyph(new Rect(at.x - s * 0.5f, at.y - s, s, s), Glyph.Pin, Palette.CatnipPurple);
            }

            if (_cachedTurtle != null) MapDot(map, _cachedTurtle.transform.position, big ? 8f : 5f, Palette.UiGood);
            Vector2 cat = MapPoint(map, me);
            float side = big ? 26f : 16f;
            Matrix4x4 before = GUI.matrix;
            // The drawn arrow points to the upper left
            GUIUtility.RotateAroundPivot(p.transform.eulerAngles.y + 45f, cat * Ui.Scale);
            Ui.Glyph(new Rect(cat.x - side * 0.62f, cat.y - side * 0.62f, side * 1.24f, side * 1.24f), Glyph.Heading, Palette.UiInk);
            Ui.Glyph(new Rect(cat.x - side * 0.5f, cat.y - side * 0.5f, side, side), Glyph.Heading, Palette.UiAccent);
            GUI.matrix = before;
        }

        /// <summary>Water and everything that stands higher than the ground around it, lighter the higher it is.</summary>
        private static void DrawGround(Rect map, RaidMapDef here, float unit)
        {
            if (here.Flat) return;
            const float slice = 2f;
            for (float x = -here.half; x < here.half; x += slice)
            {
                if (!here.Banks(x + slice * 0.5f, out float south, out float north)) continue;
                Vector2 a = MapPoint(map, new Vector3(x, 0f, north)), b = MapPoint(map, new Vector3(x + slice, 0f, south));
                Ui.Fill(Rect.MinMaxRect(a.x, a.y, b.x + 0.5f, b.y), Color.Lerp(Palette.ArmorBlue, Palette.UiInk, 0.55f));
            }
            Matrix4x4 before = GUI.matrix;
            foreach (TerrainPiece p in here.pieces)
            {
                Vector2 at = MapPoint(map, new Vector3(p.center.x, 0f, p.center.y));
                GUIUtility.RotateAroundPivot(p.yaw, at * Ui.Scale);
                float w = p.size.x * unit, h = p.size.y * unit;
                Color c = p.deck ? Palette.PropCrateWood : Color.Lerp(Palette.FloorAsphalt, Palette.HeroCream, 0.12f + 0.12f * Mathf.Max(0f, (p.low + p.high) * 0.5f));
                Ui.Fill(new Rect(at.x - w * 0.5f, at.y - h * 0.5f, w, h), c);
                GUI.matrix = before;
            }
        }

        private void DrawFullMap(PlayerController p, GameManager gm, InventorySystem inv)
        {
            const float mapSize = 538f, sideW = 400f;
            Rect win = WindowRect(mapSize + sideW + 42f);
            WindowFrame(win, Glyph.Map, "BẢN ĐỒ " + RaidMaps.Here.name.ToUpper());
            if (CloseButton(win, "M")) gm.ToggleMap(false);

            var map = new Rect(win.x + 14f, win.y + 68f, mapSize, mapSize);
            Ui.Fill(Ui.Inset(map, -3f), Palette.UiInk, 6f);
            DrawMapCanvas(map, p, gm, true);
            Ui.Border(Ui.Inset(map, -3f), Palette.UiLine, 2f, 6f);
            UiClick click = Ui.Click(map);
            if (click == UiClick.Left)
            {
                Vector2 n = (Ui.Mouse - map.position) / mapSize;
                gm.SetMapPing(new Vector3((n.x - 0.5f) * RaidMaps.Here.Span, 0f, (0.5f - n.y) * RaidMaps.Here.Span));
            }
            else if (click == UiClick.Right) gm.ClearMapPing();

            float x = map.xMax + 14f, y = map.y - 2f;
            y = SectionTitle(x, y, sideW, Glyph.Exit, "Điểm rút lui lượt này");
            foreach (var ez in _cachedExtracts)
            {
                if (ez == null) continue;
                var r = new Rect(x, y, sideW, 46f);
                Ui.Card(r);
                ExtractPill(new Rect(r.x + 8f, r.y + 10f, 40f, 26f), ez, 15f);
                int cut = ez.zoneName.IndexOf(": ");
                string[] tools = !ez.isOpenThisRaid ? null : ez.requiresCrowbar ? CrowbarIcons : ez.requiresPower && !ez.isPowered ? FuelIcons : null;
                float toolW = tools != null ? tools.Length * 32f : 0f;
                Ui.FitText(new Rect(r.x + 58f, r.y + 4f, sideW - 100f - toolW, 20f), cut > 0 ? ez.zoneName.Substring(cut + 2) : ez.zoneName, 13f, Palette.UiTextLight, UiFont.Bold);
                for (int i = 0; tools != null && i < tools.Length; i++) Ui.Badge(new Rect(r.xMax - 42f - toolW + i * 32f, r.y + 8f, 30f, 30f), tools[i]);
                Ui.FitText(new Rect(r.x + 58f, r.y + 23f, sideW - 100f - toolW, 18f), $"{ez.StatusText}  •  chờ {ez.extractTime:0} giây", 12f, Color.Lerp(ez.StatusColor, Palette.UiTextLight, 0.4f));
                Glyph g = !ez.isOpenThisRaid ? Glyph.Close : ez.requiresPower && !ez.isPowered ? Glyph.Lightning : ez.requiresCrowbar ? Glyph.Hammer : Glyph.Check;
                Ui.Glyph(new Rect(r.xMax - 34f, r.y + 11f, 24f, 24f), g, ez.StatusColor);
                y += 50f;
            }

            y = SectionTitle(x, y + 6f, sideW, Glyph.Target, "Tình hình");
            var info = new Rect(x, y, sideW, 112f);
            Ui.Card(info);
            float row = info.y + 6f;
            if (_cachedGenerators.Length > 0 && _cachedGenerators[0] != null)
            {
                PowerGenerator g = _cachedGenerators[0];
                bool on = g.State == PowerGenerator.GenState.Running, off = g.State == PowerGenerator.GenState.Off;
                MapInfoRow(x, ref row, sideW, Glyph.Lightning, "Máy phát điện", on ? $"Đang chạy, {g.linkedExtractId} có điện" : off ? "Chưa bật, cần" : $"Đang khởi động {g.SpinUpProgress * 100f:0}%", on ? Palette.UiGood : Palette.UiTextLight, off ? FuelIcons : null);
            }
            if (_cachedDoors.Length > 0 && _cachedDoors[0] != null)
            {
                bool open = _cachedDoors[0].IsOpen;
                MapInfoRow(x, ref row, sideW, Glyph.Vault, "Phòng két VIP", open ? "Đã mở" : "Đang khóa, cần", open ? Palette.UiGood : Palette.UiTextLight, open ? null : new[] { "key_backroom", "melee_axe" });
            }
            var ad = AirdropDirector.Instance;
            if (ad != null)
            {
                string ds = !ad.HasDrop ? (ad.Scheduled ? $"Khoảng {Mathf.CeilToInt(ad.TimeUntilDrop)} giây nữa" : "Không có") : ad.Looted ? "Đã lục xong" : ad.Landed ? "Đã chạm đất!" : "Đang hạ dù!";
                MapInfoRow(x, ref row, sideW, Glyph.Parachute, "Thùng tiếp tế", ds, ad.HasDrop && !ad.Looted ? Palette.UiBad : Palette.UiTextLight, null);
            }
            MapInfoRow(x, ref row, sideW, Glyph.Skull, "Kẻ địch còn lại", EnemyAI.ActiveEnemies.Count.ToString(), Palette.UiTextLight, null);

            y = SectionTitle(x, info.yMax + 10f, sideW, Glyph.Pin, "Chú giải");
            LegendDot(x + 4f, y, Palette.LanternAmber, "Hòm đồ");
            LegendDot(x + 104f, y, Palette.CatnipPurple, "Hòm khóa");
            LegendDot(x + 212f, y, Palette.HeroCream, "Đồ rơi");
            LegendDot(x + 296f, y, Palette.UiGood, "Rùa");
            y += 24f;
            Ui.Glyph(new Rect(x, y, 20f, 20f), Glyph.MouseLeft, Palette.UiTextMuted);
            Ui.Text(new Rect(x + 24f, y, 150f, 20f), "Đặt điểm đánh dấu", 12f, Palette.UiTextMuted);
            Ui.Glyph(new Rect(x + 176f, y, 20f, 20f), Glyph.MouseRight, Palette.UiTextMuted);
            Ui.Text(new Rect(x + 200f, y, 150f, 20f), "Xóa đánh dấu", 12f, Palette.UiTextMuted);
            y += 28f;
            int done = CountCompletedQuests(inv);
            Ui.Bar(new Rect(x, y + 6f, sideW - 128f, 9f), done / (float)Mathf.Max(1, inv.quests.Count), Palette.UiAccent);
            Ui.Text(new Rect(x + sideW - 124f, y, 124f, 20f), $"Nhiệm vụ {done}/{inv.quests.Count}", 12f, Palette.UiTextLight, UiFont.Bold, TextAnchor.MiddleRight);
        }

        private static void MapInfoRow(float x, ref float y, float w, Glyph g, string name, string state, Color c, string[] icons)
        {
            Ui.Glyph(new Rect(x + 9f, y + 4f, 17f, 17f), g, Palette.UiAccent);
            Ui.Text(new Rect(x + 34f, y, 120f, 25f), name, 12.5f, Palette.UiTextMuted);
            int n = icons != null ? icons.Length : 0;
            for (int i = 0; i < n; i++) Ui.Badge(new Rect(x + w - 8f - (n - i) * 26f, y + 1f, 24f, 24f), icons[i]);
            Ui.FitText(new Rect(x + 150f, y, w - 162f - n * 26f, 25f), state, 12.5f, c, UiFont.Bold, TextAnchor.MiddleRight);
            y += 25f;
        }

        private static void LegendDot(float x, float y, Color c, string text)
        {
            Ui.Fill(new Rect(x, y + 5f, 10f, 10f), c, 5f);
            Ui.Text(new Rect(x + 15f, y, 90f, 20f), text, 12f, Palette.UiTextLight);
        }

        private static int CountCompletedQuests(InventorySystem inv)
        {
            int c = 0;
            foreach (var q in inv.quests) if (q.completed) c++;
            return c;
        }
    }
}
