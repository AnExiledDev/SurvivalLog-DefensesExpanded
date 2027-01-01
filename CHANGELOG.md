# Changelog

## 0.3.1

- Saving the game does less work. Defenses Expanded now skips everything that isn't one of its defenses.

## 0.3.0

- New: all five defenses have a Christmas look. It works like the Christmas looks in the game: pick it in the Renovation tab of Planning Mode. You need the game's free Christmas DLC, Survival Log: Christmas at World's End, and to claim its Christmas Furniture Skins in your save.
- Needs Exiled's Toolkit 0.55.0 or newer.

## 0.2.13

- Now in Spanish too. This is a machine translation. For Spanish you need Exiled's Toolkit 0.53.1 or later.

## 0.2.12

- Fixed: the game could freeze for a moment a few times in the first seconds after your save loaded. The models are now made while your save loads, so the first load after you start the game takes a little longer.
- Needs Exiled's Toolkit 0.50.0 or newer.

## 0.2.11

- Now in Korean, Japanese, Russian and French too. These are machine translations. They need Exiled's Toolkit 0.47.0 or later.
- Made for Survival Log 1.2.24806.

## 0.2.10

- Made for Survival Log 1.2.24510. Needs Exiled's Toolkit 0.33.0 or newer.
- If you play with a community translation pack, the defenses and their packages now show their names and descriptions. Before, you could see text keys in their place.

## 0.2.9

- Made for Survival Log 1.2.24510.
- Barbed Wire is now called Heavy Coiled Wire, since the game now has a Wire Mesh. It fits in one defensive position where Wire Mesh takes two, and it has far more health. Your saved settings for it stay.
- New: every defense has a Level II and a Level III. Upgrade a placed one the same way as the game's defenses, or craft them at the workbench. Level III has two mod slots. Each level has its own settings, and what each upgrade costs is its `UpgradeMaterials` setting. `[Upgrades] Enabled` turns it off. Like the game's upgrades, it only works in a save started on Survival Log 1.2 or later.
- Heavy Coiled Wire and the Tesla Coil now slow a zombie's walking as well as its attacks.
- Fixed: a defense package's description named the game defense it is based on, like Sandbags. It now names the right defense.
- The Nail Gun Turret's description now says how it differs from the game's new Auto Nail Gun: it takes one defensive position and needs no nails.
- The Level I recipes are now on the game's list of recipes that a save started before Survival Log 1.2 may still craft, so they show at the workbench in such a save.
- The unlock level setting now goes up to 8, the Defense skill's new top level.
- Like the game's Electric Trap, the Tesla Coil uses the power stored in your home to soak up damage. The mod page now says so.

## 0.2.8

- Made for Survival Log 1.2.24311.
- These defenses can't be upgraded. The new tower upgrade would have swapped them for a stock defense.
- Upgrade parts on these defenses keep their bonus when you change a setting.

## 0.2.7

- Fixed: UninstallPrep stopped working on Survival Log 1.1.22650.
- Made for Survival Log 1.1.22650.

## 0.2.6

- Small speed up: the mod no longer checks the defense recipes every few seconds. It checks them only when the game shows or unlocks a recipe, or loads a save.
- Small speed up: the mod reads the time in a cheaper way.
- Fixed a rare case where a defense could be saved as itself instead of as the stock defense it copies.
- Fixed a rare case where a new turret's heads would not turn toward zombies.
- Made for Survival Log 1.1.21671.

## 0.2.5

- Fixed: if a defense could not be added to the game, for example because another mod uses the same id, loading a save with that defense in it could go wrong. Now it stays the stock defense it copies for that load and turns back once it can be added again.
- Made for Survival Log 1.1.21671.

## 0.2.4

- Mod Manager's Conflicts tab can now see what Defenses Expanded adds to the game, like the defenses and the defense skill levels that unlock them, so it can show when another mod changes the same things.
- Now needs Exiled's Toolkit 0.28.0 or newer.
- Made for Survival Log 1.1.21271.

## 0.2.3

- Clearer wording in the settings, the Cheat Menu test buttons and the log.
- Made for Survival Log 1.1.20719.

## 0.2.2

- If a game update stops the mod from hooking into the game, the Mod Manager now shows that the mod may need an update.
- Made for Survival Log 1.1.20719.

## 0.2.1

- Nail Gun Turrets are lighter on performance while they're firing.
- Fixed: if the defenses failed to load into the game, they could stay missing until you changed a setting. The mod now tries again on its own.
- The `Materials` description now says you can use up to 99 of each item.
- Made for Survival Log 1.1.20719.

## 0.2.0

- Each defense now unlocks at a Defense skill level: the Concrete Barrier, Barbed Wire and Spike Plate at level 2, the Nail Gun Turret at level 3 and the Tesla Coil at level 5. Each defense has a new `UnlockLevel` setting to change its level.
- The early defenses cost less to make and the late ones cost more, and a defense that unlocks later now does more damage. See Settings for the new numbers.
- The Nail Gun Turret turns its head to face the zombie it is shooting and kicks back on each shot.
- The Nail Gun Turret and Tesla Coil now face the right way.
- Placing a defense no longer freezes the game for a moment. The models now load a few seconds after a run starts instead of the first time you place one.
- Two new Cheat Menu test buttons: one gives you one of each defense, and one starts a large test wave.
- Made for Survival Log 1.1.20719.

## 0.1.4

- With Mod Manager, each defense's `Materials` setting shows as item cards you pick from a list. The defense's package shows beside them with its pieces, weight and value.
- Made for Survival Log 1.1.20719.

## 0.1.3

- Now needs Exiled's Toolkit 0.19.0 or newer, because some of the mod's code moved there.
- Made for Survival Log 1.1.20719.

## 0.1.2

- Setting a Nail Gun Turret's or Tesla Coil's `PowerCost` to `0`, or from `0` back up, now applies right away. The defense joins or leaves the power grid without reloading the save.

## 0.1.1

- Fixed: changing any setting could take health from a damaged defense when a talent had raised its maximum health. Now only a change to `Health` moves a defense's health, and the defense keeps the same share of its health.
- With `UninstallPrep` on, a placed Concrete Barrier is saved with no more health than Sandbags can hold.
- Fixed: a defense could show up as the game defense it is based on if its attack effect failed to play.

## 0.1.0

- First build: the Concrete Barrier, Barbed Wire, Spike Plate, Nail Gun Turret and Tesla Coil, each with its own model and icon.
- Made for Survival Log 1.1.20151.
