using System;
using System.Linq;
using Newtonsoft.Json;

namespace BelowTheCounter
{
    internal sealed class Catalog
    {
        public RoomSpec[] Rooms { get; set; }
        public Crop[] Crops { get; set; }
        public Equipment[] Equipment { get; set; }
        public int WaterPrice { get; set; }
        public int ReservePack { get; set; }
        public int DailySeedOrders { get; set; }

        public Crop FindCrop(string seed) => Array.Find(Crops, crop => crop.Seed == seed);
        public Equipment FindEquipment(string id) => Array.Find(Equipment, item => item?.Id == id);

        public static Catalog Load(string json)
        {
            var data = JsonConvert.DeserializeObject<Catalog>(json ?? "");
            if (data?.Rooms == null || data.Rooms.Length != 3 || data.Crops == null || data.Equipment == null
                || data.WaterPrice < 1 || data.ReservePack < 1 || data.DailySeedOrders < 1
                || data.Rooms.Any(room => room == null || room.Beds < 1 || room.Beds > 12 || room.Price < 1 || room.Day < 1)
                || data.Rooms.Zip(data.Rooms.Skip(1), (first, next) => first.Beds < next.Beds).Any(grows => !grows)
                || data.Crops.Any(crop => crop == null || string.IsNullOrWhiteSpace(crop.Key)
                    || string.IsNullOrWhiteSpace(crop.Seed) || string.IsNullOrWhiteSpace(crop.Produce)
                    || crop.Work < 1 || crop.Yield < 1 || crop.SeedPrice < 1 || crop.Room < 1 || crop.Room > 3
                    || crop.Contraband < 0 || crop.Contraband > 4
                    || (crop.IsCustom && string.IsNullOrWhiteSpace(crop.TradeTag)))
                || data.Crops.Select(crop => crop.Seed).Distinct().Count() != data.Crops.Length
                || data.Equipment.Any(item => item == null || string.IsNullOrWhiteSpace(item.Id)
                    || item.Price < 1 || item.Room < 1 || item.Room > 3 || item.Capacity < 0
                    || item.Fee < 0 || item.Power < 0 || item.Boost < 0
                    || (item.Requires != null && data.FindEquipment(item.Requires) == null))
                || data.Equipment.Select(item => item.Id).Distinct().Count() != data.Equipment.Length)
                throw new JsonException("Invalid basement catalogue");
            return data;
        }
    }

    internal sealed class Crop
    {
        public string Key { get; set; }
        public string Seed { get; set; }
        public string Produce { get; set; }
        public string TradeTag { get; set; }
        public int Work { get; set; }
        public int Yield { get; set; }
        public int SeedPrice { get; set; }
        public int Room { get; set; }
        public int ProduceValue { get; set; }
        public int Contraband { get; set; }
        public bool IsCustom => ProduceValue > 0;
    }

    internal sealed class RoomSpec
    {
        public int Beds { get; set; }
        public int Price { get; set; }
        public int Day { get; set; }
    }

    internal sealed class Equipment
    {
        public string Id { get; set; }
        public string Requires { get; set; }
        public int Price { get; set; }
        public int Room { get; set; }
        public int Capacity { get; set; }
        public int Power { get; set; }
        public int Fee { get; set; }
        public int Boost { get; set; }
        public bool IsLamp => Boost > 0;
        public bool IsAutomatic => Power > 0 && !IsLamp;
    }
}
