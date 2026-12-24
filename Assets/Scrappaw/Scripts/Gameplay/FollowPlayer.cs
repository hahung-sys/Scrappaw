using UnityEngine;

namespace Scrappaw.Gameplay
{
    /// <summary>Keeps falling leaves and dust around the player, so the whole map does not need particles.</summary>
    public class FollowPlayer : MonoBehaviour
    {
        private void LateUpdate()
        {
            if (PlayerController.Instance == null) return;
            Vector3 p = PlayerController.Instance.transform.position;
            transform.position = new Vector3(p.x, RaidMaps.Here.GroundBelow(p), p.z);
        }
    }
}
