// Builds the Silksong assemblies exactly like the in-game setup does; with --shim (HK 1.5.78) also downgraded.
using HornetInHallownest.Core.SilksongSetup;
using Mono.Cecil;

const string usage =
    "usage: SilksongAssemblyBuilder --hk <hkManagedDir> --silksong <silksongManagedDir> --version <silksongVersion> [--shim <UnityCompat.dll>] --out <dir>";
string? hkManaged = null, silksongManaged = null, version = null, shimPath = null, outDir = null;
for (var i = 0; i < args.Length; i++) {
    switch (args[i]) {
        case "--hk": hkManaged = args[++i]; break;
        case "--silksong": silksongManaged = args[++i]; break;
        case "--version": version = args[++i]; break;
        case "--shim": shimPath = args[++i]; break;
        case "--out": outDir = args[++i]; break;
        default: Console.Error.WriteLine($"unknown argument {args[i]}\n{usage}"); return 1;
    }
}
if (hkManaged == null || silksongManaged == null || version == null || outDir == null) {
    Console.Error.WriteLine(usage);
    return 1;
}

using (var game = ModuleDefinition.ReadModule($"{silksongManaged}/Assembly-CSharp.dll")) {
    var actual = game.GetType("Constants").Fields.Single(f => f.Name == "GAME_VERSION").Constant;
    if ((string)actual != version) {
        Console.Error.WriteLine($"{silksongManaged} is Silksong {actual}, not {version}. Pass the matching install as -p:SilksongManaged=<Managed dir>.");
        return 1;
    }
}
if (Directory.Exists(outDir)) {
    foreach (var stale in Directory.GetFiles(outDir, "*.dll")) File.Delete(stale);
}

string[] deps = shimPath == null
    ? SilksongAssemblies.Deps
    : [
        ..SilksongAssemblies.Deps, ..SilksongAssemblies.Hk1578Deps,
        ..SilksongAssemblies.PresentIn(silksongManaged, SilksongAssemblies.Hk1578PlatformDeps),
    ];
string[] shimRefs = shimPath == null ? [] : [$"{Path.GetDirectoryName(shimPath)}/{SilksongAssemblies.RepackerBindings}.dll"];
SilksongAssemblyBuilder.Build(silksongManaged, hkManaged, deps, shimPath, shimRefs, outDir, Console.WriteLine);
return 0;
