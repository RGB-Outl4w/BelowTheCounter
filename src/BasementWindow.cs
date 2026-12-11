using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace BelowTheCounter
{
    internal sealed class BasementWindow
    {
        private const string HatchId = ModEntry.Id + ".hatch";
        private const string BasementId = ModEntry.Id + ".room";
        private readonly Action open;
        private Page page;

        private enum Page { Beds, Equipment, Stock }

        public BasementWindow(Action open) => this.open = open;
        internal static string T(string key, params object[] args) => ModHelper.GetLocalized(ModEntry.Id, key, args);
        private static string Art(string name) => ModEntry.Id + ":" + name;

        public void ShowHatch()
        {
            var ui = CustomUIManager.Instance;
            if (ui == null || EmporiumEntry.Instance == null || ui.IsOpen(HatchId))
                return;
            var template = new GameObject("Basement hatch template", typeof(RectTransform),
                typeof(VerticalLayoutGroup), typeof(CustomUIWindowFrame));
            var layout = template.GetComponent<VerticalLayoutGroup>();
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;
            template.GetComponent<CustomUIWindowFrame>().contentRoot = (RectTransform)template.transform;
            var hatch = ui.CreateWindow(HatchId, null, CustomUIManager.LAYER_FRONT, template, CustomUIManager.Style.Machinery)
                .SetSize(148, 32).AddButton(T("hatch"), open).Show();
            UnityEngine.Object.Destroy(template);
            hatch.Rect.anchorMin = hatch.Rect.anchorMax = new Vector2(0.132f, 0.168f);
            hatch.Rect.anchoredPosition = Vector2.zero;
        }

        public void CloseBasement() => CustomUIManager.Instance?.CloseWindow(BasementId);

        public void CloseAll()
        {
            page = Page.Beds;
            CloseBasement();
            CustomUIManager.Instance?.CloseWindow(HatchId);
        }

        private static CustomUIBuilder Room() =>
            CustomUIManager.Instance.CreateWindow(BasementId, T("title"), CustomUIManager.LAYER_PAPER,
                    style: CustomUIManager.Style.Machinery)
                .SetSize(564, 520).SetCloseOnEscape();

        public void ShowUnavailable()
        {
            Room().AddWarning(T("unavailable")).AddButton(T("return"), CloseBasement).Show();
        }

        public void Show(BasementState state, Catalog catalog, Cultivation cultivation, BasementActions actions,
            Action<Func<string>> act, string status = null, bool keepScroll = false)
        {
            var oldScroll = keepScroll ? CustomUIManager.Instance.GetWindow(BasementId)?.ContentRoot
                .GetComponentInChildren<ScrollRect>() : null;
            float scroll = oldScroll != null ? oldScroll.verticalNormalizedPosition : 1f;
            var room = Room();
            room.AddImage(Art("cellar_" + state.Level), 512, 96)
                .BeginRow(8).AddLabel(T("cash", PlayerStore.Instance.GetCash())).AddFlexibleSpace()
                .AddButton(T("return"), CloseBasement).End();
            if (status != null)
                room.AddWarning(T(status));

            if (state.Level == 0)
            {
                var first = catalog.Rooms[0];
                room.AddLabel(T("sealed"))
                    .AddButton(T("expand", first.Beds, first.Price), () => act(actions.Expand));
            }
            else
            {
                void Tab(Page target, string label)
                {
                    if (page == target)
                        room.AddLabel(T(label));
                    else
                        room.AddButton(T(label), () =>
                        {
                            page = target;
                            Show(state, catalog, cultivation, actions, act);
                        });
                }

                room.BeginRow(12);
                Tab(Page.Beds, "beds_tab");
                Tab(Page.Equipment, "equipment_tab");
                Tab(Page.Stock, "stock_tab");
                room.End().BeginScrollFlexible(100);

                switch (page)
                {
                    case Page.Beds: ShowBeds(room, state, catalog, actions, act); break;
                    case Page.Equipment: ShowEquipment(room, state, catalog, cultivation, actions, act); break;
                    case Page.Stock: ShowStock(room, state, catalog, cultivation, actions, act); break;
                }
                room.End();
            }
            var displayed = room.Show();
            if (scroll < 1f)
            {
                var newScroll = displayed.ContentRoot.GetComponentInChildren<ScrollRect>();
                if (newScroll != null)
                    newScroll.verticalNormalizedPosition = Mathf.Clamp01(scroll);
            }
        }

        private static void ShowBeds(CustomUIBuilder room, BasementState state, Catalog catalog,
            BasementActions actions, Action<Func<string>> act)
        {
            room.AddLabel(T("instructions"));
            for (int i = 0; i < state.Plots.Length; i++)
            {
                int index = i;
                var plot = state.Plots[i];
                var crop = catalog.FindCrop(plot.Seed);
                int stage = crop == null ? 0 : plot.Pending > 0 ? 3 : plot.Growth == 0 ? 1 : 2;
                string sprite = stage == 0 ? "stage_0" : $"stage_{crop.Key}_{stage}";
                room.AddSeparator().BeginRow(10).AddImage(Art(sprite), 54, 54).BeginColumn(4)
                    .AddHeader(T("bed", i + 1));
                if (crop == null)
                {
                    var choices = catalog.Crops.Where(c => c.Room <= state.Level &&
                        (Cultivation.Count(state.Seeds, c.Seed) > 0 || ShopInventory.FindSeed(c.Seed) != null)).ToArray();
                    if (choices.Length == 0)
                        room.AddLabel(T("empty_bed"));
                    for (int start = 0; start < choices.Length; start += 2)
                    {
                        room.BeginRow(6);
                        foreach (var choice in choices.Skip(start).Take(2))
                            room.AddButton(T("plant_named", T(choice.Key)), () => act(() => actions.Plant(index, choice)));
                        room.End();
                    }
                    if (state.Runs("seeder") && plot.Repeat != null)
                        room.AddLabel(T("repeat", T(catalog.FindCrop(plot.Repeat).Key)));
                }
                else if (plot.Pending > 0)
                    room.AddButton(T("harvest", T(crop.Key), plot.Pending), () => act(() => actions.Harvest(index)));
                else
                {
                    room.AddLabel(T("growing", T(crop.Key), plot.Growth, crop.Work))
                        .AddProgressBar((float)plot.Growth / crop.Work);
                    if (plot.Watered)
                        room.AddLabel(T("watered"));
                    else
                        room.AddButton(state.Water > 0 ? T("water_tank") : T("water", catalog.WaterPrice),
                            () => act(() => actions.Water(index)));
                }
                room.End().End();
            }
        }

        private static void ShowEquipment(CustomUIBuilder room, BasementState state, Catalog catalog, Cultivation cultivation,
            BasementActions actions, Action<Func<string>> act)
        {
            if (state.Level < catalog.Rooms.Length)
            {
                var next = catalog.Rooms[state.Level];
                room.AddButton(T("expand", next.Beds, next.Price), () => act(actions.Expand))
                    .AddLabel(T("expand_day", next.Day));
            }
            room.AddLabel(T("power_explained"));
            if (state.Has("cistern"))
            {
                room.AddLabel(T("water_stock", state.Water, cultivation.Capacity(state, "cistern", "tank_extension")));
                int refill = actions.RefillAmount();
                if (refill > 0)
                    room.AddButton(T("refill", refill, refill * catalog.WaterPrice), () => act(actions.Refill));
            }
            foreach (var item in catalog.Equipment)
            {
                room.AddSeparator().BeginRow(10).AddImage(Art(item.Id), 42, 42).BeginColumn(4)
                    .AddHeader(T(item.Id)).AddLabel(T(item.Id + "_desc"));
                if (item.Power > 0)
                    room.AddLabel(T("power_cost", item.Fee, item.Power));
                if (item.IsLamp)
                    room.AddLabel(T("lamp_boost", item.Boost));

                if (state.Has(item.Id))
                {
                    if (item.IsLamp || item.IsAutomatic)
                    {
                        bool active = item.IsLamp ? state.Lamp == item.Id : state.Runs(item.Id);
                        room.AddButton(T(active ? "switch_off" : "switch_on"), () => act(() => actions.Configure(item)));
                    }
                    else
                        room.AddLabel(T("installed"));
                }
                else if (state.Level < item.Room || (item.Requires != null && !state.Has(item.Requires)))
                    room.AddLabel(T(item.Requires != null ? "needs_equipment" : "needs_room", item.Room, item.Requires == null ? "" : T(item.Requires)));
                else
                    room.AddButton(T("install", item.Price), () => act(() => actions.Install(item)));
                room.End().End();
            }
        }

        private static void ShowStock(CustomUIBuilder room, BasementState state, Catalog catalog, Cultivation cultivation,
            BasementActions actions, Action<Func<string>> act)
        {
            room.AddHeader(T("orders", actions.OrdersRemaining()));
            room.AddLabel(T(state.Has("locker") ? "orders_locker" : "orders_bag"));
            if (state.Has("locker"))
                room.AddLabel(T("seed_stock", Cultivation.Total(state.Seeds), cultivation.Capacity(state, "locker", "locker_extension")));
            foreach (var crop in catalog.Crops.Where(c => c.Room <= state.Level))
            {
                string label = T(crop.Key);
                if (crop.Contraband > 0)
                    label = T("prohibited", label);
                room.BeginRow(6).AddButton(T("order", label, crop.SeedPrice), () => act(() => actions.Order(crop)));
                int stored = Cultivation.Count(state.Seeds, crop.Seed);
                if (stored > 0)
                    room.AddButton(T("withdraw_seed", stored), () => act(() => actions.Withdraw(crop.Seed, true)));
                room.End();
            }

            if (!state.Has("crates"))
                return;
            room.AddSeparator().AddHeader(T("product_stock", Cultivation.Total(state.Products),
                cultivation.Capacity(state, "crates", "crate_extension")));
            foreach (var product in state.Products)
            {
                var crop = Array.Find(catalog.Crops, c => c.Produce == product.Key);
                room.AddButton(T("withdraw_product", T(crop.Key), product.Value), () => act(() => actions.Withdraw(product.Key, false)));
            }
        }
    }
}
