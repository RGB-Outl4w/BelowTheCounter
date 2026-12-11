namespace BelowTheCounter
{
    internal static class CropItems
    {
        public static void Register(ModItemDirectory directory, Catalog catalog)
        {
            foreach (var crop in catalog.Crops)
            {
                if (!crop.IsCustom)
                    continue;
                directory.Add(crop.Seed, () => Make(crop, true));
                directory.Add(crop.Produce, () => Make(crop, false));
            }
        }

        private static GameItem Make(Crop crop, bool seed)
        {
            var id = seed ? crop.Seed : crop.Produce;
            var item = ItemDirectory.CreateEmptyItem(id);
            item.SetSpriteAndShapeFromMod(ModEntry.Id, id);
            item.name = BasementWindow.T(crop.Key + (seed ? "_seed" : ""));
            item.shortDescription = BasementWindow.T(crop.Key + (seed ? "_seed_desc" : "_desc"));
            item.unitValue = seed ? crop.SeedPrice * 2 / 3 : crop.ProduceValue;
            item.SetGameItemType(seed ? "FARMING_SUPPLIES" : crop.TradeTag);
            if (crop.Contraband > 0)
                ContrabandHelper.InitContrabandItem(item, crop.Contraband);
            return item;
        }
    }
}
