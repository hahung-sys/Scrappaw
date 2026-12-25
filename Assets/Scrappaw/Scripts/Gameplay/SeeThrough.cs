using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Scrappaw.Gameplay
{
    /// <summary>
    /// Treetops and roofs that stand between the camera and the cat, the spot under the cursor or an enemy that is
    /// after the cat turn into a thin veil. They keep their shadow. The scene builder makes the veil materials as
    /// assets, so builds contain them.
    /// </summary>
    public class SeeThrough : MonoBehaviour
    {
        [Tooltip("What fades, and the space that has to be looked through for it")]
        public Transform[] covers = System.Array.Empty<Transform>();
        public Bounds[] volumes = System.Array.Empty<Bounds>();
        public Material[] solid = System.Array.Empty<Material>(), veil = System.Array.Empty<Material>();

        private const float Thin = 0.2f, Speed = 5f, EnemyRange = 30f;
        private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");

        private class Skin
        {
            public MeshRenderer renderer;
            public Material[] solid, veil;
        }

        private class Cover
        {
            public Bounds volume;
            public Skin[] skins;
            public float alpha = 1f;
        }

        private readonly List<Cover> _covers = new List<Cover>();
        private readonly List<Vector3> _look = new List<Vector3>();
        private MaterialPropertyBlock _block;
        private Camera _cam;

        private void Start()
        {
            _cam = Camera.main;
            _block = new MaterialPropertyBlock();
            var twins = new Dictionary<Material, Material>();
            for (int i = 0; i < solid.Length; i++) twins[solid[i]] = veil[i];
            for (int i = 0; i < covers.Length; i++)
            {
                if (covers[i] == null) continue;
                _covers.Add(new Cover
                {
                    volume = volumes[i],
                    skins = System.Array.ConvertAll(covers[i].GetComponentsInChildren<MeshRenderer>(true), r =>
                    {
                        Material[] own = r.sharedMaterials;
                        return new Skin { renderer = r, solid = own, veil = System.Array.ConvertAll(own, m => twins.TryGetValue(m, out Material v) ? v : m) };
                    })
                });
            }
        }

        private void LateUpdate()
        {
            var p = PlayerController.Instance;
            if (p == null || _cam == null) return;
            Vector3 eye = _cam.transform.position, cat = p.transform.position + Vector3.up * 0.8f;
            _look.Clear();
            _look.Add(cat);
            if (Mouse.current != null) _look.Add(RaidMaps.Here.UnderRay(_cam.ScreenPointToRay(Mouse.current.position.ReadValue()), 0.7f));
            foreach (EnemyAI e in EnemyAI.ActiveEnemies)
                if (e != null && e.IsAlive && !e.IsUnaware && (e.transform.position - cat).sqrMagnitude < EnemyRange * EnemyRange) _look.Add(e.transform.position + Vector3.up * 0.8f);

            foreach (Cover c in _covers)
            {
                float alpha = Mathf.MoveTowards(c.alpha, Hides(c.volume, eye) ? Thin : 1f, Speed * Time.unscaledDeltaTime);
                if (alpha == c.alpha) continue;
                bool wasSolid = c.alpha == 1f;
                c.alpha = alpha;
                foreach (Skin s in c.skins) Show(s, alpha, wasSolid);
            }
        }

        private void Show(Skin s, float alpha, bool wasSolid)
        {
            if (s.renderer == null) return;
            if (wasSolid) s.renderer.sharedMaterials = s.veil;
            if (alpha == 1f) s.renderer.sharedMaterials = s.solid;
            for (int m = 0; m < s.solid.Length; m++)
            {
                if (alpha == 1f)
                {
                    s.renderer.SetPropertyBlock(null, m);
                    continue;
                }
                if (!s.solid[m].HasProperty(BaseColor)) continue;
                Color color = s.solid[m].GetColor(BaseColor);
                color.a *= alpha;
                _block.SetColor(BaseColor, color);
                s.renderer.SetPropertyBlock(_block, m);
            }
        }

        private bool Hides(Bounds b, Vector3 eye)
        {
            foreach (Vector3 point in _look)
            {
                Vector3 way = point - eye;
                if (b.IntersectRay(new Ray(eye, way), out float at) && at < way.magnitude) return true;
            }
            return false;
        }
    }
}
