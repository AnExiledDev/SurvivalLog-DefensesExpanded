using System.Collections.Generic;
using System.Linq;

namespace DefensesExpanded.Core;

/// <summary>The names of the items the default recipes use, so a setting's description can say what its ids are.</summary>
public static class ItemNames
{
    private static readonly IReadOnlyDictionary<int, (string En, string Zh)> Names = new Dictionary<int, (string, string)>
    {
        [20004] = ("Scrap Metal", "铁皮"),
        [20104] = ("Wire", "铁丝"),
        [20210] = ("Electronic Components", "电器元件"),
        [20360] = ("Fine Sheet Metal", "精致铁皮"),
        [20361] = ("Iron Rod", "铁棍"),
        [20362] = ("Iron Parts", "铁制零件"),
        [20380] = ("High-Voltage Transformer", "高压变压器"),
        [20382] = ("Bolt Assembly", "枪机组件"),
        [20385] = ("Barbed Steel Strap", "带刺钢带"),
        [20387] = ("Razor Wire", "刀片刺网"),
    };

    /// <summary>"20004 is Scrap Metal and 20361 Iron Rod." for the items in a list, or "" when it names none we know.</summary>
    public static string English(string materials)
    {
        // Only the first says "is": "20004 is Scrap Metal, 20104 Wire and 20210 Electronic Components."
        var named = Known(materials).Select((id, i) => i == 0 ? $"{id} is {Names[id].En}" : $"{id} {Names[id].En}").ToList();

        if (named.Count == 0) return "";

        return (named.Count == 1 ? named[0] : string.Join(", ", named.Take(named.Count - 1)) + " and " + named[^1]) + ".";
    }

    /// <summary>"20004 是铁皮，20361 是铁棍。" for the items in a list, or "" when it names none we know.</summary>
    public static string Chinese(string materials)
    {
        var named = Known(materials).Select(id => $"{id} 是{Names[id].Zh}").ToList();

        return named.Count == 0 ? "" : string.Join("，", named) + "。";
    }

    private static IEnumerable<int> Known(string materials) =>
        MaterialList.TryParse(materials, out var ids, out _) ? ids.Distinct().Where(Names.ContainsKey) : Enumerable.Empty<int>();
}
