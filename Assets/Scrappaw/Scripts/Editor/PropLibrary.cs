#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using Scrappaw.Core;
using Scrappaw.Gameplay;

namespace Scrappaw.Editor
{
    /// <summary>
    /// Materials, furniture, signs, lights and particles shared by the scene builders, so that the bunker and the
    /// streets above it look like one world. Everything lands under the current <see cref="_room"/> (looks) and
    /// <see cref="_solid"/> (colliders).
    /// </summary>
    public static class PropLibrary
    {
        public const float Floor = 0.055f, WallTop = 3.6f, StepTop = 0.42f;
        private static readonly string[] TexDirs = { "Assets/Scrappaw/Textures/Bunker/", "Assets/Scrappaw/Textures/District/" };
        public static string MatDir = "Assets/Scrappaw/Materials/Bunker/";

        public static Material _concrete, _wall, _tile, _brick, _woodFloor, _woodDark, _woodLight, _steel, _dark, _rust, _tread;
        public static Material _teal, _red, _green, _cream, _amber, _olive, _black;                 // scratched paint
        public static Material _fabricGrey, _fabricRust, _fabricBlue, _fabricSage, _fabricCream;     // cloth
        public static Material _rubber, _glass, _leaf, _soil, _brass, _paper, _food, _water, _earth, _joint, _lane, _card;
        public static Material _bulb, _bulbCool, _bulbPink, _flame;
        public static Material _hazard, _map, _rug, _board, _stain, _shaft, _dot;
        public static Object _meshes;
        public static Transform _solid, _room;

        public static void Counter(PropKit k, Vector3 pos, float yaw, float width, Material accent)
        {
            k.At(pos, Quaternion.Euler(0f, yaw, 0f));
            k.Box(_woodDark, new Vector3(0f, 0.6f, 0.04f), new Vector3(width - 0.2f, 1.08f, 0.95f), 0.03f);
            int planks = Mathf.RoundToInt(width / 0.8f);
            for (int i = 0; i < planks; i++)
            {
                float px = (i + 0.5f - planks * 0.5f) * (width - 0.25f) / planks;
                k.Box(i % 2 == 0 ? _woodLight : accent, new Vector3(px, 0.66f, -0.47f), new Vector3((width - 0.25f) / planks - 0.05f, 0.86f, 0.06f), 0.02f);
            }
            k.Box(_dark, new Vector3(0f, 0.12f, 0f), new Vector3(width, 0.18f, 1.08f), 0.02f);
            k.Box(_woodLight, new Vector3(0f, 1.18f, 0f), new Vector3(width + 0.1f, 0.12f, 1.25f), 0.035f);
            for (int s = -1; s <= 1; s += 2) k.Box(_dark, new Vector3(s * (width * 0.5f), 0.62f, 0f), new Vector3(0.1f, 1.02f, 1.12f), 0.02f);
            k.At(0f, 0f, 0f);
        }

        /// <summary>Side view of a long gun lying in the XY plane, muzzle to the right.</summary>
        public static void Gun(PropKit k, Vector3 p, float length, int style, bool bare = false)
        {
            float u = length / 1.3f;
            Material body = style == 0 ? _black : style == 1 ? _dark : _olive;
            Material stock = style == 1 ? _woodLight : _black;
            k.Box(body, p, new Vector3(0.46f, 0.12f, 0.07f) * u, 0.015f);
            k.Cyl(_steel, p + new Vector3(0.2f, 0.02f, 0f) * u, p + new Vector3(0.68f, 0.02f, 0f) * u, 0.022f * u, -1f, 8);
            k.Box(stock, p + new Vector3(0.33f, 0.01f, 0f) * u, new Vector3(0.24f, 0.09f, 0.08f) * u, 0.015f);
            if (!bare) k.Box(stock, p + new Vector3(-0.4f, -0.035f, 0f) * u, new Vector3(0.36f, 0.13f, 0.06f) * u, 0.02f, Quaternion.Euler(0f, 0f, 7f));
            k.Box(_black, p + new Vector3(-0.15f, -0.12f, 0f) * u, new Vector3(0.07f, 0.17f, 0.055f) * u, 0.015f, Quaternion.Euler(0f, 0f, -18f));
            k.Box(_dark, p + new Vector3(0.05f, -0.15f, 0f) * u, new Vector3(0.09f, style == 0 ? 0.3f : 0.2f, 0.05f) * u, 0.012f, Quaternion.Euler(0f, 0f, 10f));
            if (style != 1) k.Cyl(_black, p + new Vector3(-0.1f, 0.12f, 0f) * u, p + new Vector3(0.14f, 0.12f, 0f) * u, 0.035f * u, -1f, 10);
            else k.Box(_steel, p + new Vector3(0.62f, 0.05f, 0f) * u, new Vector3(0.02f, 0.06f, 0.02f) * u, 0f);
        }

        public static void Pistol(PropKit k, Vector3 p)
        {
            k.Box(_black, p, new Vector3(0.36f, 0.09f, 0.06f), 0.012f);
            k.Box(_dark, p + new Vector3(-0.11f, -0.11f, 0f), new Vector3(0.1f, 0.19f, 0.055f), 0.015f, Quaternion.Euler(0f, 0f, -14f));
        }

        /// <summary>Slatted platform, so that a cat can look over its counter.</summary>
        public static void Step(PropKit k, Vector3 p, float w, float d)
        {
            int n = Mathf.RoundToInt(w / 0.28f);
            for (int i = 0; i < n; i++)
                k.Box(_woodLight, p + new Vector3((i + 0.5f - n * 0.5f) * w / n, StepTop - 0.04f, 0f), new Vector3(w / n - 0.03f, 0.07f, d), 0.015f);
            for (int s = -1; s <= 1; s += 2) k.Box(_woodDark, p + new Vector3(0f, StepTop * 0.5f - 0.03f, s * (d * 0.5f - 0.1f)), new Vector3(w - 0.08f, StepTop - 0.1f, 0.1f), 0.015f);
        }

        public static void Drum(PropKit k, Vector3 p, Material mat)
        {
            k.Cyl(mat, p + Vector3.up * 0.05f, p + Vector3.up * 1.0f, 0.38f, -1f, 22, 0.02f);
            foreach (float y in new[] { 0.09f, 0.38f, 0.69f, 0.98f }) k.Ring(mat, p + Vector3.up * y, Vector3.up, 0.38f, 0.022f, 24);
            k.Cyl(_steel, p + new Vector3(0.2f, 0.99f, 0.1f), p + new Vector3(0.2f, 1.03f, 0.1f), 0.05f, -1f, 8);
        }

        /// <summary>Open cardboard box, every cat's favourite.</summary>
        public static void Cardboard(PropKit k, Vector3 p, float s, float yaw)
        {
            k.At(p, Quaternion.Euler(0f, yaw, 0f));
            float h = s * 0.62f, w = s * 0.5f;
            k.Box(_card, new Vector3(0f, Floor + 0.02f, 0f), new Vector3(s, 0.03f, s), 0f);
            for (int e = -1; e <= 1; e += 2)
            {
                k.Box(_card, new Vector3(e * w, h * 0.5f + 0.03f, 0f), new Vector3(0.03f, h, s), 0.005f);
                k.Box(_card, new Vector3(0f, h * 0.5f + 0.03f, e * w), new Vector3(s, h, 0.03f), 0.005f);
                k.Box(_card, new Vector3(e * (w + s * 0.17f), h - 0.02f, 0f), new Vector3(s * 0.38f, 0.02f, s * 0.96f), 0.005f, Quaternion.Euler(0f, 0f, e * -22f));
                k.Box(_card, new Vector3(0f, h - 0.01f, e * (w + s * 0.17f)), new Vector3(s * 0.96f, 0.02f, s * 0.38f), 0.005f, Quaternion.Euler(e * 20f, 0f, 0f));
            }
            k.Ball(_fabricBlue, new Vector3(0f, 0.12f, 0f), new Vector3(s * 0.85f, 0.16f, s * 0.85f), 12);
            k.At(0f, 0f, 0f);
        }

        public static void GasBottle(PropKit k, Vector3 p, Material mat)
        {
            k.Cyl(mat, p + Vector3.up * 0.05f, p + Vector3.up * 1.35f, 0.2f, -1f, 18, 0.05f);
            k.Ball(mat, p + Vector3.up * 1.35f, new Vector3(0.38f, 0.32f, 0.38f), 14);
            k.Cyl(_brass, p + Vector3.up * 1.45f, p + Vector3.up * 1.65f, 0.05f, -1f, 10);
        }

        public static void AmmoBox(PropKit k, Vector3 p, Material mat)
        {
            k.Box(mat, p + Vector3.up * 0.075f, new Vector3(0.32f, 0.15f, 0.22f), 0.015f);
            k.Box(_dark, p + Vector3.up * 0.155f, new Vector3(0.1f, 0.02f, 0.05f), 0.005f);
        }

        public static void LongCrate(PropKit k, Vector3 p, float yaw)
        {
            k.At(p, Quaternion.Euler(0f, yaw, 0f));
            k.Box(_olive, new Vector3(0f, 0.25f, 0f), new Vector3(1.8f, 0.46f, 0.72f), 0.03f);
            foreach (float x in new[] { -0.6f, 0.6f }) k.Box(_woodDark, new Vector3(x, 0.26f, 0f), new Vector3(0.12f, 0.5f, 0.78f), 0.02f);
            foreach (float x in new[] { -0.3f, 0.3f }) k.Box(_steel, new Vector3(x, 0.36f, -0.37f), new Vector3(0.1f, 0.14f, 0.04f), 0.01f);
            k.At(0f, 0f, 0f);
        }

        public static void Crate(PropKit k, Vector3 p, float s, float yaw)
        {
            k.At(p, Quaternion.Euler(0f, yaw, 0f));
            float h = s * 0.5f, t = s * 0.12f;
            k.Box(_woodLight, new Vector3(0f, h, 0f), Vector3.one * s * 0.93f, 0.01f);
            for (int a = -1; a <= 1; a += 2)
                for (int b = -1; b <= 1; b += 2)
                {
                    k.Box(_woodDark, new Vector3(a * (h - t * 0.5f), h, b * (h - t * 0.5f)), new Vector3(t, s, t), 0.012f);
                    k.Box(_woodDark, new Vector3(0f, h + a * (h - t * 0.5f), b * (h - t * 0.5f)), new Vector3(s, t, t), 0.012f);
                    k.Box(_woodDark, new Vector3(b * (h - t * 0.5f), h + a * (h - t * 0.5f), 0f), new Vector3(t, t, s), 0.012f);
                }
            k.At(0f, 0f, 0f);
        }

        public static void Sofa(PropKit k, Vector3 pos, float yaw, float width, Material cloth, Material pillow)
        {
            k.At(pos, Quaternion.Euler(0f, yaw, 0f)); // seat opens towards local +Z
            k.Box(_woodDark, new Vector3(0f, 0.13f, 0f), new Vector3(width - 0.1f, 0.12f, 1.05f), 0.02f);
            k.Box(cloth, new Vector3(0f, 0.33f, 0f), new Vector3(width, 0.32f, 1.15f), 0.09f);
            int seats = Mathf.Max(1, Mathf.RoundToInt((width - 0.5f) / 1.1f));
            float w = (width - 0.52f) / seats;
            for (int i = 0; i < seats; i++)
            {
                float x = (i + 0.5f - seats * 0.5f) * w;
                k.Box(cloth, new Vector3(x, 0.55f, 0.1f), new Vector3(w - 0.03f, 0.22f, 0.92f), 0.09f);
                k.Box(cloth, new Vector3(x, 0.86f, -0.32f), new Vector3(w - 0.05f, 0.56f, 0.28f), 0.11f, Quaternion.Euler(-10f, 0f, 0f));
            }
            k.Box(cloth, new Vector3(0f, 0.68f, -0.5f), new Vector3(width, 0.8f, 0.22f), 0.09f);
            for (int s = -1; s <= 1; s += 2) k.Box(cloth, new Vector3(s * (width * 0.5f - 0.13f), 0.55f, 0.02f), new Vector3(0.28f, 0.58f, 1.12f), 0.11f);
            k.Box(pillow, new Vector3(width * 0.5f - 0.6f, 0.83f, -0.05f), new Vector3(0.5f, 0.42f, 0.18f), 0.085f, Quaternion.Euler(-24f, -14f, 8f));
            if (seats > 1) k.Box(pillow, new Vector3(-width * 0.5f + 0.55f, 0.7f, 0.15f), new Vector3(0.62f, 0.08f, 1.0f), 0.035f, Quaternion.Euler(0f, 5f, 0f)); // blanket
            k.At(0f, 0f, 0f);
        }

        public static void Bed(PropKit k, Vector3 pos, Material blanket)
        {
            k.At(pos, Quaternion.identity); // head towards the camera side
            k.Box(_woodDark, new Vector3(0f, 0.22f, 0f), new Vector3(1.75f, 0.2f, 2.8f), 0.03f);
            for (int s = -1; s <= 1; s += 2) k.Box(_woodDark, new Vector3(0f, s < 0 ? 0.5f : 0.36f, s * 1.38f), new Vector3(1.85f, s < 0 ? 0.9f : 0.6f, 0.12f), 0.04f);
            k.Box(_fabricCream, new Vector3(0f, 0.42f, 0f), new Vector3(1.62f, 0.26f, 2.6f), 0.08f);
            k.Box(blanket, new Vector3(0f, 0.5f, 0.35f), new Vector3(1.74f, 0.2f, 1.85f), 0.085f);
            k.Box(_fabricCream, new Vector3(0f, 0.6f, -0.5f), new Vector3(1.72f, 0.07f, 0.4f), 0.03f);
            k.Box(_fabricCream, new Vector3(0f, 0.63f, -0.98f), new Vector3(1.05f, 0.22f, 0.5f), 0.1f, Quaternion.Euler(-8f, 4f, 0f));
            k.At(0f, 0f, 0f);
        }

        public static void HangingLamp(PropKit k, Vector3 p, Color color, float strength, bool shadows, float flickerEvery)
        {
            k.Cyl(_dark, p + Vector3.up * 0.18f, p + Vector3.up * 0.46f, 0.02f, -1f, 6);
            k.Cyl(_dark, p + Vector3.up * 0.1f, p + Vector3.up * 0.22f, 0.09f, 0.06f, 12);
            k.Cyl(_teal, p + Vector3.down * 0.08f, p + Vector3.up * 0.13f, 0.42f, 0.1f, 22, 0.01f);
            k.Ball(_bulb, p + Vector3.down * 0.1f, new Vector3(0.24f, 0.2f, 0.24f), 10);
            Light l = SpotLight("Lamp", p + Vector3.down * 0.16f, color, strength, 15f, 142f, shadows);
            if (flickerEvery > 0f) l.gameObject.AddComponent<LightFlicker>().calmSeconds = new Vector2(flickerEvery * 0.6f, flickerEvery * 1.5f);
        }

        public static void Cable(PropKit k, params Vector3[] points)
        {
            for (int i = 0; i + 1 < points.Length; i++)
            {
                Vector3 prev = points[i];
                float sag = Vector3.Distance(points[i], points[i + 1]) * 0.02f;
                for (int s = 1; s <= 6; s++)
                {
                    float t = s / 6f;
                    Vector3 p = Vector3.Lerp(points[i], points[i + 1], t) + Vector3.down * Mathf.Sin(t * Mathf.PI) * sag;
                    k.Cyl(_black, prev, p, 0.012f, -1f, 5);
                    prev = p;
                }
            }
        }

        /// <summary>Glowing sign tilted towards the camera, on a wall top or on its own posts.</summary>
        public static void Sign(string name, Vector3 center, float width, float height, float glow, float posts = 0f)
        {
            Material face = SignMaterial(name, glow);
            var k = new PropKit();
            Quaternion tilt = Quaternion.Euler(32f, 0f, 0f);
            k.At(center, tilt);
            k.Box(_dark, new Vector3(0f, 0f, 0.06f), new Vector3(width + 0.14f, height + 0.14f, 0.1f), 0.03f);
            k.Picture(face, new Vector3(0f, 0f, -0.001f), width, height);
            k.At(0f, 0f, 0f);
            for (int s = -1; s <= 1; s += 2)
            {
                Vector3 top = center + new Vector3(s * width * 0.36f, 0f, 0.1f);
                k.Cyl(_dark, new Vector3(top.x, posts > 0f ? 0.05f : WallTop, top.z), top, 0.04f, -1f, 8);
            }
            k.Build("Sign_" + name, _room, _meshes, false);
        }

        public static Light PointLight(string name, Vector3 pos, Color color, float intensity, float range)
        {
            var go = new GameObject(name);
            go.transform.SetParent(_room, false);
            go.transform.position = pos;
            var l = go.AddComponent<Light>();
            l.type = LightType.Point;
            l.color = color;
            l.intensity = intensity;
            l.range = range;
            l.shadows = LightShadows.None;
            return l;
        }

        public static Light SpotLight(string name, Vector3 pos, Color color, float intensity, float range, float angle, bool shadows)
        {
            Light l = PointLight(name, pos, color, intensity, range);
            l.type = LightType.Spot;
            l.spotAngle = angle;
            l.innerSpotAngle = angle * 0.45f;
            l.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
            l.shadows = shadows ? LightShadows.Soft : LightShadows.None;
            l.shadowStrength = 0.85f;
            return l;
        }

        public static ParticleSystem Particles(string name, Vector3 pos, Vector3 box, float rate, float life, float speed, Vector2 size, Color color, float grow, float drift = 0f)
        {
            var go = new GameObject(name);
            go.transform.SetParent(_room, false);
            go.transform.SetPositionAndRotation(pos, Quaternion.Euler(-90f, 0f, 0f)); // emits upwards
            var ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.startLifetime = new ParticleSystem.MinMaxCurve(life * 0.75f, life * 1.2f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(speed * 0.6f, speed * 1.2f);
            main.startSize = new ParticleSystem.MinMaxCurve(size.x, size.y);
            main.startColor = color;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = 160;
            main.prewarm = true;
            var emission = ps.emission;
            emission.rateOverTime = rate;
            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(box.x, box.z, box.y); // turned upright with the object
            var fade = ps.colorOverLifetime;
            fade.enabled = true;
            var g = new Gradient();
            g.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                      new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.25f), new GradientAlphaKey(0.8f, 0.6f), new GradientAlphaKey(0f, 1f) });
            fade.color = g;
            if (grow > 1f)
            {
                var sizeOver = ps.sizeOverLifetime;
                sizeOver.enabled = true;
                sizeOver.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f / grow * 1.6f, 1f, grow));
            }
            if (drift > 0f)
            {
                var noise = ps.noise;
                noise.enabled = true;
                noise.strength = drift;
                noise.frequency = 0.25f;
            }
            var r = go.GetComponent<ParticleSystemRenderer>();
            r.sharedMaterial = _dot;
            r.shadowCastingMode = ShadowCastingMode.Off;
            return ps;
        }

        public static ParticleSystem Sparks(Vector3 pos)
        {
            ParticleSystem ps = Particles("Sparks", pos, Vector3.one * 0.05f, 0f, 0.4f, 0f, new Vector2(0.03f, 0.06f), Palette.LanternAmber, 1f);
            var main = ps.main;
            main.startSpeed = new ParticleSystem.MinMaxCurve(1.4f, 3.2f);
            main.gravityModifier = 0.9f;
            main.prewarm = false;
            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 55f;
            shape.radius = 0.04f;
            var fade = ps.colorOverLifetime;
            fade.enabled = false;
            return ps;
        }

        public static Color Fade(Color c, float alpha) => new Color(c.r, c.g, c.b, alpha);

        public static BoxCollider Solid(Vector3 center, Vector3 size, string name = "Solid")
        {
            var go = new GameObject(name);
            go.transform.SetParent(_solid, false);
            go.transform.position = center;
            var box = go.AddComponent<BoxCollider>();
            box.size = size;
            return box;
        }

        public static void LoadMaterials()
        {
            MatDir = "Assets/Scrappaw/Materials/Bunker/";
            Directory.CreateDirectory(MatDir);
            PropKit.Grained.Clear();
            Color white = Color.white;
            _concrete = Surface("FloorConcrete", "FloorConcrete", Color.Lerp(white, Palette.WallCream, 0.55f) * 0.92f, 0.21f, 0.85f, 0.9f);
            _wall = Surface("WallConcrete", "WallConcrete", white * 1.7f, 0.3f, 0.5f, 1.2f);
            _tile = Surface("WallTile", "WallTile", Palette.TileAged, 0.55f, 0.95f, 1f);
            _brick = Surface("Brick", "Brick", Palette.WallBrick * 1.15f, 0.55f, 0.6f, 1.3f);
            _woodFloor = Surface("WoodFloor", "WoodFloor", white * 1.1f, 0.36f, 0.8f, 1f);
            _woodDark = Surface("WoodDark", "WoodDark", white * 1.25f, 0.6f, 0.7f, 1f, grained: true);
            _woodLight = Surface("WoodLight", "WoodLight", Palette.WallCream * 1.25f, 0.8f, 0.7f, 1f, grained: true);
            _steel = Surface("Steel", "Steel", Palette.SteelNeutral, 0.8f, 0.7f, 0.6f, metal: false);
            _dark = Surface("DarkMetal", "Steel", Color.Lerp(Palette.PropMetalDark, Palette.WallTrim, 0.35f), 0.8f, 0.65f, 0.6f, metal: false);
            _rust = Surface("Rust", "Rust", white * 1.5f, 0.7f, 0.6f, 1f, metal: false);
            _tread = Surface("TreadPlate", "TreadPlate", Palette.SteelNeutral * 0.9f, 0.9f, 0.7f, 1.4f, metal: false);
            _teal = Surface("Paint_Teal", "Paint", Palette.PropContainer, 0.65f, 0.8f, 1f);
            _red = Surface("Paint_Red", "Paint", Palette.EnemyRusher, 0.65f, 0.85f, 1f);
            _green = Surface("Paint_Green", "Paint", Palette.PropAwningSage, 0.65f, 0.8f, 1f);
            _cream = Surface("Paint_Cream", "Paint", Palette.WallCream, 0.45f, 0.85f, 1f);
            _amber = Surface("Paint_Amber", "Paint", Palette.LanternAmber * 0.9f, 0.65f, 0.8f, 1f);
            _olive = Surface("Paint_Olive", "Paint", Palette.GearOlive, 0.65f, 0.6f, 1f);
            _black = Surface("Paint_Black", "Paint", Palette.BossBlack, 0.8f, 0.7f, 0.8f);
            _fabricGrey = Surface("Fabric_Grey", "Fabric", Palette.GearSlate, 1.6f, 0.5f, 1.2f);
            _fabricRust = Surface("Fabric_Rust", "Fabric", Palette.PropAwningWarm, 1.6f, 0.5f, 1.2f);
            _fabricBlue = Surface("Fabric_Blue", "Fabric", Palette.LinenBlue, 1.6f, 0.5f, 1.2f);
            _fabricSage = Surface("Fabric_Sage", "Fabric", Palette.PropAwningSage, 1.6f, 0.5f, 1.2f);
            _fabricCream = Surface("Fabric_Cream", "Fabric", Palette.WallCream, 1.6f, 0.5f, 1.2f);
            PropKit.Grained.Add(_woodDark);
            PropKit.Grained.Add(_woodLight);

            _rubber = Plain("Rubber", Palette.BossBlack, 0.22f, 0f);
            _glass = Plain("Glass", Palette.TileAged, 0.92f, 0f);
            _leaf = Plain("Leaf", Palette.RarityUncommon * 0.62f, 0.35f, 0f);
            _soil = Plain("Soil", Palette.WallTrim * 0.55f, 0.05f, 0f);
            _brass = Plain("Brass", Palette.BossGold * 0.85f, 0.62f, 0.45f);
            _paper = Plain("Paper", Palette.HeroCream * 0.9f, 0.08f, 0f);
            _food = Plain("Soup", Palette.PropAwningWarm, 0.75f, 0f);
            _card = Plain("Cardboard", Color.Lerp(Palette.PropCrateWood, Palette.WallCream, 0.35f), 0.08f, 0f);
            _joint = Plain("FloorJoint", Palette.WallTrim * 0.8f, 0.1f, 0f);
            _earth = Plain("Earth", Palette.EarthDark, 0f, 0f);
            _bulb = Glow("Bulb_Warm", Palette.LanternAmber, 2.6f);
            _bulbCool = Glow("Bulb_Cool", Palette.ArmorBlue, 2.4f);
            _bulbPink = Glow("Bulb_Pink", Palette.CatnipPurple, 2.6f);
            _flame = Glow("Flame", Palette.ArmorBlue, 3f);

            _hazard = Printed("Hazard", "Hazard.jpg", 0.3f);
            _map = Printed("PaperMap", "PaperMap.jpg", 0.1f);
            _rug = Printed("Rug", "Rug.jpg", 0.05f);
            _board = Printed("QuestBoard", "Board.jpg", 0.1f);
            _stain = Overlay("Stain", "Stain.png", Fade(Palette.EarthDark, 0.42f), 0.35f);
            _lane = Overlay("LanePaint", "Lane.png", Fade(Palette.LanternAmber, 0.62f), 0.3f);
            _water = Overlay("Puddle", "Stain.png", Fade(Palette.EarthDark, 0.55f), 0.96f);
            _shaft = Additive("LightShaft", "Shaft.png", Palette.ShaftDaylight * 0.20f);
            _dot = AlphaSprite("SoftDot", "SoftDot.png");
        }

        public static Material Get(string name, string shader)
        {
            string path = MatDir + name + ".mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                mat = new Material(Shader.Find(shader));
                AssetDatabase.CreateAsset(mat, path);
            }
            else mat.shader = Shader.Find(shader);
            EditorUtility.SetDirty(mat);
            return mat;
        }

        /// <param name="tiles">Texture repeats per metre.</param>
        public static Material Surface(string name, string tex, Color tint, float tiles, float smoothness, float bump, bool metal = true, bool grained = false)
        {
            Material m = Get(name, "Universal Render Pipeline/Lit");
            tint.a = 1f;
            m.SetTexture("_BaseMap", Tex(tex + "_Color.jpg"));
            m.SetTextureScale("_BaseMap", Vector2.one * tiles);
            m.SetColor("_BaseColor", tint);
            m.SetTexture("_BumpMap", Tex(tex + "_Normal.jpg", normal: true));
            m.SetFloat("_BumpScale", bump);
            m.EnableKeyword("_NORMALMAP");
            if (metal || tex != "Steel")
            {
                m.SetTexture("_MetallicGlossMap", Tex(tex + "_Mask.png", linear: true));
                m.EnableKeyword("_METALLICSPECGLOSSMAP");
                m.SetFloat("_Smoothness", smoothness);
            }
            else
            {
                m.SetFloat("_Metallic", 0.25f);
                m.SetFloat("_Smoothness", smoothness * 0.6f);
            }
            return m;
        }

        public static Material Plain(string name, Color color, float smoothness, float metallic)
        {
            Material m = Get(name, "Universal Render Pipeline/Lit");
            color.a = 1f;
            m.SetColor("_BaseColor", color);
            m.SetFloat("_Smoothness", smoothness);
            m.SetFloat("_Metallic", metallic);
            return m;
        }

        public static Material Glow(string name, Color color, float strength)
        {
            Material m = Plain(name, color, 0.3f, 0f);
            m.EnableKeyword("_EMISSION");
            m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.BakedEmissive;
            m.SetColor("_EmissionColor", color.linear * strength);
            return m;
        }

        public static Material Printed(string name, string tex, float smoothness)
        {
            Material m = Plain(name, Color.white, smoothness, 0f);
            m.SetTexture("_BaseMap", Tex(tex, clamp: true));
            return m;
        }

        public static Material SignMaterial(string name, float glow)
        {
            Material m = Plain("Sign_" + name, Palette.EarthDark, 0.5f, 0f);
            m.SetTexture("_EmissionMap", Tex("Sign_" + name + ".png", clamp: true));
            m.EnableKeyword("_EMISSION");
            m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.BakedEmissive;
            m.SetColor("_EmissionColor", Color.white * glow);
            return m;
        }

        public static Material Overlay(string name, string tex, Color tint, float smoothness)
        {
            Material m = Printed(name, tex, smoothness);
            m.SetColor("_BaseColor", tint);
            Transparent(m, BlendMode.SrcAlpha, BlendMode.OneMinusSrcAlpha);
            return m;
        }

        public static Material Additive(string name, string tex, Color tint)
        {
            Material m = Get(name, "Universal Render Pipeline/Unlit");
            tint.a = 1f;
            m.SetTexture("_BaseMap", Tex(tex, clamp: true));
            m.SetColor("_BaseColor", tint);
            Transparent(m, BlendMode.SrcAlpha, BlendMode.One);
            m.SetFloat("_Cull", (float)CullMode.Off);
            return m;
        }

        public static Material AlphaSprite(string name, string tex)
        {
            Material m = Get(name, "Sprites/Default");
            m.mainTexture = Tex(tex, clamp: true);
            m.renderQueue = (int)RenderQueue.Transparent;
            return m;
        }

        public static void Transparent(Material m, BlendMode src, BlendMode dst)
        {
            m.SetFloat("_Surface", 1f);
            m.SetFloat("_Blend", dst == BlendMode.One ? 2f : 0f);
            m.SetFloat("_SrcBlend", (float)src);
            m.SetFloat("_DstBlend", (float)dst);
            m.SetFloat("_SrcBlendAlpha", (float)BlendMode.One);
            m.SetFloat("_DstBlendAlpha", (float)dst);
            m.SetFloat("_BlendModePreserveSpecular", 0f);
            m.SetFloat("_ZWrite", 0f);
            m.SetOverrideTag("RenderType", "Transparent");
            m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            m.renderQueue = (int)RenderQueue.Transparent;
        }

        public static Texture2D Tex(string file, bool normal = false, bool linear = false, bool clamp = false)
        {
            string path = TexDirs[0] + file;
            if (!File.Exists(path)) path = TexDirs[1] + file;
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            if (importer == null) throw new FileNotFoundException("Missing texture", path);
            var type = normal ? TextureImporterType.NormalMap : TextureImporterType.Default;
            var wrap = clamp ? TextureWrapMode.Clamp : TextureWrapMode.Repeat;
            bool srgb = !linear && !normal;
            if (importer.textureType != type || importer.sRGBTexture != srgb || importer.wrapMode != wrap || importer.anisoLevel != 4)
            {
                importer.textureType = type;
                importer.sRGBTexture = srgb;
                importer.wrapMode = wrap;
                importer.anisoLevel = 4;
                importer.maxTextureSize = 1024;
                importer.alphaIsTransparency = clamp && file.EndsWith(".png");
                importer.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        public static void Decal(PropKit k, float x, float z, float w, float d, Material mat)
            => k.Picture(mat, new Vector3(x, Floor + 0.008f, z), w, d, Quaternion.Euler(90f, 0f, 0f));

        public static GameObject[] StashTemplates(Transform parent)
        {
            var list = new GameObject[6];
            for (int i = 0; i < list.Length; i++)
            {
                var k = new PropKit();
                switch (i)
                {
                    case 0:
                        Crate(k, Vector3.zero, 0.52f, 0f);
                        break;
                    case 1:
                        k.Box(_cream, new Vector3(0f, 0.2f, 0f), new Vector3(0.56f, 0.4f, 0.4f), 0.05f);
                        k.Box(_red, new Vector3(0f, 0.2f, -0.205f), new Vector3(0.24f, 0.08f, 0.02f), 0f);
                        k.Box(_red, new Vector3(0f, 0.2f, -0.205f), new Vector3(0.08f, 0.24f, 0.02f), 0f);
                        k.Box(_red, new Vector3(0f, 0.405f, 0f), new Vector3(0.24f, 0.02f, 0.08f), 0f);
                        k.Box(_red, new Vector3(0f, 0.405f, 0f), new Vector3(0.08f, 0.02f, 0.24f), 0f);
                        break;
                    case 2:
                        for (int c = 0; c < 5; c++)
                        {
                            var p = new Vector3(-0.19f + c % 3 * 0.19f + (c > 2 ? 0.09f : 0f), c > 2 ? 0.24f : 0f, c > 2 ? 0f : (c % 2) * 0.05f);
                            k.Cyl(c % 2 == 0 ? _red : _amber, p + Vector3.up * 0.02f, p + Vector3.up * 0.22f, 0.088f, -1f, 12);
                            k.Cyl(_steel, p, p + Vector3.up * 0.24f, 0.08f, -1f, 12);
                        }
                        break;
                    case 3:
                        k.Box(_olive, new Vector3(0f, 0.2f, 0f), new Vector3(0.56f, 0.38f, 0.34f), 0.03f);
                        k.Box(_olive, new Vector3(0f, 0.4f, 0f), new Vector3(0.59f, 0.07f, 0.37f), 0.02f);
                        k.Box(_amber, new Vector3(0f, 0.22f, -0.175f), new Vector3(0.3f, 0.1f, 0.01f), 0f);
                        break;
                    case 4:
                        k.Box(_woodDark, new Vector3(0f, 0.12f, 0f), new Vector3(0.54f, 0.24f, 0.38f), 0.03f);
                        for (int c = 0; c < 5; c++) k.Ball(_brass, new Vector3(-0.18f + c * 0.09f, 0.26f + (c % 2) * 0.05f, (c % 3 - 1) * 0.08f), Vector3.one * 0.17f, 8);
                        k.Cyl(_brass, new Vector3(0.05f, 0.3f, 0f), new Vector3(0.05f, 0.5f, 0f), 0.05f, 0.1f, 10);
                        break;
                    default:
                        k.Box(_dark, new Vector3(0f, 0.2f, 0f), new Vector3(0.48f, 0.4f, 0.42f), 0.04f);
                        k.Cyl(_brass, new Vector3(0f, 0.22f, -0.21f), new Vector3(0f, 0.22f, -0.26f), 0.09f);
                        break;
                }
                list[i] = k.Build("Template_" + i, parent, _meshes);
                list[i].SetActive(false);
            }
            return list;
        }

        public static void Valve(PropKit k, Vector3 pos, float r)
        {
            k.Cyl(_dark, pos + new Vector3(0f, 0f, 0.2f), pos, 0.05f);
            k.Ring(_red, pos, Vector3.forward, r, 0.032f);
            for (int i = 0; i < 3; i++)
            {
                Vector3 d = Quaternion.Euler(0f, 0f, i * 60f) * Vector3.right * r;
                k.Cyl(_red, pos - d, pos + d, 0.02f, -1f, 6);
            }
        }
    }
}
#endif
