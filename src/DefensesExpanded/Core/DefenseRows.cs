using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using ExiledToolkit.Kit;

namespace DefensesExpanded.Core;

public enum Table
{
    Item,
    Furniture,
    Recipe,
    Action,
    Effect,
    Tower,
}

/// <summary>One field to set on a row, by the name the table gives it: an int, a float, a string, a bool or an int[] list.</summary>
public sealed record RowField(string Name, object Value);

/// <summary>A row to add: a copy of the stock row <paramref name="CopyFrom"/> under <paramref name="Id"/>, with these fields changed.</summary>
public sealed record RowPlan(Table Table, int Id, int CopyFrom, IReadOnlyList<RowField> Fields);

/// <summary>A text key the rows point at, and the line it holds.</summary>
public sealed record Text(string Key, FilledPhrase Line)
{
    public Text(string key, Phrase phrase)
        : this(key, phrase.With())
    {
    }

    public string En => Line.En;

    public string Zh => Line.Zh;
}

/// <summary>
/// One entry of a game setting that lists defenses (Config_GlobalSetting's Params3, entries split by ';' and fields by
/// ':'), such as "36001:200" in the repair list.
/// </summary>
public sealed record GlobalEntry(string Global, string Entry);

public sealed record DefensePlan(IReadOnlyList<RowPlan> Rows, IReadOnlyList<Text> Lines, IReadOnlyList<GlobalEntry> Globals);

/// <summary>What the game's tables hold at one id, as far as writing our rows is concerned.</summary>
public enum Slot
{
    Empty,
    Ours,
    Stock,
}

/// <summary>
/// The five defenses and the table rows that make each one: the recipe, the package it crafts, the unpack action and
/// its effect, the furniture and its tower row, all copies of the stock defense it stands next to, plus its entries in
/// the game settings that list defenses by id (repair, shut-down, siege size, which zombies go for it).
/// </summary>
public static class DefenseRows
{
    public const string WebIconFolder = "Res/Mods/DefensesExpanded";

    /// <summary>The game's sandbags, spike barrier, electric trap and mechanical chainsaw (game 1.1.20151).</summary>
    public static readonly RowIds Sandbags = new(Item: 26001, Furniture: 36001, Recipe: 400, Action: 100026001, Effect: 100026001);
    public static readonly RowIds SpikeBarrier = new(Item: 26002, Furniture: 36002, Recipe: 401, Action: 100026002, Effect: 100026002);
    public static readonly RowIds ElectricFence = new(Item: 26003, Furniture: 36003, Recipe: 402, Action: 100026003, Effect: 100026003);
    public static readonly RowIds Chainsaw = new(Item: 26004, Furniture: 36004, Recipe: 403, Action: 100026004, Effect: 100026004);

    /// <summary>The game's Level II and III defenses (game 1.2.24311). Ours of the same level copy them.</summary>
    public static readonly RowIds EnhancedSandbag = new(Item: 26105, Furniture: 36005, Recipe: 475, Action: 100026105, Effect: 100026105);
    public static readonly RowIds EnhancedSpikes = new(Item: 26106, Furniture: 36006, Recipe: 476, Action: 100026106, Effect: 100026106);
    public static readonly RowIds SpikedBarricade = new(Item: 26107, Furniture: 36007, Recipe: 477, Action: 100026107, Effect: 100026107);
    public static readonly RowIds ReinforcedElectricTrap = new(Item: 26108, Furniture: 36008, Recipe: 478, Action: 100026108, Effect: 100026108);
    public static readonly RowIds HighVoltageFence = new(Item: 26109, Furniture: 36009, Recipe: 479, Action: 100026109, Effect: 100026109);
    public static readonly RowIds HighSpeedChainsaw = new(Item: 26110, Furniture: 36010, Recipe: 480, Action: 100026110, Effect: 100026110);
    public static readonly RowIds LethalChainsaw = new(Item: 26111, Furniture: 36011, Recipe: 481, Action: 100026111, Effect: 100026111);

    /// <summary>
    /// The stock defense recipes of one level: a player shown any of them is shown ours of that level, and the skill
    /// level locks them.
    /// </summary>
    public static IReadOnlyList<int> StockRecipesAt(int level) => level switch
    {
        1 => new[] { Sandbags.Recipe, SpikeBarrier.Recipe, ElectricFence.Recipe, Chainsaw.Recipe },
        2 => new[] { EnhancedSandbag.Recipe, EnhancedSpikes.Recipe, ReinforcedElectricTrap.Recipe, HighSpeedChainsaw.Recipe },
        _ => new[] { SpikedBarricade.Recipe, HighVoltageFence.Recipe, LethalChainsaw.Recipe },
    };

    /// <summary>The game's Repair Parts (its TowerDeviceRepairPartItemId setting). The game refuses them as an upgrade material.</summary>
    public const int RepairParts = 20302;

    /// <summary>The defense skill's highest level (8 since 1.2.24311).</summary>
    public const int TopLevel = 8;

    /// <summary>The settings the defenses' entries go in, and which field of an entry is the defense id.</summary>
    public static readonly IReadOnlyDictionary<string, int> Globals = new Dictionary<string, int>
    {
        ["TowerZombieAttackDevice"] = 1,
        ["TowerZombieDodgeVsDevice"] = 1,
        ["TowerDeviceDisableThreshold"] = 0,
        ["TowerDeviceRepairCostRatio"] = 0,
        ["TowerDeviceRepairHpPerUnit"] = 0,
        ["TowerDeviceWreckDamage"] = 0,
        ["SiegeElastic_DevPts"] = 0,
    };

    /// <summary>The zombies that also go for a defense they could walk over, as the game lists them for its chainsaw.</summary>
    public static readonly IReadOnlyList<int> WalkThroughAttackers = new[] { 9109, 9110 };

    public static readonly DefenseKind Barrier = new()
    {
        Title = Texts.Names.Barrier,
        Section = "ConcreteBarrier",
        Key = "Barrier",
        // Far above the game's ids (1.1.20151: item 70152, furniture 90291, recipe 1703), and clear of Wind Power's
        // 910000 and Hydroponics Expanded's 920000 ranges.
        Ids = new RowIds(Item: 930001, Furniture: 930001, Recipe: 9301, Action: 100930001, Effect: 100930001),
        Stock = Sandbags,
        ResName = "Mod_Defense_Barrier",
        StockPrefab = "P_Tripo01",
        ModelFile = "ConcreteBarrier.glb",
        IconFile = "UI_Item_Icon_ConcreteBarrier.png",
        SaveMarker = "DefensesExpanded.Defense.Barrier:",
        AttackPriority = 1,
        UpgradesTo = 930011,
        // Two and a half times the sandbags' 600, and its repairs go further for it.
        Defaults = new DefenseSettings { Health = 1500, Materials = "20004:4, 20361:1", RepairPerPart = 300, RepairCostRatio = 0.5f, SiegePoints = 2, UnlockLevel = 2, UpgradeMaterials = "20004:2, 20361:2" },
        Description = Texts.Descriptions.Barrier,
    };

    public static readonly DefenseKind Wire = new()
    {
        Title = Texts.Names.Wire,
        Section = "BarbedWire",
        Key = "Wire",
        Ids = new RowIds(Item: 930002, Furniture: 930002, Recipe: 9302, Action: 100930002, Effect: 100930002),
        Stock = SpikeBarrier,
        ResName = "Mod_Defense_Wire",
        StockPrefab = "P_Tripo02",
        ModelFile = "BarbedWire.glb",
        IconFile = "UI_Item_Icon_BarbedWire.png",
        SaveMarker = "DefensesExpanded.Defense.Wire:",
        WalkThrough = true,
        Attacks = true,
        Slows = true,
        UpgradesTo = 930012,
        // Unlike the game's Wire Mesh, it takes one defense slot where Wire Mesh takes two, and has 250 health where Wire Mesh has 40.
        Defaults = new DefenseSettings
        {
            Health = 250, Materials = "20004:3, 20104:2", RepairPerPart = 50, RepairCostRatio = 0.65f, SiegePoints = 3, UnlockLevel = 2,
            Damage = 1, AttackInterval = 2f, AttackRange = 1.2f, MaxTargets = 6, SlowPercent = 40, SlowSeconds = 4f, UpgradeMaterials = "20104:2, 20004:1",
        },
        Description = Texts.Descriptions.Wire,
        PackageDescription = Texts.CoilPackageDescription,
    };

    public static readonly DefenseKind Spikes = new()
    {
        Title = Texts.Names.Spikes,
        Section = "SpikePlate",
        Key = "Spikes",
        Ids = new RowIds(Item: 930003, Furniture: 930003, Recipe: 9303, Action: 100930003, Effect: 100930003),
        Stock = SpikeBarrier,
        ResName = "Mod_Defense_Spikes",
        StockPrefab = "P_Tripo02",
        ModelFile = "SpikePlate.glb",
        IconFile = "UI_Item_Icon_SpikePlate.png",
        SaveMarker = "DefensesExpanded.Defense.Spikes:",
        WalkThrough = true,
        Attacks = true,
        UpgradesTo = 930013,
        Defaults = new DefenseSettings
        {
            Health = 300, Materials = "20004:2, 20361:1", RepairPerPart = 60, RepairCostRatio = 0.65f, SiegePoints = 3, UnlockLevel = 2,
            Damage = 3, AttackInterval = 2f, AttackRange = 0.8f, MaxTargets = 6, UpgradeMaterials = "20004:2, 20361:1",
        },
        Description = Texts.Descriptions.Spikes,
    };

    public static readonly DefenseKind Turret = new()
    {
        Title = Texts.Names.Turret,
        Section = "NailGunTurret",
        Key = "Turret",
        Ids = new RowIds(Item: 930004, Furniture: 930004, Recipe: 9304, Action: 100930004, Effect: 100930004),
        Stock = Chainsaw,
        ResName = "Mod_Defense_Turret",
        StockPrefab = "P_Tripo04",
        ModelFile = "NailGunTurret.glb",
        ModelYaw = 180f,
        IconFile = "UI_Item_Icon_NailGunTurret.png",
        SaveMarker = "DefensesExpanded.Defense.Turret:",
        AttackPriority = 1,
        Attacks = true,
        Powered = true,
        UpgradesTo = 930014,
        Defaults = new DefenseSettings
        {
            Health = 250, Materials = "20210:1, 20361:1, 20004:3", RepairPerPart = 40, RepairCostRatio = 0.8f, SiegePoints = 6, UnlockLevel = 3,
            Damage = 8, AttackInterval = 1.5f, AttackRange = 4f, MaxTargets = 1, PowerCost = 4, PowerPerHit = 1f, ShutsDownBelow = 0.5f,
            UpgradeMaterials = "20361:1, 20362:2, 20210:1",
        },
        // Unlike the game's Auto Nail Gun (2 x 2 slots, loaded with nails), it takes one slot and needs only power.
        Description = Texts.Descriptions.Turret,
    };

    public static readonly DefenseKind Tesla = new()
    {
        Title = Texts.Names.Tesla,
        Section = "TeslaCoil",
        Key = "Tesla",
        Ids = new RowIds(Item: 930005, Furniture: 930005, Recipe: 9305, Action: 100930005, Effect: 100930005),
        Stock = ElectricFence,
        ResName = "Mod_Defense_Tesla",
        StockPrefab = "P_Tripo03",
        ModelFile = "TeslaCoil.glb",
        ModelYaw = 180f,
        IconFile = "UI_Item_Icon_TeslaCoil.png",
        SaveMarker = "DefensesExpanded.Defense.Tesla:",
        AttackPriority = 1,
        Attacks = true,
        Slows = true,
        Powered = true,
        UpgradesTo = 930015,
        Defaults = new DefenseSettings
        {
            Health = 250, Materials = "20210:2, 20104:3, 20004:2", RepairPerPart = 40, RepairCostRatio = 0.65f, SiegePoints = 6, UnlockLevel = 5,
            Damage = 18, AttackInterval = 3f, AttackRange = 3f, MaxTargets = 8, SlowPercent = 20, SlowSeconds = 2f, PowerCost = 6, PowerPerHit = 2f,
            UpgradeMaterials = "20104:2, 20210:1, 20360:1",
        },
        Description = Texts.Descriptions.Tesla,
    };

    // Level II and III look like Level I: they are built on its model. Each copies the game's defense of the same level
    // in the same line, so the game's upgrade, its Level III mod slots and its strike effects all work on them.

    public static readonly DefenseKind Barrier2 = Barrier with
    {
        Title = Texts.Names.Barrier2,
        Section = "ConcreteBarrier2",
        Key = "Barrier2",
        Ids = new RowIds(Item: 930011, Furniture: 930011, Recipe: 9311, Action: 100930011, Effect: 100930011),
        Stock = EnhancedSandbag,
        SaveMarker = "DefensesExpanded.Defense.Barrier2:",
        Level = 2,
        UpgradesTo = 930021,
        Defaults = new DefenseSettings { Health = 2500, Materials = "20004:6, 20361:3", RepairPerPart = 500, RepairCostRatio = 0.5f, SiegePoints = 4, UnlockLevel = 4, UpgradeMaterials = "20360:2, 20362:1, 20385:1" },
        Description = Texts.Descriptions.Barrier2,
    };

    public static readonly DefenseKind Barrier3 = Barrier with
    {
        Title = Texts.Names.Barrier3,
        Section = "ConcreteBarrier3",
        Key = "Barrier3",
        Ids = new RowIds(Item: 930021, Furniture: 930021, Recipe: 9321, Action: 100930021, Effect: 100930021),
        Stock = SpikedBarricade,
        SaveMarker = "DefensesExpanded.Defense.Barrier3:",
        Level = 3,
        UpgradesTo = 0,
        Defaults = new DefenseSettings { Health = 3750, Materials = "20004:6, 20361:3, 20360:2, 20362:1, 20385:1", RepairPerPart = 750, RepairCostRatio = 0.5f, SiegePoints = 8, UnlockLevel = 6 },
        Description = Texts.Descriptions.Barrier3,
    };

    public static readonly DefenseKind Wire2 = Wire with
    {
        Title = Texts.Names.Wire2,
        Section = "BarbedWire2",
        Key = "Wire2",
        Ids = new RowIds(Item: 930012, Furniture: 930012, Recipe: 9312, Action: 100930012, Effect: 100930012),
        Stock = EnhancedSpikes,
        SaveMarker = "DefensesExpanded.Defense.Wire2:",
        Level = 2,
        UpgradesTo = 930022,
        Defaults = new DefenseSettings
        {
            Health = 400, Materials = "20004:4, 20104:4", RepairPerPart = 80, RepairCostRatio = 0.65f, SiegePoints = 6, UnlockLevel = 4,
            Damage = 2, AttackInterval = 2f, AttackRange = 1.2f, MaxTargets = 8, SlowPercent = 45, SlowSeconds = 4f, UpgradeMaterials = "20104:2, 20360:1, 20387:1",
        },
        Description = Texts.Descriptions.Wire2,
        PackageDescription = Texts.CoilPackageDescription,
    };

    public static readonly DefenseKind Wire3 = Wire with
    {
        Title = Texts.Names.Wire3,
        Section = "BarbedWire3",
        Key = "Wire3",
        Ids = new RowIds(Item: 930022, Furniture: 930022, Recipe: 9322, Action: 100930022, Effect: 100930022),
        Stock = SpikedBarricade,
        SaveMarker = "DefensesExpanded.Defense.Wire3:",
        Level = 3,
        UpgradesTo = 0,
        Defaults = new DefenseSettings
        {
            Health = 600, Materials = "20004:4, 20104:6, 20360:1, 20387:1", RepairPerPart = 120, RepairCostRatio = 0.65f, SiegePoints = 12, UnlockLevel = 6,
            Damage = 3, AttackInterval = 2f, AttackRange = 1.2f, MaxTargets = 10, SlowPercent = 50, SlowSeconds = 4f,
        },
        Description = Texts.Descriptions.Wire3,
        PackageDescription = Texts.CoilPackageDescription,
    };

    public static readonly DefenseKind Spikes2 = Spikes with
    {
        Title = Texts.Names.Spikes2,
        Section = "SpikePlate2",
        Key = "Spikes2",
        Ids = new RowIds(Item: 930013, Furniture: 930013, Recipe: 9313, Action: 100930013, Effect: 100930013),
        Stock = EnhancedSpikes,
        SaveMarker = "DefensesExpanded.Defense.Spikes2:",
        Level = 2,
        UpgradesTo = 930023,
        Defaults = new DefenseSettings
        {
            Health = 450, Materials = "20004:4, 20361:2", RepairPerPart = 90, RepairCostRatio = 0.65f, SiegePoints = 6, UnlockLevel = 4,
            Damage = 5, AttackInterval = 2f, AttackRange = 0.8f, MaxTargets = 6, UpgradeMaterials = "20360:2, 20385:1",
        },
        Description = Texts.Descriptions.Spikes2,
    };

    public static readonly DefenseKind Spikes3 = Spikes with
    {
        Title = Texts.Names.Spikes3,
        Section = "SpikePlate3",
        Key = "Spikes3",
        Ids = new RowIds(Item: 930023, Furniture: 930023, Recipe: 9323, Action: 100930023, Effect: 100930023),
        Stock = SpikedBarricade,
        SaveMarker = "DefensesExpanded.Defense.Spikes3:",
        Level = 3,
        UpgradesTo = 0,
        Defaults = new DefenseSettings
        {
            Health = 650, Materials = "20004:4, 20361:2, 20360:2, 20385:1", RepairPerPart = 130, RepairCostRatio = 0.65f, SiegePoints = 12, UnlockLevel = 6,
            Damage = 7, AttackInterval = 2f, AttackRange = 0.8f, MaxTargets = 6,
        },
        Description = Texts.Descriptions.Spikes3,
    };

    public static readonly DefenseKind Turret2 = Turret with
    {
        Title = Texts.Names.Turret2,
        Section = "NailGunTurret2",
        Key = "Turret2",
        Ids = new RowIds(Item: 930014, Furniture: 930014, Recipe: 9314, Action: 100930014, Effect: 100930014),
        Stock = HighSpeedChainsaw,
        SaveMarker = "DefensesExpanded.Defense.Turret2:",
        Level = 2,
        UpgradesTo = 930024,
        Defaults = new DefenseSettings
        {
            Health = 375, Materials = "20210:2, 20361:2, 20004:3, 20362:2", RepairPerPart = 60, RepairCostRatio = 0.8f, SiegePoints = 13, UnlockLevel = 5,
            Damage = 12, AttackInterval = 1.5f, AttackRange = 4.5f, MaxTargets = 1, PowerCost = 4, PowerPerHit = 1f, ShutsDownBelow = 0.5f,
            UpgradeMaterials = "20360:2, 20382:1",
        },
        Description = Texts.Descriptions.Turret2,
    };

    public static readonly DefenseKind Turret3 = Turret with
    {
        Title = Texts.Names.Turret3,
        Section = "NailGunTurret3",
        Key = "Turret3",
        Ids = new RowIds(Item: 930024, Furniture: 930024, Recipe: 9324, Action: 100930024, Effect: 100930024),
        Stock = LethalChainsaw,
        SaveMarker = "DefensesExpanded.Defense.Turret3:",
        Level = 3,
        UpgradesTo = 0,
        Defaults = new DefenseSettings
        {
            Health = 500, Materials = "20210:2, 20361:2, 20004:3, 20362:2, 20360:2, 20382:1", RepairPerPart = 80, RepairCostRatio = 0.8f, SiegePoints = 25, UnlockLevel = 7,
            Damage = 17, AttackInterval = 1.5f, AttackRange = 5f, MaxTargets = 1, PowerCost = 4, PowerPerHit = 1f, ShutsDownBelow = 0.5f,
        },
        Description = Texts.Descriptions.Turret3,
    };

    public static readonly DefenseKind Tesla2 = Tesla with
    {
        Title = Texts.Names.Tesla2,
        Section = "TeslaCoil2",
        Key = "Tesla2",
        Ids = new RowIds(Item: 930015, Furniture: 930015, Recipe: 9315, Action: 100930015, Effect: 100930015),
        Stock = ReinforcedElectricTrap,
        SaveMarker = "DefensesExpanded.Defense.Tesla2:",
        Level = 2,
        UpgradesTo = 930025,
        Defaults = new DefenseSettings
        {
            Health = 375, Materials = "20210:3, 20104:5, 20004:2, 20360:1", RepairPerPart = 60, RepairCostRatio = 0.65f, SiegePoints = 13, UnlockLevel = 7,
            Damage = 27, AttackInterval = 3f, AttackRange = 3.5f, MaxTargets = 8, SlowPercent = 25, SlowSeconds = 2f, PowerCost = 6, PowerPerHit = 2f,
            UpgradeMaterials = "20210:1, 20380:1",
        },
        Description = Texts.Descriptions.Tesla2,
    };

    public static readonly DefenseKind Tesla3 = Tesla with
    {
        Title = Texts.Names.Tesla3,
        Section = "TeslaCoil3",
        Key = "Tesla3",
        Ids = new RowIds(Item: 930025, Furniture: 930025, Recipe: 9325, Action: 100930025, Effect: 100930025),
        Stock = HighVoltageFence,
        SaveMarker = "DefensesExpanded.Defense.Tesla3:",
        Level = 3,
        UpgradesTo = 0,
        Defaults = new DefenseSettings
        {
            Health = 500, Materials = "20210:4, 20104:5, 20004:2, 20360:1, 20380:1", RepairPerPart = 80, RepairCostRatio = 0.65f, SiegePoints = 25, UnlockLevel = 8,
            Damage = 36, AttackInterval = 3f, AttackRange = 4f, MaxTargets = 8, SlowPercent = 30, SlowSeconds = 2f, PowerCost = 6, PowerPerHit = 2f,
        },
        Description = Texts.Descriptions.Tesla3,
    };

    /// <summary>The five defenses at Level I: the ones with their own model and icon, and the ones a pre-1.2 save can craft.</summary>
    public static readonly IReadOnlyList<DefenseKind> LevelOne = new[] { Barrier, Wire, Spikes, Turret, Tesla };

    /// <summary>Every defense, Level I first. The settings and the table writes go in this order.</summary>
    public static readonly IReadOnlyList<DefenseKind> All = LevelOne.Concat(new[] { Barrier2, Wire2, Spikes2, Turret2, Tesla2, Barrier3, Wire3, Spikes3, Turret3, Tesla3 }).ToArray();

    /// <summary>The kind whose furniture id this is, or null.</summary>
    public static DefenseKind? ByFurniture(int furnitureId)
    {
        // A plain loop: this runs on every strike of every defense, and a foreach over the list makes garbage.
        for (var i = 0; i < All.Count; i++)
            if (All[i].Ids.Furniture == furnitureId) return All[i];

        return null;
    }

    /// <summary>
    /// Whether a furniture save is one of the defenses, standing or packed, from its ids alone. The save hooks run for
    /// every furniture in the game, so they check this before reading the rest of the save. It says yes to exactly the
    /// saves <see cref="SaveTwin.ToStock"/> can change.
    /// </summary>
    public static bool HasDefense(int agentConfigId, bool isBagFurniture, int bagFurnitureConfigId) =>
        ByFurniture(agentConfigId) != null || (isBagFurniture && ByFurniture(bagFurnitureConfigId) != null);

    /// <summary>The key the game files a recipe under: its materials, sorted.</summary>
    public static string MaterialKey(IEnumerable<int> materials) => string.Join(",", materials.OrderBy(id => id));

    /// <summary>
    /// Whether the defense's recipe can be crafted. Level II and III are only crafted while upgrades are on, the same
    /// switch that lets a placed defense upgrade into them.
    /// </summary>
    public static bool IsCraftable(DefenseKind kind, bool areUpgradesOn) => kind.Level == 1 || areUpgradesOn;

    /// <summary>The recipes a save started before game 1.2 may craft: Level I only, since that game had no levels.</summary>
    public static IReadOnlyList<int> OldSaveRecipes(IEnumerable<DefenseKind> written) => written.Where(kind => kind.Level == 1).Select(kind => kind.Ids.Recipe).ToList();

    /// <param name="materials">The recipe's materials, each id once per piece.</param>
    /// <param name="wanted">The settings to write; the parts the defense's role does not use are left out.</param>
    /// <param name="upgradeMaterials">What upgrading it to the next level costs, each id once per piece.</param>
    /// <param name="areUpgradesOn">Whether a placed defense can upgrade into the next level.</param>
    public static DefensePlan Plan(DefenseKind kind, IReadOnlyList<int> materials, DefenseSettings wanted, IReadOnlyList<int> upgradeMaterials, bool areUpgradesOn)
    {
        var ids = kind.Ids;
        var settings = kind.Used(wanted);
        var upgradesTo = areUpgradesOn ? kind.UpgradesTo : 0;
        var upgradeCost = upgradesTo > 0 ? upgradeMaterials.ToArray() : Array.Empty<int>();
        var package = kind.TextKey("Package");
        var packageDes = kind.TextKey("PackageDes");
        var name = kind.TextKey("Name");
        var des = kind.TextKey("Des");
        var unpack = kind.TextKey("Unpack");
        var unpacking = kind.TextKey("Unpacking");
        var isElectrical = settings.PowerCost > 0;

        var lines = kind.Lines;

        string Zh(string key) => lines.First(line => line.Key == key).Zh;

        var rows = new[]
        {
            // The stock defense's recipe, so it sits next to it at the workbench and gives the same defense experience.
            new RowPlan(Table.Recipe, ids.Recipe, kind.Stock.Recipe, new[]
            {
                new RowField("ID", ids.Recipe),
                new RowField("ShopName", package),
                new RowField("ShopName_Local", Zh(package)),
                new RowField("ProductID", new[] { ids.Item }),
                new RowField("MaterialList", materials.ToArray()),
                new RowField("IsUseable", IsCraftable(kind, areUpgradesOn)),
            }),
            new RowPlan(Table.Item, ids.Item, kind.Stock.Item, new[]
            {
                new RowField("ID", ids.Item),
                new RowField("ItemName", package),
                new RowField("ItemName_Local", Zh(package)),
                // The package's own line in its popup; the stock package's would name the stock defense.
                new RowField("ItemDes2", packageDes),
                new RowField("ItemDes2_Local", Zh(packageDes)),
                new RowField("TargetFurnitureID", ids.Furniture),
                new RowField("UseAction", ids.Action),
                new RowField("WebIcon", kind.WebIcon),
            }),
            new RowPlan(Table.Action, ids.Action, kind.Stock.Action, new[]
            {
                new RowField("ID", ids.Action),
                new RowField("Name", unpack),
                new RowField("Name_Local", Zh(unpack)),
                new RowField("NameDoing", unpacking),
                new RowField("NameDoing_Local", Zh(unpacking)),
                new RowField("EffectConfigID", ids.Effect),
                new RowField("WebIcon", kind.WebIcon),
            }),
            new RowPlan(Table.Effect, ids.Effect, kind.Stock.Effect, new[]
            {
                new RowField("ID", ids.Effect),
            }),
            new RowPlan(Table.Furniture, ids.Furniture, kind.Stock.Furniture, new[]
            {
                new RowField("ID", ids.Furniture),
                new RowField("Name", name),
                new RowField("Name_Local", Zh(name)),
                new RowField("Des", des),
                new RowField("Des_Local", Zh(des)),
                new RowField("ResName", kind.ResName),
                new RowField("ICON", kind.WebIcon),
                new RowField("FurnitureHP", settings.Health),
                new RowField("FurnitureHPMax", settings.Health),
                new RowField("PowerCost", settings.PowerCost),
                new RowField("IsElectrical", isElectrical),
                new RowField("ElectricalType", isElectrical ? 1 : 0),
            }),
            new RowPlan(Table.Tower, ids.Furniture, kind.Stock.Furniture, new[]
            {
                new RowField("ID", ids.Furniture),
                new RowField("AttackPriority", kind.AttackPriority),
                new RowField("IsWalkThrough", kind.WalkThrough),
                // The spike barrier hurts what bites it; ours do their harm with their own attack instead.
                new RowField("CounterDamage", 0),
                new RowField("Attack", settings.Damage),
                new RowField("AttackInterval", settings.AttackInterval),
                new RowField("AttackRange", settings.AttackRange),
                new RowField("MaxHitTargets", settings.MaxTargets),
                // Since game 1.2.24311 a strike slows a zombie's attacks by the first and its walking by the second.
                new RowField("HitSlowRatio", settings.SlowPercent / 100f),
                new RowField("HitMoveSlowRatio", settings.SlowPercent / 100f),
                new RowField("HitSlowSeconds", settings.SlowSeconds),
                new RowField("PowerCostPerHit", settings.PowerPerHit),
                // Since game 1.2.24311 a tower row names the tower it upgrades into and what that costs. The copied
                // stock link would turn ours into the game's next level, so ours always name our own.
                new RowField("UpgradeToId", upgradesTo),
                new RowField("UpgradeMaterials", upgradeCost),
            }),
        };

        return new DefensePlan(rows, lines, GlobalsOf(kind, settings));
    }

    /// <summary>The defense's entries in the game settings that list defenses by id.</summary>
    public static List<GlobalEntry> GlobalsOf(DefenseKind kind, DefenseSettings settings)
    {
        var id = kind.Ids.Furniture;
        var entries = new List<GlobalEntry>
        {
            new("TowerDeviceRepairCostRatio", $"{id}:{Number(settings.RepairCostRatio)}"),
            new("TowerDeviceRepairHpPerUnit", $"{id}:{settings.RepairPerPart}"),
            new("SiegeElastic_DevPts", $"{id}:{settings.SiegePoints}"),
        };

        if (settings.ShutsDownBelow > 0f) entries.Add(new GlobalEntry("TowerDeviceDisableThreshold", $"{id}:{Number(settings.ShutsDownBelow)}"));

        if (kind.WalkThrough)
            foreach (var zombie in WalkThroughAttackers)
                entries.Add(new GlobalEntry("TowerZombieAttackDevice", $"{zombie}:{id}:1"));

        return entries;
    }

    /// <summary>
    /// Why the plan cannot be written, or nothing if it can. Writing is all or nothing: a defense missing its recipe or
    /// tower row is worse than no defense, and a stock row at one of our ids must never be replaced.
    /// </summary>
    /// <param name="recipeUsing">The id of another recipe made of these materials in any order, or null.</param>
    public static List<string> Problems(DefensePlan plan, Func<Table, int, Slot> slotAt, Func<IReadOnlyList<int>, int?> recipeUsing)
    {
        var problems = new List<string>();

        foreach (var row in plan.Rows)
        {
            if (slotAt(row.Table, row.CopyFrom) == Slot.Empty) problems.Add($"{row.Table} {row.CopyFrom}, the row to copy, is missing");

            if (slotAt(row.Table, row.Id) == Slot.Stock) problems.Add($"{row.Table} {row.Id} is already used by the game");

            if (row.Fields.FirstOrDefault(field => field.Name == "MaterialList")?.Value is int[] materials && recipeUsing(materials) is int other)
                problems.Add($"Recipe {other} already uses the same materials, so only one of the two could be crafted");
        }

        return problems;
    }

    /// <summary>A number the way the game's settings write one: invariant, no trailing zeros.</summary>
    public static string Number(float value) => value.ToString("0.###", CultureInfo.InvariantCulture);
}
