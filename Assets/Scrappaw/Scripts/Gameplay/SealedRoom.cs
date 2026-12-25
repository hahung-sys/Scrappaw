using System.Collections.Generic;
using UnityEngine;

namespace Scrappaw.Gameplay
{
    /// <summary>The way into a room that is shut until somebody unlocks, breaks or blows it open.</summary>
    public abstract class SealedRoom : MapInteractable
    {
        [Tooltip("The room behind it on the ground (x, z): nothing in there can be reached through the walls while it is shut. Empty: walls are thick enough")]
        public Rect room;
        public bool IsOpen { get; protected set; }

        private static readonly List<SealedRoom> Rooms = new List<SealedRoom>();

        /// <summary>The thing lies in a shut room and whoever reaches for it stands outside.</summary>
        public static bool Bars(Vector3 thing, Vector3 who)
        {
            foreach (SealedRoom way in Rooms)
                if (!way.IsOpen && way.room.Contains(new Vector2(thing.x, thing.z)) && !way.room.Contains(new Vector2(who.x, who.z))) return true;
            return false;
        }

        protected virtual void OnEnable() => Rooms.Add(this);
        protected virtual void OnDisable() => Rooms.Remove(this);
    }
}
