using ExiledToolkit.Kit;

namespace DefensesExpanded.Core;

/// <summary>Every line the mod shows a player, in English and Chinese.</summary>
public static class Texts
{
    // A defense's package and the action that unwraps it. {0} is the defense's name. In the two unwrap lines it is the package's name.
    public static readonly Phrase Package = new("{0} Package", "{0}包裹");
    public static readonly Phrase PackageDescription = new("A {0} that can be installed at defensive positions.", "拆封后可安装到防御位的{0}");

    // The wire is a coil, so its package line reads "Heavy Coiled Wire that...", the way the game words its Wire Mesh.
    public static readonly Phrase CoilPackageDescription = new("{0} that can be installed at defensive positions.", "拆封后可安装到防御位的{0}");

    public static readonly Phrase Unpack = new("Unwrap {0}", "拆封 {0}");
    public static readonly Phrase Unpacking = new("Unwrapping {0}...", "拆封 {0}中…");

    /// <summary>Names an item in a setting's description. {0} is the item id, {1} its name.</summary>
    public static readonly Phrase ItemIs = new("{0} is {1}", "{0} 是{1}");

    /// <summary>The defenses' names. Each field is named after the middle of the defense's text keys, like Barrier in DefensesExpanded_Barrier_Name.</summary>
    public static class Names
    {
        public static readonly Phrase Barrier = new("Concrete Barrier", "混凝土路障");
        public static readonly Phrase Wire = new("Heavy Coiled Wire", "重型蛇腹刺网");
        public static readonly Phrase Spikes = new("Spike Plate", "钉板");
        public static readonly Phrase Turret = new("Nail Gun Turret", "射钉炮塔");
        public static readonly Phrase Tesla = new("Tesla Coil", "特斯拉线圈");
        public static readonly Phrase Barrier2 = new("Concrete Barrier II", "混凝土路障·二级");
        public static readonly Phrase Barrier3 = new("Concrete Barrier III", "混凝土路障·三级");
        public static readonly Phrase Wire2 = new("Heavy Coiled Wire II", "重型蛇腹刺网·二级");
        public static readonly Phrase Wire3 = new("Heavy Coiled Wire III", "重型蛇腹刺网·三级");
        public static readonly Phrase Spikes2 = new("Spike Plate II", "钉板·二级");
        public static readonly Phrase Spikes3 = new("Spike Plate III", "钉板·三级");
        public static readonly Phrase Turret2 = new("Nail Gun Turret II", "射钉炮塔·二级");
        public static readonly Phrase Turret3 = new("Nail Gun Turret III", "射钉炮塔·三级");
        public static readonly Phrase Tesla2 = new("Tesla Coil II", "特斯拉线圈·二级");
        public static readonly Phrase Tesla3 = new("Tesla Coil III", "特斯拉线圈·三级");
    }

    public static class Descriptions
    {
        public static readonly Phrase Barrier = new(
            "A heavy barrier of cast concrete. It blocks zombies far longer than sandbags.",
            "浇筑混凝土制成的厚重路障，比沙包更能长久挡住丧尸。");

        public static readonly Phrase Wire = new(
            "A heavy coil of barbed wire that fits in one defensive position. Zombies can push through it, but it cuts them and slows them down as they go. It takes far more damage than Wire Mesh before it breaks.",
            "一卷粗重的带刺铁丝，只占一个防御位。丧尸能挤过去，但会一路被割伤、被拖慢。比铁丝网耐打得多。");

        public static readonly Phrase Spikes = new(
            "A plank studded with spikes, laid flat on the ground. Zombies walk over it and are stabbed with every step.",
            "钉满尖刺的木板，平铺在地上。丧尸可以走过去，但每一步都会被扎伤。");

        public static readonly Phrase Turret = new(
            "A nail gun on a turning mount. It fits in one defensive position and runs on power, with no nails to load. It fires at zombies from a distance, one at a time.",
            "装在转台上的射钉枪，只占一个防御位，靠电力运转，不用装钉子。会从远处一个接一个地射击丧尸。");

        public static readonly Phrase Tesla = new(
            "A powered coil that throws arcs of electricity into the zombies around it, shocking several at once and slowing them down.",
            "通电的线圈，向周围的丧尸放出电弧，一次电击好几只并减慢它们。");

        public static readonly Phrase Barrier2 = new(
            "A Concrete Barrier with iron rods cast inside. It takes more damage before it breaks.",
            "内部浇入铁棍的混凝土路障，被打坏前能承受更多伤害。");

        public static readonly Phrase Barrier3 = new(
            "A Concrete Barrier faced with sheet metal. It takes the most damage of any barrier before it breaks.",
            "外面包着铁皮的混凝土路障，是最耐打的路障。");

        public static readonly Phrase Wire2 = new(
            "Thicker coils of barbed wire. They cut harder and catch more zombies at once.",
            "更粗的带刺铁丝，割得更狠，一次能缠住更多丧尸。");

        public static readonly Phrase Wire3 = new(
            "Coils of razor wire. They cut the hardest and slow zombies the most.",
            "刀片刺网绕成的铁丝卷，割得最狠，减速也最强。");

        public static readonly Phrase Spikes2 = new(
            "A Spike Plate with longer spikes. It stabs harder with every step.",
            "尖刺更长的钉板，每一步都扎得更狠。");

        public static readonly Phrase Spikes3 = new(
            "A Spike Plate with barbed steel spikes. It does the most damage of any plate.",
            "带刺钢做成尖刺的钉板，伤害最高。");

        public static readonly Phrase Turret2 = new(
            "A Nail Gun Turret with a stronger motor. It hits harder and reaches farther.",
            "换了更强电机的射钉炮塔，打得更狠，射得更远。");

        public static readonly Phrase Turret3 = new(
            "A Nail Gun Turret with a bolt assembly. It hits the hardest and reaches the farthest.",
            "装了枪机组件的射钉炮塔，伤害最高，射程最远。");

        public static readonly Phrase Tesla2 = new(
            "A bigger Tesla Coil. Its arcs hit harder and reach farther.",
            "更大的特斯拉线圈，电弧更强、更远。");

        public static readonly Phrase Tesla3 = new(
            "A Tesla Coil with a high-voltage transformer. Its arcs hit the hardest and reach the farthest.",
            "装了高压变压器的特斯拉线圈，电弧最强，打得最远。");
    }

    /// <summary>
    /// The game's names for the items the default recipes use. These are copies, since a setting's description is written
    /// before the game's tables load.
    /// </summary>
    public static class Materials
    {
        public static readonly Phrase ScrapMetal = new("Scrap Metal", "铁皮");
        public static readonly Phrase Wire = new("Wire", "铁丝");
        public static readonly Phrase ElectronicComponents = new("Electronic Components", "电器元件");
        public static readonly Phrase FineSheetMetal = new("Fine Sheet Metal", "精致铁皮");
        public static readonly Phrase IronRod = new("Iron Rod", "铁棍");
        public static readonly Phrase IronParts = new("Iron Parts", "铁制零件");
        public static readonly Phrase HighVoltageTransformer = new("High-Voltage Transformer", "高压变压器");
        public static readonly Phrase BoltAssembly = new("Bolt Assembly", "枪机组件");
        public static readonly Phrase BarbedSteelStrap = new("Barbed Steel Strap", "带刺钢带");
        public static readonly Phrase RazorWire = new("Razor Wire", "刀片刺网");
    }
}
