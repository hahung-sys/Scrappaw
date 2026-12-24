using UnityEngine;

namespace Scrappaw.Gameplay
{
    /// <summary>Lets the ripples of a water surface drift with the stream.</summary>
    [RequireComponent(typeof(Renderer))]
    public class WaterFlow : MonoBehaviour
    {
        public Vector2 speed = new Vector2(0.03f, 0.012f);
        private static readonly int Ripples = Shader.PropertyToID("_BaseMap");
        private Material _mat;

        private void Awake() => _mat = GetComponent<Renderer>().material; // a copy: the asset stays as it is

        private void Update() => _mat.SetTextureOffset(Ripples, new Vector2(Mathf.Repeat(Time.time * speed.x, 1f), Mathf.Repeat(Time.time * speed.y, 1f)));

        private void OnDestroy()
        {
            if (_mat != null) Destroy(_mat);
        }
    }
}
