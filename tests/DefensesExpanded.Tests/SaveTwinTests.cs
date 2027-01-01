using DefensesExpanded.Core;
using Xunit;

namespace DefensesExpanded.Tests;

public class SaveTwinTests
{
    public static IEnumerable<object[]> Keys => DefenseRows.All.Select(kind => new object[] { kind.Key });

    private static readonly IReadOnlyList<DefenseKind> Kinds = DefenseRows.All;

    private static DefenseKind Kind(string key) => DefenseRows.All.Single(kind => kind.Key == key);

    // A defense whose rows were not added has an id the game cannot create, so its save must stay the stock defense
    // and keep its marker for a later load.
    [Fact]
    public void ADefenseThatWasNotAddedStaysStockAndKeepsItsMarker()
    {
        var turret = Kind("Turret");
        var save = new SaveTwin.Fields { AgentConfigId = turret.Ids.Furniture };

        SaveTwin.ToStock(ref save, Kinds);
        var (stock, marker) = (save.AgentConfigId, save.Name);

        Assert.False(SaveTwin.FromStock(ref save, Kinds.Where(kind => kind != turret).ToList()));
        Assert.Equal((stock, marker), (save.AgentConfigId, save.Name));
        Assert.False(SaveTwin.ToStock(ref save, Kinds));
        Assert.Equal(marker, save.Name);
    }

    // Without the mod the game must find an id it knows, or the save does not load.
    [Theory]
    [InlineData("Barrier", 36001)]
    [InlineData("Wire", 36002)]
    [InlineData("Spikes", 36002)]
    [InlineData("Turret", 36004)]
    [InlineData("Tesla", 36003)]
    [InlineData("Barrier2", 36005)]
    [InlineData("Barrier3", 36007)]
    [InlineData("Wire2", 36006)]
    [InlineData("Wire3", 36007)]
    [InlineData("Spikes2", 36006)]
    [InlineData("Spikes3", 36007)]
    [InlineData("Turret2", 36010)]
    [InlineData("Turret3", 36011)]
    [InlineData("Tesla2", 36008)]
    [InlineData("Tesla3", 36009)]
    public void APlacedDefenseIsSavedAsTheStockDefenseItCopies(string key, int stock)
    {
        var kind = Kind(key);
        var save = new SaveTwin.Fields { AgentConfigId = kind.Ids.Furniture };

        Assert.True(SaveTwin.ToStock(ref save, Kinds));
        Assert.Equal(stock, save.AgentConfigId);
        Assert.StartsWith(kind.SaveMarker, save.Name);
    }

    [Theory]
    [MemberData(nameof(Keys))]
    public void LoadingWithTheModTurnsItBackIntoTheSameDefense(string key)
    {
        var kind = Kind(key);
        var save = new SaveTwin.Fields { AgentConfigId = kind.Ids.Furniture };

        SaveTwin.ToStock(ref save, Kinds);

        Assert.True(SaveTwin.FromStock(ref save, Kinds));
        Assert.Equal(kind.Ids.Furniture, save.AgentConfigId);
        Assert.Null(save.Name);
    }

    // The Heavy Coiled Wire and the Spike Plate are both saved as the Spike Barrier, and the three Level III walls and
    // traps as the Spiked Barricade: only the marker tells them apart.
    [Theory]
    [InlineData("Wire", "Spikes")]
    [InlineData("Barrier3", "Wire3")]
    [InlineData("Wire3", "Spikes3")]
    [InlineData("Barrier", "Barrier2")]
    public void TwoDefensesSavedAsTheSameStockOneComeBackAsThemselves(string first, string second)
    {
        var a = new SaveTwin.Fields { AgentConfigId = Kind(first).Ids.Furniture };
        var b = new SaveTwin.Fields { AgentConfigId = Kind(second).Ids.Furniture };

        SaveTwin.ToStock(ref a, Kinds);
        SaveTwin.ToStock(ref b, Kinds);
        SaveTwin.FromStock(ref a, Kinds);
        SaveTwin.FromStock(ref b, Kinds);

        Assert.Equal((Kind(first).Ids.Furniture, Kind(second).Ids.Furniture), (a.AgentConfigId, b.AgentConfigId));
    }

    [Theory]
    [MemberData(nameof(Keys))]
    public void APackedDefenseSwapsItsPackedId(string key)
    {
        var kind = Kind(key);
        var save = new SaveTwin.Fields { AgentConfigId = 7, IsBagFurniture = true, BagFurnitureConfigId = kind.Ids.Furniture };

        Assert.True(SaveTwin.ToStock(ref save, Kinds));
        Assert.Equal((7, kind.Stock.Furniture), (save.AgentConfigId, save.BagFurnitureConfigId));

        Assert.True(SaveTwin.FromStock(ref save, Kinds));
        Assert.Equal((7, kind.Ids.Furniture), (save.AgentConfigId, save.BagFurnitureConfigId));
    }

    // A packed defense's own save names the bag it sits in; only the packed id the marker names is ours.
    [Fact]
    public void OnlyTheIdsTheMarkerNamesAreTurnedBack()
    {
        var kind = DefenseRows.Barrier;
        var save = new SaveTwin.Fields { AgentConfigId = kind.Stock.Furniture, IsBagFurniture = true, BagFurnitureConfigId = kind.Stock.Furniture, Name = kind.SaveMarker + "b" };

        Assert.True(SaveTwin.FromStock(ref save, Kinds));
        Assert.Equal((kind.Stock.Furniture, kind.Ids.Furniture), (save.AgentConfigId, save.BagFurnitureConfigId));
    }

    // A real Sandbags placed next to a Concrete Barrier must stay Sandbags.
    [Theory]
    [InlineData(36001)]
    [InlineData(36002)]
    [InlineData(36003)]
    [InlineData(36004)]
    public void ARealStockDefenseStaysItself(int stock)
    {
        var save = new SaveTwin.Fields { AgentConfigId = stock };

        Assert.False(SaveTwin.ToStock(ref save, Kinds));
        Assert.False(SaveTwin.FromStock(ref save, Kinds));
        Assert.Equal(stock, save.AgentConfigId);
        Assert.Null(save.Name);
    }

    [Fact]
    public void ASaveThatAlreadyHasANameIsLeftAlone()
    {
        var save = new SaveTwin.Fields { AgentConfigId = DefenseRows.Barrier.Ids.Furniture, Name = "Front door" };

        Assert.False(SaveTwin.ToStock(ref save, Kinds));
        Assert.Equal((DefenseRows.Barrier.Ids.Furniture, "Front door"), (save.AgentConfigId, save.Name));
    }

    [Fact]
    public void AnotherNameIsNotReadAsAMarker()
    {
        var save = new SaveTwin.Fields { AgentConfigId = 36001, Name = "Kitchen" };

        Assert.False(SaveTwin.FromStock(ref save, Kinds));
        Assert.Equal((36001, "Kitchen"), (save.AgentConfigId, save.Name));
    }

    // The save hook skips a save on the ids alone, so every defense must still be found, standing or packed.
    [Theory]
    [MemberData(nameof(Keys))]
    public void TheIdCheckFindsEveryDefenseStandingOrPacked(string key)
    {
        var kind = Kind(key);

        Assert.True(DefenseRows.HasDefense(kind.Ids.Furniture, false, 0));
        Assert.True(DefenseRows.HasDefense(7, true, kind.Ids.Furniture));
    }

    // Whatever the id check skips must be something the swap would have left alone anyway.
    [Fact]
    public void WhatTheIdCheckSkipsTheSwapLeavesAlone()
    {
        var ids = new List<int> { 0, 7 };

        foreach (var kind in Kinds) ids.AddRange(new[] { kind.Ids.Furniture, kind.Stock.Furniture, kind.Ids.Item });

        foreach (var agent in ids)
            foreach (var isBag in new[] { false, true })
                foreach (var bag in ids)
                {
                    if (DefenseRows.HasDefense(agent, isBag, bag)) continue;

                    var save = new SaveTwin.Fields { AgentConfigId = agent, IsBagFurniture = isBag, BagFurnitureConfigId = bag };

                    Assert.False(SaveTwin.ToStock(ref save, Kinds));
                }
    }

    // A defense id sitting in the packed field of a save that is not packed is not a defense.
    [Fact]
    public void APackedIdOnAnUnpackedSaveIsNotADefense()
    {
        Assert.False(DefenseRows.HasDefense(36001, false, DefenseRows.Barrier.Ids.Furniture));
    }

    // The strike effect looks every defense up by id, and finds the right one.
    [Theory]
    [MemberData(nameof(Keys))]
    public void EachDefenseIsFoundByItsFurnitureId(string key)
    {
        var kind = Kind(key);

        Assert.Same(kind, DefenseRows.ByFurniture(kind.Ids.Furniture));
        Assert.Null(DefenseRows.ByFurniture(kind.Stock.Furniture));
    }
}
