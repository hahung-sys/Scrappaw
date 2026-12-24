using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using Scrappaw.Core;
using Scrappaw.Data;
using Scrappaw.Inventory;

namespace Scrappaw.Gameplay
{
    /// <summary>
    /// Marker for objects created during a raid (enemy loot bags, airdrops...).
    /// Everything carrying it is wiped when a new raid starts so the map never accumulates junk.
    /// </summary>
    public class RaidSpawned : MonoBehaviour
    {
        private static readonly List<RaidSpawned> All = new List<RaidSpawned>();
        private void OnEnable() => All.Add(this);
        private void OnDisable() => All.Remove(this);

        public static void CleanupAll()
        {
            for (int i = All.Count - 1; i >= 0; i--)
                if (All[i] != null) Destroy(All[i].gameObject);
            All.Clear();
        }
    }

    /// <summary>
    /// Base class for world interactables driven by PlayerController's [E] logic.
    /// Supports instant press or hold-to-interact (HoldDuration &gt; 0).
    /// </summary>
    public abstract class MapInteractable : MonoBehaviour
    {
        /// <summary>Empty string = nothing to show / not interactable at all.</summary>
        public abstract string GetPrompt(PlayerController p);
        /// <summary>Item ids drawn as icons next to the prompt: what is needed or will be used.</summary>
        public virtual string[] GetPromptIcons(PlayerController p) => null;
        public abstract bool CanInteract(PlayerController p);
        public virtual float GetHoldDuration(PlayerController p) => 0f;
        /// <summary>False when a skill must not shorten the time [E] is held.</summary>
        public virtual bool SkillSpeedsUp => true;
        public virtual void OnHoldStart(PlayerController p) { }
        public abstract void Interact(PlayerController p);
        public virtual void ResetForRaid() { }

        protected static bool CanBreachSteel(PlayerController p) => p != null && p.equippedMelee != null && p.equippedMelee.breachesSteel;
    }
}
