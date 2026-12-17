using System.Collections.Generic;
using System.Linq;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Unity.IL2CPP;
using DefensesExpanded.Adapters;
using DefensesExpanded.Core;
using ExiledToolkit;
using ExiledToolkit.Game;
using HarmonyLib;

namespace DefensesExpanded;

[BepInPlugin(Guid, "Defenses Expanded", Version)]
[BepInDependency("com.dev.survivallog.exiledtoolkit", ">=0.28.0")]
public sealed class Plugin : BasePlugin
{
    internal const string Guid = "com.dev.survivallog.defensesexpanded";
    private const string Version = "0.2.9";

    public override void Load()
    {
        var uninstallPrep = Config.Bind("Uninstall", "UninstallPrep", false,
            "Turn this on before you remove Defenses Expanded, then load your save. Every Concrete Barrier, Heavy Coiled Wire, Spike Plate, Nail Gun Turret and Tesla Coil Package, at every level, turns into the package of the game defense it is based on (Sandbags, Spike Barrier, Mechanical Chainsaw or Electric Trap, or the game's Level II or III defense of the same kind). That covers your bags, storage, the floor and every other place in the save. Placed defenses are always saved as those game defenses, so they need nothing. Then save the game, quit, and delete DefensesExpanded.dll. LogOutput.log lists what was changed. Turning this off again does not change the packages back.\n" +
            "移除防御扩展模组之前请先打开此项，然后读取存档。每个混凝土路障、重型蛇腹刺网、钉板、射钉炮塔和特斯拉线圈包裹（每个等级都算）都会变成它所仿照的游戏防御设施（沙包、尖刺障碍、机械电锯或电网，或同类的游戏二级、三级防御设施）的包裹，背包、储物、地上和存档里的其他地点都包括在内。已摆放的防御设施本来就按这些游戏防御设施保存，不用处理。然后存档、退出游戏，再删除 DefensesExpanded.dll。改了哪些东西写在 LogOutput.log 里。之后再关掉此项，包裹也不会变回来。");

        var upgrades = Config.Bind("Upgrades", "Enabled", true,
            "Lets a placed Concrete Barrier, Heavy Coiled Wire, Spike Plate, Nail Gun Turret or Tesla Coil be upgraded to Level II and then Level III, the same way as the game's defenses, and lets you craft Level II and III at the workbench. When off, they can't be upgraded and only Level I can be crafted. Level II and III defenses you already have stay as they are. Like the game's upgrades, this only works in a save started on Survival Log 1.2 or later.\n" +
            "可以像游戏里的防御设施一样，把已摆放的混凝土路障、重型蛇腹刺网、钉板、射钉炮塔或特斯拉线圈升到二级，再升到三级，也可以在工作台直接制作二级和三级。关闭后不能升级，只能制作一级。已经有的二级、三级防御设施保持不变。和游戏的升级一样，只在 Survival Log 1.2 及以后开始的存档里有效。");

        foreach (var kind in DefenseRows.All) BindSettings(kind);

        LiveSettings.Watch(upgrades, CurrentSettings.SetUpgrades);

        LiveSettings.Watch(uninstallPrep, isOn =>
        {
            UninstallPrep.Set(isOn);
            if (isOn) Log.LogInfo("Uninstall prep is on: load a save to turn the defense packages into the packages of the game defenses they are based on");
        });

        var tables = new DefenseTables(message => Log.LogInfo(message));
        var hooks = new PatchKit(new Harmony(Guid), Warn);
        var iconPlaced = false;

        SavePatches.Apply(hooks);
        RecipeWakes.Apply(hooks);
        FxPatches.Apply(hooks);
        DefenseModel.Apply(hooks, message => Log.LogInfo(message));

        DefenseTicker.Log = message => Log.LogError(message);
        UninstallPrep.Log = message => Log.LogInfo(message);
        DefenseTicker.Check = now =>
        {
            if (!iconPlaced)
            {
                iconPlaced = true;
                Log.LogInfo(DefenseIcon.Place());
            }

            tables.Tick(now);
            UninstallPrep.Tick(now);
            DefenseModel.Prewarm(now);
            TurretAim.Update(now, UnityEngine.Time.deltaTime);
        };
        AddComponent<DefenseTicker>();
        Log.LogInfo($"Defenses Expanded {Version} loaded");
    }

    /// <summary>A hook that could not be placed is an error, so the Mod Manager can show the mod may need an update.</summary>
    private void Warn(string message)
    {
        if (HookFailure.Is(message)) Log.LogError(message);
        else Log.LogWarning(message);
    }

    /// <summary>
    /// One section of settings per defense, with only the settings its role uses. Every one applies live: the
    /// defense's rows are rewritten when one changes, and the defenses already placed take the new numbers.
    /// </summary>
    private void BindSettings(DefenseKind kind)
    {
        var section = kind.Section;
        var name = kind.Name;
        var zh = kind.Texts.First(text => text.Key == kind.TextKey("Name")).Zh;
        var d = kind.Defaults;
        var entries = new List<ConfigEntryBase>();

        ConfigEntry<T> Bind<T>(string key, T value, string en, string chinese, AcceptableValueBase? range = null, params object[] tags)
        {
            var entry = Config.Bind(section, key, value, new ConfigDescription(en + "\n" + chinese, range, tags));

            entries.Add(entry);

            return entry;
        }

        var health = Bind("Health", d.Health,
            $"How much damage a {name} takes before it breaks. The game's Sandbags have 600 and its Spike Barrier 200.",
            $"{zh}被打坏前能承受多少伤害。游戏里的沙包是 600，尖刺障碍是 200。",
            new AcceptableValueRange<int>(1, 20000));
        var materials = Bind("Materials", d.Materials,
            $"What it takes to craft a {name} Package, written as item id:count pairs separated by commas. {ItemNames.English(d.Materials)} Up to {MaterialList.MostKinds} different items and up to {MaterialList.MostOfOne} of each. A list the game cannot use (an unknown item, or the same materials as another recipe) falls back to the default, and LogOutput.log says why.",
            $"制作{zh}包裹所需的材料，写成「物品id:数量」，用逗号隔开。{ItemNames.Chinese(d.Materials)}最多 {MaterialList.MostKinds} 种物品，每种最多 {MaterialList.MostOfOne} 个。游戏用不了的清单（物品不存在，或和别的配方材料相同）会改用默认值，原因写在 LogOutput.log 里。",
            null, "ModManager.Control=ItemCounts", $"ModManager.MaxKinds={MaterialList.MostKinds}", $"ModManager.MaxCount={MaterialList.MostOfOne}", $"ModManager.Makes={kind.Ids.Item}");
        var repairPerPart = Bind("RepairPerPart", d.RepairPerPart,
            $"How much health one Repair Parts puts back on a {name}. The game's Sandbags get 200 and its Spike Barrier 50.",
            $"每个维修零件能为{zh}恢复多少耐久。游戏里的沙包是 200，尖刺障碍是 50。",
            new AcceptableValueRange<int>(1, 5000));
        var repairCost = Bind("RepairCostRatio", d.RepairCostRatio,
            $"How many Repair Parts it takes to fix a broken {name}, as a share of what it costs to craft. 0.5 is half. The game uses 0.5 for its Sandbags and 0.8 for its Mechanical Chainsaw.",
            $"把完全损坏的{zh}修好要用多少维修零件，按制作材料的比例算。0.5 表示一半。游戏里的沙包是 0.5，机械电锯是 0.8。",
            new AcceptableValueRange<float>(0f, 2f));
        var siege = Bind("SiegePoints", d.SiegePoints,
            $"How much each {name} adds to the size of the next siege: the more defenses you build, the more zombies come. The game counts its Sandbags as 1 and its Mechanical Chainsaw as 6.",
            $"每个{zh}让下一次围攻增加多少规模：防御设施越多，来的丧尸越多。游戏里的沙包算 1，机械电锯算 6。",
            new AcceptableValueRange<int>(0, 50));
        // The game checks the level of the recipe it upgrades into, so for Level II and III the same level also allows the upgrade.
        var unlockLevel = Bind("UnlockLevel", d.UnlockLevel,
            kind.Level == 1
                ? $"The Defense skill level you need before you can craft a {name}. 0 needs no level. The game's Electric Trap needs level 3 and its Mechanical Chainsaw level 4."
                : $"The Defense skill level you need before you can craft a {name} or upgrade a defense into one. 0 needs no level. The game's Level {(kind.Level == 2 ? "II" : "III")} defenses need level {(kind.Level == 2 ? "4 to 6" : "6 to 8")}.",
            kind.Level == 1
                ? $"需要防御技能达到几级才能制作{zh}。0 表示不需要等级。游戏里的电网需要 3 级，机械电锯需要 4 级。"
                : $"需要防御技能达到几级才能制作{zh}，或把防御设施升级成{zh}。0 表示不需要等级。游戏里的{(kind.Level == 2 ? "二" : "三")}级防御设施需要 {(kind.Level == 2 ? "4 到 6" : "6 到 8")} 级。",
            new AcceptableValueRange<int>(0, DefenseRows.TopLevel));

        ConfigEntry<int>? damage = null, maxTargets = null, slowPercent = null, powerCost = null;
        ConfigEntry<float>? interval = null, range = null, slowSeconds = null, powerPerHit = null, shutsDown = null;

        if (kind.Attacks)
        {
            damage = Bind("Damage", d.Damage,
                $"How much damage a {name} does to each zombie it strikes. The game's Electric Trap does 2 and its Mechanical Chainsaw 12.",
                $"{zh}每次对命中的每只丧尸造成多少伤害。游戏里的电网是 2，机械电锯是 12。",
                new AcceptableValueRange<int>(0, 500));
            interval = Bind("AttackInterval", d.AttackInterval,
                $"Seconds between a {name}'s strikes.",
                $"{zh}两次攻击之间隔几秒。",
                new AcceptableValueRange<float>(0.1f, 60f));
            range = Bind("AttackRange", d.AttackRange,
                $"How close a zombie has to be for a {name} to strike it, in meters.",
                $"丧尸离{zh}多远以内会被攻击，单位是米。",
                new AcceptableValueRange<float>(0.1f, 10f));
            maxTargets = Bind("MaxTargets", d.MaxTargets,
                $"How many zombies a {name} strikes at once.",
                $"{zh}一次最多攻击几只丧尸。",
                new AcceptableValueRange<int>(1, 50));
        }

        if (kind.Slows)
        {
            slowPercent = Bind("SlowPercent", d.SlowPercent,
                $"How much a {name} slows each zombie it strikes, both its walking and its attacks, in percent. 0 means no slowing. The game's Electric Trap slows walking by 30 and attacks by 50.",
                $"被{zh}击中的丧尸走路和攻击都慢多少，单位是百分比。0 表示不减速。游戏里的电网让走路慢 30，攻击慢 50。",
                new AcceptableValueRange<int>(0, 90));
            slowSeconds = Bind("SlowSeconds", d.SlowSeconds,
                $"How many seconds the slow from a {name} lasts.",
                $"{zh}的减速效果持续几秒。",
                new AcceptableValueRange<float>(0f, 60f));
        }

        if (kind.Powered)
        {
            powerCost = Bind("PowerCost", d.PowerCost,
                $"How much power a {name} draws. Without power it does not strike. 0 means it works with no power at all. The game's Electric Trap draws 3 and its Mechanical Chainsaw 5.",
                $"{zh}的耗电量。没有电时不会攻击。0 表示完全不用电也能工作。游戏里的电网耗电 3，机械电锯耗电 5。",
                new AcceptableValueRange<int>(0, 50));
            powerPerHit = Bind("PowerPerHit", d.PowerPerHit,
                $"How much extra power a {name} uses on each strike.",
                $"{zh}每次攻击额外消耗的电量。",
                new AcceptableValueRange<float>(0f, 50f));
            shutsDown = Bind("ShutsDownBelow", d.ShutsDownBelow,
                $"When a {name}'s health falls below this share, it stops working until you repair it. 0.5 is half its health. 0 keeps it working until it breaks. The game's Mechanical Chainsaw uses 0.5.",
                $"{zh}的耐久低于这个比例时会停止工作，直到修好为止。0.5 表示一半耐久。0 表示一直工作到损坏。游戏里的机械电锯是 0.5。",
                new AcceptableValueRange<float>(0f, 0.95f));
        }

        ConfigEntry<string>? upgradeMaterials = null;

        if (kind.UpgradesTo > 0 && DefenseRows.ByFurniture(kind.UpgradesTo) is { } next)
        {
            var nextZh = next.Texts.First(text => text.Key == next.TextKey("Name")).Zh;

            upgradeMaterials = Bind("UpgradeMaterials", d.UpgradeMaterials,
                $"What it takes to upgrade a placed {name} into a {next.Name}, written as item id:count pairs separated by commas. {ItemNames.English(d.UpgradeMaterials)} Up to {MaterialList.MostKinds} different items and up to {MaterialList.MostOfOne} of each. The game takes no Repair Parts for an upgrade. A list the game cannot use (an unknown item, or Repair Parts) falls back to the default, and LogOutput.log says why.",
                $"把已摆放的{zh}升级成{nextZh}所需的材料，写成「物品id:数量」，用逗号隔开。{ItemNames.Chinese(d.UpgradeMaterials)}最多 {MaterialList.MostKinds} 种物品，每种最多 {MaterialList.MostOfOne} 个。游戏升级不收维修零件。游戏用不了的清单（物品不存在，或含有维修零件）会改用默认值，原因写在 LogOutput.log 里。",
                null, "ModManager.Control=ItemCounts", $"ModManager.MaxKinds={MaterialList.MostKinds}", $"ModManager.MaxCount={MaterialList.MostOfOne}");
        }

        LiveSettings.Watch(() => CurrentSettings.Set(kind, new DefenseSettings
        {
            Health = health.Value,
            Materials = materials.Value,
            RepairPerPart = repairPerPart.Value,
            RepairCostRatio = repairCost.Value,
            SiegePoints = siege.Value,
            UnlockLevel = unlockLevel.Value,
            Damage = damage?.Value ?? 0,
            AttackInterval = interval?.Value ?? 0f,
            AttackRange = range?.Value ?? 0f,
            MaxTargets = maxTargets?.Value ?? 0,
            SlowPercent = slowPercent?.Value ?? 0,
            SlowSeconds = slowSeconds?.Value ?? 0f,
            PowerCost = powerCost?.Value ?? 0,
            PowerPerHit = powerPerHit?.Value ?? 0f,
            ShutsDownBelow = shutsDown?.Value ?? 0f,
            UpgradeMaterials = upgradeMaterials?.Value ?? "",
        }), entries.ToArray());
    }
}
