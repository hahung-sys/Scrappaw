using System.Collections.Generic;
using UnityEngine;
using Scrappaw.Core;
using Scrappaw.Data;
using Scrappaw.Inventory;

namespace Scrappaw.Gameplay
{
    public class BunkerStation : MonoBehaviour
    {
        public string stationLabel = "Bàn Chế Tạo & Kho Đồ";
        public int targetTabIndex;
        /// <summary>Anything but None: [E] opens this station's own window instead of a tab of the bunker menu.</summary>
        public StationId station;
    }
}
