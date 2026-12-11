# Below the Counter

**A free cultivation expansion for Probably Stolen** · 101-Rev5 (1.0.1.5)

[Download the mod](https://github.com/RGB-Outl4w/BelowTheCounter/releases/latest) · [Project website](https://rgb-outl4w.github.io/BelowTheCounter/) · [Читать по-русски](README.ru.md)

![The two-bed cellar below the shop, lit by amber grow lamps](docs/assets/growroom.webp)

Open the hatch beside the shop’s floor drain and step into a full-screen cellar. Renovate it, grow crops overnight, and sell the harvest through your shop. The cellar opens at the renovation level in your save, and its artwork fades through black when the room changes.

## From utility room to grow room

| Before renovation | Expanded cellar |
| --- | --- |
| ![Abandoned equipment under tarps in the sealed cellar](docs/assets/sealed.webp) | ![The expanded cellar with more beds and copper irrigation](docs/assets/expanded.webp) |

| Renovation | Beds | Available |
| --- | ---: | --- |
| First fit-out · 90 credits | 2 | From day 1 |
| Expand the cellar · 240 credits | 4 | From day 5 |
| Add planting spots · 540 credits | 6 | From day 12 |

- **Grow and trade.** Plant compatible vanilla seeds or try Glasspod and Cinderveil. Water before sleeping, collect ripe crops, and sell them over the counter. Buyer preferences and station inspections apply to prohibited stock.
- **Outfit the cellar.** Install grow lamps, water storage, a seed locker, and produce crates. Switch the pump, cutter, and seeder on independently. Automatic equipment uses supplies and either grid power or reactor charge.
- **Tend your beds.** Crops appear in the room as they grow. Hover over the controls for English or Russian hints. Click the hatch at the top of the cellar stairs or press **Esc** to go back.

## Install

1. Download `BelowTheCounter-*.zip` from the [latest release](https://github.com/RGB-Outl4w/BelowTheCounter/releases/latest).
2. Extract the `BelowTheCounter` folder into the game’s `Mods` folder.
3. Enable the mod in the Modding menu, restart the game, and open a save. Look for **Basement hatch** near the floor drain at the lower left of the shop.

English and Russian follow the game’s locale. The mod requests zero capabilities. Cellar progress is saved with the game’s normal night save.

## Build from source

Run with the .NET 10 SDK against an installed copy of Probably Stolen. The mod targets .NET Standard 2.1 for the game’s Unity Mono runtime.

```powershell
./tools/Package.ps1 -GameDir '<path to Probably Stolen>'
```

The script stages `dist/BelowTheCounter`, runs the simulation and package checks, and invokes the game’s mod scanner. Omit `-GameDir` to use the default Windows Steam library, or set `PROBABLY_STOLEN_GAME_DIR`. Add `-InstallLocal` to copy the build into the game while it’s closed.

- [Balance and progression data](Data/basement.json)
- [API integration and verification](docs/integration.md)
- [Artwork and regeneration](docs/artwork.md)
- [Workshop preview](workshop/preview.png) · [SteamCMD template](workshop/BelowTheCounter.vdf.example) · [Official Workshop guide](https://github.com/dragonpan2/probably-stolen-modding/blob/main/ModdingGuide.md#steam-workshop)

Unofficial expansion by **OutlawRGB**.
