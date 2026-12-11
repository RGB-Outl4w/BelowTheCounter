using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;

namespace BelowTheCounter
{
    internal sealed class BasementState
    {
        [JsonProperty(Required = Required.Always)]
        public int Version = 1;
        public int LastNight = -1;
        public Plot[] Plots = Array.Empty<Plot>();
        public int Level, Water, Orders;
        public int OrderDay = -1;
        public HashSet<string> Installed = new HashSet<string>();
        public HashSet<string> Enabled = new HashSet<string>();
        public string Lamp;
        public Dictionary<string, int> Seeds = new Dictionary<string, int>();
        public Dictionary<string, int> Products = new Dictionary<string, int>();

        public bool Has(string id) => Installed.Contains(id);
        public bool Runs(string id) => Has(id) && Enabled.Contains(id);

        public static BasementState Load(string json, Catalog catalog)
        {
            if (json == null)
                return new BasementState();
            var state = JsonConvert.DeserializeObject<BasementState>(json);
            if (state?.Version != 1 || state.Plots == null || state.Installed == null || state.Enabled == null
                || state.Seeds == null || state.Products == null || state.Level < 0 || state.Level > catalog.Rooms.Length
                || state.Water < 0 || state.Orders < 0
                || state.Plots.Any(plot => plot == null || plot.Growth < 0 || plot.Pending < 0
                    || (plot.Seed != null && catalog.FindCrop(plot.Seed) == null)
                    || (plot.Repeat != null && catalog.FindCrop(plot.Repeat) == null)
                    || (plot.Pending > 0 && plot.Seed == null))
                || state.Seeds.Any(entry => entry.Value < 1 || catalog.FindCrop(entry.Key) == null)
                || state.Products.Any(entry => entry.Value < 1 || !catalog.Crops.Any(crop => crop.Produce == entry.Key))
                || state.Installed.Any(id => catalog.FindEquipment(id) == null)
                || (state.Lamp != null && (!state.Has(state.Lamp) || catalog.FindEquipment(state.Lamp)?.IsLamp != true)))
                throw new JsonException("Unsupported basement save format");

            if (state.Level == 0 && state.Plots.Length == catalog.Rooms[0].Beds)
                state.Level = 1;
            if (state.Plots.Length != (state.Level == 0 ? 0 : catalog.Rooms[state.Level - 1].Beds))
                throw new JsonException("The saved beds do not match expansion data");
            foreach (var plot in state.Plots)
                plot.Repeat ??= plot.Seed;
            return state;
        }
    }

    internal sealed class Plot
    {
        public string Seed, Repeat;
        public int Growth, Pending;
        public bool Watered;
    }

    internal sealed class Cultivation
    {
        private readonly Catalog catalog;
        public Cultivation(Catalog catalog) => this.catalog = catalog;

        public bool Advance(BasementState state, int day, Func<Equipment, bool> run)
        {
            if (state.LastNight >= day || state.Plots.Length == 0)
                return false;
            state.LastNight = day;
            var lamp = state.Lamp == null ? null : catalog.FindEquipment(state.Lamp);
            for (int i = 0; i < state.Plots.Length; i++)
            {
                var plot = state.Plots[(day + i) % state.Plots.Length];
                var crop = catalog.FindCrop(plot.Seed);
                if (crop != null && plot.Pending == 0)
                {
                    if (!plot.Watered && state.Water > 0 && Run(state, "pump", run))
                    {
                        state.Water--;
                        plot.Watered = true;
                    }
                    if (plot.Watered)
                    {
                        int boost = lamp != null && plot.Growth + 1 < crop.Work && run(lamp) ? lamp.Boost : 0;
                        plot.Growth = Math.Min(crop.Work, plot.Growth + 1 + boost);
                        plot.Watered = false;
                        if (plot.Growth == crop.Work)
                            plot.Pending = crop.Yield;
                    }
                }
                if (crop != null && plot.Pending > 0 &&
                    Capacity(state, "crates", "crate_extension") - Total(state.Products) >= plot.Pending &&
                    Run(state, "cutter", run))
                {
                    Add(state.Products, crop.Produce, plot.Pending);
                    Clear(plot);
                }
                if (plot.Seed == null && plot.Repeat != null && Count(state.Seeds, plot.Repeat) > 0
                    && Run(state, "seeder", run))
                {
                    RemoveOne(state.Seeds, plot.Repeat);
                    Plant(plot, plot.Repeat);
                }
            }
            return true;
        }

        public int Capacity(BasementState state, string baseId, string extension)
            => Capacity(state, baseId) + Capacity(state, extension);

        private int Capacity(BasementState state, string id)
            => state.Has(id) ? catalog.FindEquipment(id).Capacity : 0;

        private bool Run(BasementState state, string id, Func<Equipment, bool> run)
            => state.Runs(id) && run(catalog.FindEquipment(id));

        public static void Plant(Plot plot, string seed)
        {
            plot.Seed = seed;
            plot.Repeat = seed;
        }

        public static void Clear(Plot plot)
        {
            plot.Seed = null;
            plot.Growth = 0;
            plot.Pending = 0;
            plot.Watered = false;
        }

        public static int Total(Dictionary<string, int> stock) => stock.Values.Sum();
        public static int Count(Dictionary<string, int> stock, string id) => stock.TryGetValue(id, out int count) ? count : 0;
        public static void Add(Dictionary<string, int> stock, string id, int amount) => stock[id] = Count(stock, id) + amount;

        public static void RemoveOne(Dictionary<string, int> stock, string id)
        {
            if (stock[id] == 1)
                stock.Remove(id);
            else
                stock[id]--;
        }
    }
}
