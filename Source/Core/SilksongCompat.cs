extern alias Silksong;
using System.Linq;
using System.Reflection;
using UnityEngine;
using SHeroController = Silksong::HeroController;
using SCollisionSide = Silksong::GlobalEnums.CollisionSide;
using SHazardType = Silksong::GlobalEnums.HazardType;
using SDamagePropertyFlags = Silksong::GlobalEnums.DamagePropertyFlags;

namespace HornetInHallownest.Core;

// Silksong members whose signature differs between 1.0 and 1.1.
internal static class SilksongCompat {
    private static readonly MethodInfo bounce = typeof(SHeroController).GetMethod("Bounce")!;

    // 1.0's Bounce() is 1.1's Bounce(true).
    private static readonly object[] bounceArgs = bounce.GetParameters().Length == 0 ? [] : [true];

    internal static bool Bounce(SHeroController hero) => (bool)bounce.Invoke(hero, bounceArgs);

    private static readonly MethodInfo takeDamage = typeof(SHeroController).GetMethod("TakeDamage")!;
    private static readonly object?[] takeDamageDefaults = DefaultsAfter(takeDamage, 5);

    internal static void TakeDamage(SHeroController hero, GameObject go, SCollisionSide side, int amount,
        SHazardType hazard, SDamagePropertyFlags flags) =>
        takeDamage.Invoke(hero, WithDefaults([go, side, amount, hazard, flags], takeDamageDefaults));

    private static readonly MethodInfo spawnCollectableMsg = typeof(Silksong::CollectableUIMsg).GetMethods()
        .Single(m => m.Name == "Spawn" && m.GetParameters()[0].ParameterType == typeof(Silksong::ICollectableUIMsgItem)
                     && m.GetParameters()[1].ParameterType != typeof(Color));
    private static readonly object?[] spawnCollectableMsgDefaults = DefaultsAfter(spawnCollectableMsg, 1);

    internal static void SpawnCollectableMsg(Silksong::ICollectableUIMsgItem item) =>
        spawnCollectableMsg.Invoke(null, WithDefaults([item], spawnCollectableMsgDefaults));

    private static object?[] DefaultsAfter(MethodInfo method, int given) =>
        method.GetParameters().Skip(given).Select(p => p.DefaultValue).ToArray();

    private static object?[] WithDefaults(object?[] args, object?[] defaults) {
        var all = new object?[args.Length + defaults.Length];
        args.CopyTo(all, 0);
        defaults.CopyTo(all, args.Length);
        return all;
    }
}
