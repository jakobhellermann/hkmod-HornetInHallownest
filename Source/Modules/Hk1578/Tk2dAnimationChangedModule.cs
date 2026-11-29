#if HK1578
using System;
using HornetInHallownest.Core;
using UnityEngine.Compat;

namespace HornetInHallownest.Modules.Hk1578;

// Raises Silksong's tk2d AnimationChanged event, which HK 1.5.78's tk2d lacks.
public sealed class Tk2dAnimationChangedModule : ModuleBase {
    public override string Id => "tk2d-animation-changed";

    public override void Initialize() =>
        Detour(typeof(tk2dSpriteAnimator),
            nameof(tk2dSpriteAnimator.Play),
            OnPlay,
            typeof(tk2dSpriteAnimationClip),
            typeof(float),
            typeof(float));

    // Raises AnimationChanged unless the clip already plays from the start, like Silksong's Play.
    private static void OnPlay(
        Action<tk2dSpriteAnimator, tk2dSpriteAnimationClip, float, float> orig,
        tk2dSpriteAnimator self,
        tk2dSpriteAnimationClip clip,
        float clipStartTime,
        float overrideFps
    ) {
        if (clip != null && !(clipStartTime == 0f && self.IsPlaying(clip)))
            Tk2dAnimationChanged.Raise(self, self.CurrentClip, clip);
        orig(self, clip, clipStartTime, overrideFps);
    }
}
#endif
