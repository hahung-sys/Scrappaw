using System.Collections.Generic;
using UnityEngine;
using Scrappaw.Gameplay;

namespace Scrappaw.Core
{
    /// <summary>
    /// What is carried along while another scene loads. The save file is not involved: until the raid has begun it says
    /// "in the bunker", so a crash on the way costs nothing.
    /// </summary>
    public static class RaidTravel
    {
        public static bool Pending => _data != null;
        public static bool ToRaid { get; private set; }
        public static bool ByLadder { get; private set; } // climbs down into the bunker
        public static string Message { get; private set; }
        public static string StartAt { get; private set; } // signal relay the raid begins at, null: the usual way in
        /// <summary>Set while the scene is loaded again for a game started over.</summary>
        public static GameDifficulty? NewGame;

        /// <summary>News still waiting to be shown when the scene changes.</summary>
        public static readonly Queue<(string text, string[] icons)> News = new Queue<(string, string[])>();

        private static SaveData _data;
        private static ActiveSlotType _slot;
        private static int _throw;
        private static bool _torch;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void Forget()
        {
            _data = null;
            Message = StartAt = null;
            NewGame = null;
            News.Clear();
        }

        public static void Pack(SaveData data, bool toRaid, bool byLadder = false, string message = null, string startAt = null)
        {
            _data = data;
            StartAt = startAt;
            ToRaid = toRaid;
            ByLadder = byLadder;
            Message = message;
            var p = PlayerController.Instance;
            if (p == null) return;
            _slot = p.activeSlot;
            _throw = p.selectedThrowIndex;
            _torch = p.flashlightOn;
        }

        public static SaveData Unpack()
        {
            SaveData data = _data;
            _data = null;
            var p = PlayerController.Instance;
            if (p != null)
            {
                p.activeSlot = _slot;
                p.selectedThrowIndex = _throw;
                p.flashlightOn = _torch;
                if (p.Torch != null) p.Torch.enabled = _torch; // the player may have been set up before this
            }
            return data;
        }
    }
}
