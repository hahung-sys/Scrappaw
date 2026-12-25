using UnityEngine;
using Scrappaw.Core;

namespace Scrappaw.Gameplay
{
    /// <summary>What makes a cat the old blacksmith: leather apron and gloves, goggles, a rag on the head, soot and the hammer.</summary>
    public static class BlacksmithModel
    {
        public static void Dress(CatRigRefs rig)
        {
            if (rig == null || rig.bodyRoot == null || rig.head == null) return;
            Material leather = Palette.MakeToyMaterial(Color.Lerp(Palette.PropCrateWood, Palette.WallTrim, 0.55f), 0.3f, 0.05f);
            Material strap = Palette.MakeToyMaterial(Palette.WallTrim, 0.28f, 0.06f);
            Material rag = Palette.MakeToyMaterial(Palette.PropAwningWarm, 0.16f, 0f);
            Material iron = Palette.MakeToyMaterial(Palette.PropMetalDark, 0.45f, 0.6f);
            Material steel = Palette.MakeToyMaterial(Palette.TurtleMetal, 0.55f, 0.65f);
            Material brass = Palette.MakeToyMaterial(Palette.BossGold, 0.6f, 0.7f);
            Material soot = Palette.MakeToyMaterial(Palette.BossBlack, 0.12f, 0f);
            Material wood = Palette.MakeToyMaterial(Palette.PropCrateWood, 0.24f, 0.04f);
            Material ember = Palette.MakeToyMaterial(Palette.LanternAmber, 0.4f, 0f, Palette.LanternAmber * 1.3f);

            Transform root = rig.bodyRoot, head = rig.head;
            void Part(PrimitiveType type, Transform on, Material m, Vector3 at, Vector3 size, Vector3 turn = default) => CatModelBuilder.MakePart(type, "Smith", on, m, at, size, Quaternion.Euler(turn));

            // Apron from the chest to the knees, held by straps that cross on the back
            Part(PrimitiveType.Cube, root, leather, new Vector3(0f, 0.12f, 0.36f), new Vector3(0.5f, 0.42f, 0.09f), new Vector3(-7f, 0f, 0f));
            Part(PrimitiveType.Cube, root, leather, new Vector3(0f, -0.24f, 0.38f), new Vector3(0.74f, 0.5f, 0.09f), new Vector3(7f, 0f, 0f));
            Part(PrimitiveType.Cube, root, leather, new Vector3(-0.36f, -0.24f, 0.24f), new Vector3(0.09f, 0.48f, 0.3f), new Vector3(0f, 24f, 0f));
            Part(PrimitiveType.Cube, root, leather, new Vector3(0.36f, -0.24f, 0.24f), new Vector3(0.09f, 0.48f, 0.3f), new Vector3(0f, -24f, 0f));
            Part(PrimitiveType.Cube, root, strap, new Vector3(0f, -0.02f, 0.41f), new Vector3(0.66f, 0.09f, 0.07f));
            Part(PrimitiveType.Cube, root, brass, new Vector3(0f, -0.02f, 0.455f), new Vector3(0.14f, 0.13f, 0.04f));
            Part(PrimitiveType.Cube, root, strap, new Vector3(-0.2f, 0.36f, 0.16f), new Vector3(0.09f, 0.08f, 0.5f), new Vector3(-28f, 12f, 0f));
            Part(PrimitiveType.Cube, root, strap, new Vector3(0.2f, 0.36f, 0.16f), new Vector3(0.09f, 0.08f, 0.5f), new Vector3(-28f, -12f, 0f));
            Part(PrimitiveType.Cube, root, strap, new Vector3(0f, 0.1f, -0.38f), new Vector3(0.09f, 0.62f, 0.05f), new Vector3(0f, 0f, 34f));
            Part(PrimitiveType.Cube, root, strap, new Vector3(0f, 0.1f, -0.39f), new Vector3(0.09f, 0.62f, 0.05f), new Vector3(0f, 0f, -34f));
            // Patches of old cloth and tongs in the belt
            Part(PrimitiveType.Cube, root, rag, new Vector3(0.2f, -0.3f, 0.435f), new Vector3(0.18f, 0.2f, 0.03f), new Vector3(7f, 0f, 9f));
            Part(PrimitiveType.Cube, root, iron, new Vector3(-0.42f, -0.16f, 0.12f), new Vector3(0.05f, 0.56f, 0.05f), new Vector3(8f, 0f, 6f));
            Part(PrimitiveType.Cube, root, iron, new Vector3(-0.44f, -0.16f, 0.2f), new Vector3(0.05f, 0.56f, 0.05f), new Vector3(-8f, 0f, 6f));
            Part(PrimitiveType.Sphere, root, ember, new Vector3(-0.45f, -0.45f, 0.16f), new Vector3(0.12f, 0.1f, 0.12f));

            // Rag knotted around the head, goggles pushed up, burnt fur
            Part(PrimitiveType.Sphere, head, rag, new Vector3(0f, 0.27f, -0.06f), new Vector3(0.94f, 0.5f, 0.92f));
            Part(PrimitiveType.Cube, head, rag, new Vector3(-0.12f, 0.12f, -0.56f), new Vector3(0.16f, 0.36f, 0.05f), new Vector3(28f, 0f, 14f));
            Part(PrimitiveType.Cube, head, rag, new Vector3(0.12f, 0.1f, -0.56f), new Vector3(0.16f, 0.32f, 0.05f), new Vector3(34f, 0f, -18f));
            for (int s = -1; s <= 1; s += 2)
            {
                Part(PrimitiveType.Cylinder, head, brass, new Vector3(s * 0.19f, 0.31f, 0.4f), new Vector3(0.28f, 0.05f, 0.28f), new Vector3(62f, 0f, 0f));
                Part(PrimitiveType.Cylinder, head, soot, new Vector3(s * 0.19f, 0.335f, 0.415f), new Vector3(0.2f, 0.05f, 0.2f), new Vector3(62f, 0f, 0f));
                Part(PrimitiveType.Cube, head, soot, new Vector3(s * 0.3f, 0.2f, 0.42f), new Vector3(0.2f, 0.05f, 0.05f), new Vector3(0f, s * 20f, s * -14f)); // heavy brows
                Part(PrimitiveType.Cube, head, soot, new Vector3(s * 0.2f, -0.24f, 0.5f), new Vector3(0.24f, 0.05f, 0.04f), new Vector3(0f, 0f, s * -24f)); // moustache
            }
            Part(PrimitiveType.Sphere, head, soot, new Vector3(0.26f, -0.06f, 0.42f), new Vector3(0.2f, 0.14f, 0.08f));
            // One shoulder is a piece of scrap
            Part(PrimitiveType.Sphere, root, iron, new Vector3(-0.42f, 0.3f, 0f), new Vector3(0.36f, 0.26f, 0.42f), new Vector3(0f, 0f, 20f));
            Part(PrimitiveType.Sphere, root, brass, new Vector3(-0.5f, 0.38f, 0.12f), Vector3.one * 0.07f);

            // Sledgehammer: grip on the origin, along +Z, both paws in thick gloves
            Transform hand = rig.meleeVisual.transform;
            foreach (Transform t in hand)
                if (t.name == "Blade" || t.name == "Handle") t.gameObject.SetActive(false);
                else if (t.name == "Paw")
                {
                    t.GetComponent<Renderer>().sharedMaterial = leather;
                    t.localScale = Vector3.one * 0.3f;
                }
            Part(PrimitiveType.Cylinder, hand, wood, new Vector3(0f, 0.02f, 0.44f), new Vector3(0.1f, 0.78f, 0.1f), new Vector3(90f, 0f, 0f));
            Part(PrimitiveType.Sphere, hand, leather, new Vector3(0f, 0.02f, 0.42f), Vector3.one * 0.27f);
            Part(PrimitiveType.Cylinder, hand, rag, new Vector3(0f, 0.02f, -0.22f), new Vector3(0.13f, 0.12f, 0.13f), new Vector3(90f, 0f, 0f));
            Part(PrimitiveType.Cube, hand, iron, new Vector3(0f, 0f, 1.2f), new Vector3(0.3f, 0.62f, 0.32f));
            Part(PrimitiveType.Cube, hand, steel, new Vector3(0f, -0.33f, 1.2f), new Vector3(0.34f, 0.1f, 0.36f));
            Part(PrimitiveType.Cube, hand, steel, new Vector3(0f, 0.33f, 1.2f), new Vector3(0.34f, 0.1f, 0.36f));
            Part(PrimitiveType.Cube, hand, brass, new Vector3(0f, 0f, 1.2f), new Vector3(0.32f, 0.1f, 0.34f));
        }
    }
}
