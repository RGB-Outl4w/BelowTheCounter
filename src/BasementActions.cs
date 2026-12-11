using System;
using System.Linq;

namespace BelowTheCounter
{
    internal sealed class BasementActions
    {
        private readonly Catalog catalog;
        private readonly Cultivation cultivation;
        private readonly BasementState state;

        public BasementActions(Catalog catalog, Cultivation cultivation, BasementState state)
        {
            this.catalog = catalog;
            this.cultivation = cultivation;
            this.state = state;
        }

        public string Expand()
        {
            if (state.Level >= catalog.Rooms.Length)
                return "unavailable_action";
            var next = catalog.Rooms[state.Level];
            if (StoreStation.GetDayCounter() < next.Day)
                return "too_early";
            if (!Pay(next.Price))
                return "need_cash";

            var plots = new Plot[next.Beds];
            for (int i = 0; i < plots.Length; i++)
                plots[i] = i < state.Plots.Length ? state.Plots[i] : new Plot();
            state.Plots = plots;
            state.Level++;
            return null;
        }

        public string Install(Equipment item)
        {
            if (state.Level < item.Room || state.Has(item.Id) || (item.Requires != null && !state.Has(item.Requires)))
                return "unavailable_action";
            if (!Pay(item.Price))
                return "need_cash";
            state.Installed.Add(item.Id);
            return null;
        }

        public string Configure(Equipment item)
        {
            if (!state.Has(item.Id))
                return "unavailable_action";
            if (item.IsLamp)
                state.Lamp = state.Lamp == item.Id ? null : item.Id;
            else if (item.IsAutomatic && !state.Enabled.Add(item.Id))
                state.Enabled.Remove(item.Id);
            return null;
        }

        public string Refill()
        {
            int amount = RefillAmount();
            if (amount <= 0)
                return "tank_full";
            if (!Pay(amount * catalog.WaterPrice))
                return "need_cash";
            state.Water += amount;
            return null;
        }

        public int RefillAmount() => Math.Min(catalog.ReservePack,
            cultivation.Capacity(state, "cistern", "tank_extension") - state.Water);

        public string Water(int index)
        {
            var plot = state.Plots[index];
            if (plot.Seed == null || plot.Pending > 0 || plot.Watered)
                return "unavailable_action";
            if (state.Water > 0)
                state.Water--;
            else if (!Pay(catalog.WaterPrice))
                return "need_cash";
            plot.Watered = true;
            return null;
        }

        public string Plant(int index, Crop crop)
        {
            var plot = state.Plots[index];
            if (plot.Seed != null || state.Level < crop.Room)
                return "unavailable_action";
            if (Cultivation.Count(state.Seeds, crop.Seed) > 0)
                Cultivation.RemoveOne(state.Seeds, crop.Seed);
            else
            {
                var seed = ShopInventory.FindSeed(crop.Seed);
                if (seed == null)
                    return "need_seed";
                ShopInventory.ConsumeOne(seed);
            }
            Cultivation.Plant(plot, crop.Seed);
            return null;
        }

        public string Harvest(int index)
        {
            var plot = state.Plots[index];
            if (plot.Pending <= 0)
                return "unavailable_action";
            if (!ShopInventory.DeliverOne(catalog.FindCrop(plot.Seed).Produce))
                return "inventory_full";
            if (--plot.Pending == 0)
                Cultivation.Clear(plot);
            return null;
        }

        public int OrdersRemaining() => state.OrderDay == StoreStation.GetDayCounter()
            ? catalog.DailySeedOrders - state.Orders
            : catalog.DailySeedOrders;

        public string Order(Crop crop)
        {
            if (state.Level < crop.Room)
                return "unavailable_action";
            if (OrdersRemaining() <= 0)
                return "order_limit";
            var store = PlayerStore.Instance;
            if (store.GetCash() < crop.SeedPrice)
                return "need_cash";

            if (state.Has("locker"))
            {
                if (Cultivation.Total(state.Seeds) >= cultivation.Capacity(state, "locker", "locker_extension"))
                    return "locker_full";
                Cultivation.Add(state.Seeds, crop.Seed, 1);
            }
            else if (!ShopInventory.DeliverOne(crop.Seed))
                return "inventory_full";

            store.PayMoney(crop.SeedPrice);
            int day = StoreStation.GetDayCounter();
            if (state.OrderDay != day)
            {
                state.OrderDay = day;
                state.Orders = 0;
            }
            state.Orders++;
            return null;
        }

        public string Withdraw(string id, bool seed)
        {
            var stock = seed ? state.Seeds : state.Products;
            if (Cultivation.Count(stock, id) <= 0)
                return "unavailable_action";
            if (!ShopInventory.DeliverOne(id))
                return "inventory_full";
            Cultivation.RemoveOne(stock, id);
            return null;
        }

        private static bool Pay(int price)
        {
            var store = PlayerStore.Instance;
            if (store.GetCash() < price)
                return false;
            store.PayMoney(price);
            return true;
        }
    }
}
