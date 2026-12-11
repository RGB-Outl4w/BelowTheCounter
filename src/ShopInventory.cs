using System.Linq;

namespace BelowTheCounter
{
    internal static class ShopInventory
    {
        public static GameItem FindSeed(string id)
        {
            var shop = EmporiumEntry.Instance;
            return shop.invElement.childItems.Concat(shop.backInvinvElement.childItems)
                .FirstOrDefault(item => item.identifier == id && item.unitCount > 0
                    && GeneralHelper.IsItemEffectivelyOwned(item) && !item.IsTag("STOLEN_TAG")
                    && !item.IsTag("NOT_FOR_RESALE") && !PlantGeneticsHelper.IsModified(item));
        }

        public static void ConsumeOne(GameItem item)
        {
            if (item.unitCount == 1)
                item.Destroy();
            else
                item.GetSplitItem(1).Destroy();
        }

        public static bool DeliverOne(string id)
        {
            var shop = EmporiumEntry.Instance;
            var item = ModHelper.SpawnItem(id);
            if (item == null || item.identifier != id)
            {
                item?.Destroy();
                return false;
            }
            ModHelper.SetItemOwnerShip(item, true);
            item.SetAmount(1);
            if ((shop.invElement != null && GraphUtils.TryAcceptAll(shop.invElement, item) == 0)
                || (shop.backInvinvElement != null && GraphUtils.TryAcceptAll(shop.backInvinvElement, item) == 0))
                return true;
            item.Destroy();
            return false;
        }
    }
}
