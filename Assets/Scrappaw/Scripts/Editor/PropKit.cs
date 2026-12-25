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

        /// <summary>Where the next pieces go. Kept and put back by models that tilt a part of themselves.</summary>
        public Matrix4x4 Frame { get => _frame; set => _frame = value; }

        /// <summary>Moves on from where the model stands, unlike <see cref="At(Vector3, Quaternion)"/>.</summary>
        public PropKit Shift(Vector3 pos, Quaternion rot)
        {
            _frame *= Matrix4x4.TRS(pos, rot, Vector3.one);
            return this;
        }

        /// <param name="like">Middle of an older box that this one goes on from: the pattern runs through without a seam.</param>
        public void Box(Material mat, Vector3 center, Vector3 size, float bevel = 0.03f, Quaternion? rot = null, Vector3? like = null)
        {
            Buffer b = Get(mat);
            Matrix4x4 m = _frame * Matrix4x4.TRS(center, rot ?? Quaternion.identity, Vector3.one);
            Vector3 h = size * 0.5f, pattern = like ?? center, moved = center - pattern;
            bevel = Mathf.Min(bevel, Mathf.Min(h.x, Mathf.Min(h.y, h.z)) * 0.6f);
            Vector2 shift = new Vector2(Hash(pattern.x + pattern.y * 3.1f), Hash(pattern.z + pattern.y * 1.7f));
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
                        Vector3 q = p + moved;
                        Vector2 uv = swap ? new Vector2(q[v], q[u]) : new Vector2(q[u], q[v]);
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

        /// <summary>Uneven ball for boulders and foliage: <paramref name="rough"/> is how far its surface goes in and out.</summary>
        public void Lump(Material mat, Vector3 center, Vector3 size, float seed, float rough = 0.18f, int sides = 9, Quaternion? rot = null)
        {
            Buffer b = Get(mat);
            Matrix4x4 m = _frame * Matrix4x4.TRS(center, rot ?? Quaternion.identity, Vector3.one);
            int rows = Mathf.Max(4, sides * 2 / 3), start = b.pos.Count;
            Vector3 At(float pitch, float yaw)
            {
                var d = new Vector3(Mathf.Sin(pitch) * Mathf.Cos(yaw), Mathf.Cos(pitch), Mathf.Sin(pitch) * Mathf.Sin(yaw));
                float n = Mathf.PerlinNoise(d.x * 1.4f + d.y * 0.9f + seed * 7.13f + 50f, d.z * 1.4f - d.y * 0.7f + seed * 3.71f + 50f) * 2f - 1f;
                return Vector3.Scale(d, size * 0.5f) * (1f + n * rough * 2f);
            }
            for (int y = 0; y <= rows; y++)
                for (int x = 0; x <= sides; x++)
                {
                    float pitch = Mathf.PI * y / rows, yaw = Mathf.PI * 2f * (x % sides) / sides, soft = Mathf.Clamp(pitch, 0.06f, Mathf.PI - 0.06f);
                    Vector3 p = At(pitch, yaw), n = Vector3.Cross(At(soft, yaw + 0.05f) - At(soft, yaw - 0.05f), At(soft + 0.05f, yaw) - At(soft - 0.05f, yaw)).normalized;
                    if (Vector3.Dot(n, p) < 0f) n = -n;
                    if (y == 0) n = Vector3.up;
                    if (y == rows) n = Vector3.down;
                    Add(b, m, p, n, new Vector2(Mathf.PI * 2f * x / sides * size.x * 0.5f, pitch * size.y * 0.5f));
                }
            for (int y = 0; y < rows; y++)
                for (int x = 0; x < sides; x++)
                {
                    int i = start + y * (sides + 1) + x;
                    Quad(b, i, i + 1, i + sides + 2, i + sides + 1);
                }
        }

        /// <summary>Blade of grass with three sides. It is lit almost like the ground, so a meadow stays calm.</summary>
        public void Blade(Material mat, Vector3 foot, Vector3 tip, float width)
        {
            Buffer b = Get(mat);
            int i = b.pos.Count;
            Vector3 lean = new Vector3(tip.x - foot.x, 0f, tip.z - foot.z);
            for (int k = 0; k < 3; k++)
            {
                float a = k * Mathf.PI * 2f / 3f + foot.x * 9f;
                var r = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                Add(b, _frame, foot + r * width * 0.58f, (Vector3.up + r * 0.45f).normalized, new Vector2(k * width, 0f));
            }
            Add(b, _frame, tip, (Vector3.up + lean).normalized, new Vector2(0f, tip.y - foot.y));
            for (int k = 0; k < 3; k++) Tri(b, i + k, i + (k + 1) % 3, i + 3);
        }

        /// <summary>Flat leaf, seen from the side its normal points to.</summary>
        public void Leaf(Material mat, Vector3 stem, Vector3 along, Vector3 normal, float width)
        {
            Buffer b = Get(mat);
            Vector3 side = Vector3.Cross(along, normal).normalized * width * 0.5f, mid = stem + along * 0.45f + normal * along.magnitude * 0.1f;
            int i = Add(b, _frame, stem, normal, Vector2.zero);
            Add(b, _frame, mid - side, (normal - side * 0.8f / Mathf.Max(width, 0.01f)).normalized, new Vector2(-width * 0.5f, along.magnitude * 0.45f));
            Add(b, _frame, stem + along, normal, new Vector2(0f, along.magnitude));
            Add(b, _frame, mid + side, (normal + side * 0.8f / Mathf.Max(width, 0.01f)).normalized, new Vector2(width * 0.5f, along.magnitude * 0.45f));
            Quad(b, i, i + 1, i + 2, i + 3);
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

        /// <summary>Straight pipe with a visible hole through it.</summary>
        public void Hollow(Material mat, Vector3 from, Vector3 to, float outer, float inner, int sides = 28)
        {
            Buffer b = Get(mat);
            Vector3 axis = to - from;
            float len = axis.magnitude;
            Matrix4x4 m = _frame * Matrix4x4.TRS(from, Quaternion.FromToRotation(Vector3.up, axis / len), Vector3.one);
            Vector3 top = Vector3.up * len;
            int[] prev = null;
            for (int i = 0; i <= sides; i++)
            {
                float ang = i * Mathf.PI * 2f / sides;
                var r = new Vector3(Mathf.Cos(ang), 0f, Mathf.Sin(ang));
                float u = ang * outer;
                int[] cur =
                {
                    Add(b, m, r * outer, r, new Vector2(u, 0f)), Add(b, m, r * outer + top, r, new Vector2(u, len)),
                    Add(b, m, r * outer + top, Vector3.up, new Vector2(u, 0f)), Add(b, m, r * inner + top, Vector3.up, new Vector2(u, outer - inner)),
                    Add(b, m, r * inner + top, -r, new Vector2(u, len)), Add(b, m, r * inner, -r, new Vector2(u, 0f)),
                    Add(b, m, r * inner, Vector3.down, new Vector2(u, outer - inner)), Add(b, m, r * outer, Vector3.down, new Vector2(u, 0f))
                };
                if (prev != null)
                    for (int k = 0; k < 8; k += 2) Quad(b, prev[k], cur[k], cur[k + 1], prev[k + 1]);
                prev = cur;
            }
        }

        /// <summary>
        /// Plate cut along an outline in the XY plane and centred on <paramref name="z"/>. Soft edges, and gentle
        /// corners are shaded round, so arcs may be given as a few points.
        /// </summary>
        public void Prism(Material mat, IList<Vector2> outline, float z, float depth, float bevel = 0.02f)
        {
            var pts = new List<Vector2>(outline);
            float area = 0f;
            for (int i = 0; i < pts.Count; i++) area += Cross(pts[i], pts[(i + 1) % pts.Count]);
            if (area < 0f) pts.Reverse();
            int n = pts.Count;
            Buffer b = Get(mat);
            bevel = Mathf.Min(bevel, depth * 0.4f);

            var edge = new Vector2[n]; // outward normal of the edge that starts at each point
            for (int i = 0; i < n; i++)
            {
                Vector2 d = (pts[(i + 1) % n] - pts[i]).normalized;
                edge[i] = new Vector2(d.y, -d.x);
            }
            var inset = new Vector2[n];
            for (int i = 0; i < n; i++)
            {
                Vector2 a = edge[(i + n - 1) % n], c = edge[i], mid = (a + c).normalized;
                inset[i] = pts[i] - mid * (bevel / Mathf.Max(0.5f, Vector2.Dot(mid, c)));
            }

            List<int> tris = EarClip(inset);
            for (int side = -1; side <= 1; side += 2)
            {
                float zFace = z + side * depth * 0.5f, zEdge = z + side * (depth * 0.5f - bevel);
                Vector3 face = Vector3.forward * side;
                int start = b.pos.Count;
                foreach (Vector2 p in inset) Add(b, _frame, new Vector3(p.x, p.y, zFace), face, p);
                for (int i = 0; i < tris.Count; i += 3) Tri(b, start + tris[i], start + tris[i + 1], start + tris[i + 2]);
                for (int i = 0; i < n; i++)
                {
                    int j = (i + 1) % n;
                    Vector3 ni = Soft(edge, i, i), nj = Soft(edge, i, j);
                    int q = Add(b, _frame, new Vector3(inset[i].x, inset[i].y, zFace), (face + ni * 0.4f).normalized, inset[i]);
                    Add(b, _frame, new Vector3(inset[j].x, inset[j].y, zFace), (face + nj * 0.4f).normalized, inset[j]);
                    Add(b, _frame, new Vector3(pts[j].x, pts[j].y, zEdge), nj, pts[j]);
                    Add(b, _frame, new Vector3(pts[i].x, pts[i].y, zEdge), ni, pts[i]);
                    Quad(b, q, q + 1, q + 2, q + 3);
                }
            }
            float half = depth * 0.5f - bevel, run = 0f;
            for (int i = 0; i < n; i++)
            {
                int j = (i + 1) % n;
                Vector3 ni = Soft(edge, i, i), nj = Soft(edge, i, j);
                float len = Vector2.Distance(pts[i], pts[j]);
                int q = Add(b, _frame, new Vector3(pts[i].x, pts[i].y, z - half), ni, new Vector2(run, 0f));
                Add(b, _frame, new Vector3(pts[j].x, pts[j].y, z - half), nj, new Vector2(run + len, 0f));
                Add(b, _frame, new Vector3(pts[j].x, pts[j].y, z + half), nj, new Vector2(run + len, depth));
                Add(b, _frame, new Vector3(pts[i].x, pts[i].y, z + half), ni, new Vector2(run, depth));
                Quad(b, q, q + 1, q + 2, q + 3);
                run += len;
            }
        }

        /// <summary>Normal of edge <paramref name="e"/> at one of its ends, blended with the neighbour when the corner is gentle.</summary>
        private static Vector3 Soft(Vector2[] edge, int e, int corner)
        {
            int n = edge.Length;
            Vector2 other = corner == e ? edge[(e + n - 1) % n] : edge[corner];
            return Vector2.Dot(edge[e], other) > 0.76f ? (edge[e] + other).normalized : edge[e];
        }

        private static float Cross(Vector2 a, Vector2 b) => a.x * b.y - a.y * b.x;

        private static List<int> EarClip(Vector2[] p)
        {
            var tris = new List<int>();
            var left = new List<int>();
            for (int i = 0; i < p.Length; i++) left.Add(i);
            int guard = p.Length * p.Length;
            while (left.Count > 2 && guard-- > 0)
                for (int i = 0; i < left.Count; i++)
                {
                    int a = left[(i + left.Count - 1) % left.Count], c = left[i], d = left[(i + 1) % left.Count];
                    if (Cross(p[c] - p[a], p[d] - p[c]) <= 0f && left.Count > 3) continue;
                    bool ear = true;
                    foreach (int o in left)
                        if (o != a && o != c && o != d && Inside(p[o], p[a], p[c], p[d])) { ear = false; break; }
                    if (!ear) continue;
                    tris.Add(a); tris.Add(c); tris.Add(d);
                    left.RemoveAt(i);
                    break;
                }
            return tris;
        }

        private static bool Inside(Vector2 q, Vector2 a, Vector2 b, Vector2 c)
            => Cross(b - a, q - a) >= 0f && Cross(c - b, q - b) >= 0f && Cross(a - c, q - c) >= 0f;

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

        /// <summary>Creates one child renderer per material and stores the meshes in the given asset (null = keep them in memory).</summary>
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
                Pack(mesh);
                mesh.RecalculateBounds();
                if (meshAsset != null) mesh = MeshStore.Put(mesh, meshAsset);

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

        /// <summary>Everything in one mesh with a part per material: for models that stand in many places.</summary>
        public Mesh BuildShared(string name, Object meshAsset, out Material[] materials)
        {
            var pos = new List<Vector3>();
            var normal = new List<Vector3>();
            var uv = new List<Vector2>();
            foreach (Buffer b in _buffers.Values)
            {
                pos.AddRange(b.pos);
                normal.AddRange(b.normal);
                uv.AddRange(b.uv);
            }
            var mesh = new Mesh { name = name, subMeshCount = _buffers.Count };
            if (pos.Count > 65000) mesh.indexFormat = IndexFormat.UInt32;
            mesh.SetVertices(pos);
            mesh.SetNormals(normal);
            mesh.SetUVs(0, uv);
            materials = new Material[_buffers.Count];
            int part = 0, first = 0;
            foreach (var pair in _buffers)
            {
                materials[part] = pair.Key;
                mesh.SetTriangles(pair.Value.tris, part++, true, first);
                first += pair.Value.pos.Count;
            }
            mesh.RecalculateTangents();
            Pack(mesh);
            mesh.RecalculateBounds();
            mesh = MeshStore.Put(mesh, meshAsset);
            return mesh;
        }

        private struct PackedVertex
        {
            public Vector3 pos;
            public short nx, ny, nz, nw;
            public sbyte tx, ty, tz, tw;
            public Vector2 uv;
        }

        private static readonly VertexAttributeDescriptor[] PackedLayout =
        {
            new VertexAttributeDescriptor(VertexAttribute.Position, VertexAttributeFormat.Float32, 3),
            new VertexAttributeDescriptor(VertexAttribute.Normal, VertexAttributeFormat.SNorm16, 4),
            new VertexAttributeDescriptor(VertexAttribute.Tangent, VertexAttributeFormat.SNorm8, 4),
            new VertexAttributeDescriptor(VertexAttribute.TexCoord0, VertexAttributeFormat.Float32, 2)
        };

        /// <summary>
        /// 32 bytes a vertex instead of 48, which keeps the mesh files small enough for GitHub.
        /// UVs stay full floats: they repeat across whole streets, where half floats would visibly swim.
        /// </summary>
        private static void Pack(Mesh mesh)
        {
            Vector3[] pos = mesh.vertices, normal = mesh.normals;
            Vector4[] tangent = mesh.tangents;
            Vector2[] uv = mesh.uv;
            var data = new PackedVertex[pos.Length];
            for (int i = 0; i < data.Length; i++)
                data[i] = new PackedVertex
                {
                    pos = pos[i],
                    nx = Short(normal[i].x), ny = Short(normal[i].y), nz = Short(normal[i].z),
                    tx = Byte(tangent[i].x), ty = Byte(tangent[i].y), tz = Byte(tangent[i].z), tw = Byte(tangent[i].w),
                    uv = uv[i]
                };
            mesh.SetVertexBufferParams(data.Length, PackedLayout);
            mesh.SetVertexBufferData(data, 0, 0, data.Length);
        }

        private static short Short(float v) => (short)Mathf.RoundToInt(Mathf.Clamp(v, -1f, 1f) * 32767f);
        private static sbyte Byte(float v) => (sbyte)Mathf.RoundToInt(Mathf.Clamp(v, -1f, 1f) * 127f);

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
