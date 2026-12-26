using UnityEngine;
using Scrappaw.Core;

namespace Scrappaw.Gameplay
{
    /// <summary>
    /// A cellar under the map. Its rooms are built beside the map on the same level, so neither noise nor bullets nor the
    /// question for the ground mix up what lies on top of each other: only the hatch leads there.
    /// </summary>
    public class CellarDef
    {
        public Rect area;            // where its rooms are built
        public Vector3 hatch, foot;  // where the cat stands above and at the foot of the ladder
        public MapZoneDef zone;

        public bool Contains(Vector3 p) => area.Contains(new Vector2(p.x, p.z));
    }

    /// <summary>One end of the ladder between a map and its cellar.</summary>
    public class CellarPortal : MapInteractable
    {
        public bool down; // leads down
        public string prompt = ""; // where it leads; empty: the forest

        public override string GetPrompt(PlayerController p) => prompt != "" ? prompt : down ? "[Giữ E] Mở nắp xuống Hầm Quân Nhu" : "[Giữ E] Leo thang lên sân Kho Quân Nhu";
        public override bool CanInteract(PlayerController p) => RaidMaps.Here.cellar != null;
        public override float GetHoldDuration(PlayerController p) => 1.3f;
        public override void OnHoldStart(PlayerController p) => AudioSynth.PlayAt("door", transform.position, 0.4f, 0.1f);

        public override void Interact(PlayerController p)
        {
            CellarDef c = RaidMaps.Here.cellar;
            GameManager.Instance?.TakePassage(down ? c.foot : c.hatch, 180f);
        }
    }
}
