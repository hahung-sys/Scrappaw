using System.Collections.Generic;
using UnityEngine;
using Scrappaw.Core;
using Scrappaw.Data;

namespace Scrappaw.Gameplay
{
    /// <summary>
    /// The enemies of the town: the fast squad, shield bearers, the recovery squad of K-09 and the four bosses. All are the
    /// usual toy cat with other clothes on; pieces of one colour are joined, so that a dressed cat costs few draw calls.
    /// </summary>
    public static class TownFoeModels
    {
        private const string PlateName = "IronPlates";

        private static Material Toy(Color c, float smooth = 0.26f, float metal = 0.04f) => Palette.MakeToyMaterial(c, smooth, metal);
        private static Material Lit(Color c, float glow) => Palette.MakeToyMaterial(c, 0.6f, 0.05f, c * glow);

        /// <summary>Collects pieces under one bone and makes one mesh for each material.</summary>
        private class Kit
        {
            private readonly Transform _on;
            private readonly Dictionary<Material, List<CombineInstance>> _parts = new Dictionary<Material, List<CombineInstance>>();
            private static readonly Dictionary<PrimitiveType, Mesh> Shapes = new Dictionary<PrimitiveType, Mesh>();

            public Kit(Transform on) => _on = on;

            private static Mesh Shape(PrimitiveType type)
            {
                if (Shapes.TryGetValue(type, out Mesh m) && m != null) return m;
                GameObject go = GameObject.CreatePrimitive(type);
                Shapes[type] = m = go.GetComponent<MeshFilter>().sharedMesh;
                Object.Destroy(go);
                return m;
            }

            private void Add(PrimitiveType type, Material m, Vector3 at, Vector3 size, Vector3 turn)
            {
                if (!_parts.TryGetValue(m, out List<CombineInstance> list)) _parts[m] = list = new List<CombineInstance>();
                list.Add(new CombineInstance { mesh = Shape(type), transform = Matrix4x4.TRS(at, Quaternion.Euler(turn), size) });
            }

            public void Box(Material m, float x, float y, float z, float w, float h, float d, Vector3 turn = default) => Add(PrimitiveType.Cube, m, new Vector3(x, y, z), new Vector3(w, h, d), turn);
            public void Ball(Material m, float x, float y, float z, float w, float h, float d, Vector3 turn = default) => Add(PrimitiveType.Sphere, m, new Vector3(x, y, z), new Vector3(w, h, d), turn);
            /// <param name="h">Half its length, as with Unity's own cylinder.</param>
            public void Drum(Material m, float x, float y, float z, float w, float h, float d, Vector3 turn = default) => Add(PrimitiveType.Cylinder, m, new Vector3(x, y, z), new Vector3(w, h, d), turn);

            public Transform Done(string name)
            {
                var holder = new GameObject(name).transform;
                holder.SetParent(_on, false);
                foreach (var pair in _parts)
                {
                    var mesh = new Mesh { name = name };
                    mesh.CombineMeshes(pair.Value.ToArray(), true, true);
                    var go = new GameObject("Part");
                    go.transform.SetParent(holder, false);
                    go.AddComponent<MeshFilter>().sharedMesh = mesh;
                    go.AddComponent<MeshRenderer>().sharedMaterial = pair.Key;
                    go.AddComponent<OwnedMesh>().mesh = mesh;
                }
                return holder;
            }
        }

        /// <summary>Meshes made at run time are not freed with the object that shows them.</summary>
        private class OwnedMesh : MonoBehaviour
        {
            public Mesh mesh;
            private void OnDestroy() { if (mesh != null) Destroy(mesh); }
        }

        /// <returns>The shield, for those who carry one.</returns>
        public static Transform Build(Transform on, EnemyArchetype type, MeleeDef pick, MeleeDef bat)
        {
            CatRigRefs rig;
            switch (type)
            {
                case EnemyArchetype.Speeder:
                    Speeder(CatModelBuilder.BuildCat(on, Palette.HouseOchre, Palette.HeroCream, Palette.PropAwningWarm, 0.96f, false));
                    return null;
                case EnemyArchetype.Shielder:
                    return Shielder(CatModelBuilder.BuildCat(on, Palette.EnemyGuard, Palette.HeroCream, Palette.GearSlate, 1.06f, false));
                case EnemyArchetype.Recovery:
                    Recovery(CatModelBuilder.BuildCat(on, Palette.HouseSea, Palette.HeroCream, Palette.HeroCream, 1.02f, false));
                    return null;
                case EnemyArchetype.BossColonel:
                    Colonel(CatModelBuilder.BuildCat(on, Palette.NpcWolfGray, Palette.SmokeGray, Palette.GearOlive, 1.36f, false));
                    return null;
                case EnemyArchetype.BossCrackers:
                    rig = CatModelBuilder.BuildCat(on, Palette.SmokeGray, Palette.HeroCream, Palette.PropGasRed, 1.2f, false);
                    Object.Destroy(rig.gunVisual);
                    Crackers(rig);
                    return null;
                case EnemyArchetype.BossForeman:
                    rig = CatModelBuilder.BuildCat(on, Palette.EnemyTabby, Palette.HouseOchre, Palette.PropAwningWarm, 1.32f, false);
                    rig.RefreshLoadoutVisuals(null, null, pick, null, true);
                    Foreman(rig);
                    return null;
                default:
                    rig = CatModelBuilder.BuildCat(on, Palette.HeroGinger, Palette.HeroCream, Palette.GearSlate, 1.26f, false);
                    rig.RefreshLoadoutVisuals(null, null, bat, null, true);
                    Bully(rig);
                    return null;
            }
        }

        // ---------------------------------------------------------------- fast squad: racing helmet, goggles, roller skates
        private static void Speeder(CatRigRefs rig)
        {
            Material red = Toy(Palette.EnemyRusher, 0.5f, 0.1f), cream = Toy(Palette.HeroCream, 0.45f), dark = Toy(Palette.BossBlack, 0.35f, 0.15f), brass = Toy(Palette.BossGold, 0.6f, 0.65f),
                lens = Lit(Palette.LanternAmber, 0.5f), scarf = Toy(Palette.LanternAmber, 0.2f);
            var h = new Kit(rig.head);
            h.Ball(red, 0f, 0.2f, -0.05f, 1.1f, 0.84f, 1.08f);
            h.Box(cream, 0f, 0.42f, -0.02f, 0.2f, 0.44f, 0.9f, new Vector3(-4f, 0f, 0f)); // racing stripe
            for (int s = -1; s <= 1; s += 2)
            {
                h.Box(red, s * 0.32f, 0.58f, -0.02f, 0.26f, 0.38f, 0.16f, new Vector3(0f, s * 10f, s * -16f)); // ears in the helmet
                h.Drum(brass, s * 0.53f, 0.06f, 0f, 0.28f, 0.04f, 0.28f, new Vector3(0f, 0f, 90f));
                h.Drum(dark, s * 0.2f, 0.1f, 0.47f, 0.34f, 0.05f, 0.3f, new Vector3(84f, s * 8f, 0f));
                h.Drum(lens, s * 0.2f, 0.1f, 0.51f, 0.26f, 0.03f, 0.22f, new Vector3(84f, s * 8f, 0f));
            }
            h.Box(dark, 0f, 0.1f, 0.5f, 0.14f, 0.07f, 0.06f);
            h.Box(dark, 0f, -0.3f, 0.12f, 0.8f, 0.07f, 0.5f, new Vector3(20f, 0f, 0f));
            h.Done("SpeedHead");

            var b = new Kit(rig.bodyRoot);
            b.Drum(scarf, 0f, 0.27f, 0.02f, 0.74f, 0.08f, 0.68f, new Vector3(6f, 0f, 0f));
            b.Box(scarf, -0.12f, 0.24f, -0.52f, 0.2f, 0.05f, 0.42f, new Vector3(-16f, 8f, 8f));
            b.Box(scarf, 0.08f, 0.2f, -0.56f, 0.18f, 0.05f, 0.5f, new Vector3(-8f, -10f, -6f));
            b.Box(cream, 0f, 0.02f, 0.385f, 0.2f, 0.5f, 0.05f);
            b.Drum(dark, 0f, -0.2f, 0f, 0.84f, 0.045f, 0.78f);
            b.Box(brass, 0f, -0.2f, 0.39f, 0.16f, 0.12f, 0.05f);
            for (int s = -1; s <= 1; s += 2)
            {
                b.Ball(dark, s * 0.22f, -0.42f, 0.17f, 0.2f, 0.18f, 0.12f); // knee pads
                b.Box(red, s * 0.22f, -0.6f, 0.07f, 0.24f, 0.14f, 0.42f);
                b.Box(cream, s * 0.22f, -0.6f, 0.2f, 0.25f, 0.06f, 0.1f);
                for (int w = -1; w <= 1; w += 2) b.Drum(brass, s * 0.22f, -0.67f, 0.07f + w * 0.14f, 0.1f, 0.13f, 0.1f, new Vector3(0f, 0f, 90f));
                b.Drum(dark, s * 0.16f, 0.06f, -0.42f, 0.16f, 0.2f, 0.16f, new Vector3(6f, 0f, 0f)); // two little boosters
                b.Drum(brass, s * 0.16f, -0.16f, -0.42f, 0.2f, 0.035f, 0.2f, new Vector3(6f, 0f, 0f));
            }
            b.Done("SpeedBody");
        }

        // ---------------------------------------------------------------- shield bearer: riot helmet and a door of a car as a shield
        private static Transform Shielder(CatRigRefs rig)
        {
            Material slate = Toy(Palette.GearSlate, 0.35f, 0.2f), dark = Toy(Palette.BossBlack, 0.35f, 0.15f), steel = Toy(Palette.TurtleMetal, 0.5f, 0.6f), blue = Toy(Palette.PropContainer, 0.35f, 0.2f),
                rust = Toy(Palette.PropContainer2, 0.2f, 0.2f), amber = Toy(Palette.LanternAmber, 0.3f), glass = Lit(Palette.ArmorBlue, 0.35f), cream = Toy(Palette.HeroCream, 0.3f);
            var h = new Kit(rig.head);
            h.Ball(slate, 0f, 0.22f, -0.04f, 1.12f, 0.78f, 1.08f);
            h.Box(amber, 0f, 0.3f, 0.5f, 0.34f, 0.09f, 0.04f, new Vector3(-22f, 0f, 0f));
            h.Drum(steel, 0f, 0.14f, 0f, 1.12f, 0.035f, 1.1f, new Vector3(-6f, 0f, 0f));
            h.Box(glass, 0f, 0.05f, 0.56f, 0.78f, 0.2f, 0.05f, new Vector3(-6f, 0f, 0f)); // visor
            for (int s = -1; s <= 1; s += 2)
            {
                h.Drum(steel, s * 0.52f, 0.1f, 0.12f, 0.18f, 0.05f, 0.18f, new Vector3(0f, 0f, 90f));
                h.Box(slate, s * 0.46f, -0.08f, 0.1f, 0.1f, 0.34f, 0.4f, new Vector3(0f, s * 6f, 0f));
            }
            h.Done("RiotHead");

            var b = new Kit(rig.bodyRoot);
            b.Box(dark, 0f, 0.06f, 0.37f, 0.56f, 0.42f, 0.09f, new Vector3(-4f, 0f, 0f));
            b.Drum(dark, 0f, -0.2f, 0f, 0.86f, 0.05f, 0.78f);
            b.Box(amber, 0f, 0.14f, -0.385f, 0.5f, 0.1f, 0.04f);
            for (int s = -1; s <= 1; s += 2)
            {
                b.Ball(slate, s * 0.42f, 0.27f, 0f, 0.34f, 0.26f, 0.4f, new Vector3(0f, 0f, s * -18f));
                b.Box(dark, s * 0.22f, -0.46f, 0.16f, 0.2f, 0.3f, 0.09f);
                b.Box(dark, s * 0.22f, -0.65f, 0.08f, 0.26f, 0.12f, 0.38f);
                b.Box(slate, s * 0.3f, -0.24f, 0.36f, 0.16f, 0.16f, 0.1f);
            }
            b.Done("RiotBody");

            // The shield stands a little to the left, the barrel looks past it on the right
            var k = new Kit(rig.bodyRoot);
            const float z = 0.74f, x = -0.12f;
            k.Box(blue, x, -0.02f, z, 0.62f, 1.22f, 0.07f);
            k.Box(blue, x - 0.4f, -0.02f, z - 0.075f, 0.26f, 1.22f, 0.07f, new Vector3(0f, -34f, 0f));
            k.Box(blue, x + 0.4f, -0.02f, z - 0.075f, 0.26f, 1.22f, 0.07f, new Vector3(0f, 34f, 0f));
            k.Box(steel, x, 0.6f, z, 0.68f, 0.07f, 0.11f);
            k.Box(steel, x, -0.64f, z, 0.68f, 0.07f, 0.11f);
            k.Box(dark, x, 0.36f, z + 0.03f, 0.5f, 0.17f, 0.05f);
            k.Box(glass, x, 0.36f, z + 0.05f, 0.42f, 0.1f, 0.03f);
            for (int i = -2; i <= 2; i++) k.Box(i % 2 == 0 ? amber : dark, x + i * 0.12f, -0.47f, z + 0.035f, 0.1f, 0.17f, 0.03f, new Vector3(0f, 0f, -24f));
            k.Ball(cream, x, -0.08f, z + 0.035f, 0.24f, 0.2f, 0.05f); // a paw in cream
            for (int i = -1; i <= 1; i++) k.Ball(cream, x + i * 0.11f, 0.08f - Mathf.Abs(i) * 0.03f, z + 0.035f, 0.09f, 0.1f, 0.05f);
            k.Box(rust, x - 0.18f, -0.26f, z + 0.036f, 0.2f, 0.12f, 0.02f, new Vector3(0f, 0f, 12f));
            k.Box(rust, x + 0.22f, 0.16f, z + 0.036f, 0.14f, 0.2f, 0.02f, new Vector3(0f, 0f, -8f));
            foreach (var p in new[] { new Vector2(-0.27f, 0.52f), new Vector2(0.27f, 0.52f), new Vector2(-0.27f, -0.56f), new Vector2(0.27f, -0.56f) }) k.Ball(steel, x + p.x, p.y, z + 0.04f, 0.07f, 0.07f, 0.05f);
            k.Box(dark, x, -0.02f, z - 0.12f, 0.09f, 0.34f, 0.12f);
            return k.Done("Shield");
        }

        // ---------------------------------------------------------------- recovery squad: closed suit, breathing mask, tank
        private static void Recovery(CatRigRefs rig)
        {
            Material suit = Toy(Palette.HeroCream, 0.4f), teal = Toy(Palette.PropContainer, 0.35f, 0.08f), dark = Toy(Palette.BossBlack, 0.35f, 0.15f), steel = Toy(Palette.TurtleMetal, 0.5f, 0.55f),
                eye = Lit(Palette.ExtractGreen, 1.1f), red = Toy(Palette.PropGasRed, 0.3f);
            var h = new Kit(rig.head);
            h.Ball(suit, 0f, 0.1f, -0.08f, 1.14f, 1.08f, 1.08f);
            h.Box(teal, 0f, 0.5f, -0.1f, 0.16f, 0.24f, 0.72f, new Vector3(-6f, 0f, 0f));
            h.Box(dark, 0f, 0.08f, 0.46f, 0.74f, 0.32f, 0.14f);
            for (int s = -1; s <= 1; s += 2)
            {
                h.Box(suit, s * 0.32f, 0.58f, -0.02f, 0.26f, 0.34f, 0.18f, new Vector3(0f, s * 10f, s * -16f));
                h.Drum(eye, s * 0.19f, 0.1f, 0.54f, 0.24f, 0.03f, 0.22f, new Vector3(90f, 0f, 0f));
                h.Drum(teal, s * 0.26f, -0.2f, 0.52f, 0.24f, 0.09f, 0.24f, new Vector3(70f, s * 34f, 0f));
                h.Drum(steel, s * 0.3f, -0.23f, 0.6f, 0.18f, 0.03f, 0.18f, new Vector3(70f, s * 34f, 0f));
            }
            h.Ball(dark, 0f, -0.16f, 0.48f, 0.38f, 0.32f, 0.28f);
            h.Done("SuitHead");

            var b = new Kit(rig.bodyRoot);
            b.Drum(teal, 0f, 0.26f, 0f, 0.8f, 0.06f, 0.74f);
            b.Drum(teal, 0f, -0.22f, 0f, 0.86f, 0.045f, 0.8f);
            b.Box(dark, 0f, 0.06f, 0.385f, 0.36f, 0.22f, 0.07f);
            b.Box(eye, -0.09f, 0.1f, 0.425f, 0.08f, 0.06f, 0.02f);
            b.Box(red, 0.07f, 0.1f, 0.425f, 0.08f, 0.06f, 0.02f);
            b.Box(steel, 0f, 0.01f, 0.425f, 0.26f, 0.05f, 0.02f);
            b.Drum(teal, 0f, 0.06f, -0.48f, 0.34f, 0.3f, 0.34f); // tank with two bands and a hose
            b.Drum(steel, 0f, 0.2f, -0.48f, 0.36f, 0.025f, 0.36f);
            b.Drum(steel, 0f, -0.1f, -0.48f, 0.36f, 0.025f, 0.36f);
            b.Ball(steel, 0f, 0.38f, -0.48f, 0.2f, 0.16f, 0.2f);
            b.Drum(dark, 0.24f, 0.36f, -0.24f, 0.07f, 0.28f, 0.07f, new Vector3(68f, 24f, 0f));
            for (int s = -1; s <= 1; s += 2)
            {
                b.Drum(teal, s * 0.22f, -0.5f, 0.04f, 0.27f, 0.04f, 0.27f);
                b.Box(dark, s * 0.22f, -0.65f, 0.08f, 0.26f, 0.13f, 0.38f);
                b.Box(teal, s * 0.4f, 0.12f, 0.02f, 0.09f, 0.2f, 0.3f);
            }
            b.Done("SuitBody");
        }

        // ---------------------------------------------------------------- Đại Tá Sắt: peaked cap, greatcoat, iron over it
        private static void Colonel(CatRigRefs rig)
        {
            Material coat = Toy(Color.Lerp(Palette.GearOlive, Palette.BossBlack, 0.35f), 0.2f), dark = Toy(Palette.BossBlack, 0.4f, 0.15f), gold = Toy(Palette.BossGold, 0.65f, 0.7f), red = Toy(Palette.EnemyRusher, 0.25f),
                iron = Toy(Palette.PropMetalDark, 0.5f, 0.65f), steel = Toy(Palette.TurtleMetal, 0.6f, 0.7f), eye = Lit(Palette.EnemyRusher, 0.55f), cream = Toy(Palette.HeroCream, 0.25f);
            var h = new Kit(rig.head);
            h.Drum(coat, 0f, 0.42f, -0.04f, 0.98f, 0.12f, 0.98f, new Vector3(-6f, 0f, 0f));
            h.Drum(red, 0f, 0.36f, -0.03f, 1f, 0.05f, 1f, new Vector3(-6f, 0f, 0f));
            h.Drum(coat, 0f, 0.6f, -0.02f, 1.2f, 0.08f, 1.16f, new Vector3(-12f, 0f, 0f)); // the wide top
            h.Drum(gold, 0f, 0.53f, -0.02f, 1.12f, 0.02f, 1.08f, new Vector3(-12f, 0f, 0f));
            h.Box(dark, 0f, 0.28f, 0.52f, 0.74f, 0.05f, 0.34f, new Vector3(20f, 0f, 0f));
            h.Drum(gold, 0f, 0.5f, 0.53f, 0.24f, 0.03f, 0.24f, new Vector3(78f, 0f, 0f)); // badge
            h.Box(red, 0f, 0.51f, 0.57f, 0.1f, 0.1f, 0.03f, new Vector3(-12f, 0f, 45f));
            h.Drum(gold, 0.2f, 0.08f, 0.47f, 0.27f, 0.03f, 0.27f, new Vector3(90f, 0f, 0f)); // the eye behind the glass
            h.Drum(eye, 0.2f, 0.08f, 0.5f, 0.2f, 0.02f, 0.2f, new Vector3(90f, 0f, 0f));
            h.Box(dark, -0.2f, 0.2f, 0.45f, 0.26f, 0.05f, 0.06f, new Vector3(0f, 0f, -16f));
            h.Box(steel, 0f, -0.26f, 0.4f, 0.5f, 0.17f, 0.36f, new Vector3(6f, 0f, 0f)); // iron jaw
            for (int i = -2; i <= 2; i++) h.Box(cream, i * 0.09f, -0.16f, 0.57f, 0.06f, 0.08f, 0.04f);
            for (int s = -1; s <= 1; s += 2)
            {
                h.Ball(iron, s * 0.27f, -0.22f, 0.4f, 0.1f, 0.1f, 0.1f);
                h.Box(cream, s * 0.24f, -0.08f, 0.55f, 0.3f, 0.09f, 0.08f, new Vector3(0f, s * 8f, s * -10f)); // moustache
            }
            h.Done("ColonelHead");

            var b = new Kit(rig.bodyRoot);
            b.Drum(coat, 0f, -0.12f, -0.01f, 0.94f, 0.34f, 0.86f);
            b.Drum(coat, 0f, -0.44f, -0.03f, 1.06f, 0.1f, 0.98f);
            b.Drum(red, 0f, 0.27f, 0f, 0.8f, 0.05f, 0.74f);
            b.Drum(dark, 0f, -0.2f, 0f, 0.98f, 0.05f, 0.9f);
            b.Box(gold, 0f, -0.2f, 0.45f, 0.2f, 0.15f, 0.05f);
            b.Box(red, 0f, -0.36f, 0.46f, 0.05f, 0.24f, 0.04f);
            b.Box(coat, 0f, 0f, -0.46f, 0.84f, 0.7f, 0.06f, new Vector3(10f, 0f, 0f)); // short cape with a red lining
            b.Box(red, 0f, -0.33f, -0.53f, 0.88f, 0.06f, 0.07f, new Vector3(10f, 0f, 0f));
            for (int s = -1; s <= 1; s += 2)
            {
                b.Box(gold, s * 0.42f, 0.34f, 0f, 0.3f, 0.06f, 0.34f, new Vector3(0f, 0f, s * -14f)); // epaulettes with fringes
                for (int i = -1; i <= 1; i++) b.Drum(gold, s * 0.56f, 0.24f, i * 0.11f, 0.05f, 0.07f, 0.05f);
                b.Box(dark, s * 0.22f, -0.62f, 0.08f, 0.28f, 0.18f, 0.4f);
                b.Box(gold, s * 0.3f, -0.06f, 0.42f, 0.06f, 0.06f, 0.05f);
            }
            for (int i = 0; i < 3; i++) // medals, on the plate's left
            {
                b.Box(i == 1 ? cream : red, -0.34f + i * 0.09f, 0.16f, 0.4f, 0.07f, 0.1f, 0.03f);
                b.Drum(gold, -0.34f + i * 0.09f, 0.07f, 0.42f, 0.08f, 0.02f, 0.08f, new Vector3(90f, 0f, 0f));
            }
            b.Done("ColonelBody");

            var p = new Kit(rig.bodyRoot);
            p.Box(iron, 0.06f, 0.08f, 0.46f, 0.5f, 0.38f, 0.09f, new Vector3(-6f, 0f, 0f));
            p.Box(steel, 0.06f, 0.08f, 0.51f, 0.38f, 0.26f, 0.04f, new Vector3(-6f, 0f, 0f));
            p.Box(iron, 0f, 0.06f, -0.54f, 0.6f, 0.44f, 0.08f, new Vector3(8f, 0f, 0f));
            for (int s = -1; s <= 1; s += 2)
            {
                p.Ball(iron, s * 0.52f, 0.4f, 0f, 0.46f, 0.32f, 0.54f, new Vector3(0f, 0f, s * -20f));
                p.Drum(steel, s * 0.52f, 0.34f, 0f, 0.48f, 0.03f, 0.56f, new Vector3(0f, 0f, s * -20f));
                p.Ball(steel, s * 0.58f, 0.52f, 0.16f, 0.08f, 0.08f, 0.08f);
                p.Ball(steel, s * 0.58f, 0.52f, -0.16f, 0.08f, 0.08f, 0.08f);
                p.Box(iron, s * 0.47f, -0.3f, 0.12f, 0.09f, 0.3f, 0.32f, new Vector3(0f, 0f, s * 8f));
                p.Ball(steel, 0.06f + s * 0.2f, 0.22f, 0.5f, 0.06f, 0.06f, 0.06f);
                p.Ball(steel, 0.06f + s * 0.2f, -0.06f, 0.52f, 0.06f, 0.06f, 0.06f);
            }
            p.Done(PlateName);
        }

        /// <summary>The colonel loses his iron.</summary>
        public static void DropPlates(CatRigRefs rig)
        {
            Transform plates = rig != null && rig.bodyRoot != null ? rig.bodyRoot.Find(PlateName) : null;
            if (plates != null) plates.gameObject.SetActive(false);
        }

        // ---------------------------------------------------------------- Lão Pháo Dây: straw hat, beard, strings of red firecrackers
        private static void Crackers(CatRigRefs rig)
        {
            Material straw = Toy(Palette.NpcButter, 0.15f), band = Toy(Palette.PropGasRed, 0.25f), red = Toy(Palette.DangerCoral, 0.3f), gold = Toy(Palette.BossGold, 0.6f, 0.6f), beard = Toy(Palette.HeroCream, 0.15f),
                wicker = Toy(Palette.PropCrateWood, 0.2f), dark = Toy(Palette.WallTrim, 0.2f), ember = Lit(Palette.LanternAmber, 2.2f), cloth = Toy(Palette.LinenBlue, 0.15f);
            var h = new Kit(rig.head);
            for (int i = 0; i < 5; i++) h.Drum(straw, 0f, 0.36f + i * 0.075f, -0.02f, 1.5f - i * 0.3f, 0.04f, 1.5f - i * 0.3f, new Vector3(-4f, 0f, 0f)); // the pointed hat
            h.Drum(band, 0f, 0.45f, -0.02f, 1.22f, 0.02f, 1.22f, new Vector3(-4f, 0f, 0f));
            h.Ball(gold, 0f, 0.72f, -0.03f, 0.12f, 0.12f, 0.12f);
            h.Ball(beard, 0f, -0.34f, 0.44f, 0.44f, 0.4f, 0.26f);
            h.Ball(beard, 0f, -0.58f, 0.42f, 0.28f, 0.44f, 0.18f, new Vector3(-8f, 0f, 0f));
            for (int s = -1; s <= 1; s += 2)
            {
                h.Box(beard, s * 0.2f, 0.22f, 0.45f, 0.26f, 0.08f, 0.08f, new Vector3(0f, s * 10f, s * 16f)); // brows
                h.Box(beard, s * 0.3f, -0.14f, 0.5f, 0.36f, 0.07f, 0.07f, new Vector3(0f, s * 24f, s * -26f));
            }
            h.Done("CrackerHead");

            var b = new Kit(rig.bodyRoot);
            b.Drum(cloth, 0f, -0.3f, 0f, 0.9f, 0.14f, 0.82f);
            b.Drum(dark, 0f, -0.18f, 0f, 0.88f, 0.05f, 0.8f);
            b.Drum(gold, 0f, -0.18f, 0.42f, 0.17f, 0.03f, 0.17f, new Vector3(90f, 0f, 0f));
            // Two strings of crackers cross over the chest and hang down from the belt
            for (int s = -1; s <= 1; s += 2)
                for (int i = 0; i < 7; i++)
                {
                    float t = i / 6f, x = Mathf.Lerp(-0.34f, 0.32f, t) * s, y = Mathf.Lerp(0.26f, -0.12f, t);
                    b.Drum(i % 3 == 2 ? gold : red, x, y, 0.4f + Mathf.Sin(t * Mathf.PI) * 0.03f + (s > 0 ? 0.03f : 0f), 0.075f, 0.075f, 0.075f, new Vector3(0f, 0f, s * 58f + (i % 2 == 0 ? 90f : 60f)));
                }
            for (int s = -1; s <= 1; s += 2)
                for (int i = 0; i < 4; i++) b.Drum(i % 3 == 1 ? gold : red, s * 0.32f + (i % 2 - 0.5f) * 0.05f, -0.28f - i * 0.075f, 0.36f, 0.07f, 0.07f, 0.07f, new Vector3(0f, 0f, i % 2 == 0 ? 74f : 106f));
            // A basket full of rolls on his back
            b.Drum(wicker, 0f, 0.02f, -0.52f, 0.62f, 0.27f, 0.46f);
            b.Drum(dark, 0f, 0.27f, -0.52f, 0.68f, 0.03f, 0.52f);
            b.Drum(dark, 0f, -0.1f, -0.52f, 0.65f, 0.025f, 0.49f);
            for (int i = 0; i < 5; i++)
            {
                float a = i * 72f * Mathf.Deg2Rad;
                Vector3 at = new Vector3(Mathf.Sin(a) * 0.17f, 0.38f + (i % 2) * 0.05f, -0.52f + Mathf.Cos(a) * 0.12f);
                b.Drum(red, at.x, at.y, at.z, 0.15f, 0.16f, 0.15f, new Vector3(Mathf.Cos(a) * 16f, 0f, -Mathf.Sin(a) * 16f));
                b.Drum(gold, at.x * 1.08f, at.y + 0.14f, at.z, 0.16f, 0.02f, 0.16f, new Vector3(Mathf.Cos(a) * 16f, 0f, -Mathf.Sin(a) * 16f));
                b.Drum(dark, at.x * 1.1f, at.y + 0.22f, at.z, 0.03f, 0.07f, 0.03f);
            }
            // The glowing stick in his right paw
            b.Ball(beard, 0.46f, 0.02f, 0.4f, 0.24f, 0.22f, 0.24f);
            b.Drum(wicker, 0.46f, 0.12f, 0.56f, 0.05f, 0.24f, 0.05f, new Vector3(56f, 0f, 0f));
            b.Ball(ember, 0.46f, 0.26f, 0.77f, 0.11f, 0.11f, 0.11f);
            for (int s = -1; s <= 1; s += 2) b.Box(wicker, s * 0.22f, -0.67f, 0.08f, 0.26f, 0.07f, 0.4f); // sandals
            b.Done("CrackerBody");
        }

        // ---------------------------------------------------------------- Quản Đốc Mỏ: hard hat with a lamp, reflecting vest, pick
        private static void Foreman(CatRigRefs rig)
        {
            Material hat = Toy(Palette.LanternAmber, 0.5f, 0.05f), vest = Toy(Palette.PropAwningWarm, 0.25f), stripe = Lit(Palette.FlashlightWarm, 0.35f), dark = Toy(Palette.BossBlack, 0.25f, 0.1f), lamp = Lit(Palette.FlashlightWarm, 2.4f),
                iron = Toy(Palette.PropMetalDark, 0.45f, 0.6f), steel = Toy(Palette.TurtleMetal, 0.6f, 0.7f), wood = Toy(Palette.PropCrateWood, 0.24f), dust = Toy(Palette.FloorTile, 0.1f), leather = Toy(Palette.WallTrim, 0.25f), red = Toy(Palette.PropGasRed, 0.25f);
            Transform head = rig.head;
            var h = new Kit(head);
            h.Ball(hat, 0f, 0.28f, -0.03f, 1.12f, 0.76f, 1.1f);
            h.Drum(hat, 0f, 0.26f, 0.04f, 1.24f, 0.03f, 1.3f, new Vector3(4f, 0f, 0f));
            h.Box(hat, 0f, 0.52f, -0.04f, 0.16f, 0.32f, 0.92f, new Vector3(-3f, 0f, 0f));
            h.Drum(dark, 0f, 0.4f, 0.54f, 0.28f, 0.07f, 0.28f, new Vector3(80f, 0f, 0f));
            h.Drum(lamp, 0f, 0.415f, 0.61f, 0.21f, 0.025f, 0.21f, new Vector3(80f, 0f, 0f));
            h.Drum(dark, 0.3f, 0.36f, 0.3f, 0.05f, 0.3f, 0.05f, new Vector3(70f, 50f, 0f));
            h.Ball(dust, -0.3f, -0.04f, 0.4f, 0.2f, 0.14f, 0.08f);
            h.Box(dark, 0f, -0.14f, 0.57f, 0.16f, 0.1f, 0.08f);
            for (int s = -1; s <= 1; s += 2)
            {
                h.Box(dark, s * 0.24f, -0.19f, 0.52f, 0.34f, 0.15f, 0.1f, new Vector3(0f, s * 18f, s * -20f)); // the moustache he is known for
                h.Ball(dark, s * 0.42f, -0.26f, 0.44f, 0.16f, 0.14f, 0.12f);
                h.Box(dark, s * 0.2f, 0.19f, 0.46f, 0.24f, 0.07f, 0.06f, new Vector3(0f, s * 8f, s * 14f));
            }
            h.Done("ForemanHead");

            var b = new Kit(rig.bodyRoot);
            b.Drum(vest, 0f, 0.02f, 0f, 0.9f, 0.29f, 0.82f);
            b.Drum(stripe, 0f, -0.06f, 0f, 0.915f, 0.035f, 0.835f);
            b.Drum(stripe, 0f, 0.1f, 0f, 0.915f, 0.035f, 0.835f);
            b.Box(dark, 0f, 0.05f, 0.4f, 0.09f, 0.48f, 0.05f);
            b.Drum(leather, 0f, -0.25f, 0f, 0.92f, 0.055f, 0.84f);
            b.Box(steel, 0f, -0.25f, 0.43f, 0.18f, 0.13f, 0.04f);
            for (int i = 0; i < 3; i++) b.Drum(red, 0.2f + i * 0.085f, -0.28f, 0.42f, 0.075f, 0.11f, 0.075f, new Vector3(0f, 0f, 4f - i * 4f)); // three sticks for blasting
            b.Box(dark, 0.285f, -0.28f, 0.45f, 0.28f, 0.05f, 0.05f);
            b.Drum(steel, -0.3f, -0.34f, 0.38f, 0.17f, 0.02f, 0.17f, new Vector3(90f, 0f, 0f)); // ring with keys
            for (int i = -1; i <= 1; i++) b.Box(steel, -0.3f + i * 0.05f, -0.46f, 0.39f, 0.03f, 0.14f, 0.02f, new Vector3(0f, 0f, i * 14f));
            b.Drum(leather, 0.05f, 0.02f, -0.5f, 0.42f, 0.2f, 0.36f, new Vector3(0f, 0f, 90f)); // rolled blanket
            b.Drum(dust, 0.05f, 0.02f, -0.5f, 0.45f, 0.03f, 0.39f, new Vector3(0f, 0f, 90f));
            for (int s = -1; s <= 1; s += 2)
            {
                b.Ball(leather, s * 0.44f, 0.27f, 0f, 0.32f, 0.24f, 0.38f, new Vector3(0f, 0f, s * -18f));
                b.Box(dark, s * 0.22f, -0.6f, 0.08f, 0.29f, 0.2f, 0.42f);
                b.Box(steel, s * 0.22f, -0.63f, 0.27f, 0.27f, 0.13f, 0.06f);
            }
            b.Done("ForemanBody");

            Transform hand = rig.meleeVisual.transform;
            foreach (Transform t in hand) if (t.name != "Paw") t.gameObject.SetActive(false);
            var k = new Kit(hand);
            k.Drum(wood, 0f, 0.02f, 0.44f, 0.1f, 0.78f, 0.1f, new Vector3(90f, 0f, 0f));
            k.Drum(red, 0f, 0.02f, -0.22f, 0.13f, 0.11f, 0.13f, new Vector3(90f, 0f, 0f));
            k.Box(iron, 0f, 0.02f, 1.14f, 0.18f, 0.24f, 0.2f);
            for (int s = -1; s <= 1; s += 2) // two curved points
            {
                k.Box(iron, 0f, 0.02f + s * 0.22f, 1.12f, 0.12f, 0.3f, 0.14f, new Vector3(s * -10f, 0f, 0f));
                k.Box(steel, 0f, 0.02f + s * 0.46f, 1.05f, 0.09f, 0.28f, 0.1f, new Vector3(s * -24f, 0f, 0f));
            }
            k.Ball(leather, 0f, 0.02f, 0.42f, 0.27f, 0.27f, 0.27f);
            k.Done("Pick");
        }

        // ---------------------------------------------------------------- Đầu Gấu Trường Cũ: school jacket, great quiff, studded bat
        private static void Bully(CatRigRefs rig)
        {
            Material navy = Toy(Palette.ShadowSlate, 0.25f), shirt = Toy(Palette.HeroCream, 0.2f), hair = Toy(Palette.BossBlack, 0.55f, 0.05f), red = Toy(Palette.PropGasRed, 0.25f), gold = Toy(Palette.BossGold, 0.6f, 0.65f),
                plaster = Toy(Palette.BulbWarm, 0.15f), steel = Toy(Palette.TurtleMetal, 0.6f, 0.7f), dark = Toy(Palette.WallTrim, 0.25f), stick = Toy(Palette.NpcButter, 0.2f);
            var h = new Kit(rig.head);
            h.Ball(hair, 0f, 0.36f, -0.12f, 0.92f, 0.52f, 0.86f);
            h.Ball(hair, 0f, 0.48f, 0.3f, 0.66f, 0.42f, 0.66f, new Vector3(-14f, 0f, 0f)); // the quiff
            h.Ball(hair, 0f, 0.56f, 0.56f, 0.5f, 0.34f, 0.42f, new Vector3(-26f, 0f, 0f));
            h.Ball(hair, 0f, 0.02f, -0.5f, 0.5f, 0.6f, 0.26f);
            h.Box(plaster, 0.02f, 0f, 0.6f, 0.26f, 0.07f, 0.03f, new Vector3(0f, 0f, -14f));
            h.Box(shirt, 0.02f, 0f, 0.612f, 0.08f, 0.06f, 0.02f, new Vector3(0f, 0f, -14f));
            h.Box(plaster, -0.36f, -0.08f, 0.4f, 0.16f, 0.06f, 0.03f, new Vector3(0f, -40f, 50f));
            h.Box(plaster, -0.36f, -0.08f, 0.4f, 0.16f, 0.06f, 0.03f, new Vector3(0f, -40f, -40f));
            h.Drum(stick, 0.16f, -0.2f, 0.62f, 0.035f, 0.14f, 0.035f, new Vector3(70f, 30f, 0f)); // a straw between the teeth
            for (int s = -1; s <= 1; s += 2)
            {
                h.Box(hair, s * 0.2f, 0.2f, 0.46f, 0.27f, 0.08f, 0.07f, new Vector3(0f, s * 8f, s * 22f));
                h.Box(hair, s * 0.44f, 0.08f, 0.14f, 0.08f, 0.34f, 0.2f);
            }
            h.Drum(gold, -0.38f, 0.5f, 0.06f, 0.12f, 0.02f, 0.12f, new Vector3(80f, 0f, 0f));
            h.Done("BullyHead");

            var b = new Kit(rig.bodyRoot);
            b.Drum(shirt, 0f, 0.02f, 0.02f, 0.86f, 0.29f, 0.79f);
            b.Drum(navy, 0f, -0.02f, -0.07f, 0.94f, 0.33f, 0.76f);
            for (int s = -1; s <= 1; s += 2)
            {
                b.Box(navy, s * 0.31f, -0.02f, 0.32f, 0.26f, 0.62f, 0.12f, new Vector3(0f, s * 32f, 0f)); // open front
                b.Box(navy, s * 0.23f, 0.29f, 0.24f, 0.2f, 0.14f, 0.2f, new Vector3(0f, s * 34f, 0f));    // stand-up collar
                for (int i = 0; i < 3; i++) b.Ball(gold, s * 0.27f, 0.16f - i * 0.16f, 0.41f, 0.07f, 0.07f, 0.05f);
                b.Ball(navy, s * 0.42f, 0.24f, -0.02f, 0.32f, 0.3f, 0.4f);
                b.Drum(navy, s * 0.22f, -0.46f, 0.04f, 0.32f, 0.13f, 0.32f);
                b.Box(shirt, s * 0.22f, -0.64f, 0.08f, 0.27f, 0.14f, 0.4f);
                b.Box(red, s * 0.22f, -0.63f, 0.1f, 0.275f, 0.05f, 0.2f);
            }
            b.Box(red, 0f, 0.17f, 0.42f, 0.13f, 0.12f, 0.08f); // the red scarf of a pupil, badly tied
            b.Box(red, -0.06f, 0.02f, 0.43f, 0.1f, 0.26f, 0.04f, new Vector3(0f, 0f, -14f));
            b.Box(red, 0.06f, 0.04f, 0.43f, 0.1f, 0.22f, 0.04f, new Vector3(0f, 0f, 18f));
            b.Drum(dark, 0f, -0.27f, 0f, 0.92f, 0.045f, 0.8f);
            b.Box(gold, 0f, -0.27f, 0.42f, 0.16f, 0.12f, 0.05f);
            for (int i = 0; i < 5; i++) b.Drum(steel, 0.12f + i * 0.07f, -0.35f - Mathf.Sin(i / 4f * Mathf.PI) * 0.08f, 0.42f - i * 0.012f, 0.07f, 0.014f, 0.07f, new Vector3(i % 2 == 0 ? 90f : 0f, 0f, i % 2 == 0 ? 0f : 90f)); // chain at the belt
            b.Box(gold, 0f, 0.1f, -0.46f, 0.3f, 0.3f, 0.03f, new Vector3(0f, 0f, 45f)); // his mark on the back
            b.Ball(navy, 0f, 0.09f, -0.475f, 0.2f, 0.17f, 0.04f);
            b.Done("BullyBody");

            var k = new Kit(rig.meleeVisual.transform);
            for (int i = 0; i < 9; i++) // nails in the bat
            {
                float a = i * 137f;
                Vector3 dir = Quaternion.Euler(0f, 0f, a) * Vector3.up;
                k.Drum(steel, dir.x * 0.11f, 0.02f + dir.y * 0.11f, 0.72f + i * 0.055f, 0.03f, 0.05f, 0.03f, new Vector3(0f, 0f, a));
            }
            k.Done("Nails");
        }
    }
}
