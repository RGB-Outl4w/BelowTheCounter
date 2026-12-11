# Integration notes

The installed target is Steam build 27316719 with `ModGameVersion.Current` **1.0.1.5**. The official repository was available locally at commit `1d0a0f8`. The installed assembly supplied the definitive signatures and call order where the guide described upcoming revisions. [Official API guide](https://github.com/dragonpan2/probably-stolen-modding/blob/main/ModdingGuide.md) · [API changelog](https://github.com/dragonpan2/probably-stolen-modding/blob/main/APIChanges.md)

| Area | Integration |
| --- | --- |
| Navigation | The installed API exposes `AddAfterhourLocation` for afterhours trips, which record an outing and change the carried inventory. For daytime use, the front-shop hatch opens a full-screen cellar on the shop's paper canvas. A separate input-blocking veil switches views and applies changes to the room artwork at full black. The stairs and Escape share the exit sequence. Shop travel, sleep, and session hooks clear the view. |
| Clock and machinery | `OnGoingSleepLate` runs after vanilla nightly machinery and power handling and before the next day's save. `StoreStation.GetDayCounter` keys growth, ordering, and expansion. A saved night marker makes the tick idempotent. Equipment checks the existing grid status or uses `ReactorHelper.DrawStoreEnergy` with an up-to-date full-charge check. |
| Items and demand | `OnModItemDirectoryInit` registers the two mod seed/product pairs. Native ownership and inventory insertion transfer actual items. Glasspod is a material and Cinderveil is a chemical commodity with the game's medium contraband marking on both seed and product. Native customer filters, market prices, inspections, and trade apply once items enter ordinary inventory. The mod adds no guaranteed buyers or direct crop-to-cash conversion. |
| Inventory | Planting accepts effectively owned standard seeds at the top level of the bag or back room. Stolen, modified, and non-resale seeds are excluded. Harvest and withdrawal move one unit at a time and only debit basement stock after the game accepts an item. Pending manual harvest and powered cutting share one remaining quantity. |
| Persistence | `ModHelper.SetModData` stores the schema and state alongside credits and inventory in the same game save. State is read anew for every slot and the original two-bed slice upgrades automatically. An unsupported or malformed payload opens an error panel and is preserved. |
| UI and artwork | The cellar shows a sealed interior, a two-bed renovation, and an expanded interior shared by the four- and six-bed layouts. It opens on the artwork associated with the save's renovation level. High-resolution foliage is anchored to the illustrated soil and drawn back to front under a lightweight dust layer. The console uses native widgets, type, and localized hover hints. `GetModSprite` loads the room, console, and plant layers from `Textures/Paper`. Custom inventory art is 16×16, matching one installed-game grid cell. |
| Security | Zero manifest capabilities, no Harmony patches, no bundled dependencies, no networking, and no direct file access in the mod. The catalogue is read through the supported mod-folder helper after the game registers the mod. |

## Vanilla plant catalogue

The vanilla factories and `PlantList` register the following crops. Basement growth follows its own fictional work and yield values while preserving the game items by ID.

| Plant | Seed ID | Vanilla output used |
| --- | --- | --- |
| Fillerweed | `fillerweed_seed` | `fillerweed` |
| Nutrifruit | `nutrifruit_seed` | `nutrifruit` |
| Kotton | `kotton_seed` | `kotton_fiber` |
| Dream Cap | `dream_cap_seed` | `dream_cap` |
| Coffee | `coffee_bean` | `coffee_bean` |
| Hydroreed | `hydroreed_seed` | Left to vanilla hydroponics. Its harvest is seeds plus filters when fitted with the relevant module. |
| Bloomberry | `bloomberry_seed` | Left to vanilla hydroponics. Its perennial harvest rolls condition-specific `wine_berry` for the winemaking system. |

The seed locker receives new seed orders directly. The produce crates receive freshly cut units. These stores track counts of standard stock, so they do not abstract away item condition, genetic variants, or markings on arbitrary inventory items.

## Economy

At nominal base value, three Fillerweed units total 33 credits. A 10-credit seed and three manual waterings leave 17 credits per bed per complete cycle before vanilla sale effects. Glasspod yields 87 credits nominal against 38 in seed and 10 in manual watering. Cinderveil yields 156 nominal against 65 in seed and 12 in watering, with fewer eligible buyers and inspection exposure once stocked in the shop. Those are estimates at base value and exclude machine fees, construction, or changes in sale prices.

Automation saves handling and can shorten growth, but tank refills, ordered seed, capacity, power, and matching demand remain constraints. At installation, automatic controls are off. A successful cutter cycle occupies crate capacity, and an automatic replant consumes one paid seed and starts at zero work. Growth can continue by hand if powered gear cannot operate.

## Verification

The 0.2.1 smoke test used the day-five Apprentice save at 1920×1080 with Russian localization. The two-bed room faded into the expanded artwork after the renovation. Glasspod in bed two rendered with its roots in the rear tray. The stair hatch hover outline, hatch exit, and Esc exit worked in-game. The package checks passed, and the installed scanner reported zero capabilities, pending findings, or hard flags across 227 methods.

The 0.2.0 build was installed in Probably Stolen 101-Rev5. A 1920×1080 Russian-language smoke test exercised the hatch fade, native hover hints on the console, the switch from two to four beds, and the change to the illustrated bed immediately after planting Glasspod. Both Escape and the in-room hatch returned to the shop. Package verification checked all scene assets and crop stages and all 105 keys per locale. The installed scanner accepted 216 methods with zero capabilities, pending findings, or hard flags.

`tools/Package.ps1` runs simulation and save tests, compares localization keys, checks packaged crop art, and calls the installed game's `ModScanner.Scan` against the staged DLL with the installed managed assembly list. The 0.1.0 package built with zero warnings. The scanner checked 187 methods and reported zero detected capabilities, pending findings, or hard flags. The archive contained 41 original PNGs, 84 keys per locale, and a single mod DLL. The live test used ordinary local mod activation with developer mode off.

The Russian UI was exercised at 1920×1080 in a separate Apprentice save. The game loaded the custom assets and localization. The 90-credit renovation opened two beds, a 10-credit order delivered a vanilla seed, and planting consumed it. Growth survived an application restart on day two. Each of three collections on day four delivered one vanilla Fillerweed item, and the bed returned to empty. Model tests exercise blocked/full storage, insufficient power, daily tick idempotence, exact seed and harvest counts, and schema migration.

On day five the 240-credit renovation opened four beds, the tank accepted a four-charge refill for 8 credits, and both original seeds appeared in normal inventory with their packaged sprites. The game identified Cinderveil seed as medium contraband. Both original crops were planted and the tank watering action ran without a second cash charge.

The six-bed tier, actual buyer transactions for the new products, and end-to-end reactor and automation play remain outside the live smoke test. The tests exercise their cultivation and capacity rules with simulated power. The Workshop template has not been submitted.
