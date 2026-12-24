namespace Scrappaw.Data
{
    /// <summary>
    /// Everything in the bunker with a window of its own. The altar, the trophy case and the gun rack are there from
    /// the start; the others are built and have a price in <see cref="StationCatalog"/>.
    /// </summary>
    public enum StationId { None, Miner, Market, Medic, Skills, Altar, Gate, Range, Trophies, Rack }

    /// <summary>The four branches of the training station.</summary>
    public enum SkillId { Reload, Steps, Calm, Hands }
}
