extern alias Silksong;
using System;
using System.Collections.Generic;
using System.Reflection;
using HornetInHallownest.Bootstrap;
using HornetInHallownest.Core;
using HornetInHallownest.Core.SilksongSetup;
using HornetInHallownest.Modules;
using HornetInHallownest.Playground;
#if HK1578
using HornetInHallownest.Modules.Hk1578;
#endif
using HornetInHallownest.Save;
using Modding;
using UnityEngine;
using Object = UnityEngine.Object;

// ReSharper disable once CheckNamespace
namespace HornetInHallownest;

// ReSharper disable once ClassNeverInstantiated.Global (the Modding API instantiates mods via reflection)
public class HornetInHallownest() : Mod("HornetInHallownest"),
    ITogglableMod,
    IMenuMod,
    ILocalSettings<HornetSaveData>,
    IGlobalSettings<HornetGlobalSettings> {
#if HK1578
    private const string TargetHkVersion = "1.5.78";
#elif HK1512620
    private const string TargetHkVersion = "1.5.12620";
#endif

    private readonly ModuleHost moduleHost = new();

    internal ModuleHost Modules => moduleHost;

    private GameObject? playgroundHost;
    private HornetGlobalSettings globalSettings = new();

    internal HornetGlobalSettings GlobalSettings => globalSettings;

    private bool initialized;

    public static HornetInHallownest? LoadedInstance { get; private set; }

    // Persist Hornet's PlayerData inside HK's save file (per slot).
    // Don't overwrite save data when the mod failed to initialize (null return -> API skips writing this slot).
    public HornetSaveData OnSaveLocal() {
        return (initialized ? HornetSaveBridge.Snapshot() : null)!;
    }

    public void OnLoadLocal(HornetSaveData s) {
        if (initialized) HornetSaveBridge.Load(s);
    }

    public void OnLoadGlobal(HornetGlobalSettings s) {
        globalSettings = s;
    }

    public HornetGlobalSettings OnSaveGlobal() {
        return globalSettings; // Controls stay in sync: InputModule.Settings is the same object we set in Bootstrap.
    }

    public override string GetVersion() {
        return Assembly.GetExecutingAssembly().GetName().Version.ToString();
    }

    private IMenuMod.MenuEntry GetBoolMenu(string name, string description,
        Func<HornetGlobalSettings, bool> get, Action<HornetGlobalSettings, bool> set, Action apply) {
        return new IMenuMod.MenuEntry {
            Name = name,
            Description = description,
            Values = [ "No", "Yes" ],
            Saver = opt => {
                set(globalSettings, opt == 1);
                if (HornetSpawner.HornetRoot) apply();
            },
            Loader = () => get(globalSettings) ? 1 : 0,
        };
    }

    public List<IMenuMod.MenuEntry> GetMenuData(IMenuMod.MenuEntry? toggleButtonEntry) {
        return [
            toggleButtonEntry!.Value,
            GetBoolMenu("Unlock all crests", "All crests are usable from the start. Can be disabled later.",
                s => s.UnlockAllCrests, (s, v) => s.UnlockAllCrests = v, () => ProgressionModule.Apply()),
            GetBoolMenu("Unlock all tools", "All tools are usable fom the start. Can be disabled later.",
                s => s.UnlockAllTools, (s, v) => s.UnlockAllTools = v, () => ProgressionModule.Apply()),
            GetBoolMenu("Knight height", "Reduce hornets size to the one of the Knight, to fit through low passages.",
                s => s.KnightHeight, (s, v) => s.KnightHeight = v, HornetSpawner.ApplyColliderHeight),
            GetBoolMenu("Lore Accurate Hornet", "Double all damage taken by Hornet.",
                s => s.LoreAccurateHornet, (s, v) => s.LoreAccurateHornet = v, () => { }),
            new IMenuMod.MenuEntry {
                Name = "Challenge crest",
                Description = "Enable Cursed or Cloakless crest, which currently cannot be found in game",
                Values = Enum.GetNames(typeof(ChallengeCrest)),
                Saver = opt => {
                    globalSettings.ChallengeCrest = (ChallengeCrest)opt;
                    if (HornetSpawner.HornetRoot) ProgressionModule.Apply();
                },
                Loader = () => (int)globalSettings.ChallengeCrest,
            },
        ];
    }

    public bool ToggleButtonInsideMenu => true;

    public void Unload() {
        initialized = false;
        // TP Knight to hornet if hornet was active during hot reload.
        try {
            HeroSwitch.TpKnightToActiveHornet();
        } catch (Exception e) {
            Util.Log.Error($"[Unload] Knight TP: {e.Message}");
        }

        moduleHost.DeinitializeAll();
#if HK1578
        MonoModCacheFix.Uninstall();
#endif

        SilksongResources.Cleanup();
        GameCamerasBootstrap.Cleanup();
        UIManagerBootstrap.Cleanup();
        SilksongBootstrap.Cleanup();
        ToolItemManagerBootstrap.Cleanup();
        CollectableItemManagerBootstrap.Cleanup();
        ManagerSingletonBootstrap.Destroy("Silksong_InteractManager");
        ManagerSingletonBootstrap.Cleanup();
        GlobalSettingsBootstrap.Cleanup();
        SilksongPlayMaker.Cleanup();
        Stub.Cleanup();
        HeroSwitch.Cleanup();
        DebugHost.Cleanup();
        if (playgroundHost != null) Object.Destroy(playgroundHost);
        playgroundHost = null;
        LoadedInstance = null;
    }

    public override void Initialize() {
        if (LoadedInstance != null) return;
        LoadedInstance = this;
#if HK1578
        MonoModCacheFix.Install(); // before any of our hooks resolve Silksong types
#endif

        Util.Log.SinkInfo = Log;
        Util.Log.SinkDebug = LogDebug;
        Util.Log.SinkError = LogError;

        Log($"version {GetVersion()}, built for HK {TargetHkVersion}");

        Paths.SilksongInstallOverride = globalSettings.SilksongPath;

        if (!SilksongSetup.EnsureInstalled()) {
            throw new Exception(
                "Installed missing Silksong support files. Please restart Hollow Knight to finish loading HornetInHallownest.");
        }

        Bootstrap();
    }

    // Initialization steps taken only after the initial restart was performed.
    private void Bootstrap() {
        // Read at runtime to prevent inlining const
        var silksongVersion = typeof(Silksong::Constants).GetField(nameof(Silksong::Constants.GAME_VERSION))!.GetRawConstantValue();
        Log($"Silksong {silksongVersion}");

        // Must run before any MonoMod Hook is created
        playgroundHost = new GameObject("HornetInHallownest.Playground");
        Object.DontDestroyOnLoad(playgroundHost);
        var host = playgroundHost.AddComponent<HornetRuntime>();
        ModuleBase.Runtime = host;

        DebugHost.Install();

        // must run before any silksong code attempts to access addressables, since one failure permanently poisons the addressables somehow
        SilksongAddressables.EnsureMounted();
        SilksongResources.Install();
        SilksongPlayMaker.Apply();
        Stub.Install();
        HeroSwitch.Install();

        InputModule.Settings = globalSettings.Controls; // apply the loaded key bindings before the module reads them
#if HK1578
        moduleHost.Add(new ShaderFallbackModule()); // first: snapshots HK's shaders before any Silksong content loads
#endif
        moduleHost.Add(new InputModule()); // before any module reads input actions
        moduleHost.Add(new PlayerLoopModule());
        moduleHost.Add(new LanguageSyncModule());
        moduleHost.Add(new BreakableFloorModule());
        moduleHost.Add(new DashGeoPickupModule());
        moduleHost.Add(new PogoModule());
        moduleHost.Add(new AnimationRemapModule());
        moduleHost.Add(new MinorFixesModule());
#if HK1578
        moduleHost.Add(new AnimatorSafetyModule());
        moduleHost.Add(new Tk2dAnimationChangedModule());
        moduleHost.Add(new GateFacingModule());
#endif
        moduleHost.Add(new PlayerDataSyncModule());
        moduleHost.Add(new ProgressionModule());
        moduleHost.Add(new ToolCharmBridgeModule());
        moduleHost.Add(new CurrencyModule());
        moduleHost.Add(new ShopItemsModule());
        moduleHost.Add(new EssenceCounterModule());
        moduleHost.Add(new SortingLayerModule());
#if HK1512620
        moduleHost.Add(new HudAppearanceModule());
#endif
        moduleHost.Add(new FsmLookupModule());
        moduleHost.Add(new HeroSfxModule());
#if HK1512620
        moduleHost.Add(new VibrationBridgeModule());
#endif
        moduleHost.Add(new HitBridgeModule());
        moduleHost.Add(new GameObjectLookupModule());
        moduleHost.Add(new ConveyorModule());
        moduleHost.Add(new QuickMapModule());
        moduleHost.Add(new MapMarkerModule());
        moduleHost.Add(new FsmMethodCallRemapModule());
        moduleHost.Add(new HeroTargetModule());
        moduleHost.Add(new LifebloodModule());
        moduleHost.Add(new InventoryModule());
        moduleHost.Add(new HkInventoryItemsModule());
        moduleHost.Add(new DelicateFlowerModule());
        moduleHost.Add(new HkJournalModule());
        moduleHost.Add(new DeathModule());
        moduleHost.Add(new HeroBroadcastModule());
        moduleHost.Add(new SceneFixesModule());
        moduleHost.Add(new ContactDamageModule());
        moduleHost.Add(new LoreAccurateHornetModule());
        moduleHost.Add(new GodhomeDifficultyBridgeModule());
        moduleHost.Add(new SwimModule());
        moduleHost.Add(new ShadowDashModule());
        moduleHost.Add(new NeedolinDreamNailModule());
        moduleHost.Add(new BeastlingCallModule());
        moduleHost.Add(new CrystalHeartModule());
        moduleHost.Add(new KnightStandInModule());
        moduleHost.Add(new ControlReminderModule());
        moduleHost.Add(new BenchModule());
        moduleHost.Add(new DreamRestoreModule());
        moduleHost.Add(new SceneTransitionModule());
        moduleHost.Add(new HornetSaveBridge());
        moduleHost.Add(new HornetSpawner());
#if HK1578
        moduleHost.Add(new Modules.Hkmp.HkmpModule());
#endif
        moduleHost.InitializeAll();

        initialized = true;
    }
}
