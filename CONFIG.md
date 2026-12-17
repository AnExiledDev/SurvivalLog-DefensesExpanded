# Defenses Expanded settings

The settings are in `BepInEx\config\com.dev.survivallog.defensesexpanded.cfg`, which is made the first time you start the game with the mod. You can change them in game on the Mod Manager's Mods screen, or edit the file while the game is closed. A change on the Mods screen applies right away, to the defenses you've already placed too. Delete the file to get the defaults back.

Each defense has its own section: `[ConcreteBarrier]`, `[BarbedWire]`, `[SpikePlate]`, `[NailGunTurret]` and `[TeslaCoil]`. Level II and III have their own too, with 2 or 3 on the end: `[ConcreteBarrier2]`, `[ConcreteBarrier3]` and so on. The Heavy Coiled Wire keeps the `[BarbedWire]` sections from when it was called Barbed Wire, so your saved settings stay. A section holds only the settings that defense uses.

## Upgrades

| Setting | Default | What it does |
| --- | --- | --- |
| `Enabled` | `true` | Lets a placed defense be upgraded to Level II and then Level III, the same way as the game's defenses, and lets you craft Level II and III at the workbench. When off, they can't be upgraded and only Level I can be crafted. Level II and III defenses you already have stay as they are. Like the game's upgrades, this only works in a save started on Survival Log 1.2 or later. |

## Every defense

| Setting | Barrier | Wire | Spikes | Turret | Tesla | What it does |
| --- | --- | --- | --- | --- | --- | --- |
| `Health` | `1500` | `250` | `300` | `250` | `250` | How much damage it takes before it breaks. The game's Sandbags have 600 and its other defenses 200. A change keeps each placed defense at the same share of its health. Any value from `1` to `20000`. |
| `Materials` | `20004:4, 20361:1` | `20004:3, 20104:2` | `20004:2, 20361:1` | `20210:1, 20361:1, 20004:3` | `20210:2, 20104:3, 20004:2` | What it takes to craft its package, written as item id:count pairs separated by commas. 20004 is Scrap Metal, 20104 Wire, 20210 Electronic Components, 20360 Fine Sheet Metal, 20361 Iron Rod, 20362 Iron Parts, 20380 High-Voltage Transformer, 20382 Bolt Assembly, 20385 Barbed Steel Strap and 20387 Razor Wire. Up to 7 different items and up to 99 of each. A list the game cannot use (one it cannot read, an item that does not exist, or the same materials as another recipe, the other defenses' included) falls back to the default, with a line in `BepInEx\LogOutput.log` saying why. |
| `RepairPerPart` | `300` | `50` | `60` | `40` | `40` | How much health one Repair Parts puts back. The game's Sandbags get 200 and its Spike Barrier 50. Any value from `1` to `5000`. |
| `RepairCostRatio` | `0.5` | `0.65` | `0.65` | `0.8` | `0.65` | How many Repair Parts it takes to fix it from broken, as a share of what it costs to craft. `0.5` is half. The game uses 0.5 for its Sandbags and 0.8 for its Mechanical Chainsaw. Any value from `0` to `2`. |
| `SiegePoints` | `2` | `3` | `3` | `6` | `6` | How much each one adds to the size of the next siege. The game counts its Sandbags as 1 and its Mechanical Chainsaw as 6. Any value from `0` to `50`. |
| `UnlockLevel` | `2` | `2` | `2` | `3` | `5` | The Defense skill level you need before you can craft it. For Level II and III it is also the level you need to upgrade a defense into it. `0` needs no level. The game's Electric Trap needs level 3 and its Mechanical Chainsaw level 4. Any value from `0` to `8`. |
| `UpgradeMaterials` | `20004:2, 20361:2` | `20104:2, 20004:1` | `20004:2, 20361:1` | `20361:1, 20362:2, 20210:1` | `20104:2, 20210:1, 20360:1` | What it takes to upgrade a placed one to the next level, written like `Materials`. Only Level I and II have it. The game takes no Repair Parts for an upgrade, so a list with Repair Parts in it falls back to the default, like a list the game cannot use. |

## Defenses that strike (Wire, Spikes, Turret, Tesla)

| Setting | Wire | Spikes | Turret | Tesla | What it does |
| --- | --- | --- | --- | --- | --- |
| `Damage` | `1` | `3` | `8` | `18` | How much damage it does to each zombie it strikes. The game's Electric Trap does 2 and its Mechanical Chainsaw 12. Any value from `0` to `500`. |
| `AttackInterval` | `2` | `2` | `1.5` | `3` | Seconds between strikes. Any value from `0.1` to `60`. |
| `AttackRange` | `1.2` | `0.8` | `4` | `3` | How close a zombie has to be to get struck, in meters. Any value from `0.1` to `10`. |
| `MaxTargets` | `6` | `6` | `1` | `8` | How many zombies it strikes at once. Any value from `1` to `50`. |

## Defenses that slow (Wire, Tesla)

| Setting | Wire | Tesla | What it does |
| --- | --- | --- | --- |
| `SlowPercent` | `40` | `20` | How much it slows each zombie it strikes, both its walking and its attacks, in percent. `0` means no slowing. The game's Electric Trap slows walking by 30 and attacks by 50. Any value from `0` to `90`. |
| `SlowSeconds` | `4` | `2` | How long the slow lasts, in seconds. Any value from `0` to `60`. |

## Defenses that need power (Turret, Tesla)

| Setting | Turret | Tesla | What it does |
| --- | --- | --- | --- |
| `PowerCost` | `4` | `6` | How much power it draws. Without power it does not strike. `0` means it works with no power at all. The game's Electric Trap draws 3 and its Mechanical Chainsaw 5. Any value from `0` to `50`. |
| `PowerPerHit` | `1` | `2` | How much extra power it uses on each strike. Any value from `0` to `50`. |
| `ShutsDownBelow` | `0.5` | `0` | When its health falls below this share, it stops working until you repair it. `0.5` is half. `0` keeps it working until it breaks. The game's Mechanical Chainsaw uses 0.5. Any value from `0` to `0.95`. |

## Level II and III

Their sections have the same settings as Level I. These are the defaults.

| Section | `Health` | `Materials` | `RepairPerPart` | `RepairCostRatio` | `SiegePoints` | `UnlockLevel` | `UpgradeMaterials` |
| --- | --- | --- | --- | --- | --- | --- | --- |
| `ConcreteBarrier2` | `2500` | `20004:6, 20361:3` | `500` | `0.5` | `4` | `4` | `20360:2, 20362:1, 20385:1` |
| `ConcreteBarrier3` | `3750` | `20004:6, 20361:3, 20360:2, 20362:1, 20385:1` | `750` | `0.5` | `8` | `6` | |
| `BarbedWire2` | `400` | `20004:4, 20104:4` | `80` | `0.65` | `6` | `4` | `20104:2, 20360:1, 20387:1` |
| `BarbedWire3` | `600` | `20004:4, 20104:6, 20360:1, 20387:1` | `120` | `0.65` | `12` | `6` | |
| `SpikePlate2` | `450` | `20004:4, 20361:2` | `90` | `0.65` | `6` | `4` | `20360:2, 20385:1` |
| `SpikePlate3` | `650` | `20004:4, 20361:2, 20360:2, 20385:1` | `130` | `0.65` | `12` | `6` | |
| `NailGunTurret2` | `375` | `20210:2, 20361:2, 20004:3, 20362:2` | `60` | `0.8` | `13` | `5` | `20360:2, 20382:1` |
| `NailGunTurret3` | `500` | `20210:2, 20361:2, 20004:3, 20362:2, 20360:2, 20382:1` | `80` | `0.8` | `25` | `7` | |
| `TeslaCoil2` | `375` | `20210:3, 20104:5, 20004:2, 20360:1` | `60` | `0.65` | `13` | `7` | `20210:1, 20380:1` |
| `TeslaCoil3` | `500` | `20210:4, 20104:5, 20004:2, 20360:1, 20380:1` | `80` | `0.65` | `25` | `8` | |

| Section | `Damage` | `AttackInterval` | `AttackRange` | `MaxTargets` | `SlowPercent` | `SlowSeconds` | `PowerCost` | `PowerPerHit` | `ShutsDownBelow` |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| `BarbedWire2` | `2` | `2` | `1.2` | `8` | `45` | `4` | | | |
| `BarbedWire3` | `3` | `2` | `1.2` | `10` | `50` | `4` | | | |
| `SpikePlate2` | `5` | `2` | `0.8` | `6` | | | | | |
| `SpikePlate3` | `7` | `2` | `0.8` | `6` | | | | | |
| `NailGunTurret2` | `12` | `1.5` | `4.5` | `1` | | | `4` | `1` | `0.5` |
| `NailGunTurret3` | `17` | `1.5` | `5` | `1` | | | `4` | `1` | `0.5` |
| `TeslaCoil2` | `27` | `3` | `3.5` | `8` | `25` | `2` | `6` | `2` | `0` |
| `TeslaCoil3` | `36` | `3` | `4` | `8` | `30` | `2` | `6` | `2` | `0` |

## Uninstall

| Setting | Default | What it does |
| --- | --- | --- |
| `UninstallPrep` | `false` | Turn this on before you remove the mod, then load your save. Every defense package of every level turns into the package of the game defense it is based on. That covers your bags, storage, the floor and every other place in the save. Placed defenses are always saved as those game defenses, so they need nothing. Then save the game, quit, and delete `DefensesExpanded.dll`. `BepInEx\LogOutput.log` lists what was changed. Turning this off again does not change the packages back. |
