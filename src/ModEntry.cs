using System;
using Newtonsoft.Json;

namespace BelowTheCounter
{
    public sealed class ModEntry : IMod
    {
        internal const string Id = "below_the_counter";
        private const string SaveKey = "basement";
        private BasementState state;
        private BasementWindow window;
        private ModLog log;
        private Catalog catalog;
        private bool catalogueRead;
        private Cultivation cultivation;
        private BasementActions actions;

        public void Init(ModManifest manifest)
        {
            log = new ModLog(manifest);
            window = new BasementWindow(Open);
        }

        public void OnEnable()
        {
            ModHook.OnModItemDirectoryInit += RegisterItems;
            ModHook.OnGameLoadedLate += Load;
            ModHook.OnReturningStoreLate += window.ShowHatch;
            ModHook.OnLeavingStoreEarly += window.CloseAll;
            ModHook.OnGoingSleepLate += Night;
            log.Log("Basement cultivation enabled");
        }

        private bool ReadCatalogue()
        {
            if (catalogueRead)
                return catalog != null;
            catalogueRead = true;
            try
            {
                catalog = Catalog.Load(ModHelper.ReadModFileText(Id, "Data/basement.json"));
                cultivation = new Cultivation(catalog);
            }
            catch (JsonException error)
            {
                log.Log("Basement catalogue could not be read. " + error.Message);
            }
            return catalog != null;
        }

        public void OnDisable()
        {
            ModHook.OnModItemDirectoryInit -= RegisterItems;
            ModHook.OnGameLoadedLate -= Load;
            ModHook.OnReturningStoreLate -= window.ShowHatch;
            ModHook.OnLeavingStoreEarly -= window.CloseAll;
            ModHook.OnGoingSleepLate -= Night;
            window.CloseAll();
            state = null;
            actions = null;
            catalogueRead = false;
            catalog = null;
        }

        private void RegisterItems(ModItemDirectory directory)
        {
            if (ReadCatalogue())
                CropItems.Register(directory, catalog);
        }

        private void Load()
        {
            state = null;
            actions = null;
            try
            {
                if (ReadCatalogue())
                {
                    state = BasementState.Load(ModHelper.GetModData(Id, SaveKey), catalog);
                    actions = new BasementActions(catalog, cultivation, state);
                }
            }
            catch (JsonException error)
            {
                log.Log("Basement save could not be read. " + error.Message);
            }
            window.ShowHatch();
        }

        private void Save() => ModHelper.SetModData(Id, SaveKey, JsonConvert.SerializeObject(state));

        private void Night()
        {
            window.CloseBasement();
            if (state != null && cultivation.Advance(state, StoreStation.GetDayCounter(), BasementPower.Run))
                Save();
        }

        private void Open()
        {
            if (state == null || PlayerStore.Instance == null)
                window.ShowUnavailable();
            else
                window.Show(state, catalog, cultivation, actions, Act);
        }

        private void Act(Func<string> action)
        {
            if (state == null || PlayerStore.Instance == null || EmporiumEntry.Instance == null)
                return;
            var status = action();
            if (status == null)
                Save();
            window.Show(state, catalog, cultivation, actions, Act, status, keepScroll: true);
        }
    }
}
