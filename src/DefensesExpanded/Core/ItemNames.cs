using System.Collections.Generic;
using System.Linq;
using ExiledToolkit.Kit;

namespace DefensesExpanded.Core;

/// <summary>The names of the items the default recipes use, so a setting's description can say what its ids are.</summary>
public static class ItemNames
{
    private static readonly IReadOnlyDictionary<int, Phrase> Names = new Dictionary<int, Phrase>
    {
        [20004] = Texts.Materials.ScrapMetal,
        [20104] = Texts.Materials.Wire,
        [20210] = Texts.Materials.ElectronicComponents,
        [20360] = Texts.Materials.FineSheetMetal,
        [20361] = Texts.Materials.IronRod,
        [20362] = Texts.Materials.IronParts,
        [20380] = Texts.Materials.HighVoltageTransformer,
        [20382] = Texts.Materials.BoltAssembly,
        [20385] = Texts.Materials.BarbedSteelStrap,
        [20387] = Texts.Materials.RazorWire,
    };

    /// <summary>"20004 is Scrap Metal and 20361 Iron Rod." for the items in a list, or "" when it names none we know.</summary>
    public static string English(string materials)
    {
        // Only the first says "is": "20004 is Scrap Metal, 20104 Wire and 20210 Electronic Components."
        var named = Known(materials).Select((id, i) => i == 0 ? string.Format(Texts.ItemIs.En, id, Names[id].En) : $"{id} {Names[id].En}").ToList();

        if (named.Count == 0) return "";

        return (named.Count == 1 ? named[0] : string.Join(", ", named.Take(named.Count - 1)) + " and " + named[^1]) + ".";
    }

    /// <summary>The same in Chinese, where each item gets its own "is". "" when it names none we know.</summary>
    public static string Chinese(string materials)
    {
        var named = Known(materials).Select(id => string.Format(Texts.ItemIs.Zh, id, Names[id].Zh)).ToList();

        return named.Count == 0 ? "" : string.Join("，", named) + "。";
    }

    private static IEnumerable<int> Known(string materials) =>
        MaterialList.TryParse(materials, out var ids, out _) ? ids.Distinct().Where(Names.ContainsKey) : Enumerable.Empty<int>();
}
