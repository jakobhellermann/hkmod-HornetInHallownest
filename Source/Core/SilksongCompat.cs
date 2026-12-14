extern alias Silksong;
using System.Reflection;

namespace HornetInHallownest.Core;

// Silksong members whose signature differs between 1.0 and 1.1.
internal static class SilksongCompat {
    private static readonly MethodInfo bounce = typeof(Silksong::HeroController).GetMethod("Bounce")!;

    // 1.0's Bounce() is 1.1's Bounce(true).
    private static readonly object[] bounceArgs = bounce.GetParameters().Length == 0 ? [] : [true];

    internal static bool Bounce(Silksong::HeroController hero) => (bool)bounce.Invoke(hero, bounceArgs);
}
