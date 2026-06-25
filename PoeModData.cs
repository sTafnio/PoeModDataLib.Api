using System;
using System.Collections.Generic;

namespace PoeModDataLib.Api;

/// <summary>
/// Process-wide access point to the shared dataset. Lives in the contract assembly
/// (<c>PoeModDataLib.Api.dll</c>) which is loaded once at the HUD root, so this static is shared across
/// plugins. The library plugin calls <see cref="Register"/> in its <c>Initialise()</c>; consumers read
/// <see cref="Instance"/>, which is never null - before the plugin has loaded it returns a not-ready stub.
/// </summary>
public static class PoeModData
{
    private static IPoeModData _instance;

    public static IPoeModData Instance => _instance ?? NotReadyStub.Singleton;

    /// <summary>Called once by the library plugin to publish its implementation.</summary>
    public static void Register(IPoeModData instance) => _instance = instance;
}

/// <summary>The value of <see cref="PoeModData.Instance"/> before the plugin has loaded: not ready, all
/// queries return null/empty rather than throwing.</summary>
internal sealed class NotReadyStub : IPoeModData
{
    public static readonly NotReadyStub Singleton = new();

    public string DataVersion => null;
    public bool IsReady => false;
    public string Status => "PoeModDataLib is not loaded.";

    public BaseInfo GetBase(string metadataPath) => null;
    public BaseInfo FindBaseByName(string name) => null;
    public IReadOnlyList<BaseInfo> BasesOfClass(string itemClass) => Array.Empty<BaseInfo>();
    public IReadOnlyList<string> ItemClasses() => Array.Empty<string>();

    public ModInfo GetMod(string id) => null;
    public IReadOnlyList<ModInfo> ModsOfGenerationType(string generationType, string domain = null) => Array.Empty<ModInfo>();
    public int SpawnWeight(string modId, IReadOnlyCollection<string> tags) => 0;
    public IReadOnlyList<EligibleMod> EligibleMods(string basePath, string generationType = null, int? itemLevel = null, string influence = null) => Array.Empty<EligibleMod>();
    public IReadOnlyList<ModInfo> ImplicitMods(string basePath) => Array.Empty<ModInfo>();
    public bool IsEssenceMod(string modId) => false;
    public ModClassification ClassifyMod(string modId) => null;

    public IReadOnlyList<ModInfo> ModGroup(string group) => Array.Empty<ModInfo>();
    public ModTierInfo TierOf(string basePath, string modId) => null;
    public ModTable GetModTable(string basePath, int? itemLevel = null, string influence = null) => null;
    public IReadOnlyList<ModFamily> ModFamiliesFor(string basePath, string generationType, string influence = null) => Array.Empty<ModFamily>();

    public IReadOnlyList<StatLine> TranslateStats(IReadOnlyDictionary<string, double> statValues) => Array.Empty<StatLine>();
    public string TranslateStat(string statId, double value) => null;
    public IReadOnlyList<StatTextMatch> MatchStatText(string renderedLine) => Array.Empty<StatTextMatch>();
    public string TradeStatId(string statId) => null;

    public IReadOnlyList<EssenceInfo> Essences() => Array.Empty<EssenceInfo>();
    public EssenceInfo GetEssence(string keyOrName) => null;
    public string EssenceModFor(string essenceKeyOrName, string itemClass) => null;
    public IReadOnlyList<EssenceOption> EssenceOptionsFor(string itemClass) => Array.Empty<EssenceOption>();
    public IReadOnlyList<FossilInfo> Fossils() => Array.Empty<FossilInfo>();
    public IReadOnlyList<BenchCraft> BenchCrafts(string itemClass = null) => Array.Empty<BenchCraft>();
    public IReadOnlyList<ClusterJewelPassive> ClusterJewelPassives() => Array.Empty<ClusterJewelPassive>();
}
