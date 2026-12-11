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
        private BasementLocation location;
        private ModLog log;
        private Catalog catalog;
        private bool catalogueRead;
        private Cultivation cultivation;
        private BasementActions actions;

        public void Init(ModManifest manifest)
        {
            log = new ModLog(manifest);
            window = new BasementWindow(Enter, () => location.Leave());
            location = new BasementLocation(window.CloseBasement);
        }

        public void OnEnable()
        {
            ModHook.OnModItemDirectoryInit += RegisterItems;
            ModHook.OnGameLoadedLate += Load;
            ModHook.OnReturningStoreLate += window.ShowHatch;
            ModHook.OnLeavingStoreEarly += LeaveStore;
            ModHook.OnGoingSleepEarly += location.Reset;
            ModHook.OnGoingSleepLate += Night;
            ModHook.OnGameOver += EndRun;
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
            ModHook.OnLeavingStoreEarly -= LeaveStore;
            ModHook.OnGoingSleepEarly -= location.Reset;
            ModHook.OnGoingSleepLate -= Night;
            ModHook.OnGameOver -= EndRun;
            LeaveStore();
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
            LeaveStore();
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
            if (state != null && cultivation.Advance(state, StoreStation.GetDayCounter(), BasementPower.Run))
                Save();
        }

        private void LeaveStore()
        {
            location.Reset();
            window.CloseAll();
        }

        private void EndRun(string reason) => LeaveStore();

        private void Enter() => location.Enter(state?.Level ?? 0, OpenControls);

        private void OpenControls()
        {
            location.ShowPlants(state, catalog);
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
            location.Refresh(state.Level, () =>
            {
                location.ShowPlants(state, catalog);
                window.Show(state, catalog, cultivation, actions, Act, status, keepScroll: true);
            });
        }
    }
}
