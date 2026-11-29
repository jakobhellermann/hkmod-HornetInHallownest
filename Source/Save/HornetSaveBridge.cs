extern alias Silksong;
using System;
using HornetInHallownest.Bootstrap;
using HornetInHallownest.Core;
using Newtonsoft.Json;
using Newtonsoft.Json.UnityConverters;
using HornetInHallownest.Modules;
using HornetInHallownest.Util;
using Modding;

namespace HornetInHallownest.Save;

// Persists Hornet's Silksong PlayerData in modded savefile.
// Since the modded settings may be loaded before the hornet is activated, stash to-be-loaded settings away until she is.
public sealed class HornetSaveBridge : ModuleBase {
    public override string Id => "save-bridge";

    public override void Initialize() => ModHooks.NewGameHook += OnNewGame;

    protected override void OnDeinitialize() => ModHooks.NewGameHook -= OnNewGame;

    // Matches Silksong's PlayerData serializer
    private static JsonSerializerSettings SaveSettings => field ??= BuildSettings();

    private static HornetSaveData? pending;

    // Reset Hornet's data in place instead of swapping in a new instance: the GameManager, the hero and the HUD keep
    // references to the current one.
    private static void ResetPlayerData() {
        var current = Silksong::PlayerData.instance;
        var fresh = Silksong::PlayerData.CreateNewSingleton(false);
        Silksong::PlayerData.instance = current;
        JsonConvert.PopulateObject(JsonConvert.SerializeObject(fresh, SaveSettings), current, ResetSettings);
        SilksongBootstrap.SeedPlayerData(current);
        if (HornetSpawner.Hornet) Resync();
    }

    private static JsonSerializerSettings ResetSettings => field ??= BuildResetSettings();

    private static JsonSerializerSettings BuildResetSettings() {
        var s = BuildSettings();
        s.ObjectCreationHandling = ObjectCreationHandling.Replace;
        return s;
    }

    private static JsonSerializerSettings BuildSettings() {
        var s = new JsonSerializerSettings {
            DefaultValueHandling = DefaultValueHandling.Populate,
            ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
            NullValueHandling = NullValueHandling.Ignore,
            MissingMemberHandling = MissingMemberHandling.Ignore
        };
        foreach (var c in UnityConverterInitializer.defaultUnityConvertersSettings.Converters) s.Converters.Add(c);
        return s;
    }

    internal static HornetSaveData Snapshot() {
        if (pending != null) return pending;
        var spd = Silksong::PlayerData.instance;
        return new HornetSaveData {
            Version = 1,
            PlayerData = JsonConvert.SerializeObject(spd, SaveSettings),
            HornetActive = HeroSwitch.HornetActive
        };
    }

    private static void OnNewGame() =>
        Stash(new HornetSaveData {
            HornetActive = HornetInHallownest.LoadedInstance!.GlobalSettings.StartAsHornet
        });

    // The API stashes a new HornetSaveData, without PlayerData, when the main menu loads, and nothing else for a slot
    // saved without the mod.
    internal static void Stash(HornetSaveData? data) {
        if (data?.PlayerData == null) ResetPlayerData();
        pending = data;
        ApplyPending(); // apply now if the hero already exists; otherwise deferred to the post-spawn call
    }

    internal static void ApplyPending() {
        var hero = HornetSpawner.Hornet;
        if (!hero) return; // hero not spawned yet, the post-spawn hook will call us again
        var spd = Silksong::PlayerData.instance;

        if (pending is not { } data) return;
        pending = null;

        if (data.PlayerData != null)
            try {
                JsonConvert.PopulateObject(data.PlayerData, spd, ResetSettings);
                // HK PD owns the synced progression; the snapshot's copy can be stale. Masks picked up as Hornet before
                // upgrades reached HK PD exist only in the snapshot, so carry them over before re-syncing.
                var hk = PlayerData.instance;
                if (spd.maxHealthBase > hk.maxHealthBase) hk.AddToMaxHealth(spd.maxHealthBase - hk.maxHealthBase);
                Resync();
            } catch (Exception e) {
                Log.Error($"[HornetSave] PopulateObject failed: {e.Message}");
            }

        var want = data.HornetActive ? ActiveHero.Hornet : ActiveHero.Knight;
        if (HeroSwitch.Active != want) HeroSwitch.SetActive(want);
    }

    private static void Resync() {
        PlayerDataSyncModule.SyncHkToSs();
        CurrencyModule.Resync();
        ProgressionModule.Apply();
        HudRefresh.ResetHealthHud();
        HudRefresh.RefreshMaxSilkHud();
        // A restore bypasses SetEquippedTools, so refresh them manually.
        ToolItemManagerBootstrap.RefreshBoundAttackTools();
    }
}
