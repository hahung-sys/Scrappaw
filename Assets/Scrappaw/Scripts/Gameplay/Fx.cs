using UnityEngine;
using UnityEngine.Rendering;
using Scrappaw.Core;

namespace Scrappaw.Gameplay
{
    /// <summary>
    /// Shared particle systems for sparks, fire, smoke and marks on the ground. Everything in the game emits into the
    /// same few systems, so a long burst or a big explosion creates no objects of its own.
    /// </summary>
    public static class Fx
    {
        private static GameObject _root;
        private static ParticleSystem _sparks, _fire, _tongues, _smoke, _glow, _ring, _scorch, _pool, _bits, _chunks;
        private static Material _ribbon;
        private static Shader _sprite;
        private static Camera _cam;

        /// <summary>Plain vertex-coloured material for ribbons and lines, a little brighter than white.</summary>
        public static Material Ribbon
        {
            get
            {
                if (_ribbon == null) _ribbon = Make(null, 1.5f);
                return _ribbon;
            }
        }

        private static Material Make(Texture2D tex, float brightness)
        {
            if (_sprite == null) _sprite = Shader.Find("Sprites/Default"); // always in the build
            var m = new Material(_sprite);
            if (tex != null) m.mainTexture = tex;
            m.SetColor("_Color", new Color(brightness, brightness, brightness, 1f));
            return m;
        }

        private static bool Wake()
        {
            if (_root != null) return true;
            _root = new GameObject("Fx");
            Texture2D soft = Draw(64, (u, v, r) => Mathf.Pow(Mathf.Clamp01(1f - r), 2.4f));

            _sparks = System("Sparks", Make(soft, 3.2f), 900, ParticleSystemRenderMode.Stretch, 1.5f);
            Shape(_sparks, Curve(1f, 1f, 0.15f), Fade(0f, 1f, 0.6f, 1f, 1f, 0f));
            var stretch = _sparks.GetComponent<ParticleSystemRenderer>();
            stretch.lengthScale = 1.6f;
            stretch.velocityScale = 0.055f;

            _fire = System("Fire", Make(Draw(96, Flame), 1.75f), 700, ParticleSystemRenderMode.Billboard, -0.22f);
            Shape(_fire, Curve(0.5f, 1f, 0.7f), Burn(0.95f));
            Slow(_fire, 0.16f);
            Spin(_fire, 1.4f);

            _tongues = System("Tongues", Make(Draw(96, Tongue), 1.6f), 500, ParticleSystemRenderMode.Billboard, -0.1f);
            Shape(_tongues, Curve(0.55f, 1f, 0.6f), Burn(0.62f));

            _smoke = System("Smoke", Make(Draw(128, Puff, true), 1.3f), 900, ParticleSystemRenderMode.Billboard, -0.03f);
            Shape(_smoke, Curve(0.5f, 0.85f, 1.15f), Fade(0f, 0f, 0.12f, 1f, 0.55f, 0.8f, 1f, 0f));
            Slow(_smoke, 0.09f);
            Spin(_smoke, 0.25f);

            _glow = System("Glow", Make(soft, 2.1f), 160, ParticleSystemRenderMode.Billboard, 0f);
            Shape(_glow, Curve(0.7f, 1f, 1.1f), Fade(0f, 1f, 1f, 0f));

            _ring = System("Rings", Make(Draw(128, (u, v, r) => Mathf.Exp(-Mathf.Pow((r - 0.86f) / 0.055f, 2f)) + 0.35f * Mathf.Clamp01(r / 0.86f) * Mathf.Clamp01((0.9f - r) * 12f) * r * r), 1.7f), 80, ParticleSystemRenderMode.HorizontalBillboard, 0f);
            Shape(_ring, new AnimationCurve(new Keyframe(0f, 0.08f, 0f, 3.4f), new Keyframe(0.45f, 0.82f), new Keyframe(1f, 1f, 0.15f, 0f)), Fade(0f, 0.95f, 0.35f, 0.6f, 1f, 0f));

            _scorch = System("Scorch", Make(Draw(128, Burnt), 1f), 60, ParticleSystemRenderMode.HorizontalBillboard, 0f);
            Shape(_scorch, Curve(1f, 1f, 1f), Fade(0f, 0f, 0.015f, 1f, 0.75f, 1f, 1f, 0f));
            _scorch.GetComponent<ParticleSystemRenderer>().sortingOrder = -2;

            _pool = System("GroundGlow", Make(soft, 1.5f), 120, ParticleSystemRenderMode.HorizontalBillboard, 0f);
            Shape(_pool, Curve(0.9f, 1f, 1.05f), Fade(0f, 0f, 0.3f, 1f, 1f, 0f));
            _pool.GetComponent<ParticleSystemRenderer>().sortingOrder = -1;

            _bits = System("Bits", Make(null, 1f), 260, ParticleSystemRenderMode.Billboard, 0.9f);
            Shape(_bits, Curve(1f, 1f, 0.7f), Fade(0f, 1f, 0.8f, 1f, 1f, 0f));
            Slow(_bits, 0.05f);
            Spin(_bits, 9f);

            _chunks = System("Chunks", Palette.MakeToyMaterial(Palette.WallTrim * 0.7f, 0.15f, 0f), 220, ParticleSystemRenderMode.Mesh, 2f);
            var cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            var chunkRenderer = _chunks.GetComponent<ParticleSystemRenderer>();
            chunkRenderer.mesh = cube.GetComponent<MeshFilter>().sharedMesh;
            chunkRenderer.shadowCastingMode = ShadowCastingMode.On;
            Object.Destroy(cube);
            Shape(_chunks, new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(0.75f, 1f), new Keyframe(1f, 0f)), Fade(0f, 1f, 1f, 1f));
            Spin(_chunks, 9f);
            var floor = new GameObject("Floor").transform;
            floor.SetParent(_root.transform, false);
            floor.localPosition = new Vector3(0f, 0.04f, 0f);
            var bounce = _chunks.collision;
            bounce.enabled = true;
            bounce.type = ParticleSystemCollisionType.Planes;
            bounce.AddPlane(floor);
            bounce.bounce = 0.35f;
            bounce.dampen = 0.4f;
            return true;
        }

        // ---------------------------------------------------------------- setting up
        private static ParticleSystem System(string name, Material mat, int max, ParticleSystemRenderMode mode, float gravity)
        {
            var go = new GameObject(name);
            go.transform.SetParent(_root.transform, false);
            var ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = ps.main;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = max;
            main.gravityModifier = gravity;
            main.playOnAwake = false;
            main.loop = true;
            var emission = ps.emission;
            emission.enabled = false;
            var shape = ps.shape;
            shape.enabled = false;
            var r = go.GetComponent<ParticleSystemRenderer>();
            r.sharedMaterial = mat;
            r.renderMode = mode;
            r.shadowCastingMode = ShadowCastingMode.Off;
            r.receiveShadows = false;
            r.maxParticleSize = 3f;
            ps.Play();
            return ps;
        }

        private static AnimationCurve Curve(float a, float b, float c) => new AnimationCurve(new Keyframe(0f, a), new Keyframe(0.4f, b), new Keyframe(1f, c));

        private static void Shape(ParticleSystem ps, AnimationCurve size, Gradient color)
        {
            var s = ps.sizeOverLifetime;
            s.enabled = true;
            s.size = new ParticleSystem.MinMaxCurve(1f, size);
            var c = ps.colorOverLifetime;
            c.enabled = true;
            c.color = color;
        }

        private static void Slow(ParticleSystem ps, float dampen)
        {
            var l = ps.limitVelocityOverLifetime;
            l.enabled = true;
            l.limit = 0.6f;
            l.dampen = dampen;
        }

        private static void Spin(ParticleSystem ps, float speed)
        {
            var r = ps.rotationOverLifetime;
            r.enabled = true;
            r.z = new ParticleSystem.MinMaxCurve(-speed, speed);
        }

        /// <summary>Pairs of time and opacity.</summary>
        private static Gradient Fade(params float[] keys)
        {
            var alpha = new GradientAlphaKey[keys.Length / 2];
            for (int i = 0; i < alpha.Length; i++) alpha[i] = new GradientAlphaKey(keys[i * 2 + 1], keys[i * 2]);
            var g = new Gradient();
            g.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) }, alpha);
            return g;
        }

        private static Gradient Burn(float strength)
        {
            var g = new Gradient();
            g.SetKeys(new[]
                {
                    new GradientColorKey(new Color(1f, 0.95f, 0.75f), 0f), new GradientColorKey(new Color(1f, 0.70f, 0.24f), 0.22f),
                    new GradientColorKey(new Color(0.95f, 0.33f, 0.09f), 0.55f), new GradientColorKey(new Color(0.24f, 0.09f, 0.07f), 1f)
                },
                new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(strength, 0.14f), new GradientAlphaKey(strength * 0.85f, 0.55f), new GradientAlphaKey(0f, 1f) });
            return g;
        }

        // ---------------------------------------------------------------- textures, drawn once
        private delegate float Ink(float u, float v, float r);

        private static Texture2D Draw(int n, Ink ink, bool shaded = false)
        {
            var tex = new Texture2D(n, n, TextureFormat.RGBA32, true) { wrapMode = TextureWrapMode.Clamp, name = "Fx" };
            var px = new Color[n * n];
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float u = (x + 0.5f) / n * 2f - 1f, v = (y + 0.5f) / n * 2f - 1f, r = Mathf.Sqrt(u * u + v * v);
                    float light = shaded ? Mathf.Clamp01(0.80f + 0.20f * v + 0.22f * (Cloud(u * 1.6f + 9f, v * 1.6f + 4f) - 0.5f)) : 1f;
                    px[y * n + x] = new Color(light, light, light, r >= 1f ? 0f : Mathf.Clamp01(ink(u, v, r)));
                }
            tex.SetPixels(px);
            tex.Apply(true, true);
            return tex;
        }

        private static float Cloud(float x, float y)
            => Mathf.PerlinNoise(x * 1.7f + 11f, y * 1.7f + 5f) * 0.55f + Mathf.PerlinNoise(x * 3.9f + 3f, y * 3.9f + 17f) * 0.3f + Mathf.PerlinNoise(x * 8.3f + 7f, y * 8.3f + 1f) * 0.15f;

        private static float Puff(float u, float v, float r) => Mathf.SmoothStep(0f, 1f, (1f - r) * 1.9f + (Cloud(u, v) - 0.62f) * 1.5f) * Mathf.Clamp01((1f - r) * 6f);
        private static float Flame(float u, float v, float r) => Mathf.SmoothStep(0f, 1f, (1f - r) * 1.55f + (Cloud(u * 1.4f + 2f, v * 1.4f + 8f) - 0.56f) * 1.7f) * Mathf.Clamp01((1f - r) * 7f);

        /// <summary>One lick of fire: round below, drawn out to a wavering tip.</summary>
        private static float Tongue(float u, float v, float r)
        {
            float up = (v + 1f) * 0.5f, wide = 0.74f * Mathf.Sqrt(Mathf.Clamp01(up * 5f)) * Mathf.Pow(Mathf.Clamp01(1f - up), 0.75f);
            float bend = 0.16f * Mathf.Sin(up * 5.5f) * up;
            return Mathf.SmoothStep(0f, 1f, (wide - Mathf.Abs(u - bend)) * 2.6f + (Cloud(u + 3f, v + 6f) - 0.5f) * 0.5f) * Mathf.Clamp01((1f - r) * 8f);
        }

        private static float Burnt(float u, float v, float r)
        {
            float a = Mathf.Atan2(v, u);
            float ray = Mathf.PerlinNoise(a * 3.2f + 20f, 2f) * 0.35f + Mathf.PerlinNoise(a * 9f + 50f, 6f) * 0.22f;
            return Mathf.SmoothStep(0f, 1f, (0.62f + ray - r) * 2.2f) * (0.72f + 0.28f * Cloud(u * 2f, v * 2f)) * Mathf.Clamp01((1f - r) * 5f);
        }

        // ---------------------------------------------------------------- emitting
        private static void Emit(ParticleSystem ps, Vector3 pos, Vector3 vel, Color color, float size, float life, float turn = 180f)
        {
            var p = new ParticleSystem.EmitParams { position = pos, velocity = vel, startColor = color, startSize = size, startLifetime = life, rotation = Random.Range(-turn, turn) };
            ps.Emit(p, 1);
        }

        /// <summary>Brings a picture that always faces the camera forward, so that the ground does not cut it in half.</summary>
        private static Vector3 Lifted(Vector3 pos, float size)
        {
            if (_cam == null) _cam = Camera.main;
            return _cam != null ? pos - _cam.transform.forward * (size * 0.4f) : pos;
        }

        private static Vector3 Around(float up)
        {
            Vector2 d = Random.insideUnitCircle.normalized;
            return new Vector3(d.x, Random.Range(0f, up), d.y);
        }

        public static void Sparks(Vector3 pos, Color color, int count, float speed = 6f)
        {
            if (!Wake()) return;
            for (int i = 0; i < count; i++)
                Emit(_sparks, pos, Around(1.1f) * (speed * Random.Range(0.35f, 1f)), color, Random.Range(0.10f, 0.2f), Random.Range(0.18f, 0.42f));
        }

        /// <summary>Sparks thrown mostly one way, as from a blow or a ricochet.</summary>
        public static void SparkFan(Vector3 pos, Vector3 dir, Color color, int count, float speed)
        {
            if (!Wake()) return;
            for (int i = 0; i < count; i++)
                Emit(_sparks, pos, (Quaternion.Euler(0f, Random.Range(-38f, 38f), 0f) * dir + Vector3.up * Random.Range(0f, 0.7f)) * (speed * Random.Range(0.4f, 1f)), color, Random.Range(0.11f, 0.22f), Random.Range(0.14f, 0.34f));
        }

        public static void Flame(Vector3 pos, Vector3 vel, float size, float life) { if (Wake()) Emit(_fire, Lifted(pos, size), vel, Color.white, size, life); }
        /// <summary>A flame standing on the ground.</summary>
        public static void Tongue(Vector3 ground, float height, float life)
        {
            if (!Wake()) return;
            Color c = Color.Lerp(Color.white, new Color(1f, 0.62f, 0.4f), Random.value);
            var p = new ParticleSystem.EmitParams { position = Lifted(ground + Vector3.up * height * 0.42f, height * 0.6f), velocity = new Vector3(Random.Range(-0.3f, 0.3f), Random.Range(0.3f, 0.9f), 0f), startColor = c, startLifetime = life, rotation = Random.Range(-10f, 10f) };
            p.startSize3D = new Vector3(height * Random.Range(0.85f, 1.25f), height, 1f);
            _tongues.Emit(p, 1);
        }

        public static void Smoke(Vector3 pos, Vector3 vel, Color color, float size, float life) { if (Wake()) Emit(_smoke, Lifted(pos, size), vel, color, size, life, 24f); }
        public static void Glow(Vector3 pos, Color color, float size, float life) { if (Wake()) Emit(_glow, Lifted(pos, size), Vector3.zero, color, size, life); }
        public static void Ring(Vector3 ground, Color color, float radius, float life) { if (Wake()) Emit(_ring, ground + Vector3.up * 0.12f, Vector3.zero, color, radius * 2.2f, life); }
        public static void Scorch(Vector3 ground, float radius, float life, float alpha = 0.85f) { if (Wake()) Emit(_scorch, ground + Vector3.up * 0.035f, Vector3.zero, Faded(Palette.EarthDark, alpha), radius * 2f, life); }
        public static void GroundGlow(Vector3 ground, Color color, float radius, float life) { if (Wake()) Emit(_pool, ground + Vector3.up * 0.07f, Vector3.zero, color, radius * 2.4f, life); }

        public static void Bits(Vector3 pos, Color color, int count, float speed, float size = 0.12f)
        {
            if (!Wake()) return;
            for (int i = 0; i < count; i++)
                Emit(_bits, pos, Around(1.4f) * (speed * Random.Range(0.3f, 1f)), color * Random.Range(0.75f, 1.1f), size * Random.Range(0.6f, 1.2f), Random.Range(0.5f, 1.1f));
        }

        public static void Chunks(Vector3 pos, int count, float speed, float size)
        {
            if (!Wake()) return;
            for (int i = 0; i < count; i++)
                Emit(_chunks, pos + Vector3.up * 0.15f, Around(1.5f) * (speed * Random.Range(0.35f, 1f)) + Vector3.up * speed * 0.35f, Color.white, size * Random.Range(0.4f, 1f), Random.Range(0.8f, 1.6f));
        }

        public static void Dust(Vector3 ground, int count, float speed, float size, Color color)
        {
            if (!Wake()) return;
            for (int i = 0; i < count; i++)
                Emit(_smoke, ground + Vector3.up * 0.2f, Around(0.15f) * (speed * Random.Range(0.7f, 1f)), color, size * Random.Range(0.7f, 1.1f), Random.Range(0.45f, 0.9f), 24f);
        }

        public static void Glint(Vector3 pos, Color color)
        {
            Glow(pos, color, 0.75f, 0.16f);
            Sparks(pos, color, 5, 2.5f);
        }

        /// <summary>A blow landing on a body.</summary>
        public static void Impact(Vector3 pos, Vector3 dir, Color color, bool heavy)
        {
            Glow(pos, color, heavy ? 2.2f : 1.4f, heavy ? 0.13f : 0.09f);
            SparkFan(pos, dir, color, heavy ? 16 : 9, heavy ? 12f : 9f);
            Dust(new Vector3(pos.x, pos.y - 0.5f, pos.z), heavy ? 5 : 2, 2.2f, 0.7f, Faded(Palette.SmokeGray, 0.35f));
        }

        public static Color Faded(Color c, float a) => new Color(c.r, c.g, c.b, a);
    }
}
