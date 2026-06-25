using System.Collections.Generic;

namespace PoeModDataLib.Api;

/// <summary>
/// Public, read-only query surface over the RePoE-fork PoE1 dataset.
///
/// Other plugins reference <c>PoeModDataLib.dll</c> and reach this through
/// <see cref="PoeModData.Instance"/> - a single shared instance per HUD process (one download, one
/// parse, shared by every consumer).
///
/// The full query API (bases, mods, eligibility/probability, stat translation, essences/fossils/bench,
/// live-item identification) is added in later phases. Phase 1 only establishes the stable entry point
/// and load state so consumers can be written against it.
/// </summary>
public interface IPoeModData
{
    /// <summary>Game build of the loaded dataset (RePoE-fork <c>version.txt</c>), or null if not loaded yet.</summary>
    string DataVersion { get; }

    /// <summary>True once the dataset is downloaded, parsed and ready to query.</summary>
    bool IsReady { get; }

    /// <summary>Human-readable one-line status for the settings panel and diagnostics.</summary>
    string Status { get; }

    // ---- Bases ----

    /// <summary>The base item at <paramref name="metadataPath"/>, or null if unknown / not ready.</summary>
    BaseInfo GetBase(string metadataPath);

    /// <summary>First base with this display name (case-insensitive), or null.</summary>
    BaseInfo FindBaseByName(string name);

    /// <summary>All bases of an item class (e.g. "Body Armour", "Ring"); empty if none / not ready.</summary>
    IReadOnlyList<BaseInfo> BasesOfClass(string itemClass);

    /// <summary>All item classes that have craftable bases, sorted.</summary>
    IReadOnlyList<string> ItemClasses();

    // ---- Mods ----

    /// <summary>The mod with this id (e.g. "Strength1"), or null if unknown / not ready.</summary>
    ModInfo GetMod(string id);

    /// <summary>All mods of a generation type ("prefix", "suffix", "enchantment", "searing_exarch_implicit",
    /// …), optionally restricted to one mod domain ("item", "flask", …). For building mod ladders.</summary>
    IReadOnlyList<ModInfo> ModsOfGenerationType(string generationType, string domain = null);

    /// <summary>The resolved spawn weight of a mod on an item with the given tag set (0 = cannot roll). The
    /// single source of truth for spawn-weight eligibility - consumers delegate here instead of reimplementing it.</summary>
    int SpawnWeight(string modId, IReadOnlyCollection<string> tags);

    // ---- Eligibility ----

    /// <summary>
    /// The mods that can roll on a base, with each mod's spawn weight and its probability within its
    /// generation type. Optionally restrict to one generation type ("prefix"/"suffix"/"enchantment"/
    /// "searing_exarch_implicit"/…), drop mods above <paramref name="itemLevel"/>, or pass an
    /// <paramref name="influence"/> ("Shaper"/"Elder"/"Hunter"/"Crusader"/"Warlord"/"Redeemer") to get only
    /// the mods that influence unlocks. Spawn-weight engine, verified against mods_by_base. Empty if not ready.
    /// </summary>
    IReadOnlyList<EligibleMod> EligibleMods(string basePath, string generationType = null, int? itemLevel = null, string influence = null);

    /// <summary>The base's implicit modifiers, resolved to mods. Empty if none / not ready.</summary>
    IReadOnlyList<ModInfo> ImplicitMods(string basePath);

    /// <summary>True if the mod can only be obtained via essences (never rolls normally).</summary>
    bool IsEssenceMod(string modId);

    /// <summary>Runtime classification of a mod for matching a live item's mod against a requirement.</summary>
    ModClassification ClassifyMod(string modId);

    // ---- Stat translation ----

    /// <summary>Renders a set of stat id -> value into item text lines (multi-id lines are rendered once,
    /// hidden stats omitted). Empty if not ready.</summary>
    IReadOnlyList<StatLine> TranslateStats(IReadOnlyDictionary<string, double> statValues);

    /// <summary>Convenience: the line a single stat renders to at <paramref name="value"/>, or null.</summary>
    string TranslateStat(string statId, double value);

    /// <summary>Reverse: the stat ids (and parsed numbers) a rendered item line maps to; empty if none.</summary>
    IReadOnlyList<StatTextMatch> MatchStatText(string renderedLine);

    /// <summary>The official trade-API stat id for a stat id (e.g. "explicit.stat_…"), or null.</summary>
    string TradeStatId(string statId);

    // ---- Tier ladders ----

    /// <summary>Every mod sharing a group (a mutually-exclusive family), ordered low -> high required level
    /// (i.e. worst -> best tier). Empty if unknown / not ready.</summary>
    IReadOnlyList<ModInfo> ModGroup(string group);

    /// <summary>The tier a mod occupies among its group's tiers eligible on a base (Tier 1 = best), or null
    /// if the mod can't normally roll there. The join from a live item: pass the item's base path and the
    /// mod's id (which equals ExileCore's mod Key).</summary>
    ModTierInfo TierOf(string basePath, string modId);

    /// <summary>The full PoeDB-style modifier table for a base: every eligible prefix and suffix mod family,
    /// each as a tier ladder (Tier 1 = best) in English with ilvl, weight and probability. Optionally gated
    /// to an item level, or to one <paramref name="influence"/> (returns only that influence's unlocked
    /// families). This is the "select a base, browse all rollable mods and tiers" view. Null if not ready;
    /// empty sections if the base is uncraftable.</summary>
    ModTable GetModTable(string basePath, int? itemLevel = null, string influence = null);

    /// <summary>The eligible mod families on a base for one generation type ("prefix"/"suffix"/"enchantment"/
    /// "searing_exarch_implicit"/…), optionally for one influence (returns only that influence's unlocked
    /// families). Each family is a tier ladder. The building block behind the picker's sections.</summary>
    IReadOnlyList<ModFamily> ModFamiliesFor(string basePath, string generationType, string influence = null);

    // ---- Crafting methods ----

    /// <summary>All essences. Lazy: parses essences.json on first call.</summary>
    IReadOnlyList<EssenceInfo> Essences();

    /// <summary>An essence by metadata key or display name (case-insensitive), or null.</summary>
    EssenceInfo GetEssence(string keyOrName);

    /// <summary>The mod id an essence forces on a given item class, or null.</summary>
    string EssenceModFor(string essenceKeyOrName, string itemClass);

    /// <summary>Every essence that forces a mod on an item class, as pickable options (name, tier, mod).</summary>
    IReadOnlyList<EssenceOption> EssenceOptionsFor(string itemClass);

    /// <summary>All fossils. Lazy: parses fossils.json on first call.</summary>
    IReadOnlyList<FossilInfo> Fossils();

    /// <summary>Crafting-bench options, optionally filtered to those usable on an item class. Lazy.</summary>
    IReadOnlyList<BenchCraft> BenchCrafts(string itemClass = null);

    /// <summary>The cluster-jewel "added small passive" types in game index order - Large's, then Medium's, then
    /// Small's, flattened from cluster_jewels.json. The 1-based position equals a live cluster jewel's
    /// <c>LocalJewelExpansionPassiveNodeIndex</c>. Lazy; empty if not ready.</summary>
    IReadOnlyList<ClusterJewelPassive> ClusterJewelPassives();
}
