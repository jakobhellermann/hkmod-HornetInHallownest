#if HK1578
using System;
using System.Reflection;
using MonoMod.RuntimeDetour;
using MonoMod.Utils;

namespace HornetInHallownest.Core;

// MonoMod 21 caches generic instances by FullName without their arguments' assemblies, so Action<HeroController> resolves to whichever HeroController was cached first
internal static class MonoModCacheFix {
    private static Hook? hook;

    internal static void Install() {
        hook = new Hook(typeof(ReflectionHelper).GetMethod("_Cache", BindingFlags.NonPublic | BindingFlags.Static)!,
            OnCache);
    }

    internal static void Uninstall() {
        hook?.Dispose();
        hook = null;
    }

    private static MemberInfo OnCache(Func<string, MemberInfo, MemberInfo> orig, string cacheKey, MemberInfo value) {
        // A null value is a failed lookup, which orig logs
        if (value != null && IsGenericInstance(value)) return value;

        return orig(cacheKey, value);
    }

    private static bool IsGenericInstance(MemberInfo member) =>
        member is Type type
            ? IsConstructed(type)
            : IsConstructed(member.DeclaringType) || member is MethodInfo { IsGenericMethod: true, IsGenericMethodDefinition: false };

    private static bool IsConstructed(Type? type) => type is { IsGenericType: true, IsGenericTypeDefinition: false };
}
#endif
