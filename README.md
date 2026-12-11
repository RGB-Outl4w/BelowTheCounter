# Below the Counter

Below the Counter is a standalone cultivation expansion for Probably Stolen **101-Rev5 (1.0.1.5)**. Open **Basement hatch** near the floor drain at the lower left of the shop. Renovate for 90 credits to start with two beds. The second and third renovations become available on days 5 and 12 and expand the cellar to four and six beds.

Plant compatible seeds from your bag or back room, or place a limited daily seed order. Water a bed before sleeping. Collect the ripe crop into your bag or back room and sell it through the ordinary shop. Grow legal Glasspod for material buyers or risk trading prohibited Cinderveil with customers who accept contraband.

Equipment allows you to buy and store water, store delivered seed, and collect produce from crates. The pump, cutter, and seeder have independent switches. The two lamp types trade speed for operating cost. Grid shops pay credits per operation and reactor shops draw charge from the installed machine. Dry beds stall and ripe crops stay in their beds until collected. A full crate or inventory leaves the outstanding harvest available.

## Build and install

Run from the project directory with a .NET 10 SDK. The mod targets .NET Standard 2.1 for the game's Unity Mono runtime.

```powershell
./tools/Package.ps1 -GameDir '<path to Probably Stolen>'
```

The script compiles against the installed game, stages `dist/BelowTheCounter`, checks the simulation and package, and invokes the game's scanner. Omit `-GameDir` for the default Windows Steam library or set `PROBABLY_STOLEN_GAME_DIR` to your install path. The script creates a ZIP you can extract into the game's `Mods` folder. Use `-InstallLocal` to copy the package directly while the game is closed. Activate it through the game's Modding menu, restart, and open a run. English and Russian follow the game's locale. The mod asks for zero capabilities.

Regenerate original PNGs with `python tools/draw_assets.py` using Pillow 13. The package uses the engine's shop UI widgets and fonts. It ships original sprites and no game assemblies, artwork, fonts, or sounds.

## Progression and compatibility

[Data/basement.json](Data/basement.json) holds room costs and gates, crop yields, seed orders, machine cost, power, and capacities. Keep stable seed, product, and equipment identifiers across releases. Save data belongs to the current game slot and is committed with the game's normal night save.

See [integration notes and verification](docs/integration.md) for the API decisions, balancing examples, and live test coverage.

## Steam Workshop

`dist/BelowTheCounter` is the content folder. [Workshop preview](workshop/preview.png) is original art, and [the SteamCMD template](workshop/BelowTheCounter.vdf.example) has the game app ID and hidden visibility for a test upload. Supply absolute content and preview paths in a copy of the template and retain the assigned item ID for later updates. See the [official Workshop instructions](https://github.com/dragonpan2/probably-stolen-modding/blob/main/ModdingGuide.md#steam-workshop).
