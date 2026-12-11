using System.Linq;

namespace BelowTheCounter
{
    internal static class BasementPower
    {
        public static bool Run(Equipment equipment)
        {
            var store = PlayerStore.Instance;
            if (StartingPerk.IsMakeshiftReactor())
            {
                // GetStoreEnergy is cached for the frame. The night can draw several times in one frame.
                int energy = EmporiumEntry.Instance.GetAllItems()
                    .Where(item => ReactorHelper.IsReactor(item) && GeneralHelper.IsItemOwned(item))
                    .Sum(ReactorHelper.GetEnergy);
                return energy >= equipment.Power && ReactorHelper.DrawStoreEnergy(equipment.Power) == equipment.Power;
            }
            if (!store.isPowerOn || store.GetCash() < equipment.Fee)
                return false;
            store.PayMoney(equipment.Fee);
            return true;
        }
    }
}
