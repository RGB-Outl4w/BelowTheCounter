using System;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using BelowTheCounter;

static void Require(bool expected, string scenario)
{
    if (!expected)
        throw new Exception(scenario);
    Console.WriteLine("PASS " + scenario);
}

var dll = Path.GetFullPath(args[0]);
var package = Path.GetDirectoryName(dll);
var catalog = Catalog.Load(File.ReadAllText(Path.Combine(package, "Data", "basement.json")));
var cultivation = new Cultivation(catalog);
const string seed = "fillerweed_seed";
const string product = "fillerweed";
var state = new BasementState { Level = 1, Orders = 1, Plots = new[] { new Plot { Seed = seed }, new Plot() } };
Require(cultivation.Advance(state, 1, _ => false) && state.Plots[0].Growth == 0, "Dry night stalls growth");
for (int day = 2; day <= 4; day++)
{
    state.Plots[0].Watered = true;
    Require(cultivation.Advance(state, day, _ => false), "Watered night " + day);
    Require(!cultivation.Advance(state, day, _ => false), "Same night cannot run twice");
    state = BasementState.Load(JsonConvert.SerializeObject(state), catalog);
}
Require(state.Plots[0].Pending == 3 && state.Plots[1].Pending == 0, "Save round trips preserve harvest and empty beds");
Require(cultivation.Advance(state, 5, _ => false) && state.Plots[0].Pending == 3, "Uncollected harvest survives another night");

var plot = state.Plots[0];
plot.Repeat = seed;
state.Installed.UnionWith(new[] { "cistern", "crates", "cutter", "seeder", "locker", "task_lamp", "pump" });
state.Enabled.UnionWith(new[] { "cutter", "seeder", "pump" });
state.Lamp = "task_lamp";
state.Water = 2;
state.Seeds[seed] = 2;
state.Products[product] = 16;
Require(cultivation.Advance(state, 6, _ => throw new Exception("Full crates should prevent machinery from running"))
    && plot.Pending == 3, "Capacity preserves blocked harvest and avoids running the cutter");
state.Products[product] = 15;
Require(cultivation.Advance(state, 7, _ => false) && plot.Pending == 3 && state.Seeds[seed] == 2,
    "Unpowered equipment leaves resources and harvest intact");
Require(cultivation.Advance(state, 8, _ => true) && state.Products[product] == 18 && plot.Pending == 0
    && plot.Seed == seed && plot.Growth == 0 && state.Seeds[seed] == 1, "Cutter and seeder transfer exact quantities");
Require(cultivation.Advance(state, 9, _ => true) && state.Water == 1 && plot.Growth == 2,
    "Pump consumes one water and strip lamp adds one growth");
Require(cultivation.Advance(state, 10, item => item.Id != "pump") && state.Water == 1 && plot.Growth == 2,
    "An unpowered pump draws no water and a dry bed does not run its lamp");
Require(BasementState.Load(JsonConvert.SerializeObject(state), catalog).Enabled.SetEquals(state.Enabled),
    "Save round trip retains automation controls");
Require(BasementState.Load("{\"Version\":1,\"Plots\":[{},{}]}", catalog).Level == 1,
    "Vertical-slice save upgrades to the first room");
try
{
    BasementState.Load("{\"Version\":2}", catalog);
    throw new Exception("Unsupported save version was accepted");
}
catch (JsonException)
{
    Console.WriteLine("PASS Unsupported save version is rejected");
}

var english = File.ReadLines(Path.Combine(package, "Localization", "en.csv"))
    .Select(line => line.Split(',', 2)[0]).ToHashSet();
var russian = File.ReadLines(Path.Combine(package, "Localization", "ru.csv"))
    .Select(line => line.Split(',', 2)[0]).ToHashSet();
Require(english.SetEquals(russian), $"English and Russian have the same {english.Count} keys");
var paper = Path.Combine(package, "Textures", "Paper");
Require(new[] { "scene_sealed", "scene_growroom", "scene_expanded", "door_highlight", "control_bezel" }
    .All(key => File.Exists(Path.Combine(paper, key + ".png"))),
    "All cellar scenes and interface furnishings are packaged");
Require(catalog.Crops.All(crop => english.Contains(crop.Key)
    && Enumerable.Range(1, 3).All(stage => File.Exists(Path.Combine(paper, $"stage_{crop.Key}_{stage}.png"))
        && File.Exists(Path.Combine(paper, $"plant_{crop.Key}_{stage}.png")))
    && (!crop.IsCustom || File.Exists(Path.Combine(package, "Textures", "Items", crop.Produce + ".png"))
        && File.Exists(Path.Combine(package, "Textures", "Items", crop.Seed + ".png")))),
    "All crops have localized names and packaged artwork");

var managed = Path.Combine(args[1], "Probably Stolen_Data", "Managed");
var gameAssemblies = System.IO.Directory.EnumerateFiles(managed, "*.dll").Select(Path.GetFileNameWithoutExtension);
var scan = ModScanner.Scan(new[] { dll }, gameAssemblies, folderPath: Path.GetDirectoryName(dll));
Console.WriteLine($"Official scanner ({ModGameVersion.Current}): {scan.MethodsScanned} methods, capabilities [{string.Join(", ", scan.Capabilities)}], pending {scan.Pending.Count}, hard flags {scan.HardFlags.Count}");
Console.WriteLine(scan.FormatFindings());
Require(!scan.Refused && scan.Capabilities.Count == 0 && scan.Pending.Count == 0 && scan.MethodsScanned > 0,
    "Official scanner accepts the mod with no capabilities. " + scan.Error);
