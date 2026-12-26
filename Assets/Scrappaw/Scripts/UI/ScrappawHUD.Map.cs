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
            float w = MiniMapSize / Mathf.Max(4, _cachedExtracts.Length);
            for (int i = 0; i < _cachedExtracts.Length; i++)
            {
                ExtractZone ez = _cachedExtracts[i];
                if (ez != null) ExtractPill(new Rect(r.x + 7f + i * w, r.yMax - 27f, w - 3f, 21f), ez, 12f);
            }
        }

        /// <summary>Extract name on its state colour: green open, amber needs a tool, blue needs power, red shut.</summary>
        private static void ExtractPill(Rect r, ExtractZone ez, float size)
        {
            bool blocked = ez.RouteBlocked, open = ez.isOpenThisRaid && !blocked;
            Ui.Fill(r, Ui.Fade(blocked ? Palette.UiBad : ez.StatusColor, open ? 0.95f : 0.45f), r.height * 0.3f);
            Ui.Text(r, ez.extractId, size, open ? Palette.UiInk : Palette.UiTextLight, UiFont.Bold, TextAnchor.MiddleCenter);
        }

        private static readonly string[] CrowbarIcons = { "melee_crowbar", "melee_axe" };
        private static readonly string[] FuelIcons = { "fuse", "fuel_can", "car_battery" };

        private static Vector2 MapPoint(Rect map, Vector3 world)
        {
            Vector2 n = RaidMaps.Here.WorldToMap01(world);
            return new Vector2(map.x + Mathf.Clamp01(n.x) * map.width, map.y + (1f - Mathf.Clamp01(n.y)) * map.height);
        }

        /// <summary>The bunker is wider than its box on the map, so at home the markers stop at the edge of the box.</summary>
        private static Vector3 AtHome(Vector3 world, GameManager gm)
        {
            if (!gm.InBunker) return world;
            MapZoneDef b = HemChoCuLayout.Bunker;
            Vector2 half = b.size * 0.5f - Vector2.one * 2f;
            return new Vector3(Mathf.Clamp(world.x, b.center.x - half.x, b.center.x + half.x), world.y, Mathf.Clamp(world.z, b.center.y - half.y, b.center.y + half.y));
        }

        /// <summary>
        /// Place of a marker of so many pixels to each side. At home on the big map it stays inside the bunker's box and
        /// below its name: the depth of the room is spread over the free part.
        /// </summary>
        private static Vector2 MarkerPoint(Rect map, Vector3 world, float half, bool big, GameManager gm)
        {
            Vector2 at = MapPoint(map, AtHome(world, gm));
            if (!big || !gm.InBunker) return at;
            Rect free = HomeRoom(map, half);
            Vector2 far = MapPoint(map, AtHome(new Vector3(0f, 0f, 1000f), gm)), near = MapPoint(map, AtHome(new Vector3(0f, 0f, -1000f), gm));
            return new Vector2(Mathf.Clamp(at.x, free.x, free.xMax), Mathf.Lerp(free.y, free.yMax, Mathf.InverseLerp(far.y, near.y, at.y)));
        }

        /// <summary>Where the middle of such a marker may be in the bunker's box.</summary>
        private static Rect HomeRoom(Rect map, float half)
        {
            MapZoneDef b = HemChoCuLayout.Bunker;
            Vector2 a = MapPoint(map, new Vector3(b.center.x - b.size.x * 0.5f, 0f, b.center.y + b.size.y * 0.5f));
            Vector2 c = MapPoint(map, new Vector3(b.center.x + b.size.x * 0.5f, 0f, b.center.y - b.size.y * 0.5f));
            return Rect.MinMaxRect(a.x + half, a.y + ZoneNameBottom + half, c.x - half, c.y - half);
        }

        private const float ZoneNameBottom = 20f, TurtleHalf = 5f;

        /// <summary>
        /// The turtle walks so close to the cat that the arrow would cover its dot, so the dot steps aside: in its real
        /// direction, at home as far as the free part of the bunker's box allows and else to the other side.
        /// </summary>
        private static Vector2 BesideArrow(Rect map, Vector2 cat, Vector2 turtle, float side, GameManager gm)
        {
            float apart = side * 0.62f + 6f;
            Vector2 way = turtle - cat;
            if (way.sqrMagnitude >= apart * apart) return turtle;
            way = way.sqrMagnitude > 0.01f ? way.normalized * apart : new Vector2(-apart, 0f);
            if (!gm.InBunker) return cat + way;
            Rect free = HomeRoom(map, TurtleHalf);
            float y = Mathf.Clamp(cat.y + way.y, free.y, free.yMax);
            float aside = Mathf.Sqrt(Mathf.Max(0f, apart * apart - (y - cat.y) * (y - cat.y))) * (way.x < 0f ? -1f : 1f);
            float x = cat.x + aside;
            return new Vector2(x < free.x || x > free.xMax ? cat.x - aside : x, y);
        }

        private static void MapDot(Rect map, Vector3 world, float size, Color c) => Dot(MapPoint(map, world), size, c);

        private static void Dot(Vector2 at, float size, Color c)
        {
            var r = new Rect(at.x - size * 0.5f, at.y - size * 0.5f, size, size);
            Ui.Fill(Ui.Inset(r, -1f), Palette.UiInk, size);
            Ui.Fill(r, c, size * 0.5f);
        }

        private static float LabelHalf(string label) => Ui.TextWidth(label, 10.5f, UiFont.Bold) * 0.5f + 5f;

        /// <summary>Symbol in a dark disc, with a readable label below on the big map.</summary>
        private static void MapSymbol(Rect map, Vector3 world, float size, Glyph glyph, Color c, string label = null)
        {
            Vector2 at = MapPoint(map, world);
            var r = new Rect(at.x - size * 0.5f, at.y - size * 0.5f, size, size);
            Ui.Fill(r, Palette.UiInk, size * 0.5f);
            Ui.Border(r, c, 1.5f, size * 0.5f);
            Ui.Glyph(Ui.Inset(r, size * 0.2f), glyph, c);
            _mapTaken.Add(r);
            if (label == null) return;
            float half = LabelHalf(label), x = Mathf.Clamp(at.x, map.x + half, map.xMax - half);
            float y = r.yMax - 1f;
            foreach (ExtractZone ez in ExtractZone.All) // an exit right below would cover the name
                if (ez != null && Mathf.Abs(MapPoint(map, ez.transform.position).x - x) < half + 17f && Mathf.Abs(MapPoint(map, ez.transform.position).y - y - 7f) < 18f) y = r.y - 14f;
            Ui.Outlined(new Rect(x - 70f, y, 140f, 15f), label, 10.5f, Color.Lerp(c, Palette.UiTextLight, 0.45f));
            _mapTaken.Add(new Rect(x - half, y + 1f, half * 2f, 13f));
        }

        private static readonly Color WallColor = Color.Lerp(Palette.HouseOchre, Palette.UiInk, 0.3f);

        /// <summary>Rectangle between two corners on the ground, wider by a margin across a line.</summary>
        private static void MapArea(Rect map, Vector2 min, Vector2 max, float margin, Color c)
        {
            var wide = new Vector2(min.x == max.x ? margin : 0f, min.y == max.y ? margin : 0f);
            Vector2 a = MapPoint(map, new Vector3(min.x - wide.x, 0f, max.y + wide.y)), b = MapPoint(map, new Vector3(max.x + wide.x, 0f, min.y - wide.y));
            Ui.Fill(Rect.MinMaxRect(a.x, a.y, b.x, b.y), c);
        }

        private void DrawMapCanvas(Rect map, PlayerController p, GameManager gm, bool big)
        {
            if (!Ui.Repainting) return;
            Color ground = Color.Lerp(Palette.FloorAsphalt, Palette.UiInk, 0.55f), road = Color.Lerp(Palette.FloorAsphalt, Palette.UiInk, 0.15f);
            RaidMapDef here = RaidMaps.Here;
            float unit = map.width / here.Span;
            Ui.Fill(map, here.open.Length == 0 ? ground : Color.Lerp(Palette.FloorAsphalt, Palette.UiInk, 0.86f));
            foreach (Rect o in here.open) MapArea(map, o.min, o.max, 0f, ground);
            foreach (MapLineDef r in here.roads) MapArea(map, r.from, r.to, 3.5f, road);

            if (!here.builtUp) DrawGround(map, here, unit, big);
            foreach (var z in here.zones)
            {
                Vector2 at = MapPoint(map, new Vector3(z.center.x, 0f, z.center.y));
                var r = new Rect(at.x - z.size.x * unit * 0.5f, at.y - z.size.y * unit * 0.5f, z.size.x * unit, z.size.y * unit);
                Ui.Fill(r, Ui.Fade(z.color, here.Flat || here.builtUp ? 0.62f : 0.2f), big ? 6f : 3f); // hills, water and paths stay readable
                Ui.Border(r, Ui.Fade(Color.Lerp(z.color, Palette.UiTextLight, 0.35f), 0.7f), 1f, big ? 6f : 3f);
            }

            if (here.builtUp) DrawGround(map, here, unit, big);

            foreach (MapLineDef w in here.walls) MapArea(map, w.from, w.to, big ? 0.7f : 1f, WallColor);

            Vector3 me = p.transform.position;
            foreach (var c in _cachedCrates)
                if (c != null && !c.IsEmpty && ((big && !SignalTower.Silent) || (SignalTower.OnAir && !big) || Vector3.Distance(me, c.transform.position) < 54f))
                    MapDot(map, c.transform.position, big ? 7f : 4f, c.isLocked ? Palette.CatnipPurple : Palette.LanternAmber);
            foreach (var g in _cachedPickups)
                if (g != null && !g.IsPickedUp && Vector3.Distance(me, g.transform.position) < (big ? 90f : 38f))
                    MapDot(map, g.transform.position, big ? 5f : 3f, Palette.HeroCream);

            _mapTaken.Clear();
            foreach (var gen in _cachedGenerators)
                if (gen != null) MapSymbol(map, gen.transform.position, big ? 24f : 13f, Glyph.Lightning, gen.State == PowerGenerator.GenState.Running ? Palette.UiGood : Palette.ArmorBlue, big ? (gen is SignalTower ? "Tháp sóng" : gen is MasterBreaker ? gen.MapLabel : "Máy phát") : null);
            foreach (RelayDef relay in here.relays)
                if (InventorySystem.Instance.RelayActive(relay.id)) MapSymbol(map, relay.pos, big ? 24f : 13f, Glyph.Target, Palette.ArmorBlue, big ? "Cột Tín Hiệu" : null);
            foreach (var door in _cachedDoors)
                if (door != null && !door.IsOpen) MapSymbol(map, door.transform.position, big ? 24f : 13f, Glyph.Vault, Palette.BossGold, big ? door.MapName : null);

            if (big) DrawSecrets(map);
            foreach (CrowFlock flock in CrowFlock.All)
                if (flock.TellsOfEnemy) MapSymbol(map, flock.transform.position, (big ? 24f : 14f) + Mathf.PingPong(Time.unscaledTime * 8f, 4f), Glyph.Warning, Palette.UiBad, big ? "Quạ bay" : null);

            var drop = AirdropDirector.Instance;
            if (drop != null)
                foreach (LootCrate c in drop.Earlier)
                    if (c != null && !c.IsEmpty) MapSymbol(map, c.transform.position, big ? 26f : 14f, Glyph.Parachute, Palette.UiBad, big ? "Tiếp tế" : null);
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
                _mapTaken.Add(pill);
            }

            if (big)
                foreach (var z in here.zones) DrawZoneName(map, z, unit);

            if (gm.HasMapPing)
            {
                Vector2 at = MapPoint(map, gm.MapPingWorld);
                float s = big ? 30f : 16f;
                Ui.Glyph(new Rect(at.x - s * 0.5f + 1f, at.y - s + 2f, s, s), Glyph.Pin, Palette.UiInk);
                Ui.Glyph(new Rect(at.x - s * 0.5f, at.y - s, s, s), Glyph.Pin, Palette.CatnipPurple);
            }

            float side = big ? 26f : 16f;
            Vector2 cat = MarkerPoint(map, me, side * 0.5f, big, gm);
            if (_cachedTurtle != null)
            {
                Vector2 turtle = MarkerPoint(map, _cachedTurtle.transform.position, TurtleHalf, big, gm);
                Dot(big ? BesideArrow(map, cat, turtle, side, gm) : turtle, big ? 8f : 5f, Palette.UiGood);
            }
            Matrix4x4 before = GUI.matrix;
            // The drawn arrow points to the upper left
            GUIUtility.RotateAroundPivot(p.transform.eulerAngles.y + 45f, cat * Ui.Scale);
            Ui.Glyph(new Rect(cat.x - side * 0.62f, cat.y - side * 0.62f, side * 1.24f, side * 1.24f), Glyph.Heading, Palette.UiInk);
            Ui.Glyph(new Rect(cat.x - side * 0.5f, cat.y - side * 0.5f, side, side), Glyph.Heading, Palette.UiAccent);
            GUI.matrix = before;
        }

        /// <summary>Boxes of the symbols, labels and names on the map so far, which the next zone name keeps clear of.</summary>
        private static readonly System.Collections.Generic.List<Rect> _mapTaken = new System.Collections.Generic.List<Rect>();

        /// <summary>Name and danger of a zone at the top of its box, or lower down where symbols would cover them.</summary>
        private static void DrawZoneName(Rect map, MapZoneDef z, float unit)
        {
            Vector2 at = MapPoint(map, new Vector3(z.center.x, 0f, z.center.y));
            float w = z.size.x * unit - 6f, h = z.size.y * unit, size = 12.5f;
            while (size > 8.5f && Ui.TextWidth(z.name, size, UiFont.Bold) > w) size -= 0.5f;
            float half = Ui.TextWidth(z.name, size, UiFont.Bold) * 0.5f + 5f, tall = z.danger > 0 ? 30f : 17f;
            at.x = Mathf.Clamp(at.x, map.x + half, map.xMax - half); // a zone at the edge is narrower than its name
            float top = at.y - h * 0.5f + 3f, best = top, least = float.MaxValue;
            for (float y = top; y <= Mathf.Max(top, top + h - tall - 5f) && least > 0f; y += 3f)
            {
                float covered = 0f;
                foreach (Rect r in _mapTaken)
                    covered += Mathf.Max(0f, Mathf.Min(r.xMax, at.x + half) - Mathf.Max(r.x, at.x - half)) * Mathf.Max(0f, Mathf.Min(r.yMax, y + tall) - Mathf.Max(r.y, y));
                if (covered < least) { least = covered; best = y; }
            }
            Ui.Outlined(new Rect(at.x - half, best, half * 2f, 17f), z.name, size, Palette.UiTextLight);
            for (int i = 0; i < z.danger; i++) Ui.Glyph(new Rect(at.x - z.danger * 7f + i * 14f, best + 17f, 13f, 13f), Glyph.Skull, Ui.Fade(Palette.UiTextLight, 0.75f));
            _mapTaken.Add(new Rect(at.x - half, best, half * 2f, tall));
        }

        /// <summary>Loose ground, cracked walls and letters: only what the cat has been close to, and only on the big map. The legend names them.</summary>
        private void DrawSecrets(Rect map)
        {
            foreach (LoreNote note in _cachedNotes)
                if (note != null && note.IsFound) MapSymbol(map, note.transform.position, 17f, Glyph.Scroll, Palette.HeroCream);
            foreach (DigSpot spot in _cachedDigSpots)
                if (spot != null && spot.IsFound) MapSymbol(map, spot.transform.position, 20f, Glyph.Hammer, spot.IsDug ? Palette.UiTextMuted : Palette.HouseOchre);
            foreach (CrackedWall wall in _cachedCrackedWalls)
                if (wall != null && wall.IsFound) MapSymbol(map, wall.transform.position, 20f, Glyph.Bomb, wall.IsOpen ? Palette.UiGood : Palette.UiBad);
            foreach (OneWayGate gate in _cachedGates)
                if (gate != null && gate.IsFound) MapSymbol(map, gate.transform.position, 20f, gate.IsOpen ? Glyph.LockOpen : Glyph.Lock, gate.IsOpen ? Palette.UiGood : Palette.UiAccent, "Cổng chốt");
        }

        /// <summary>
        /// Water, paths and everything that stands higher than the ground around it, lighter the higher it is. Ledges
        /// have a bright line with teeth on the side one can only jump down to; slopes have neither.
        /// </summary>
        private static void DrawGround(Rect map, RaidMapDef here, float unit, bool big)
        {
            if (here.Flat) return;
            const float slice = 2f;
            Color water = Color.Lerp(Palette.ArmorBlue, Palette.UiInk, 0.55f), shore = Color.Lerp(Palette.ArmorBlue, Palette.UiTextLight, 0.3f);
            for (float x = -here.half; x < here.half; x += slice)
            {
                if (!here.Banks(x + slice * 0.5f, out float south, out float north)) continue;
                Vector2 a = MapPoint(map, new Vector3(x, 0f, north)), b = MapPoint(map, new Vector3(x + slice, 0f, south));
                Ui.Fill(Rect.MinMaxRect(a.x, a.y, b.x + 0.5f, b.y), water);
            }
            if (here.lake.width > 0f)
            {
                Vector2 a = MapPoint(map, new Vector3(here.lake.xMin, 0f, here.lake.yMax)), b = MapPoint(map, new Vector3(here.lake.xMax, 0f, here.lake.yMin));
                Ui.Fill(Rect.MinMaxRect(a.x, a.y, b.x, b.y), Color.Lerp(Palette.ArmorBlue, Palette.UiInk, 0.72f), big ? 14f : 5f);
            }
            float line = big ? 1.6f : 1f;
            for (int i = 1; i < here.stream.Length; i++)
            {
                Vector3 p = here.stream[i - 1], q = here.stream[i];
                MapLine(map, new Vector2(p.x, p.y), new Vector2(q.x, q.y), line, Ui.Fade(shore, 0.6f));
                MapLine(map, new Vector2(p.x, p.z), new Vector2(q.x, q.z), line, Ui.Fade(shore, 0.6f));
            }
            if (here.builtUp)
                foreach (TerrainPiece floor in here.sunken)
                {
                    Vector2 min = floor.center - floor.size * 0.5f, max = floor.center + floor.size * 0.5f;
                    if (floor.name == "TrackBed") // dry, with a ledge along the platforms
                    {
                        MapArea(map, min, max, 0f, HeightColor(-0.6f));
                        MapLine(map, new Vector2(min.x, max.y), max, line, LedgeColor);
                    }
                    else if (floor.low != floor.high) // a slope down to it
                    {
                        MapArea(map, min, max, 0f, HeightColor(0f));
                        for (int i = 1; big && i <= 3; i++) MapLine(map, Vector2.Lerp(min, new Vector2(min.x, max.y), i * 0.25f), Vector2.Lerp(new Vector2(max.x, min.y), max, i * 0.25f), 1f, Ui.Fade(Palette.UiInk, 0.6f));
                    }
                    if (floor.name != "CanalBed") continue;
                    MapArea(map, min, max, 0f, water);
                    MapLine(map, min, new Vector2(min.x, max.y), line, LedgeColor);
                    MapLine(map, new Vector2(max.x, min.y), max, line, LedgeColor);
                }
            foreach (MapLineDef rail in here.rails)
            {
                Vector2 way = rail.to - rail.from, across = new Vector2(-way.y, way.x).normalized;
                for (float t = 1f; big && t < way.magnitude; t += 3f) // sleepers
                    MapLine(map, rail.from + way.normalized * t - across * 1.2f, rail.from + way.normalized * t + across * 1.2f, 1f, Ui.Fade(LedgeColor, 0.55f));
                MapLine(map, rail.from, rail.to, line, Ui.Fade(LedgeColor, 0.8f));
            }
            foreach (Vector2[] trail in here.trails)
                for (int i = 1; i < trail.Length; i++) MapLine(map, trail[i - 1], trail[i], big ? 3.4f : 1.6f, Ui.Fade(TrailColor, 0.75f));
            foreach (Vector2[] ford in here.fords)
                for (int i = 1; i < ford.Length; i++)
                {
                    float length = Vector2.Distance(ford[i - 1], ford[i]), dot = big ? 4f : 2f;
                    for (float t = 0f; t < length; t += big ? 3f : 6f)
                    {
                        Vector2 at = Vector2.Lerp(ford[i - 1], ford[i], t / length), c = MapPoint(map, new Vector3(at.x, 0f, at.y));
                        Ui.Fill(new Rect(c.x - dot * 0.5f, c.y - dot * 0.5f, dot, dot), FordColor, dot * 0.5f);
                    }
                }

            Matrix4x4 before = GUI.matrix;
            foreach (TerrainPiece p in here.pieces)
            {
                Vector2 at = MapPoint(map, new Vector3(p.center.x, 0f, p.center.y));
                GUIUtility.RotateAroundPivot(p.yaw, at * Ui.Scale);
                float w = p.size.x * unit, h = p.size.y * unit;
                var r = new Rect(at.x - w * 0.5f, at.y - h * 0.5f, w, h);
                if (p.deck)
                {
                    float over = big ? 2f : 1f; // planks between two rails
                    Ui.Fill(Ui.Inset(r, -over), Palette.UiInk);
                    bool broken = p.gap > 0f;
                    Ui.Fill(r, BrokenBridge.All.Exists(b => b.map == here.id && b.piece == p.name && b.IsMended) ? Palette.UiGood : broken ? Palette.UiBad : BridgeColor);
                    if (big)
                        for (float y = r.y + 3f; y < r.yMax - 1f; y += 4f) Ui.Fill(new Rect(r.x, y, r.width, 1f), Ui.Fade(Palette.UiInk, 0.7f));
                    if (broken) Ui.Fill(new Rect(r.x - 2f, r.center.y - p.gap * unit, r.width + 4f, p.gap * 2f * unit), water);
                    GUI.matrix = before;
                    continue;
                }
                Ui.Fill(r, HeightColor(Mathf.Max(0f, (p.low + p.high) * 0.5f)));
                if (p.low != p.high)
                {
                    if (big) // steps across the slope: here one can walk up
                        for (int i = 1; i <= 3; i++) Ui.Fill(new Rect(r.x + 1.5f, r.y + r.height * i * 0.25f - 0.5f, r.width - 3f, 1f), Ui.Fade(Palette.UiInk, 0.45f));
                    GUI.matrix = before;
                    continue;
                }
                Ui.Border(r, LedgeColor, line);
                if (big)
                {
                    for (float x = r.x + 5f; x < r.xMax - 3f; x += 9f)
                    {
                        Ui.Fill(new Rect(x, r.y - 3.5f, 2f, 4f), LedgeColor);
                        Ui.Fill(new Rect(x, r.yMax - 0.5f, 2f, 4f), LedgeColor);
                    }
                    for (float y = r.y + 5f; y < r.yMax - 3f; y += 9f)
                    {
                        Ui.Fill(new Rect(r.x - 3.5f, y, 4f, 2f), LedgeColor);
                        Ui.Fill(new Rect(r.xMax - 0.5f, y, 4f, 2f), LedgeColor);
                    }
                }
                GUI.matrix = before;
            }
        }

        private static readonly Color TrailColor = Color.Lerp(Palette.FloorTile, Palette.HouseOchre, 0.35f), LedgeColor = Color.Lerp(Palette.HouseOchre, Palette.UiTextLight, 0.4f),
            FordColor = Color.Lerp(TrailColor, Palette.UiTextLight, 0.55f), BridgeColor = Color.Lerp(Palette.PropCrateWood, Palette.LanternAmber, 0.35f);

        private static Color HeightColor(float height) => Color.Lerp(Color.Lerp(Palette.FloorAsphalt, Palette.UiInk, 0.25f), Palette.HouseOchre, Mathf.Clamp01(0.16f + height * 0.2f));

        private static void MapLine(Rect map, Vector2 from, Vector2 to, float width, Color c)
        {
            Vector2 a = MapPoint(map, new Vector3(from.x, 0f, from.y)), b = MapPoint(map, new Vector3(to.x, 0f, to.y)), way = b - a;
            Matrix4x4 before = GUI.matrix;
            GUIUtility.RotateAroundPivot(Mathf.Atan2(way.y, way.x) * Mathf.Rad2Deg, a * Ui.Scale);
            Ui.Fill(new Rect(a.x - width * 0.5f, a.y - width * 0.5f, way.magnitude + width, width), c, width * 0.5f);
            GUI.matrix = before;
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
                Vector3 at = RaidMaps.Here.MapToWorld(new Vector2(n.x, 1f - n.y));
                if (RaidMaps.Here.IsPlayable(at)) gm.SetMapPing(at);
            }
            else if (click == UiClick.Right) gm.ClearMapPing();

            float x = map.xMax + 14f, y = map.y - 2f;
            bool tight = _cachedExtracts.Length + _cachedDoors.Length > 5; // many exits and doors: lower rows, so that all of it fits
            float card = tight ? 37f : 46f, info1 = tight ? 22f : 25f;
            y = SectionTitle(x, y, sideW, Glyph.Exit, "Điểm rút lui lượt này");
            foreach (var ez in _cachedExtracts)
            {
                if (ez == null) continue;
                var r = new Rect(x, y, sideW, card);
                Ui.Card(r);
                ExtractPill(new Rect(r.x + 8f, r.center.y - 13f, 40f, 26f), ez, 15f);
                int cut = ez.zoneName.IndexOf(": ");
                string[] tools = !ez.isOpenThisRaid ? null : ez.requiresCrowbar ? CrowbarIcons : ez.requiresPower && !ez.isPowered ? (_cachedGenerators.Length > 0 && _cachedGenerators[0] != null ? _cachedGenerators[0].Fuels : FuelIcons) : null;
                float toolW = tools != null ? tools.Length * 32f : 0f;
                Ui.FitText(new Rect(r.x + 58f, r.y + (tight ? 1f : 4f), sideW - 100f - toolW, 20f), cut > 0 ? ez.zoneName.Substring(cut + 2) : ez.zoneName, 13f, Palette.UiTextLight, UiFont.Bold);
                for (int i = 0; tools != null && i < tools.Length; i++) Ui.Badge(new Rect(r.xMax - 42f - toolW + i * 32f, r.center.y - 15f, 30f, 30f), tools[i]);
                bool blocked = ez.RouteBlocked;
                string status = blocked ? ez.StatusText : $"{ez.StatusText}  •  chờ {ez.extractTime:0} giây";
                Color statusColor = blocked ? Palette.UiBad : ez.StatusColor;
                Ui.FitText(new Rect(r.x + 58f, r.y + (tight ? 18f : 23f), sideW - 100f - toolW, 18f), status, 12f, Color.Lerp(statusColor, Palette.UiTextLight, 0.4f));
                Glyph g = blocked || !ez.isOpenThisRaid ? Glyph.Close : ez.requiresPower && !ez.isPowered ? Glyph.Lightning : ez.requiresCrowbar ? Glyph.Hammer : Glyph.Check;
                Ui.Glyph(new Rect(r.xMax - 34f, r.center.y - 12f, 24f, 24f), g, statusColor);
                y += card + (tight ? 3f : 4f);
            }

            y = SectionTitle(x, y + (tight ? 2f : 6f), sideW, Glyph.Target, "Tình hình");
            var info = new Rect(x, y, sideW, 12f + (3 + _cachedDoors.Length) * info1);
            Ui.Card(info);
            float row = info.y + 6f;
            if (_cachedGenerators.Length > 0 && _cachedGenerators[0] != null)
            {
                PowerGenerator g = _cachedGenerators[0];
                bool on = g.State == PowerGenerator.GenState.Running, off = g.State == PowerGenerator.GenState.Off;
                MapInfoRow(x, ref row, info1, sideW, Glyph.Lightning, g.MapLabel, on ? $"Đang chạy, {g.linkedExtractId} có điện" : off ? "Chưa bật, cần" : $"Đang khởi động {g.SpinUpProgress * 100f:0}%", on ? Palette.UiGood : Palette.UiTextLight, off ? g.Fuels : null);
            }
            foreach (LockedDoor door in _cachedDoors)
                if (door != null) MapInfoRow(x, ref row, info1, sideW, Glyph.Vault, door.MapName, door.IsOpen ? "Đã mở" : "Đang khóa, cần", door.IsOpen ? Palette.UiGood : Palette.UiTextLight, door.IsOpen ? null : door.Needs);
            var ad = AirdropDirector.Instance;
            if (ad != null)
            {
                string ds = !ad.HasDrop ? (ad.Scheduled ? $"Khoảng {Mathf.CeilToInt(ad.TimeUntilDrop)} giây nữa" : "Không có") : ad.Looted ? "Đã lục xong" : ad.Landed ? "Đã chạm đất!" : "Đang hạ dù!";
                MapInfoRow(x, ref row, info1, sideW, Glyph.Parachute, "Thùng tiếp tế", ds, ad.HasDrop && !ad.Looted ? Palette.UiBad : Palette.UiTextLight, null);
            }
            MapInfoRow(x, ref row, info1, sideW, Glyph.Skull, "Kẻ địch còn lại", EnemyAI.ActiveEnemies.Count.ToString(), Palette.UiTextLight, null);

            y = SectionTitle(x, info.yMax + (tight ? 4f : 10f), sideW, Glyph.Pin, "Chú giải");
            float line = tight ? 21f : 24f;
            LegendDot(x + 4f, y, Palette.LanternAmber, "Hòm đồ");
            LegendDot(x + 104f, y, Palette.CatnipPurple, "Hòm khóa");
            LegendDot(x + 212f, y, Palette.HeroCream, "Đồ rơi");
            LegendDot(x + 296f, y, Palette.UiGood, "Rùa");
            y += line;
            Ui.Glyph(new Rect(x, y, 20f, 20f), Glyph.MouseLeft, Palette.UiTextMuted);
            Ui.Text(new Rect(x + 24f, y, 150f, 20f), "Đặt điểm đánh dấu", 12f, Palette.UiTextMuted);
            Ui.Glyph(new Rect(x + 176f, y, 20f, 20f), Glyph.MouseRight, Palette.UiTextMuted);
            Ui.Text(new Rect(x + 200f, y, 150f, 20f), "Xóa đánh dấu", 12f, Palette.UiTextMuted);
            if (RaidMaps.Here.builtUp)
            {
                y += line;
                LegendDot(x + 4f, y, LedgeColor, "Vách thấp");
                LegendDot(x + 104f, y, HeightColor(0.7f), "Dốc");
                if (BrokenBridge.All.Exists(b => b.map == RaidMaps.Here.id))
                {
                    LegendDot(x + 168f, y, Palette.UiBad, "Cầu gãy");
                    LegendDot(x + 266f, y, Palette.UiGood, "Đã sửa");
                }
                if (_cachedDigSpots.Length + _cachedCrackedWalls.Length > 0)
                {
                    y += line;
                    LegendGlyph(x, y, Glyph.Hammer, Palette.HouseOchre, "Chỗ đào");
                    LegendGlyph(x + 100f, y, Glyph.Bomb, Palette.UiBad, "Tường nứt");
                    LegendGlyph(x + 208f, y, Glyph.Scroll, Palette.HeroCream, "Ghi chú");
                }
            }
            else if (!RaidMaps.Here.Flat)
            {
                y += line;
                LegendDot(x + 4f, y, TrailColor, "Đường mòn");
                LegendDot(x + 98f, y, Palette.UiBad, "Cầu gãy");
                LegendDot(x + 172f, y, Palette.UiGood, "Đã sửa");
                LegendDot(x + 238f, y, LedgeColor, "Vách thấp");
                LegendDot(x + 330f, y, HeightColor(0.7f), "Dốc");
                y += line;
                LegendDot(x + 4f, y, FordColor, "Chỗ lội");
                LegendGlyph(x + 86f, y, Glyph.Hammer, Palette.HouseOchre, "Chỗ đào");
                LegendGlyph(x + 180f, y, Glyph.Bomb, Palette.UiBad, "Tường nứt");
                LegendGlyph(x + 284f, y, Glyph.Scroll, Palette.HeroCream, "Ghi chú");
            }
            y += tight ? 23f : 28f;
            int done = CountCompletedQuests(inv);
            Ui.Bar(new Rect(x, y + 6f, sideW - 128f, 9f), done / (float)Mathf.Max(1, inv.OfferedQuests.Count), Palette.UiAccent);
            Ui.Text(new Rect(x + sideW - 124f, y, 124f, 20f), $"Nhiệm vụ {done}/{inv.OfferedQuests.Count}", 12f, Palette.UiTextLight, UiFont.Bold, TextAnchor.MiddleRight);
        }

        private static void MapInfoRow(float x, ref float y, float h, float w, Glyph g, string name, string state, Color c, string[] icons)
        {
            Ui.Glyph(new Rect(x + 9f, y + h * 0.5f - 8.5f, 17f, 17f), g, Palette.UiAccent);
            Ui.Text(new Rect(x + 34f, y, 120f, h), name, 12.5f, Palette.UiTextMuted);
            int n = icons != null ? icons.Length : 0;
            for (int i = 0; i < n; i++) Ui.Badge(new Rect(x + w - 8f - (n - i) * 26f, y + 0.5f, h - 1f, h - 1f), icons[i]);
            Ui.FitText(new Rect(x + 150f, y, w - 162f - n * 26f, h), state, 12.5f, c, UiFont.Bold, TextAnchor.MiddleRight);
            y += h;
        }

        private static void LegendDot(float x, float y, Color c, string text)
        {
            Ui.Fill(new Rect(x, y + 5f, 10f, 10f), c, 5f);
            Ui.Text(new Rect(x + 15f, y, 140f, 20f), text, 12f, Palette.UiTextLight);
        }

        private static void LegendGlyph(float x, float y, Glyph glyph, Color c, string text)
        {
            Ui.Glyph(new Rect(x + 1f, y + 2f, 16f, 16f), glyph, c);
            Ui.Text(new Rect(x + 21f, y, 140f, 20f), text, 12f, Palette.UiTextLight);
        }

        private static int CountCompletedQuests(InventorySystem inv)
        {
            int c = 0;
            foreach (var q in inv.quests) if (q.completed) c++;
            return c;
        }
    }
}
