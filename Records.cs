using System.Collections.Generic;

namespace PoeModDataLib.Api;

// Public, read-only projections returned by the query API. These are stable, clean shapes - consumers
// never see the raw generated DTOs in Model/.

/// <summary>One rolled stat of a mod: the stat id and its inclusive roll range for this tier.</summary>
public sealed record StatRange(string Id, int Min, int Max);

/// <summary>A tag/weight entry: this mod can roll at <paramref name="Weight"/> on items carrying the tag
/// (first-match-wins; weight 0 blocks). Order is significant.</summary>
public sealed record SpawnWeight(string Tag, int Weight);

/// <summary>Attribute/level requirements to use a base item (null fields are 0).</summary>
public sealed record ItemRequirements(int Strength, int Dexterity, int Intelligence, int Level);

/// <summary>A modifier from mods.json.</summary>
public sealed record ModInfo(
    string Id,
    string Name,
    string Domain,
    string GenerationType,                 // "prefix", "suffix", "unique", "essence", …
    IReadOnlyList<string> Groups,          // mutually-exclusive families (one per group at a time)
    string Type,
    bool IsEssenceOnly,
    int RequiredLevel,
    IReadOnlyList<string> AddsTags,
    IReadOnlyList<string> ImplicitTags,
    IReadOnlyList<SpawnWeight> SpawnWeights,
    IReadOnlyList<StatRange> Stats,
    string Text);

/// <summary>Selected fields from a base item's "properties" block (base_items.json). For currency the
/// <paramref name="Directions"/> text is the cleanest "what does this do" signal - e.g. "Right click this
/// item then left click a rare item to apply it." vs a Portal Scroll's "Right click on this item to use it."
/// Null for bases with no properties block.</summary>
public sealed record ItemProperties(string Description, string Directions, int StackSize);

/// <summary>A base item type from base_items.json.</summary>
public sealed record BaseInfo(
    string Path,                           // metadata path (the id used across the API)
    string Name,
    string ItemClass,
    string Domain,
    IReadOnlyList<string> Tags,
    IReadOnlyList<string> Implicits,
    int DropLevel,
    ItemRequirements Requirements,         // null for items without requirements (e.g. currency)
    string ReleaseState,
    ItemProperties Properties);            // null for bases with no "properties" block

/// <summary>
/// A mod that can roll on a given base, with the spawn weight that applies to that base and its
/// probability within its generation type (weight / sum of weights of the same generation type in the
/// returned pool).
/// </summary>
public sealed record EligibleMod(
    string ModId,
    string GenerationType,
    string Group,
    int Weight,
    double Probability,
    ModInfo Mod);

/// <summary>Where a mod ranks among its group's tiers eligible on a base (Tier 1 = best/highest).</summary>
public sealed record ModTierInfo(int Tier, int OfTiers, ModInfo Mod);

// PoeDB-style "modifiers for this base" view: a base -> prefix/suffix sections -> mod families -> tiers.

/// <summary>One tier row in a mod family (Tier 1 = best). <see cref="Text"/> is RePoE's English range text
/// (e.g. "+(175-189) to maximum Life").</summary>
public sealed record ModTierRow(
    int Tier,
    string ModId,
    string Name,                  // affix name, e.g. "Prime", "of the Brute"
    int RequiredLevel,            // item level the tier needs
    int Weight,
    double Probability,
    string Text);

/// <summary>A mod family (one group = a mutually-exclusive ladder), with its tiers best-first.</summary>
public sealed record ModFamily(
    string Group,
    string Display,               // English label with rolls stripped, e.g. "+# to maximum Life"
    IReadOnlyList<ModTierRow> Tiers);

/// <summary>Every prefix and suffix mod family that can roll on a base, each a tier ladder.</summary>
public sealed record ModTable(
    string BasePath,
    IReadOnlyList<ModFamily> Prefixes,
    IReadOnlyList<ModFamily> Suffixes);

/// <summary>A rendered translation line and the stat ids it covers.</summary>
public sealed record StatLine(string Text, IReadOnlyList<string> StatIds);

/// <summary>A reverse match: the stat ids a rendered line maps to, the numbers parsed from it (in
/// placeholder order), and the trade-API stat id if any.</summary>
public sealed record StatTextMatch(IReadOnlyList<string> StatIds, IReadOnlyList<double> Values, string TradeId);

/// <summary>A tag/weight entry used by fossils to bias the mod pool.</summary>
public sealed record TagWeight(string Tag, int Weight);

/// <summary>An essence: the mod it forces, per item class.</summary>
public sealed record EssenceInfo(
    string Key,
    string Name,
    int Tier,
    int Level,
    int? ItemLevelRestriction,
    bool IsCorruptionOnly,
    IReadOnlyDictionary<string, string> ModByItemClass);   // item class -> forced mod id

/// <summary>A fossil and how it reshapes the mod pool.</summary>
public sealed record FossilInfo(
    string Key,
    string Name,
    IReadOnlyList<TagWeight> PositiveModWeights,
    IReadOnlyList<TagWeight> NegativeModWeights,
    IReadOnlyList<string> ForcedMods,
    IReadOnlyList<string> AddedMods,
    IReadOnlyList<string> AllowedTags,
    IReadOnlyList<string> ForbiddenTags,
    bool ChangesQuality,
    bool RollsLucky);

/// <summary>An essence as a pickable option for one item class: the mod it forces there, plus its tier.</summary>
public sealed record EssenceOption(
    string EssenceName,
    string EssenceKey,
    int Tier,
    bool IsCorruptionOnly,
    string ModId,
    ModInfo Mod);

/// <summary>Runtime classification of a mod (for matching a live item's mod against a requirement):
/// its family, slot, a local/global-aware stat signature, and essence/influence flags.</summary>
public sealed record ModClassification(
    string ModId,
    string Group,
    string GenerationType,
    string StatSig,                       // "statId:L|statId2:G" (L=local, G=global)
    bool IsEssenceOnly,
    string Influence,                     // "Shaper"/"Elder"/… if influence-gated, else null
    IReadOnlyList<string> StatIds,
    bool IsLocal);

/// <summary>One cluster-jewel "added small passive" type: its jewel size ("Large"/"Medium"/"Small"), display
/// name, the spawn tag the rollable notables/mods gate on, and the granted stat-text lines. The list from
/// <see cref="IPoeModData.ClusterJewelPassives"/> is in the game's passive-type index order, so the 1-based
/// position equals the live item's <c>LocalJewelExpansionPassiveNodeIndex</c>.</summary>
public sealed record ClusterJewelPassive(string Size, string Name, string Tag, IReadOnlyList<string> StatText);

/// <summary>A crafting-bench option (the mod/enchant it can add, the classes it applies to, and the cost).</summary>
public sealed record BenchCraft(
    string AddsModId,
    string AddsEnchantModId,
    IReadOnlyList<string> ItemClasses,
    IReadOnlyDictionary<string, int> Cost,    // currency metadata path -> count
    int BenchTier,
    string Master);
