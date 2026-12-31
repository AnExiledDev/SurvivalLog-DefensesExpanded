# Defenses Expanded

Adds five new defenses to build against the siege in Survival Log. Each has its own model and icon, unlocks at a Defense skill level, and can be upgraded to Level II and Level III the same way as the game's defenses. The numbers below are the defaults, and you can change every one of them in the settings.

- **Concrete Barrier**: a heavy wall of cast concrete. It blocks zombies like Sandbags do, but with 1500 health instead of 600, and each Repair Parts puts back 300 health.
- **Heavy Coiled Wire**: zombies can walk through it, but it cuts up to 6 of them at a time for 1 damage every 2 seconds and slows them by 40% for 4 seconds. Unlike the game's Wire Mesh, it fits in one defensive position instead of two, and it has 250 health where Wire Mesh has 40.
- **Spike Plate**: it lies flat on the ground. Zombies walk over it and take 3 damage every 2 seconds, up to 6 of them at once.
- **Nail Gun Turret**: runs on 4 power. It turns to face one zombie up to 4 m away and fires for 8 damage every 1.5 seconds. Below half health it stops working until you repair it. Unlike the game's Auto Nail Gun, it takes one defensive position instead of four, and you never load it with nails.
- **Tesla Coil**: runs on 6 power. Every 3 seconds it shocks up to 8 zombies within 3 m for 18 damage and slows them by 20% for 2 seconds. Like the game's Electric Trap, it uses the power stored in your home to soak up damage before it loses health.

Zombies attack them like any other defense, and you fix them with Repair Parts. Each one you build also makes the next siege a bit bigger.

## Level II and III

Upgrade a placed defense the same way you upgrade the game's: it turns into the next level where it stands. Each level looks like Level I and has more health, and the ones that strike hit harder. Level III gets two mod slots, the same ones as the game's Level III defense it is based on. You can also craft Level II and III at the workbench.

| Defense | Health | Damage | Skill level | Upgrade to II | Upgrade to III |
| --- | --- | --- | --- | --- | --- |
| Concrete Barrier | 1500, 2500, 3750 | | 2, 4, 6 | 2 Scrap Metal, 2 Iron Rod | 2 Fine Sheet Metal, 1 Iron Parts, 1 Barbed Steel Strap |
| Heavy Coiled Wire | 250, 400, 600 | 1, 2, 3, hitting up to 6, 8, 10 zombies and slowing them by 40, 45, 50% | 2, 4, 6 | 2 Wire, 1 Scrap Metal | 2 Wire, 1 Fine Sheet Metal, 1 Razor Wire |
| Spike Plate | 300, 450, 650 | 3, 5, 7 | 2, 4, 6 | 2 Scrap Metal, 1 Iron Rod | 2 Fine Sheet Metal, 1 Barbed Steel Strap |
| Nail Gun Turret | 250, 375, 500 | 8, 12, 17 at up to 4, 4.5, 5 m | 3, 5, 7 | 1 Iron Rod, 2 Iron Parts, 1 Electronic Components | 2 Fine Sheet Metal, 1 Bolt Assembly |
| Tesla Coil | 250, 375, 500 | 18, 27, 36 at up to 3, 3.5, 4 m, slowing by 20, 25, 30% | 5, 7, 8 | 2 Wire, 1 Electronic Components, 1 Fine Sheet Metal | 1 Electronic Components, 1 High-Voltage Transformer |

Like the game's upgrades, this only works in a save started on Survival Log 1.2 or later. To turn it off, set `[Upgrades] Enabled` to false: then nothing can be upgraded and only Level I can be crafted. Level II and III defenses you already have keep working.

All five defenses have a Christmas look. It works like the Christmas looks in the game: pick it in the Renovation tab of Planning Mode. You need the game's free Christmas DLC, Survival Log: Christmas at World's End, and to claim its Christmas Furniture Skins in your save.

The mod comes in English, Chinese, Korean, Japanese, Russian, French and Spanish. Korean, Japanese, Russian, French and Spanish are machine translations. The defenses' names and descriptions follow the game's language pack. The game has no French pack, so French covers only the mod's settings, once you pick it in Exiled's Toolkit's `Language` setting.

## Getting them

The recipes show up at the workbench once you have any of the game's defense recipes of the same level. Each one unlocks at a Defense skill level: the Concrete Barrier, Heavy Coiled Wire and Spike Plate at level 2, the Nail Gun Turret at level 3 and the Tesla Coil at level 5. For comparison, the game's Electric Trap needs level 3 and its Mechanical Chainsaw level 4. The Level I recipes:

- Concrete Barrier: 4 Scrap Metal and 1 Iron Rod.
- Heavy Coiled Wire: 3 Scrap Metal and 2 Wire.
- Spike Plate: 2 Scrap Metal and 1 Iron Rod.
- Nail Gun Turret: 1 Electronic Components, 1 Iron Rod and 3 Scrap Metal.
- Tesla Coil: 2 Electronic Components, 3 Wire and 2 Scrap Metal.

With Cheat Menu installed, its Mod tests tab has test buttons that show each defense's numbers, show all five recipes right away, give you one of each defense and start a large test wave.

## Settings

The settings are in `BepInEx\config\com.dev.survivallog.defensesexpanded.cfg`, which is made the first time you start the game with the mod. You can change them in game on the Mod Manager's Mods screen, or edit the file while the game is closed. A change on the Mods screen applies right away, to the defenses you've already placed too. See [CONFIG.md](CONFIG.md) for every setting.

## Save safety

Each defense is saved as the game defense it is based on: the Concrete Barrier as Sandbags, Heavy Coiled Wire and the Spike Plate as the Spike Barrier, the Nail Gun Turret as the Mechanical Chainsaw and the Tesla Coil as the Electric Trap. Level II and III are saved as the game's defense of the same kind and level: Enhanced Sandbag, Enhanced Spikes, High-Speed Chainsaw and Reinforced Electric Trap at Level II, and Spiked Barricade, Lethal Chainsaw and High-Voltage Fence at Level III. When the save loads, the mod turns them back. If you load the save without the mod, they show up as those game defenses and the save still loads.

## Uninstall

Defense packages in your bags or storage would be lost without the mod, so do this first:

1. Turn on `UninstallPrep` (on the Mods screen, or in the config file while the game is closed).
2. Load your save. Every defense package of every level, wherever it is, turns into the package of the game defense it is based on. `BepInEx\LogOutput.log` lists what was changed.
3. Save the game and quit. Do steps 2 and 3 for every save you want to keep.

Then delete `DefensesExpanded.dll` from the `BepInEx\plugins` folder. To remove the settings too, also delete `com.dev.survivallog.defensesexpanded.cfg` from `BepInEx\config`.

## Requirements

- Survival Log 1.2.24806.
- BepInEx for Survival Log.
- [Exiled's Toolkit](https://github.com/AnExiledDev/SurvivalLog-ExiledToolkit) 0.55.0 or newer. Defenses Expanded does not load without it. It lets settings changed on the Mod Manager's Mods screen take effect without restarting the game.
- Optional: [Mod Manager](https://www.nexusmods.com/survivallog/mods/73). With it, you can change every setting in game on its Mods screen and see what each one does, without opening the config file. Each defense's materials show as item cards with the item's picture and name: pick an item from a list and set how many, with no item ids to look up.

## Install

Download `DefensesExpanded-x.y.z.zip` from the [latest release](https://github.com/AnExiledDev/SurvivalLog-DefensesExpanded/releases/latest) or from [Nexus Mods](https://www.nexusmods.com/survivallog/mods/139). Extract it into the game folder (the folder with `SurvivalLog.exe`), so `DefensesExpanded.dll` lands in `BepInEx\plugins`. Install BepInEx and Exiled's Toolkit first.

## Known issues

The new defenses can't be dyed. Each one uses the sounds of the game defense it is based on. Level II and III look the same as Level I.

## Feedback and bug reports

Found a bug, have an idea, or something feels off? Come say hi in the [unofficial modding Discord for Survival Log](https://discord.gg/pDrQtqbZgb). You can also post in the Posts tab of the mod's Nexus Mods page. When reporting a bug, attach `BepInEx\LogOutput.log`.

To reach me directly, message `exiled.dev` on Discord, you can find me in the [unofficial modding Discord](https://discord.gg/pDrQtqbZgb) and the [official Survival Log Discord](https://discord.gg/MZGg4gQAUe). I'm also on X as [@AnExiledDev](https://x.com/AnExiledDev).

A Survival Log wiki with detailed documentation for all of my mods is coming soon.

## License

MIT. Copyright (c) 2026 AnExiledDev. See [LICENSE](LICENSE).
