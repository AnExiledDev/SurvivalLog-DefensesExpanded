using DefensesExpanded.Core;
using Xunit;

namespace DefensesExpanded.Tests;

// A materials setting is a list of item ids, so its description says which item each id is.
public class ItemNamesTests
{
    [Fact]
    public void OneItemIsNamedAlone()
    {
        Assert.Equal("20004 is Scrap Metal.", ItemNames.English("20004:3"));
        Assert.Equal("20004 是铁皮。", ItemNames.Chinese("20004:3"));
    }

    [Fact]
    public void SeveralItemsAreNamedInTheOrderTheListGivesThem()
    {
        Assert.Equal("20210 is Electronic Components, 20104 Wire and 20004 Scrap Metal.", ItemNames.English("20210:2, 20104:3, 20004:2"));
        Assert.Equal("20361 is Iron Rod and 20385 Barbed Steel Strap.", ItemNames.English("20361:1, 20385:1"));
    }

    [Fact]
    public void AnItemListedTwiceIsNamedOnce()
    {
        Assert.Equal("20004 is Scrap Metal.", ItemNames.English("20004:1, 20004:2"));
    }

    [Fact]
    public void AListWithNoKnownItemNamesNothing()
    {
        Assert.Equal("", ItemNames.English("99999:1"));
        Assert.Equal("", ItemNames.Chinese("not a list"));
    }
}
