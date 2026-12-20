using System.Globalization;
using DefensesExpanded.Core;
using Xunit;

namespace DefensesExpanded.Tests;

public class DefenseRowsTests
{
    public static IEnumerable<object[]> Keys => DefenseRows.All.Select(kind => new object[] { kind.Key });

    public static IEnumerable<object[]> Upgradable => DefenseRows.All.Where(kind => kind.UpgradesTo > 0).Select(kind => new object[] { kind.Key });

    public static IEnumerable<object[]> TopLevel => DefenseRows.All.Where(kind => kind.Level == 3).Select(kind => new object[] { kind.Key });

    private static DefenseKind Kind(string key) => DefenseRows.All.Single(kind => kind.Key == key);

    private static int[] UpgradeCost(DefenseKind kind) => kind.UpgradesTo > 0 ? MaterialList.Standard(kind.Defaults.UpgradeMaterials) : Array.Empty<int>();

    private static DefensePlan Plan(DefenseKind kind, DefenseSettings? settings = null, bool areUpgradesOn = true) =>
        DefenseRows.Plan(kind, MaterialList.Standard(kind.Defaults.Materials), settings ?? kind.Defaults, UpgradeCost(kind), areUpgradesOn);

    private static RowPlan Row(DefensePlan plan, Table table) => plan.Rows.Single(row => row.Table == table);

    private static object Field(DefensePlan plan, Table table, string name) => Row(plan, table).Fields.Single(field => field.Name == name).Value;

    // The game follows recipe -> package -> unpack action -> effect -> furniture, and finds the tower row by the
    // furniture id. One wrong link crafts or places the stock defense instead.
    [Theory]
    [MemberData(nameof(Keys))]
    public void EveryLinkPointsAtTheDefensesOwnRows(string key)
    {
        var plan = Plan(Kind(key));

        Assert.Equal(new[] { Row(plan, Table.Item).Id }, (int[])Field(plan, Table.Recipe, "ProductID"));
        Assert.Equal(Row(plan, Table.Furniture).Id, Field(plan, Table.Item, "TargetFurnitureID"));
        Assert.Equal(Row(plan, Table.Action).Id, Field(plan, Table.Item, "UseAction"));
        Assert.Equal(Row(plan, Table.Effect).Id, Field(plan, Table.Action, "EffectConfigID"));
        Assert.Equal(Row(plan, Table.Furniture).Id, Row(plan, Table.Tower).Id);
    }

    [Theory]
    [MemberData(nameof(Keys))]
    public void EachRowSetsItsOwnIdFieldAndCopiesTheStockDefense(string key)
    {
        var kind = Kind(key);
        var plan = Plan(kind);
        var copied = plan.Rows.ToDictionary(row => row.Table, row => row.CopyFrom);

        foreach (var row in plan.Rows) Assert.Equal(row.Id, Field(plan, row.Table, "ID"));

        Assert.Equal(kind.Stock.Recipe, copied[Table.Recipe]);
        Assert.Equal(kind.Stock.Item, copied[Table.Item]);
        Assert.Equal(kind.Stock.Action, copied[Table.Action]);
        Assert.Equal(kind.Stock.Effect, copied[Table.Effect]);
        Assert.Equal(kind.Stock.Furniture, copied[Table.Furniture]);
        Assert.Equal(kind.Stock.Furniture, copied[Table.Tower]);
        Assert.All(plan.Rows, row => Assert.NotEqual(row.CopyFrom, row.Id));
    }

    // The game's upgrade chain in 1.2.24311 (Config_TowerDevice UpgradeToId): sandbags 36001 > 36005 > 36007, spike
    // barrier 36002 > 36006 > 36007, electric trap 36003 > 36008 > 36009, chainsaw 36004 > 36010 > 36011.
    private static readonly IReadOnlyDictionary<int, int> StockUpgrades = new Dictionary<int, int>
    {
        [36001] = 36005, [36002] = 36006, [36003] = 36008, [36004] = 36010,
        [36005] = 36007, [36006] = 36007, [36008] = 36009, [36010] = 36011,
    };

    // Since game 1.2.24311 a tower row names the tower it upgrades into. Ours copy a stock row, so a copied link would
    // turn one of ours into the game's next level and the player would lose it. Each must name ours, one level up,
    // built on the same model.
    [Theory]
    [MemberData(nameof(Upgradable))]
    public void EachDefenseUpgradesIntoItsOwnNextLevel(string key)
    {
        var kind = Kind(key);
        var plan = Plan(kind);
        var next = DefenseRows.ByFurniture((int)Field(plan, Table.Tower, "UpgradeToId"));

        Assert.NotNull(next);
        Assert.Equal(kind.Level + 1, next!.Level);
        Assert.Equal(kind.ResName, next.ResName);
        Assert.Equal(MaterialList.Standard(kind.Defaults.UpgradeMaterials), (int[])Field(plan, Table.Tower, "UpgradeMaterials"));
    }

    [Theory]
    [MemberData(nameof(TopLevel))]
    public void TheTopLevelUpgradesIntoNothing(string key)
    {
        var plan = Plan(Kind(key));

        Assert.Equal(0, Field(plan, Table.Tower, "UpgradeToId"));
        Assert.Empty((int[])Field(plan, Table.Tower, "UpgradeMaterials"));
    }

    // The game only upgrades between rows with the same footprint, and gives Level III mod slots by the row it reads.
    // Each level copies the game's defense one level up the same line, so it matches what the game upgrades into.
    [Theory]
    [MemberData(nameof(Upgradable))]
    public void EachLevelCopiesTheGameDefenseOneStepUpTheSameChain(string key)
    {
        var kind = Kind(key);
        var next = DefenseRows.ByFurniture(kind.UpgradesTo)!;

        Assert.Equal(StockUpgrades[kind.Stock.Furniture], next.Stock.Furniture);
    }

    // With the switch off a placed defense cannot upgrade, and only Level I can be crafted. The rows are still written,
    // so a Level II or III already placed keeps working.
    [Theory]
    [MemberData(nameof(Keys))]
    public void WithUpgradesOffNothingUpgradesAndOnlyLevelOneIsCrafted(string key)
    {
        var kind = Kind(key);
        var off = Plan(kind, areUpgradesOn: false);

        Assert.Equal(0, Field(off, Table.Tower, "UpgradeToId"));
        Assert.Empty((int[])Field(off, Table.Tower, "UpgradeMaterials"));
        Assert.Equal(kind.Level == 1, Field(off, Table.Recipe, "IsUseable"));
        Assert.Equal(true, Field(Plan(kind), Table.Recipe, "IsUseable"));
    }

    // A save started before game 1.2 cannot upgrade, so only Level I joins the recipes such a save may craft.
    [Fact]
    public void AnOlderSaveIsOnlyGivenTheLevelOneRecipes()
    {
        Assert.Equal(DefenseRows.LevelOne.Select(kind => kind.Ids.Recipe), DefenseRows.OldSaveRecipes(DefenseRows.All));
    }

    [Fact]
    public void TheUpgradeMaterialsSettingIsWhatTheUpgradeCosts()
    {
        var kind = DefenseRows.Turret;
        var plan = DefenseRows.Plan(kind, MaterialList.Standard(kind.Defaults.Materials), kind.Defaults, new[] { 20360, 20360, 20382 }, true);

        Assert.Equal(new[] { 20360, 20360, 20382 }, (int[])Field(plan, Table.Tower, "UpgradeMaterials"));
    }

    // Upgrading should be worth it: each level up holds out longer, and one that attacks hurts more each second.
    [Theory]
    [MemberData(nameof(Upgradable))]
    public void EachLevelUpHoldsOutLongerAndHitsHarder(string key)
    {
        var kind = Kind(key);
        var next = DefenseRows.ByFurniture(kind.UpgradesTo)!;

        Assert.True(next.Defaults.Health > kind.Defaults.Health, $"{next.Name} should have more health than {kind.Name}");

        if (kind.Attacks) Assert.True(next.Defaults.Damage / next.Defaults.AttackInterval > kind.Defaults.Damage / kind.Defaults.AttackInterval, $"{next.Name} should out-hit {kind.Name}");
    }

    // A level up is a step further along the defense skill, never back.
    [Theory]
    [MemberData(nameof(Upgradable))]
    public void ALevelUpNeedsAtLeastTheSkillLevelOfTheOneBelow(string key)
    {
        var kind = Kind(key);

        Assert.True(DefenseRows.ByFurniture(kind.UpgradesTo)!.Defaults.UnlockLevel >= kind.Defaults.UnlockLevel);
    }

    // The game takes no Repair Parts for an upgrade (TowerUpgradeRules.BuildCost logs an error and skips them).
    [Theory]
    [MemberData(nameof(Upgradable))]
    public void NoDefaultUpgradeAsksForRepairParts(string key) => Assert.DoesNotContain(DefenseRows.RepairParts, MaterialList.Standard(Kind(key).Defaults.UpgradeMaterials));

    // The package popup shows the item's second description line; the copied stock one would name the stock defense.
    [Theory]
    [MemberData(nameof(Keys))]
    public void ThePackageDescribesItsOwnDefense(string key)
    {
        var kind = Kind(key);
        var plan = Plan(kind);
        var line = plan.Lines.Single(text => text.Key == (string)Field(plan, Table.Item, "ItemDes2"));
        var name = plan.Lines.Single(text => text.Key == kind.TextKey("Name"));

        Assert.Contains(name.En, line.En);
        Assert.Contains(name.Zh, line.Zh);
        Assert.Equal(line.Zh, Field(plan, Table.Item, "ItemDes2_Local"));
    }

    // Every id must be clear of the game's and of the other defenses', or one row would replace another.
    [Fact]
    public void NoTwoDefensesShareAnIdAndNoneUsesAStockId()
    {
        var stock = new[]
        {
            DefenseRows.Sandbags, DefenseRows.SpikeBarrier, DefenseRows.ElectricFence, DefenseRows.Chainsaw, DefenseRows.EnhancedSandbag, DefenseRows.EnhancedSpikes,
            DefenseRows.SpikedBarricade, DefenseRows.ReinforcedElectricTrap, DefenseRows.HighVoltageFence, DefenseRows.HighSpeedChainsaw, DefenseRows.LethalChainsaw,
        };

        foreach (var pick in new Func<RowIds, int>[] { ids => ids.Item, ids => ids.Furniture, ids => ids.Recipe, ids => ids.Action, ids => ids.Effect })
        {
            var ours = DefenseRows.All.Select(kind => pick(kind.Ids)).ToList();

            Assert.Equal(ours.Count, ours.Distinct().Count());
            Assert.Empty(ours.Intersect(stock.Select(pick)));
        }

        Assert.Equal(DefenseRows.All.Count, DefenseRows.All.Select(kind => kind.SaveMarker).Distinct().Count());
        Assert.All(DefenseRows.All, kind => Assert.StartsWith(SaveTwin.MarkerStart, kind.SaveMarker));
    }

    // The settings decide the numbers the game reads: health on the furniture, the fight on the tower row.
    [Fact]
    public void TheSettingsReachTheRowsTheGameReads()
    {
        var kind = DefenseRows.Tesla;
        var settings = kind.Defaults with { Health = 777, Damage = 13, AttackInterval = 2.5f, AttackRange = 3f, MaxTargets = 5, SlowPercent = 40, SlowSeconds = 3f, PowerCost = 9, PowerPerHit = 1.5f };
        var plan = Plan(kind, settings);

        Assert.Equal(777, Field(plan, Table.Furniture, "FurnitureHP"));
        Assert.Equal(777, Field(plan, Table.Furniture, "FurnitureHPMax"));
        Assert.Equal(9, Field(plan, Table.Furniture, "PowerCost"));
        Assert.Equal(true, Field(plan, Table.Furniture, "IsElectrical"));
        Assert.Equal(13, Field(plan, Table.Tower, "Attack"));
        Assert.Equal(2.5f, Field(plan, Table.Tower, "AttackInterval"));
        Assert.Equal(3f, Field(plan, Table.Tower, "AttackRange"));
        Assert.Equal(5, Field(plan, Table.Tower, "MaxHitTargets"));
        Assert.Equal(0.4f, (float)Field(plan, Table.Tower, "HitSlowRatio"), 3);
        Assert.Equal(0.4f, (float)Field(plan, Table.Tower, "HitMoveSlowRatio"), 3);
        Assert.Equal(3f, Field(plan, Table.Tower, "HitSlowSeconds"));
        Assert.Equal(1.5f, Field(plan, Table.Tower, "PowerCostPerHit"));
    }

    // A barrier only blocks: even a setting file with attack numbers in it must not make it strike or draw power.
    [Fact]
    public void ARoleNeverGetsTheNumbersOfAnother()
    {
        var kind = DefenseRows.Barrier;
        var plan = Plan(kind, kind.Defaults with { Damage = 50, AttackInterval = 1f, AttackRange = 3f, MaxTargets = 4, SlowPercent = 50, PowerCost = 5, ShutsDownBelow = 0.5f });

        Assert.Equal(0, Field(plan, Table.Tower, "Attack"));
        Assert.Equal(0, Field(plan, Table.Tower, "MaxHitTargets"));
        Assert.Equal(0f, (float)Field(plan, Table.Tower, "HitSlowRatio"));
        Assert.Equal(0f, (float)Field(plan, Table.Tower, "HitMoveSlowRatio"));
        Assert.Equal(0, Field(plan, Table.Furniture, "PowerCost"));
        Assert.Equal(false, Field(plan, Table.Furniture, "IsElectrical"));
        Assert.DoesNotContain(plan.Globals, entry => entry.Global == "TowerDeviceDisableThreshold");
    }

    // The spike barrier hurts whatever bites it; the copies do their harm by their own attack, or not at all.
    [Theory]
    [MemberData(nameof(Keys))]
    public void NoDefenseHurtsWhatBitesIt(string key) => Assert.Equal(0, Field(Plan(Kind(key)), Table.Tower, "CounterDamage"));

    // Walk-over defenses must be walk-over in the tower row, and the zombies that would skip them must go for them.
    [Theory]
    [MemberData(nameof(Keys))]
    public void WalkOverDefensesAreWalkOverAndTheOthersBlock(string key)
    {
        var kind = Kind(key);
        var plan = Plan(kind);
        var attackers = plan.Globals.Where(entry => entry.Global == "TowerZombieAttackDevice").Select(entry => entry.Entry).ToList();

        Assert.Equal(kind.WalkThrough, Field(plan, Table.Tower, "IsWalkThrough"));

        if (kind.WalkThrough) Assert.Equal(DefenseRows.WalkThroughAttackers.Select(zombie => $"{zombie}:{kind.Ids.Furniture}:1"), attackers);
        else Assert.Empty(attackers);
    }

    // The game reads these lists by the defense id in a set field; an entry under any other key is never found.
    [Theory]
    [MemberData(nameof(Keys))]
    public void EveryGlobalEntryNamesTheDefenseWhereTheGameLooks(string key)
    {
        var kind = Kind(key);

        foreach (var entry in Plan(kind).Globals)
        {
            Assert.True(DefenseRows.Globals.TryGetValue(entry.Global, out var keyIndex), entry.Global);
            Assert.Equal(kind.Ids.Furniture.ToString(CultureInfo.InvariantCulture), entry.Entry.Split(':')[keyIndex]);
        }
    }

    [Fact]
    public void TheRepairAndSiegeSettingsAreWrittenTheWayTheGameWritesItsOwn()
    {
        var kind = DefenseRows.Barrier;
        var globals = Plan(kind, kind.Defaults with { RepairCostRatio = 0.45f, RepairPerPart = 320, SiegePoints = 4 }).Globals;

        Assert.Contains(new GlobalEntry("TowerDeviceRepairCostRatio", "930001:0.45"), globals);
        Assert.Contains(new GlobalEntry("TowerDeviceRepairHpPerUnit", "930001:320"), globals);
        Assert.Contains(new GlobalEntry("SiegeElastic_DevPts", "930001:4"), globals);
    }

    [Fact]
    public void ATurretShutsDownOnlyWhenItsSettingSaysSo()
    {
        var kind = DefenseRows.Turret;

        Assert.Contains(new GlobalEntry("TowerDeviceDisableThreshold", "930004:0.5"), Plan(kind).Globals);
        Assert.DoesNotContain(Plan(kind, kind.Defaults with { ShutsDownBelow = 0f }).Globals, entry => entry.Global == "TowerDeviceDisableThreshold");
    }

    [Fact]
    public void APoweredDefenseSetToNoPowerIsNotElectrical()
    {
        var plan = Plan(DefenseRows.Turret, DefenseRows.Turret.Defaults with { PowerCost = 0 });

        Assert.Equal(false, Field(plan, Table.Furniture, "IsElectrical"));
        Assert.Equal(0, Field(plan, Table.Furniture, "ElectricalType"));
    }

    // Our own rows are free (empty, or ours from an earlier write); everything else is the game's.
    private static Func<Table, int, Slot> Free(DefensePlan plan, Table? stockAt = null, int? missing = null) => (table, id) =>
        table == stockAt && plan.Rows.Any(row => row.Table == table && row.Id == id) ? Slot.Stock
        : missing == id && plan.Rows.Any(row => row.Table == table && row.CopyFrom == id) ? Slot.Empty
        : plan.Rows.Any(row => row.Table == table && row.Id == id) ? Slot.Empty : Slot.Stock;

    [Fact]
    public void ADefenseWithAllItsRowsFreeHasNoProblems()
    {
        var plan = Plan(DefenseRows.Wire);

        Assert.Empty(DefenseRows.Problems(plan, Free(plan), _ => null));
    }

    [Fact]
    public void AStockRowAtOneOfOurIdsIsNeverReplaced()
    {
        var plan = Plan(DefenseRows.Wire);
        var problems = DefenseRows.Problems(plan, Free(plan, stockAt: Table.Tower), _ => null);

        Assert.Contains(problems, reason => reason.Contains("Tower 930002 is already used by the game"));
    }

    [Fact]
    public void AMissingRowToCopyStopsTheWholeDefense()
    {
        var plan = Plan(DefenseRows.Wire);
        var problems = DefenseRows.Problems(plan, Free(plan, missing: DefenseRows.SpikeBarrier.Furniture), _ => null);

        Assert.Contains(problems, reason => reason.Contains("Tower 36002, the row to copy, is missing"));
    }

    [Fact]
    public void ARecipeWithTheSameMaterialsStopsTheDefense()
    {
        var plan = Plan(DefenseRows.Wire);

        Assert.Contains(DefenseRows.Problems(plan, Free(plan), _ => 401), reason => reason.Contains("Recipe 401"));
    }

    // The game's text and the mod's must match in both languages, or one language shows a raw key.
    [Theory]
    [MemberData(nameof(Keys))]
    public void EveryTextTheRowsNameExistsInBothLanguages(string key)
    {
        var kind = Kind(key);
        var plan = Plan(kind);
        var named = plan.Rows.SelectMany(row => row.Fields).Where(field => field.Value is string text && text.StartsWith("DefensesExpanded_", StringComparison.Ordinal)).Select(field => (string)field.Value).Distinct();

        foreach (var name in named)
        {
            var text = plan.Lines.Single(t => t.Key == name);

            Assert.False(string.IsNullOrWhiteSpace(text.En));
            Assert.False(string.IsNullOrWhiteSpace(text.Zh));
        }
    }

    [Theory]
    [InlineData(0.5f, "0.5")]
    [InlineData(0.65f, "0.65")]
    [InlineData(2f, "2")]
    public void NumbersAreWrittenWithoutTrailingZeros(float value, string text) => Assert.Equal(text, DefenseRows.Number(value));

    // The operator's levels: the three walls and traps at 2, the turret at 3, the coil at 5.
    [Fact]
    public void EachDefenseUnlocksAtItsSkillLevel()
    {
        var levels = DefenseRows.LevelOne.ToDictionary(kind => kind.Key, kind => kind.Defaults.UnlockLevel);

        Assert.Equal(new Dictionary<string, int> { ["Barrier"] = 2, ["Wire"] = 2, ["Spikes"] = 2, ["Turret"] = 3, ["Tesla"] = 5 }, levels);
        Assert.All(DefenseRows.All, kind => Assert.InRange(kind.Defaults.UnlockLevel, 0, DefenseRows.TopLevel));
    }

    // A defense that takes longer to reach must hit each zombie harder; how many it strikes at once is on top of that.
    [Fact]
    public void ALaterDefenseDoesMoreDamageASecond()
    {
        static float PerSecond(DefenseKind kind) => kind.Defaults.Damage / kind.Defaults.AttackInterval;

        var attackers = DefenseRows.LevelOne.Where(kind => kind.Attacks && kind.Defaults.Damage > 1).OrderBy(kind => kind.Defaults.UnlockLevel).ToList();

        for (var i = 1; i < attackers.Count; i++)
            if (attackers[i].Defaults.UnlockLevel > attackers[i - 1].Defaults.UnlockLevel)
                Assert.True(PerSecond(attackers[i]) > PerSecond(attackers[i - 1]), $"{attackers[i].Name} should out-hit {attackers[i - 1].Name}");
    }

    // A player's saved settings sit under these sections. Renaming a defense must not move them, or every saved
    // number goes back to its default.
    [Fact]
    public void SettingsStayInTheSectionsPlayersSavedThemIn()
    {
        var sections = DefenseRows.LevelOne.ToDictionary(kind => kind.Key, kind => kind.Section);

        Assert.Equal(new Dictionary<string, string> { ["Barrier"] = "ConcreteBarrier", ["Wire"] = "BarbedWire", ["Spikes"] = "SpikePlate", ["Turret"] = "NailGunTurret", ["Tesla"] = "TeslaCoil" }, sections);
        Assert.Equal(DefenseRows.All.Count, DefenseRows.All.Select(kind => kind.Section).Distinct().Count());
    }

    // Since 1.2 the defense skill goes to level 8, so a defense can be set to need any level up to it.
    [Fact]
    public void TheUnlockLevelReachesTheSkillsTopLevel()
    {
        Assert.Equal(8, DefenseRows.TopLevel);
    }

    // The game's Wire Mesh has the Chinese name our wire used to have, and its level 2 is "Barbed Wire II", so ours
    // needs a name of its own in both languages. The same goes for the game's other defenses of 1.2.24311.
    [Fact]
    public void NoDefenseSharesANameWithAGameDefense()
    {
        string[] gameNames =
        {
            "Barbed Wire", "Barbed Wire II", "Wire Mesh", "Wire Mesh III", "Razor Wire", "Sandbags", "Spike Barrier", "Electric Trap", "Mechanical Chainsaw",
            "Enhanced Sandbag", "Enhanced Spikes", "Spiked Barricade", "Reinforced Electric Trap", "High-Voltage Fence", "High-Speed Chainsaw", "Lethal Chainsaw",
            "Auto Crossbow", "Auto Nail Gun", "Auto Gun",
            "\u94c1\u4e1d\u7f51", "\u94c1\u4e1d\u7f51\u00b7\u4e8c\u7ea7", "\u94c1\u4e1d\u7f51\u00b7\u4e09\u7ea7", "\u5200\u7247\u523a\u7f51",
            "\u5f3a\u5316\u6c99\u5305", "\u5f3a\u5316\u5c16\u523a", "\u5c16\u523a\u63a9\u4f53", "\u5f3a\u5316\u7535\u7f51", "\u9ad8\u538b\u9632\u62a4\u7f51",
            "\u9ad8\u901f\u7535\u952f", "\u6740\u4f24\u7535\u952f", "\u81ea\u52a8\u77ed\u5f29", "\u81ea\u52a8\u9489\u67aa", "\u81ea\u52a8\u67aa",
        };
        var names = DefenseRows.All.SelectMany(kind => kind.Lines.Where(text => text.Key == kind.TextKey("Name"))).SelectMany(text => new[] { text.En, text.Zh });

        Assert.DoesNotContain(names, name => gameNames.Contains(name));
    }
}
