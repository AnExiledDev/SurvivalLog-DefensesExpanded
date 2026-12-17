using System;
using System.Collections.Generic;
using System.Linq;
using DefensesExpanded.Core;

namespace DefensesExpanded.Adapters;

/// <summary>The settings the mod runs on now: each defense's, in the order of <see cref="DefenseRows.All"/>, and the upgrade switch.</summary>
internal sealed record SettingsNow(IReadOnlyList<DefenseSettings> Defenses, bool AreUpgradesOn);

/// <summary>
/// The settings the mod runs on now. A change replaces the whole set, so a reader always sees one complete set and
/// the table check sees a change by the set itself.
/// </summary>
internal static class CurrentSettings
{
    private static SettingsNow _current = new(DefenseRows.All.Select(kind => kind.Defaults).ToArray(), true);

    public static SettingsNow Current => _current;

    public static void Set(DefenseKind kind, DefenseSettings settings)
    {
        var next = _current.Defenses.ToArray();

        next[IndexOf(kind)] = settings;
        _current = _current with { Defenses = next };
    }

    public static void SetUpgrades(bool areUpgradesOn)
    {
        if (areUpgradesOn != _current.AreUpgradesOn) _current = _current with { AreUpgradesOn = areUpgradesOn };
    }

    private static int IndexOf(DefenseKind kind)
    {
        for (var i = 0; i < DefenseRows.All.Count; i++)
            if (ReferenceEquals(DefenseRows.All[i], kind)) return i;

        throw new ArgumentException(kind.Name + " is not one of the mod's defenses", nameof(kind));
    }
}
