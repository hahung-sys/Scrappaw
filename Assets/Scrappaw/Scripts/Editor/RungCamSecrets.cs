#if UNITY_EDITOR
using UnityEngine;
using Scrappaw.Gameplay;
using static Scrappaw.Editor.PropLibrary;
using static Scrappaw.Editor.DistrictBuilder;

namespace Scrappaw.Editor
{
    // What there is to find out in the forest: crows, strings of cans, the ranger's papers, loose ground, an old
    // blockhouse behind a cracked wall and the gate with its bolt on the inside.
    public static partial class RungCamBuilder
    {
        /// <summary>Things with a script. Their looks come later, with those of everything else one can use.</summary>
        private static void MakeSecrets(Transform root)
        {
            foreach (PlaceDef note in RungCamLayout.Notes) ScrappawSetupEditor.BuildLoreNote(root, note, Map);
            foreach (PlaceDef dig in RungCamLayout.DigSpots) ScrappawSetupEditor.BuildDigSpot(root, dig, Map);
            ScrappawSetupEditor.BuildCrackedWall(root, RungCamLayout.BlockhouseWall, Map, RungCamLayout.BlockhouseFloor);
            ScrappawSetupEditor.BuildGrenadeBox(root, On(79.6f, 111.1f, 0f));

            Vector2 b = RungCamLayout.Blockhouse;
            ScrappawSetupEditor.MakeLoosePickup(root, On(b.x - 2.2f, b.y + 1f, 0.2f), "gunpowder", "weapon", 1f, 0.6f);
            ScrappawSetupEditor.MakeLoosePickup(root, On(b.x + 0.2f, b.y + 1.2f, 0.2f), "old_watch", "weapon", 1f, 0.4f);
            ScrappawSetupEditor.MakeLoosePickup(root, On(b.x + 2.2f, b.y + 0.8f, 0.2f), "pcb", "tech", 1f, 0.6f);
        }

        private static void BuildSecrets()
        {
            var root = new GameObject("Secrets").transform;
            root.SetParent(_room, false);

            foreach (Vector3 t in RungCamLayout.CrowTrees)
            {
                if (!CalmNow(t.x, t.y, 0.8f)) Debug.LogWarning($"[SCRAPPAW] No room for a crow tree at {t.x}, {t.y}");
                Prop(t.x, t.y, t.z, DeadTree, new Vector3(0.9f, 3f, 0.9f), "Crow_Tree");
                MakeCrows(root, On(t.x, t.y, 0f), t.z);
            }
            foreach (Vector3 t in RungCamLayout.CanLines) MakeCanLine(root, t);

            // The blockhouse: brick on all sides, the way in has been walled up
            Vector2 b = RungCamLayout.Blockhouse;
            const float w = 7f, d = 6f, h = 2.6f, thick = 0.4f, gap = CrackedWall.Width;
            Blockhouse(Put(b.x, b.y));
            Building("BlockhouseRoof", b.x, b.y, BlockhouseRoof, Span(-w * 0.5f, w * 0.5f, 0f, 3.2f, -d * 0.5f, d * 0.5f));
            Block("Bunker_Back", b.x, 0f, b.y + (d - thick) * 0.5f, 0f, new Vector3(w, h, thick));
            foreach (float s in new[] { -1f, 1f })
            {
                Block("Bunker_Side", b.x + s * (w - thick) * 0.5f, 0f, b.y, 0f, new Vector3(thick, h, d));
                Block("Bunker_Front", b.x + s * (w + gap) * 0.25f, 0f, b.y - (d - thick) * 0.5f, 0f, new Vector3((w - gap) * 0.5f, h, thick));
            }
            for (float x = -2.6f; x <= 2.6f; x += 1.3f)
                for (float z = -2f; z <= 2f; z += 1.3f) Taken.Add(new Vector3(b.x + x, b.y + z, 0.9f));
            Lantern(On(b.x, b.y + 0.6f, 2.1f), 7f, 8f);

            MakeGate(root);
            foreach (PlaceDef dig in RungCamLayout.DigSpots) Taken.Add(new Vector3(dig.x, dig.z, 1.4f));
            foreach (PlaceDef note in RungCamLayout.Notes) Taken.Add(new Vector3(note.x, note.z, 0.6f));
        }

        // Where the ends of the branches of DeadTree are
        private static readonly Vector3[] Perches =
        {
            new Vector3(-1.5f, 3f, -0.5f), new Vector3(1.4f, 3.3f, -0.4f), new Vector3(-0.9f, 3.9f, 0.5f),
            new Vector3(1f, 4.2f, 0.4f), new Vector3(0.2f, 3.5f, -1.3f), new Vector3(-0.3f, 4.6f, -0.2f)
        };

        private static void MakeCrows(Transform parent, Vector3 at, float yaw)
        {
            var go = new GameObject("CrowFlock");
            go.transform.SetParent(parent, false);
            go.transform.SetPositionAndRotation(at, Quaternion.Euler(0f, yaw, 0f));
            var crows = new Transform[Perches.Length];
            for (int i = 0; i < crows.Length; i++)
            {
                var crow = new GameObject("Crow_" + i).transform;
                crow.SetParent(go.transform, false);
                foreach (int side in new[] { -1, 1 })
                {
                    GameObject wing = Place(Shared("CrowWing", CrowWing), side < 0 ? "WingL" : "WingR", crow, Vector3.zero, 0f, Vector3.one);
                    wing.transform.localPosition = new Vector3(side * 0.09f, 0.27f, 0.02f);
                }
                Place(Shared("CrowBody", CrowBody), "Body", crow, Vector3.zero, 0f, Vector3.one).transform.localPosition = Vector3.zero;
                crow.localPosition = Perches[i];
                crow.localRotation = Quaternion.Euler(0f, i * 67 % 120 - 60f - yaw, 0f); // most of them look towards the camera
                crow.localScale = Vector3.one * (1f + i % 3 * 0.08f);
                crows[i] = crow;
            }
            go.AddComponent<CrowFlock>().crows = crows;
        }

        private static void MakeCanLine(Transform parent, Vector3 t)
        {
            var go = new GameObject("TinCanLine");
            go.transform.SetParent(parent, false);
            go.transform.SetPositionAndRotation(On(t.x, t.y, 0f), Quaternion.Euler(0f, t.z, 0f));
            var reach = go.AddComponent<SphereCollider>();
            reach.isTrigger = true;
            reach.radius = 0.8f;
            var line = go.AddComponent<TinCanLine>();
            foreach (float s in new[] { -1f, 1f })
            {
                var post = new GameObject("Post");
                post.transform.SetParent(go.transform, false);
                post.transform.localPosition = new Vector3(s * line.half, 0f, 0f);
                Place(Shared("CanPost", CanPost), "Look", post.transform, post.transform.position, t.z + s * 20f, Vector3.one);
                var box = post.AddComponent<BoxCollider>();
                box.center = new Vector3(0f, 0.5f, 0f);
                box.size = new Vector3(0.3f, 1f, 0.3f);
                Taken.Add(new Vector3(post.transform.position.x, post.transform.position.z, 0.5f));
            }
            for (float x = -2.4f; x <= 2.4f; x += 1.2f)
            {
                Vector3 p = go.transform.TransformPoint(new Vector3(x, 0f, 0f));
                Taken.Add(new Vector3(p.x, p.z, 0.7f));
            }
            line.hung = Place(Shared("CanString", CanString), "Hung", go.transform, go.transform.position, t.z, Vector3.one);
            line.fallen = Place(Shared("CanStringDown", CanStringDown), "Fallen", go.transform, go.transform.position, t.z, Vector3.one);
            line.fallen.SetActive(false);
        }

        /// <summary>The way out of the back of the camp, straight to the timber yard.</summary>
        private static void MakeGate(Transform parent)
        {
            PlaceDef g = RungCamLayout.CampGate;
            var at = new Vector3(g.x, Map.Top(g.x, g.z), g.z);
            const float hinge = 1.25f;
            var go = new GameObject("OneWayGate_" + g.id);
            go.transform.SetParent(parent, false);
            go.transform.SetPositionAndRotation(at, Quaternion.Euler(0f, g.yaw, 0f));
            Place(Shared("CampGateFrame", CampGateFrame), "Frame", go.transform, at, g.yaw, Vector3.one);
            foreach (float s in new[] { -1.45f, 1.45f }) Block("Gate_Post", at.x + s, at.y, at.z, 0f, new Vector3(0.4f, 2.4f, 0.4f));
            var reach = go.AddComponent<SphereCollider>();
            reach.isTrigger = true;
            reach.radius = 1f;
            ScrappawSetupEditor.AddBoxObstacle(go, new Vector3(0f, 0.9f, 0f), new Vector3(2.6f, 1.8f, 0.5f));

            GameObject leaf = Place(Shared("CampGateLeaf", CampGateLeaf), "Leaf", go.transform, Vector3.zero, 0f, Vector3.one);
            leaf.transform.localPosition = new Vector3(-hinge, 0f, 0f);
            leaf.transform.localRotation = Quaternion.identity;
            var body = leaf.AddComponent<BoxCollider>();
            body.center = new Vector3(hinge, 1.1f, 0f);
            body.size = new Vector3(2.5f, 2.2f, 0.24f);
            var gate = go.AddComponent<OneWayGate>();
            gate.placeId = g.id;
            gate.gateName = "Cổng sau Trại Phỉ";
            gate.leaf = leaf.transform;

            foreach (var (x, length) in new[] { (-67.45f, 3.9f), (-73.6f, 2.6f) })
                Prop(x, g.z, 0f, k => Palisade(k, length), new Vector3(length, 1.5f, 0.35f), "Palisade");
        }
    }
}
#endif
