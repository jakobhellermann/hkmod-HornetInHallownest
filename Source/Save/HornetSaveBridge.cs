extern alias Silksong;
using HornetInHallownest.Bootstrap;
using HornetInHallownest.Core;
using Newtonsoft.Json;
using Newtonsoft.Json.UnityConverters;
using HornetInHallownest.Modules;
using Modding;
using SPlayerData = Silksong::PlayerData;

namespace HornetInHallownest.Save;

public sealed class HornetSaveBridge : ModuleBase {
    public override string Id => "save-bridge";

    private static JsonSerializerSettings SaveSettings => field ??= BuildSettings(ObjectCreationHandling.Auto);
    private static JsonSerializerSettings LoadSettings => field ??= BuildSettings(ObjectCreationHandling.Replace);

    private static HornetSaveData? pending;

    public override void Initialize() => ModHooks.NewGameHook += OnNewGame;

    protected override void OnDeinitialize() => ModHooks.NewGameHook -= OnNewGame;

    private static void OnNewGame() {
        var startAsHornet = HornetInHallownest.LoadedInstance!.GlobalSettings.StartAsHornet;
        Load(new HornetSaveData { HornetActive = startAsHornet });
    }

    internal static HornetSaveData Snapshot() {
        if (pending != null) return pending;

        return new HornetSaveData {
            Version = 1,
            PlayerData = JsonConvert.SerializeObject(SPlayerData.instance, SaveSettings),
            HornetActive = HeroSwitch.HornetActive
        };
    }

    internal static void Load(HornetSaveData? data) {
        var json = data?.PlayerData;
        if (json != null) {
            JsonConvert.PopulateObject(json, SPlayerData.instance, LoadSettings);
        } else {
            ResetPlayerData();
            if (HornetSpawner.Hornet) Resync();
        }

        pending = data;
        ApplyPending();
    }

    internal static void ApplyPending() {
        if (!HornetSpawner.Hornet || pending == null) return;

        var data = pending;
        pending = null;

        if (data.PlayerData != null) Resync();

        var want = data.HornetActive ? ActiveHero.Hornet : ActiveHero.Knight;
        if (HeroSwitch.Active != want) HeroSwitch.SetActive(want);
    }

    private static void ResetPlayerData() {
        var current = SPlayerData.instance;
        var fresh = SPlayerData.CreateNewSingleton(false);
        SPlayerData.instance = current;

        JsonConvert.PopulateObject(JsonConvert.SerializeObject(fresh, SaveSettings), current, LoadSettings);
        SilksongBootstrap.SeedPlayerData(current);
    }

    private static void Resync() {
        PlayerDataSyncModule.SyncHkToSs();
        CurrencyModule.Resync();
        ProgressionModule.Apply();
        HudRefresh.ResetHealthHud();
        HudRefresh.RefreshMaxSilkHud();
        ToolItemManagerBootstrap.RefreshBoundAttackTools();
    }

    private static JsonSerializerSettings BuildSettings(ObjectCreationHandling objectCreation) {
        var settings = new JsonSerializerSettings {
            DefaultValueHandling = DefaultValueHandling.Populate,
            ObjectCreationHandling = objectCreation,
            ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
            NullValueHandling = NullValueHandling.Ignore,
            MissingMemberHandling = MissingMemberHandling.Ignore
        };
        foreach (var converter in UnityConverterInitializer.defaultUnityConvertersSettings.Converters)
            settings.Converters.Add(converter);
        return settings;
    }
}
