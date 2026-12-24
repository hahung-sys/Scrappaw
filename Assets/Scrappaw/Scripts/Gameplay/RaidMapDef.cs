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

        public bool HeightAt(float x, float z, out float height)
        {
            float a = yaw * Mathf.Deg2Rad, sin = Mathf.Sin(a), cos = Mathf.Cos(a), dx = x - center.x, dz = z - center.y;
            float across = dx * cos - dz * sin, along = dx * sin + dz * cos;
            height = Mathf.Lerp(low, high, along / size.y + 0.5f);
            return Mathf.Abs(across) <= size.x * 0.5f && Mathf.Abs(along) <= size.y * 0.5f;
        }
    }

    public enum RaidMapId { HemChoCu, RungCam }

    /// <summary>
    /// Everything the game has to know about a raid map. The scene is built from the same numbers, so bullets,
    /// grenades, the turtle and the rain can ask for the height of the ground without touching the physics.
    /// </summary>
    public class RaidMapDef
    {
        public RaidMapId id;
        public string sceneName;     // file name without extension
        public string number, name, place, features; // "Khu 1", full name, name after "ở", what is found there
        public float half;           // the map is a square from -half to half
        public bool hasBunker;       // home is part of this scene
        public float northOfBunker = float.NegativeInfinity; // enemies never go south of this line
        public MapZoneDef[] zones;
        public MapZoneDef openZone;  // whatever lies between the zones
        public EnemySpawnDef[] enemySpawns;
        public Vector3[] airdropSpots;
        public Rect[] covered = System.Array.Empty<Rect>(); // roofed halls: no rain
        public float[] roadsX = System.Array.Empty<float>(), roadsZ = System.Array.Empty<float>(); // drawn on the map
        public string[] rolledExtracts; // two that take turns, at least one of them open
        public string powerHint;     // where the extract without power gets it from

        // ---- ground
        public TerrainPiece[] pieces = System.Array.Empty<TerrainPiece>();
        /// <summary>Stream bed from west to east: x, southern bank, northern bank. Empty: none.</summary>
        public Vector3[] stream = System.Array.Empty<Vector3>();
        public float streamBed;

        public float Span => half * 2f;
        public bool Flat => pieces.Length == 0 && stream.Length == 0;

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

        /// <summary>Height of the floor under a point. Floors more than a step above it do not count.</summary>
        public float GroundBelow(Vector3 p, float step = 0.6f)
        {
            if (Flat) return 0f;
            float best = InStream(p.x, p.z) ? streamBed : 0f;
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
            foreach (TerrainPiece piece in pieces) highest = Mathf.Max(highest, piece.low, piece.high);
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

        private bool Above(Vector3 p, float lift) => p.y > Top(p.x, p.z) + lift;

        // ---- places
        public bool IsCovered(Vector3 p)
        {
            foreach (Rect r in covered)
                if (r.Contains(new Vector2(p.x, p.z))) return true;
            return false;
        }

        public MapZoneDef GetZoneAt(Vector3 p)
        {
            foreach (MapZoneDef zone in zones)
                if (zone.Contains(p)) return zone;
            return openZone;
        }

        /// <summary>World XZ → normalized [0..1] map coordinates (x right, y up).</summary>
        public Vector2 WorldToMap01(Vector3 world) => new Vector2(Mathf.Clamp01((world.x + half) / Span), Mathf.Clamp01((world.z + half) / Span));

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
            ai.patrolRoute = (Vector3[])def.route.Clone(); // the enemy moves its points onto the NavMesh
            return ai;
        }
    }
}
