#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Scrappaw.Editor
{
    /// <summary>
    /// Small modelling kit for the scene builder: soft-edged boxes, cylinders, balls, rings and picture quads.
    /// UVs are in metres, so every surface keeps its real texture size. Everything added to one kit is merged
    /// into one mesh per material, which keeps a room full of props down to a few draw calls.
    /// </summary>
    public class PropKit
    {
        private class Buffer
        {
            public readonly List<Vector3> pos = new List<Vector3>();
            public readonly List<Vector3> normal = new List<Vector3>();
            public readonly List<Vector2> uv = new List<Vector2>();
            public readonly List<int> tris = new List<int>();
        }

        /// <summary>Materials whose texture runs along U (wood grain): boxes line it up with their long side.</summary>
        public static readonly HashSet<Material> Grained = new HashSet<Material>();

        private readonly Dictionary<Material, Buffer> _buffers = new Dictionary<Material, Buffer>();
        private Matrix4x4 _frame = Matrix4x4.identity;

        /// <summary>Following parts are placed relative to this spot.</summary>
        public PropKit At(float x, float y, float z, float yaw = 0f) => At(new Vector3(x, y, z), Quaternion.Euler(0f, yaw, 0f));

        public PropKit At(Vector3 pos, Quaternion rot)
        {
            _frame = Matrix4x4.TRS(pos, rot, Vector3.one);
            return this;
        }

        public void Box(Material mat, Vector3 center, Vector3 size, float bevel = 0.03f, Quaternion? rot = null)
        {
            Buffer b = Get(mat);
            Matrix4x4 m = _frame * Matrix4x4.TRS(center, rot ?? Quaternion.identity, Vector3.one);
            Vector3 h = size * 0.5f;
            bevel = Mathf.Min(bevel, Mathf.Min(h.x, Mathf.Min(h.y, h.z)) * 0.6f);
            Vector2 shift = new Vector2(Hash(center.x + center.y * 3.1f), Hash(center.z + center.y * 1.7f));
            bool grained = Grained.Contains(mat);

            // Four vertices per face, pulled in by the bevel. Strips between the faces blend their normals.
            int[,,] face = new int[3, 2, 4];
            for (int axis = 0; axis < 3; axis++)
            {
                int u = axis == 0 ? 2 : 0, v = axis == 1 ? 2 : 1;
                bool swap = grained && size[v] > size[u];
                for (int side = 0; side < 2; side++)
                {
                    Vector3 n = Vector3.zero;
                    n[axis] = side == 0 ? -1f : 1f;
                    for (int c = 0; c < 4; c++)
                    {
                        Vector3 p = Vector3.zero;
                        p[axis] = n[axis] * h[axis];
                        p[u] = ((c & 1) == 0 ? -1f : 1f) * (h[u] - bevel);
                        p[v] = ((c & 2) == 0 ? -1f : 1f) * (h[v] - bevel);
                        Vector2 uv = swap ? new Vector2(p[v], p[u]) : new Vector2(p[u], p[v]);
                        face[axis, side, c] = Add(b, m, p, n, uv + shift);
                    }
                    Quad(b, face[axis, side, 0], face[axis, side, 1], face[axis, side, 3], face[axis, side, 2]);
                }
            }

            int V(int axis, Vector3Int s) // vertex of the face on 'axis' at the corner with signs s (0/1)
            {
                int u = axis == 0 ? 2 : 0, v = axis == 1 ? 2 : 1;
                return face[axis, s[axis], s[u] + s[v] * 2];
            }
            for (int along = 0; along < 3; along++)
            {
                int a = (along + 1) % 3, c = (along + 2) % 3;
                for (int k = 0; k < 4; k++)
                {
                    Vector3Int s0 = Vector3Int.zero;
                    s0[a] = k & 1;
                    s0[c] = k >> 1;
                    Vector3Int s1 = s0;
                    s1[along] = 1;
                    Quad(b, V(a, s0), V(a, s1), V(c, s1), V(c, s0));
                }
            }
            for (int k = 0; k < 8; k++)
            {
                var s = new Vector3Int(k & 1, (k >> 1) & 1, k >> 2);
                Tri(b, V(0, s), V(1, s), V(2, s));
            }
        }

        /// <summary>Cylinder or cone between two points, with softened rims.</summary>
        public void Cyl(Material mat, Vector3 from, Vector3 to, float radius, float radiusTo = -1f, int sides = 14, float bevel = 0.015f)
        {
            if (radiusTo < 0f) radiusTo = radius;
            Buffer b = Get(mat);
            Vector3 axis = to - from;
            float len = axis.magnitude;
            Matrix4x4 m = _frame * Matrix4x4.TRS(from, Quaternion.FromToRotation(Vector3.up, axis / len), Vector3.one);
            bevel = Mathf.Min(bevel, len * 0.3f);
            float slope = (radius - radiusTo) / len;
            int[] prev = null;
            for (int i = 0; i <= sides; i++)
            {
                float ang = i * Mathf.PI * 2f / sides;
                Vector3 r = new Vector3(Mathf.Cos(ang), 0f, Mathf.Sin(ang));
                Vector3 n = (r + Vector3.up * slope).normalized;
                float u = i * Mathf.PI * 2f * Mathf.Max(radius, radiusTo) / sides;
                float r0 = Mathf.Max(0f, radius - bevel), r1 = Mathf.Max(0f, radiusTo - bevel);
                int[] cur =
                {
                    Add(b, m, r * r0, Vector3.down, new Vector2(r.x, r.z) * r0),
                    Add(b, m, r * radius + Vector3.up * bevel, n, new Vector2(u, 0f)),
                    Add(b, m, r * radiusTo + Vector3.up * (len - bevel), n, new Vector2(u, len)),
                    Add(b, m, r * r1 + Vector3.up * len, Vector3.up, new Vector2(r.x, r.z) * r1)
                };
                if (prev != null)
                    for (int k = 0; k < 3; k++) Quad(b, prev[k], cur[k], cur[k + 1], prev[k + 1]);
                prev = cur;
            }
            int baseIdx = b.pos.Count - (sides + 1) * 4;
            for (int i = 1; i < sides - 1; i++)
            {
                Tri(b, baseIdx, baseIdx + i * 4, baseIdx + (i + 1) * 4);
                Tri(b, baseIdx + 3, baseIdx + i * 4 + 3, baseIdx + (i + 1) * 4 + 3);
            }
        }

        /// <summary>Pipe along a list of points with rounded corners.</summary>
        public void Tube(Material mat, float radius, params Vector3[] points)
        {
            for (int i = 0; i + 1 < points.Length; i++)
            {
                Cyl(mat, points[i], points[i + 1], radius, -1f, 10, 0.005f);
                if (i > 0) Ball(mat, points[i], Vector3.one * radius * 2.15f);
            }
        }

        public void Ball(Material mat, Vector3 center, Vector3 size, int sides = 12)
        {
            Buffer b = Get(mat);
            Matrix4x4 m = _frame * Matrix4x4.Translate(center);
            int rows = Mathf.Max(4, sides * 2 / 3), start = b.pos.Count;
            for (int y = 0; y <= rows; y++)
                for (int x = 0; x <= sides; x++)
                {
                    float pitch = Mathf.PI * y / rows, yaw = Mathf.PI * 2f * x / sides;
                    var d = new Vector3(Mathf.Sin(pitch) * Mathf.Cos(yaw), Mathf.Cos(pitch), Mathf.Sin(pitch) * Mathf.Sin(yaw));
                    var n = new Vector3(d.x / size.x, d.y / size.y, d.z / size.z).normalized;
                    Add(b, m, Vector3.Scale(d, size * 0.5f), n, new Vector2(yaw * size.x * 0.5f, pitch * size.y * 0.5f));
                }
            for (int y = 0; y < rows; y++)
                for (int x = 0; x < sides; x++)
                {
                    int i = start + y * (sides + 1) + x;
                    Quad(b, i, i + 1, i + sides + 2, i + sides + 1);
                }
        }

        public void Ring(Material mat, Vector3 center, Vector3 axis, float radius, float thickness, int sides = 20)
        {
            Buffer b = Get(mat);
            Matrix4x4 m = _frame * Matrix4x4.TRS(center, Quaternion.FromToRotation(Vector3.up, axis), Vector3.one);
            const int around = 8;
            int start = b.pos.Count;
            for (int i = 0; i <= sides; i++)
            {
                float a = i * Mathf.PI * 2f / sides;
                var r = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                for (int k = 0; k <= around; k++)
                {
                    float c = k * Mathf.PI * 2f / around;
                    Vector3 n = r * Mathf.Cos(c) + Vector3.up * Mathf.Sin(c);
                    Add(b, m, r * radius + n * thickness, n, new Vector2(a * radius, c * thickness));
                }
            }
            for (int i = 0; i < sides; i++)
                for (int k = 0; k < around; k++)
                {
                    int q = start + i * (around + 1) + k;
                    Quad(b, q, q + 1, q + around + 2, q + around + 1);
                }
        }

        /// <summary>
        /// Flat picture showing the whole texture once. Without rotation it faces the camera side (-Z);
        /// Euler(90,0,0) lays it on the floor.
        /// </summary>
        public void Picture(Material mat, Vector3 center, float width, float height, Quaternion? rot = null)
        {
            Buffer b = Get(mat);
            Matrix4x4 m = _frame * Matrix4x4.TRS(center, rot ?? Quaternion.identity, Vector3.one);
            float w = width * 0.5f, h = height * 0.5f;
            int i = Add(b, m, new Vector3(-w, -h), Vector3.back, new Vector2(0f, 0f));
            Add(b, m, new Vector3(w, -h), Vector3.back, new Vector2(1f, 0f));
            Add(b, m, new Vector3(w, h), Vector3.back, new Vector2(1f, 1f));
            Add(b, m, new Vector3(-w, h), Vector3.back, new Vector2(0f, 1f));
            Quad(b, i, i + 1, i + 2, i + 3);
        }

        /// <summary>Creates one child renderer per material and stores the meshes in the given asset.</summary>
        public GameObject Build(string name, Transform parent, Object meshAsset, bool castShadows = true)
        {
            var root = new GameObject(name);
            root.transform.SetParent(parent, false);
            foreach (var pair in _buffers)
            {
                Buffer b = pair.Value;
                var mesh = new Mesh { name = name + "_" + pair.Key.name };
                if (b.pos.Count > 65000) mesh.indexFormat = IndexFormat.UInt32;
                mesh.SetVertices(b.pos);
                mesh.SetNormals(b.normal);
                mesh.SetUVs(0, b.uv);
                mesh.SetTriangles(b.tris, 0);
                mesh.RecalculateTangents();
                mesh.RecalculateBounds();
                AssetDatabase.AddObjectToAsset(mesh, meshAsset);

                var part = new GameObject(pair.Key.name);
                part.transform.SetParent(root.transform, false);
                part.AddComponent<MeshFilter>().sharedMesh = mesh;
                var r = part.AddComponent<MeshRenderer>();
                r.sharedMaterial = pair.Key;
                bool transparent = pair.Key.renderQueue >= (int)RenderQueue.Transparent;
                r.shadowCastingMode = castShadows && !transparent ? ShadowCastingMode.On : ShadowCastingMode.Off;
            }
            return root;
        }

        private Buffer Get(Material mat)
        {
            if (!_buffers.TryGetValue(mat, out Buffer b)) _buffers[mat] = b = new Buffer();
            return b;
        }

        private static float Hash(float v) => Mathf.Repeat(Mathf.Sin(v * 12.9898f) * 437.585f, 1f);

        private static int Add(Buffer b, Matrix4x4 m, Vector3 p, Vector3 n, Vector2 uv)
        {
            b.pos.Add(m.MultiplyPoint3x4(p));
            b.normal.Add(m.MultiplyVector(n).normalized);
            b.uv.Add(uv);
            return b.pos.Count - 1;
        }

        private static void Quad(Buffer b, int i, int j, int k, int l)
        {
            Tri(b, i, j, k);
            Tri(b, i, k, l);
        }

        /// <summary>Winds the triangle so that it faces the way its normals point.</summary>
        private static void Tri(Buffer b, int i, int j, int k)
        {
            Vector3 g = Vector3.Cross(b.pos[j] - b.pos[i], b.pos[k] - b.pos[i]);
            if (g.sqrMagnitude < 1e-14f) return;
            bool flip = Vector3.Dot(g, b.normal[i] + b.normal[j] + b.normal[k]) < 0f;
            b.tris.Add(i);
            b.tris.Add(flip ? k : j);
            b.tris.Add(flip ? j : k);
        }
    }
}
#endif
