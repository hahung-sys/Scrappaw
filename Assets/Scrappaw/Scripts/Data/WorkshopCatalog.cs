using System.Collections.Generic;

namespace Scrappaw.Data
{
    /// <summary>So many of one item.</summary>
    public readonly struct Need
    {
        public readonly string id;
        public readonly int count;

        public Need(string id, int count)
        {
            this.id = id;
            this.count = count;
        }
    }

    /// <summary>What the next level of a bunker station costs.</summary>
    public class StationUpgrade
    {
        public readonly int cash;
        public readonly Need[] parts;

        public StationUpgrade(int cash, params Need[] parts)
        {
            this.cash = cash;
            this.parts = parts;
        }
    }

    /// <summary>Something made out of scrap: a bundle of rounds, medicine, or an attachment to keep.</summary>
    public class CraftRecipe
    {
        public string id;
        public int amount = 1;
        public int level = 1;
        public Need[] anyOf; // one of these on top of the parts, the first one that is there; null = none
        public Need[] parts;
    }

    /// <summary>
    /// Prices of the bunker upgrades and what the workbench makes. Scarce rounds (.50 and 40 mm) are left out on
    /// purpose: they would no longer be scarce.
    /// </summary>
    public static class WorkshopCatalog
    {
        // The first entry leads to level 2 for the workbench and kitchen, to level 1 for the gym and backpack
        public static readonly StationUpgrade[] Workbench =
        {
            new StationUpgrade(250, new Need("wood", 4), new Need("screw", 4)),
            new StationUpgrade(600, new Need("metal_pipe", 3), new Need("wire", 2), new Need("spark_plug", 1))
        };
        public static readonly StationUpgrade[] Kitchen =
        {
            new StationUpgrade(200, new Need("wood", 3), new Need("tape", 2)),
            new StationUpgrade(450, new Need("metal_pipe", 2), new Need("aa_battery", 3))
        };
        public static readonly StationUpgrade[] Gym =
        {
            new StationUpgrade(150),
            new StationUpgrade(270, new Need("cloth", 2)),
            new StationUpgrade(390, new Need("cloth", 2), new Need("metal_pipe", 1)),
            new StationUpgrade(510, new Need("tape", 2), new Need("metal_pipe", 2))
        };
        public static readonly StationUpgrade[] Backpack =
        {
            new StationUpgrade(180),
            new StationUpgrade(340, new Need("cloth", 3), new Need("tape", 1))
        };

        public static readonly List<CraftRecipe> Recipes = new List<CraftRecipe>
        {
            new CraftRecipe { id = "rounds_pistol", amount = 60, level = 2, parts = new[] { new Need("screw", 2) } },
            new CraftRecipe { id = "rounds_rifle", amount = 60, level = 2, parts = new[] { new Need("metal_pipe", 1), new Need("screw", 1) } },
            new CraftRecipe { id = "rounds_shell", amount = 24, level = 2, parts = new[] { new Need("cloth", 1), new Need("screw", 2) } },
            new CraftRecipe { id = "mag_quick", level = 2, parts = new[] { new Need("tape", 2), new Need("screw", 1) } },
            new CraftRecipe { id = "rounds_sniper", amount = 30, level = 3, parts = new[] { new Need("gunpowder", 1), new Need("metal_pipe", 1) } },
            new CraftRecipe { id = "rounds_cell", amount = 30, level = 3, parts = new[] { new Need("aa_battery", 2), new Need("wire", 1) } },
            new CraftRecipe { id = "muz_comp", level = 3, parts = new[] { new Need("metal_pipe", 2), new Need("screw", 2) } },
            new CraftRecipe { id = "opt_scope", level = 3, parts = new[] { new Need("pcb", 1), new Need("metal_pipe", 1) } },
            new CraftRecipe { id = "mag_drum", level = 3, parts = new[] { new Need("metal_pipe", 2), new Need("spark_plug", 1) } },
            new CraftRecipe { id = "ammo_ap", level = 3, parts = new[] { new Need("gunpowder", 1), new Need("screw", 3) } }
        };
    }
}
