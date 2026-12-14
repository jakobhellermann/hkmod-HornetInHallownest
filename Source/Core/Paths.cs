using System;
using System.IO;
using System.Linq;
using System.Reflection;
using HornetInHallownest.Util;
using UnityEngine;

namespace HornetInHallownest.Core;

internal static class Paths {
    private const string SilksongName = "Hollow Knight Silksong";

    // Directory holding HornetInHallownest.dll and the data files shipped beside it.
    internal static readonly string ModDir = ResolveModDir();

    private static string ResolveModDir() {
        // Under a hot-reload the assembly is loaded from an in-memory byte[] so Location is empty; fall back then.
        var location = Assembly.GetExecutingAssembly().Location;
        return string.IsNullOrEmpty(location)
            ? $"{Application.dataPath}/Managed/Mods/HornetInHallownest"
            : Path.GetDirectoryName(location)!.Replace('\\', '/');
    }

    internal static string HkDataDir => Application.platform == RuntimePlatform.OSXPlayer
        ? $"{Application.dataPath}/Resources/Data"
        : Application.dataPath;

    internal static string HkManagedDir => $"{HkDataDir}/Managed";

    // Config override for the Silksong install, can point to data or installation folder
    internal static string? SilksongInstallOverride {
        get;
        set => field = string.IsNullOrWhiteSpace(value) ? null : value;
    }

    internal static string SilksongAddressables => $"{SilksongDataDir}/StreamingAssets/aa";

    internal static string SilksongAddressablesBundle(string name) => $"{SilksongAddressables}/{AaTarget}/{name}";

    internal static string SilksongManagedDir => $"{SilksongDataDir}/Managed";


    internal static string ModFile(string name) {
        var path = $"{ModDir}/{name}";
        if (!StrictIO.Exists(path)) {
            var present = Directory.GetFiles(ModDir, "*", SearchOption.AllDirectories)
                .Select(f => f.Substring(ModDir.Length + 1).Replace('\\', '/'));
            throw new FileNotFoundException(
                $"HornetInHallownest is missing a required file ({name}). Present in {ModDir}: {string.Join(", ", present)}",
                path);
        }

        return path;
    }

    // Silksong's data folder, resolved from the config override or auto-detected next to HK.
    private static string SilksongDataDir => field ??= ResolveSilksongDataDir();

    private static string ResolveSilksongDataDir() {
        var overridden = SilksongInstallOverride != null;
        var install = (SilksongInstallOverride ?? AutoDetectedInstall).Replace('\\', '/');
        var dataDir = install.EndsWith(DataFolder) ? install : $"{install}/{DataFolder}";

        Log.Info(overridden
            ? $"Using custom silksong path: {install}"
            : $"Using auto detected silksong path: {install}");

        if (StrictIO.Exists(dataDir)) {
            CheckSamePlatform(install, dataDir);
            return dataDir;
        }

        throw new DirectoryNotFoundException(overridden
            ? $"""
               Couldn't find Hollow Knight Silksong at the configured SilksongPath.
                 Looked in: {install}
                 To fix: close the game, open {ConfigFile}
                 and set SilksongPath to your Hollow Knight Silksong install folder.
               """
            : $"""
               Couldn't find Hollow Knight Silksong.
                 Tried to auto-detect it next to Hollow Knight at: {install}
                 Install it next to Hollow Knight, or specify the path manually:
                 close the game, open {ConfigFile}
                 and set SilksongPath to your Hollow Knight Silksong install folder.
               """);
    }

    private static void CheckSamePlatform(string install, string dataDir) {
        var builds = Directory.GetDirectories($"{dataDir}/StreamingAssets/aa", "Standalone*").Select(Path.GetFileName).ToArray();
        if (builds.Contains(AaTarget)) return;

        throw new PlatformNotSupportedException($"""
                                                 Hollow Knight Silksong at {install} is the {string.Join(", ", builds)} build, but Hollow Knight runs as {AaTarget}.
                                                   Run both games natively, or both through Proton.
                                                 """);
    }

    // Where the modding API serializes our global settings (see Modding.Mod.GetGlobalSettingsPath): beside the mod
    // DLL if the file already exists there, else persistentDataPath.
    private static string ConfigFile {
        get {
            const string name = "HornetInHallownest.GlobalSettings.json";
            var beside = $"{ModDir}/{name}";
            return StrictIO.Exists(beside) ? beside : $"{Application.persistentDataPath}/{name}";
        }
    }

    // Steam installs the two games as siblings in the same library: ".../common/Hollow Knight" and its sibling here.
    private static string AutoDetectedInstall {
        get {
            // Win/Linux: dataPath is <install>/<game>_Data.
            // macOS: dataPath is <install>/<game>.app/Contents
            var library = Application.platform == RuntimePlatform.OSXPlayer
                ? Directory.GetParent(Application.dataPath)?.Parent?.Parent?.FullName
                : Directory.GetParent(Application.dataPath)?.Parent?.FullName;
            return $"{library}/{SilksongName}";
        }
    }

    private static string DataFolder => Application.platform == RuntimePlatform.OSXPlayer
        ? $"{SilksongName}.app/Contents/Resources/Data"
        : $"{SilksongName}_Data";

    private static string AaTarget => Application.platform switch {
        RuntimePlatform.WindowsPlayer => "StandaloneWindows64",
        RuntimePlatform.OSXPlayer => "StandaloneOSX",
        RuntimePlatform.LinuxPlayer => "StandaloneLinux64",
        var p => throw new PlatformNotSupportedException($"unsupported platform: {p}")
    };
}
