using UnityEngine;

namespace Scrappaw.Gameplay
{
    /// <summary>
    /// One raised part of a map: a level block, a deck on posts or a slope. Its top runs from <see cref="low"/> at the
    /// near end to <see cref="high"/> at the far end; yaw 0 means that the far end is north.
    /// </summary>
    public struct TerrainPiece
    {
        public string name;
        public Vector2 center, size; // size: across, along
        public float yaw, low, high;
        public bool deck;            // a thin floor: the block does not reach down to the ground
        public float gap;            // half the length of a hole in its middle: a broken bridge

        public bool HeightAt(float x, float z, out float height)
        {
            float a = yaw * Mathf.Deg2Rad, sin = Mathf.Sin(a), cos = Mathf.Cos(a), dx = x - center.x, dz = z - center.y;
            float across = dx * cos - dz * sin, along = dx * sin + dz * cos;
            height = Mathf.Lerp(low, high, along / size.y + 0.5f);
            return Mathf.Abs(across) <= size.x * 0.5f && Mathf.Abs(along) <= size.y * 0.5f && (gap <= 0f || Mathf.Abs(along) >= gap);
        }
    }

    /// <summary>A wall or a road as a line on the ground.</summary>
    public readonly struct MapLineDef
    {
        public readonly string name;
        public readonly Vector2 from, to;

        public MapLineDef(string name, float x0, float z0, float x1, float z1)
        {
            this.name = name;
            from = new Vector2(x0, z0);
            to = new Vector2(x1, z1);
        }
    }

    /// <summary>A spot where something small stands or lies. The id is used in the save: never change it.</summary>
    public readonly struct PlaceDef
    {
        public readonly string id;
        public readonly float x, z, yaw;
        /// <summary>Above the floor there.</summary>
        public readonly float lift;

        public PlaceDef(string id, float x, float z, float yaw = 0f, float lift = 0f)
        {
            this.id = id;
            this.x = x;
            this.z = z;
            this.yaw = yaw;
            this.lift = lift;
        }
    }

    /// <summary>In the save as a number: only add to the end.</summary>
    public enum RaidMapId { HemChoCu, RungCam, BenSat }

    /// <summary>A signal relay: switched on once, it is a place to begin a raid at.</summary>
    public class RelayDef
    {
        public string id;     // in the save: never change it
        public string name;
        public string where;  // told in the bunker as long as it is off
        public Vector3 pos;
        public float yaw;     // the side the console looks at
        public Vector3 spawn; // where the cat arrives
    }

    /// <summary>
    /// Everything the game has to know about a raid map. The scene is built from the same numbers, so bullets,
    /// grenades, the turtle and the rain can ask for the height of the ground without touching the physics.
    /// </summary>
    public class RaidMapDef
    {
        public RaidMapId id;
        public string sceneName;     // file name without extension
        public string number, name, place, features; // "Khu 1", full name, name after "ở", what is found there
        public float half;           // the map is a square from -half to half, unless it has an area
        public Rect area;            // edges of a map that is not such a square
        public Rect[] open = System.Array.Empty<Rect>(); // what lies between the walls; empty: everything
        public MapLineDef[] walls = System.Array.Empty<MapLineDef>(), roads = System.Array.Empty<MapLineDef>(), rails = System.Array.Empty<MapLineDef>(); // drawn on the map
        public bool hasBunker;       // home is part of this scene
        public float northOfBunker = float.NegativeInfinity; // enemies never go south of this line
        public MapZoneDef[] zones;
        public MapZoneDef openZone;  // whatever lies between the zones
        public EnemySpawnDef[] enemySpawns;
        public Vector3[] airdropSpots;
        public Rect[] covered = System.Array.Empty<Rect>(); // roofed halls: no rain
        public Vector2[][] trails = System.Array.Empty<Vector2[]>(); // trodden paths, painted on the ground and drawn on the map
        public Vector2[][] fords = System.Array.Empty<Vector2[]>(); // ways through the water, dotted on the map
        public Rect lake;            // deep water, drawn on the map
        public string[] rolledExtracts; // two that take turns, at least one of them open
        public RelayDef[] relays = System.Array.Empty<RelayDef>();
        public CellarDef cellar;     // null: none
        public string powerHint;     // where the extract without power gets it from
        /// <summary>The quest that has to be done before one can go there, and how the board puts it. Null: open from the start.</summary>
        public string unlockQuest, unlockHint;

        // ---- ground
        /// <summary>Streets and houses with some raised ground, not a landscape: the map keeps its zones in full colour and draws the heights on top.</summary>
        public bool builtUp;
        public TerrainPiece[] pieces = System.Array.Empty<TerrainPiece>();
        /// <summary>Recessed ground that replaces the street level beneath decks and ramps.</summary>
        public TerrainPiece[] sunken = System.Array.Empty<TerrainPiece>();
        /// <summary>Stream bed from west to east: x, southern bank, northern bank. Empty: none.</summary>
        public Vector3[] stream = System.Array.Empty<Vector3>();
        public float streamBed;

        public Rect Area => area.width > 0f ? area : new Rect(-half, -half, half * 2f, half * 2f);
        /// <summary>Side of the square that the map shows. A map that is not a square lies in the middle of it.</summary>
        public float Span => Mathf.Max(Area.width, Area.height);
        public bool Flat => pieces.Length == 0 && stream.Length == 0 && sunken.Length == 0;

        public bool InStream(float x, float z) => Banks(x, out float south, out float north) && z > south && z < north;

        public bool Banks(float x, out float south, out float north)
        {
            for (int i = 1; i < stream.Length; i++)
            {
                if (x < stream[i - 1].x || x > stream[i].x) continue;
                float t = Mathf.InverseLerp(stream[i - 1].x, stream[i].x, x);
                south = Mathf.Lerp(stream[i - 1].y, stream[i].y, t);
                north = Mathf.Lerp(stream[i - 1].z, stream[i].z, t);
                return true;
            }
            south = north = 0f;
            return false;
        }

        public void SetGap(string piece, float half)
        {
            for (int i = 0; i < pieces.Length; i++)
                if (pieces[i].name == piece) pieces[i].gap = half;
        }

        /// <summary>Shallow water that comes up to the paws.</summary>
        public bool Wades(Vector3 feet) => !Flat && feet.y < streamBed + 0.3f && InStream(feet.x, feet.z);

        /// <summary>Height of the floor under a point. Floors more than a step above it do not count.</summary>
        public float GroundBelow(Vector3 p, float step = 0.6f)
        {
            if (Flat) return 0f;
            float best = InStream(p.x, p.z) ? streamBed : 0f;
            foreach (TerrainPiece floor in sunken)
                if (floor.HeightAt(p.x, p.z, out float h)) best = Mathf.Min(best, h);
            foreach (TerrainPiece piece in pieces)
                if (piece.HeightAt(p.x, p.z, out float h) && h > best && h <= p.y + step) best = h;
            return best;
        }

        /// <summary>The highest floor at a spot, the one seen from above.</summary>
        public float Top(float x, float z) => GroundBelow(new Vector3(x, 1000f, z));

        /// <summary>The floor a character stands on.</summary>
        public float LevelOf(Transform who) => Flat ? 0f : who.position.y - 0.08f; // skin width of the controllers

        /// <summary>Where a view ray comes within <paramref name="lift"/> metres of the ground.</summary>
        public Vector3 UnderRay(Ray ray, float lift)
        {
            float down = Mathf.Min(ray.direction.y, -0.05f);
            if (Flat) return ray.GetPoint((lift - ray.origin.y) / down);
            float highest = 0f, lowest = streamBed;
            foreach (TerrainPiece floor in sunken) lowest = Mathf.Min(lowest, Mathf.Min(floor.low, floor.high));
            foreach (TerrainPiece piece in pieces) highest = Mathf.Max(highest, Mathf.Max(piece.low, piece.high));
            float near = Mathf.Max(0f, (highest + lift - ray.origin.y) / down), far = (lowest + lift - ray.origin.y) / down;
            const float stride = 0.25f;
            for (float t = near; t < far; t += stride)
            {
                if (Above(ray.GetPoint(t), lift)) continue;
                float a = Mathf.Max(near, t - stride), b = t;
                for (int i = 0; i < 6; i++)
                {
                    float mid = (a + b) * 0.5f;
                    if (Above(ray.GetPoint(mid), lift)) a = mid; else b = mid;
                }
                return ray.GetPoint(b);
            }
            return ray.GetPoint(far);
        }

        /// <summary>Like <see cref="UnderRay"/> on the ground, but in three looks instead of dozens: beside a ledge it may miss a little.</summary>
        public Vector3 RoughlyUnderRay(Ray ray)
        {
            float down = Mathf.Min(ray.direction.y, -0.05f);
            Vector3 at = ray.GetPoint(-ray.origin.y / down);
            if (Flat) return at;
            for (int i = 0; i < 2; i++) at = ray.GetPoint((Top(at.x, at.z) - ray.origin.y) / down);
            return at;
        }

        private bool Above(Vector3 p, float lift) => p.y > Top(p.x, p.z) + lift;

        /// <summary>How far a spot is from the middle of the nearest path, among the first so many of them.</summary>
        public float TrailDistance(float x, float z, int among = int.MaxValue)
        {
            float best = float.MaxValue;
            var p = new Vector2(x, z);
            foreach (Vector2[] trail in trails)
            {
                if (among-- <= 0) break;
                for (int i = 1; i < trail.Length; i++)
                {
                    Vector2 a = trail[i - 1], ab = trail[i] - a;
                    float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude);
                    best = Mathf.Min(best, (a + ab * t - p).sqrMagnitude);
                }
            }
            return Mathf.Sqrt(best);
        }

        // ---- places
        public bool IsCovered(Vector3 p)
        {
            foreach (Rect r in covered)
                if (r.Contains(new Vector2(p.x, p.z))) return true;
            return false;
        }

        public RelayDef Relay(string relayId) => System.Array.Find(relays, r => r.id == relayId);

        public MapZoneDef GetZoneAt(Vector3 p)
        {
            if (Below(p)) return cellar.zone;
            foreach (MapZoneDef zone in zones)
                if (zone.Contains(p)) return zone;
            return openZone;
        }

        /// <summary>In the cellar, not in the open.</summary>
        public bool Below(Vector3 p) => cellar != null && cellar.Contains(p);

        /// <summary>Where the map shows a spot: all of the cellar lies under its hatch.</summary>
        public Vector3 OnMap(Vector3 p) => Below(p) ? cellar.hatch : p;

        /// <summary>World XZ → normalized [0..1] map coordinates (x right, y up).</summary>
        public Vector2 WorldToMap01(Vector3 spot)
        {
            Vector3 world = OnMap(spot);
            return new Vector2(Mathf.Clamp01((world.x - Area.center.x) / Span + 0.5f), Mathf.Clamp01((world.z - Area.center.y) / Span + 0.5f));
        }

        /// <summary>The way back.</summary>
        public Vector3 MapToWorld(Vector2 map01) => new Vector3((map01.x - 0.5f) * Span + Area.center.x, 0f, (map01.y - 0.5f) * Span + Area.center.y);

        /// <summary>Between the walls, where one can walk to.</summary>
        public bool IsPlayable(Vector3 p)
        {
            var at = new Vector2(p.x, p.z);
            return open.Length == 0 ? Area.Contains(at) : System.Array.Exists(open, r => r.Contains(at));
        }

        public Vector3 Inside(Vector3 p) => new Vector3(Mathf.Clamp(p.x, Area.xMin, Area.xMax), p.y, Mathf.Clamp(p.z, Area.yMin, Area.yMax));

        public static EnemyAI SpawnEnemy(EnemySpawnDef def, Transform parent)
        {
            var go = new GameObject("Enemy_" + def.type);
            if (parent != null) go.transform.SetParent(parent);
            go.transform.position = def.home;
            var cc = go.AddComponent<CharacterController>();
            cc.height = 1.6f;
            cc.radius = 0.48f;
            cc.center = new Vector3(0f, 0.8f, 0f);
            var ai = go.AddComponent<EnemyAI>();
            ai.archetype = def.type;
            ai.gunId = def.gun;
            ai.feuds = def.feuds;
            ai.pack = def.pack;
            ai.patrolRoute = (Vector3[])def.route.Clone(); // the enemy moves its points onto the NavMesh
            return ai;
        }
    }
}
