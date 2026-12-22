#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using Scrappaw.Core;
using Object = UnityEngine.Object;

namespace Scrappaw.Editor
{
    /// <summary>
    /// Photographs the little models of <see cref="IconModels"/> in a private preview scene and saves one PNG per
    /// item id. To add an icon, give the item a model there and run the menu command again.
    /// </summary>
    public static class IconStudio
    {
        private const string Dir = "Assets/Scrappaw/Resources/ItemIcons/";
        private const int Size = 256, Super = 4;
        private const float Margin = 0.05f, OutlinePixels = 2.6f;

        [MenuItem("SCRAPPAW/Render Item Icons")]
        public static void RenderAll()
        {
            // "-icons wood,screw" on the command line redraws just those
            string[] args = Environment.GetCommandLineArgs();
            int at = Array.IndexOf(args, "-icons");
            string[] only = at >= 0 && at + 1 < args.Length ? args[at + 1].Split(',') : null;
            Directory.CreateDirectory(Dir);
            var scene = EditorSceneManager.NewPreviewScene();
            Unsupported.SetOverrideLightingSettings(scene);
            Cubemap studio = BuildStudioReflection();
            var written = new List<string>();
            try
            {
                Camera cam = BuildRig(scene, studio);
                foreach (string id in IconModels.Ids)
                {
                    if (only != null && Array.IndexOf(only, id) < 0) continue;
                    var kit = new PropKit();
                    IconModels.View view = IconModels.Build(id, kit);
                    GameObject model = kit.Build(id, null, null);
                    EditorSceneManager.MoveGameObjectToScene(model, scene);
                    string path = Dir + id + ".png";
                    File.WriteAllBytes(path, Photograph(cam, model, view));
                    written.Add(path);
                    foreach (var filter in model.GetComponentsInChildren<MeshFilter>()) Object.DestroyImmediate(filter.sharedMesh);
                    Object.DestroyImmediate(model);
                }
            }
            finally
            {
                Unsupported.RestoreOverrideLightingSettings();
                EditorSceneManager.ClosePreviewScene(scene);
                Object.DestroyImmediate(studio);
                IconModels.ReleaseMaterials();
            }
            AssetDatabase.Refresh();
            foreach (string path in written) ConfigureImport(path);
            Debug.Log($"[SCRAPPAW] Rendered {written.Count} item icons into {Dir}");
        }

        private static Camera BuildRig(UnityEngine.SceneManagement.Scene scene, Cubemap studio)
        {
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = Palette.Hex("#8E97AB");
            RenderSettings.ambientEquatorColor = Palette.Hex("#857C78");
            RenderSettings.ambientGroundColor = Palette.Hex("#5A4F4A");
            RenderSettings.defaultReflectionMode = DefaultReflectionMode.Custom;
            RenderSettings.customReflectionTexture = studio;
            RenderSettings.fog = false;

            AddLight(scene, new Vector3(48f, 38f, 0f), Palette.SunWarm, 1.75f, true);
            AddLight(scene, new Vector3(12f, -62f, 0f), Palette.DuskSky, 0.55f, false);
            AddLight(scene, new Vector3(25f, 165f, 0f), Palette.BulbWork, 0.9f, false);

            var go = new GameObject("IconCamera");
            EditorSceneManager.MoveGameObjectToScene(go, scene);
            var cam = go.AddComponent<Camera>();
            cam.scene = scene;
            cam.enabled = false;
            cam.orthographic = true;
            cam.allowHDR = false;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Color.clear;
            cam.nearClipPlane = 0.1f;
            cam.farClipPlane = 40f;
            return cam;
        }

        private static void AddLight(UnityEngine.SceneManagement.Scene scene, Vector3 angles, Color color, float intensity, bool shadows)
        {
            var go = new GameObject("IconLight");
            EditorSceneManager.MoveGameObjectToScene(go, scene);
            go.transform.eulerAngles = angles;
            var light = go.AddComponent<Light>();
            light.type = LightType.Directional;
            light.color = color;
            light.intensity = intensity;
            light.shadows = shadows ? LightShadows.Soft : LightShadows.None;
            light.shadowStrength = 0.55f;
        }

        /// <summary>A bright ceiling and two soft boxes, so that metal has something to reflect.</summary>
        private static Cubemap BuildStudioReflection()
        {
            const int n = 32;
            var cube = new Cubemap(n, TextureFormat.RGBAHalf, true);
            for (int f = 0; f < 6; f++)
                for (int y = 0; y < n; y++)
                    for (int x = 0; x < n; x++)
                    {
                        float u = (x + 0.5f) / n * 2f - 1f, v = 1f - (y + 0.5f) / n * 2f;
                        Vector3 d = ((CubemapFace)f switch
                        {
                            CubemapFace.PositiveX => new Vector3(1f, v, -u),
                            CubemapFace.NegativeX => new Vector3(-1f, v, u),
                            CubemapFace.PositiveY => new Vector3(u, 1f, -v),
                            CubemapFace.NegativeY => new Vector3(u, -1f, v),
                            CubemapFace.PositiveZ => new Vector3(u, v, 1f),
                            _ => new Vector3(-u, v, -1f)
                        }).normalized;
                        Color c = Color.Lerp(Palette.WallTrim.linear * 0.5f, Palette.SmokeGray.linear * 1.15f, Mathf.SmoothStep(0f, 1f, d.y * 0.5f + 0.5f));
                        c += Palette.SunWarm.linear * (2.2f * SoftBox(d, new Vector3(-0.6f, 0.55f, -0.6f)));
                        c += Palette.DuskSky.linear * (1.2f * SoftBox(d, new Vector3(0.9f, 0.1f, -0.3f)));
                        cube.SetPixel((CubemapFace)f, x, y, c);
                    }
            cube.Apply(true);
            return cube;
        }

        private static float SoftBox(Vector3 d, Vector3 toward) => Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.82f, 0.95f, Vector3.Dot(d, toward.normalized)));

        private static byte[] Photograph(Camera cam, GameObject model, IconModels.View view)
        {
            int w = Size * (view.wide ? 2 : 1), h = Size;
            cam.transform.rotation = Quaternion.Euler(view.pitch, view.yaw, 0f);
            model.transform.rotation = Quaternion.AngleAxis(view.roll, cam.transform.forward);
            Frame(cam, model, (float)w / h);

            var rt = new RenderTexture(w * Super, h * Super, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB) { antiAliasing = 4 };
            var shot = new Texture2D(rt.width, rt.height, TextureFormat.RGBA32, false);
            cam.targetTexture = rt;
            cam.Render();
            RenderTexture.active = rt;
            shot.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0);
            RenderTexture.active = null;
            cam.targetTexture = null;
            Color32[] pixels = shot.GetPixels32();
            Object.DestroyImmediate(shot);
            rt.Release();
            Object.DestroyImmediate(rt);
            return EncodePng(Develop(pixels, w, h), w, h);
        }

        /// <summary>Fits the picture tightly around the model, whatever its real size.</summary>
        private static void Frame(Camera cam, GameObject model, float aspect)
        {
            Matrix4x4 toView = Matrix4x4.Rotate(Quaternion.Inverse(cam.transform.rotation));
            Vector3 min = Vector3.one * float.MaxValue, max = -min;
            foreach (var filter in model.GetComponentsInChildren<MeshFilter>())
            {
                Matrix4x4 m = toView * filter.transform.localToWorldMatrix;
                foreach (Vector3 v in filter.sharedMesh.vertices)
                {
                    Vector3 p = m.MultiplyPoint3x4(v);
                    min = Vector3.Min(min, p);
                    max = Vector3.Max(max, p);
                }
            }
            Vector3 size = max - min;
            cam.aspect = aspect;
            cam.orthographicSize = Mathf.Max(size.y, size.x / aspect) * 0.5f / (1f - Margin * 2f);
            Vector3 center = cam.transform.rotation * ((min + max) * 0.5f);
            cam.transform.position = center - cam.transform.forward * 15f;
        }

        /// <summary>Adds the dark sticker outline, then averages down to the final size.</summary>
        private static Color32[] Develop(Color32[] src, int w, int h)
        {
            int sw = w * Super, sh = h * Super;
            float reach = OutlinePixels * Super;
            var dist = new float[src.Length];
            for (int i = 0; i < src.Length; i++) dist[i] = src[i].a > 127 ? 0f : 1e6f;
            const float diagonal = 1.4142f;
            for (int pass = 0; pass < 2; pass++)
            {
                int step = pass == 0 ? 1 : -1;
                for (int yy = 0; yy < sh; yy++)
                    for (int xx = 0; xx < sw; xx++)
                    {
                        int x = pass == 0 ? xx : sw - 1 - xx, y = pass == 0 ? yy : sh - 1 - yy, i = y * sw + x;
                        int bx = x - step, by = y - step, fx = x + step;
                        bool hasB = bx >= 0 && bx < sw, hasF = fx >= 0 && fx < sw;
                        if (hasB) dist[i] = Mathf.Min(dist[i], dist[y * sw + bx] + 1f);
                        if (by < 0 || by >= sh) continue;
                        dist[i] = Mathf.Min(dist[i], dist[by * sw + x] + 1f);
                        if (hasB) dist[i] = Mathf.Min(dist[i], dist[by * sw + bx] + diagonal);
                        if (hasF) dist[i] = Mathf.Min(dist[i], dist[by * sw + fx] + diagonal);
                    }
            }

            Color ink = Palette.EarthDark;
            var result = new Color32[w * h];
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    float r = 0f, g = 0f, b = 0f, a = 0f;
                    for (int sy = 0; sy < Super; sy++)
                        for (int sx = 0; sx < Super; sx++)
                        {
                            int i = (y * Super + sy) * sw + x * Super + sx;
                            float item = src[i].a / 255f;
                            float line = Mathf.Clamp01(reach + 0.5f - dist[i]) * 0.92f * (1f - item);
                            // The background is black, so half-covered pixels are already multiplied by their alpha
                            r += src[i].r / 255f + ink.r * line;
                            g += src[i].g / 255f + ink.g * line;
                            b += src[i].b / 255f + ink.b * line;
                            a += item + line;
                        }
                    if (a > 0f) result[y * w + x] = new Color(r / a, g / a, b / a, a / (Super * Super));
                }
            return result;
        }

        private static void ConfigureImport(string path)
        {
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Default;
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = true; // the same picture is shown from 24 to 250 pixels
            importer.mipMapBias = -0.35f;
            importer.filterMode = FilterMode.Trilinear;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.maxTextureSize = 512;
            importer.textureCompression = TextureImporterCompression.CompressedHQ;
            importer.SaveAndReimport();
        }

        // ---------------------------------------------------------------- PNG (the image module is not in this project)
        private static byte[] EncodePng(Color32[] pixels, int w, int h)
        {
            var raw = new byte[h * (w * 4 + 1)];
            int o = 0;
            for (int y = h - 1; y >= 0; y--)
            {
                raw[o++] = 0;
                for (int x = 0; x < w; x++)
                {
                    Color32 c = pixels[y * w + x];
                    raw[o++] = c.r; raw[o++] = c.g; raw[o++] = c.b; raw[o++] = c.a;
                }
            }
            using var file = new MemoryStream();
            file.Write(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 }, 0, 8);
            var head = new byte[13];
            BigEndian((uint)w).CopyTo(head, 0);
            BigEndian((uint)h).CopyTo(head, 4);
            head[8] = 8;
            head[9] = 6;
            Chunk(file, "IHDR", head);

            using var packed = new MemoryStream();
            packed.WriteByte(0x78);
            packed.WriteByte(0xDA);
            using (var deflate = new DeflateStream(packed, System.IO.Compression.CompressionLevel.Optimal, true)) deflate.Write(raw, 0, raw.Length);
            uint a = 1, b = 0;
            foreach (byte v in raw) { a = (a + v) % 65521; b = (b + a) % 65521; }
            packed.Write(BigEndian((b << 16) | a), 0, 4);
            Chunk(file, "IDAT", packed.ToArray());
            Chunk(file, "IEND", Array.Empty<byte>());
            return file.ToArray();
        }

        private static void Chunk(Stream file, string type, byte[] data)
        {
            byte[] name = System.Text.Encoding.ASCII.GetBytes(type);
            file.Write(BigEndian((uint)data.Length), 0, 4);
            file.Write(name, 0, 4);
            file.Write(data, 0, data.Length);
            uint crc = 0xFFFFFFFF;
            foreach (byte[] part in new[] { name, data })
                foreach (byte v in part)
                {
                    crc ^= v;
                    for (int k = 0; k < 8; k++) crc = (crc & 1) != 0 ? 0xEDB88320 ^ (crc >> 1) : crc >> 1;
                }
            file.Write(BigEndian(~crc), 0, 4);
        }

        private static byte[] BigEndian(uint v) => new[] { (byte)(v >> 24), (byte)(v >> 16), (byte)(v >> 8), (byte)v };
    }
}
#endif
