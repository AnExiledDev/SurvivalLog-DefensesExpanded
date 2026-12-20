using DefensesExpanded.Core;
using ExiledToolkit.Kit;
using Xunit;

namespace DefensesExpanded.Tests;

public sealed class TextsTests
{
    // A line with its Chinese missing, or a {0} only one language has, shows the player a broken sentence.
    [Fact]
    public void EveryLineHasBothLanguagesWithTheSameSlots()
    {
        Assert.NotEmpty(TextsCheck.Collect(typeof(Texts)));
        Assert.Empty(TextsCheck.Problems(typeof(Texts)));
    }

    // The package lines are built from the defense's name, so each language has to get its own name in its own place.
    [Fact]
    public void APackageAndItsUnwrapLinesNameTheDefenseInEachLanguage()
    {
        var lines = DefenseRows.Barrier.Lines.ToDictionary(line => line.Key, line => line.Line);

        Assert.Equal("Concrete Barrier Package", lines["DefensesExpanded_Barrier_Package"].Pick(false));
        Assert.Equal("混凝土路障包裹", lines["DefensesExpanded_Barrier_Package"].Pick(true));
        Assert.Equal("A Concrete Barrier that can be installed at defensive positions.", lines["DefensesExpanded_Barrier_PackageDes"].Pick(false));
        Assert.Equal("拆封后可安装到防御位的混凝土路障", lines["DefensesExpanded_Barrier_PackageDes"].Pick(true));
        Assert.Equal("Unwrap Concrete Barrier Package", lines["DefensesExpanded_Barrier_Unpack"].Pick(false));
        Assert.Equal("拆封 混凝土路障包裹", lines["DefensesExpanded_Barrier_Unpack"].Pick(true));
        Assert.Equal("Unwrapping Concrete Barrier Package...", lines["DefensesExpanded_Barrier_Unpacking"].Pick(false));
        Assert.Equal("拆封 混凝土路障包裹中…", lines["DefensesExpanded_Barrier_Unpacking"].Pick(true));
    }

    // The wire is a coil, so its package line has no "A" in front, at every level.
    [Theory]
    [InlineData("Wire", "Heavy Coiled Wire")]
    [InlineData("Wire2", "Heavy Coiled Wire II")]
    [InlineData("Wire3", "Heavy Coiled Wire III")]
    public void TheWirePackageReadsLikeTheGamesWireMesh(string key, string name)
    {
        var kind = DefenseRows.All.Single(kind => kind.Key == key);
        var line = kind.Lines.Single(line => line.Key == kind.TextKey("PackageDes"));

        Assert.Equal($"{name} that can be installed at defensive positions.", line.En);
    }
}
