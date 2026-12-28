using System.Collections.Generic;
using HornetInHallownest.Util;
using UnityEngine;

namespace HornetInHallownest.Modules.Hero;

internal sealed class KnightPresence : HeroPresence {
    private readonly HashSet<PlayMakerFSM> disabledByUs = [];
    private readonly HashSet<Renderer> hiddenByUs = [];

    public override GameObject? Root =>
        HeroController.UnsafeInstance ? HeroController.UnsafeInstance.gameObject : null;

    protected override Behaviour? AnimCtrl(GameObject go) => go.GetComponent<HeroAnimationController>();

    protected override void OnDeactivate(GameObject go) {
        PlayMakerFSM? vignetteFsm = null;
        Transform? vignette = null;
        Renderer? heroLight = null;
        if (go.TryGetComponent<HeroController>(out var hk)) {
            // Only HK FallCheck cancels rumble
            hk.CancelFallEffects();
            hk.enabled = false;
            vignetteFsm = hk.vignetteFSM;
            vignette = hk.vignette ? hk.vignette.transform : null;
            heroLight = hk.heroLight;
        }

        // Disable every FSM on the Knight (root + children): the ability FSMs (Superdash/Spell Control/Nail Arts) listen
        // for input independently of HeroController.enabled and would fire on shared input; the rest target the PlayMaker
        // "Hero" global (repointed to Hornet) and would act on her. Remember only what we actually disabled, so restore
        // doesn't re-enable FSMs the game itself had off. The vignette's Darkness Control stays on: HK's scene setup
        // darkens dark rooms through it, for both heroes. So does Spawn Grimmchild, which spawns the Grimmchild at the
        // "Hero" global, Hornet, while her Grimmchild tool is on.
        foreach (var fsm in go.GetComponentsInChildren<PlayMakerFSM>(true))
            if (fsm.enabled && fsm != vignetteFsm && fsm.FsmName != "Spawn Grimmchild") {
                fsm.enabled = false;
                disabledByUs.Add(fsm);
            }

        // An effect playing at the switch freezes mid-animation (his animators are paused) and never hides itself, and he
        // stands on Hornet, so hide his child renderers too (Monarch Wings stuck behind her). The vignette and his light
        // stay: they light dark rooms for both heroes.
        foreach (var r in go.GetComponentsInChildren<Renderer>(true))
            if (r.enabled && r.gameObject != go && r != heroLight && !(vignette && r.transform.IsChildOf(vignette))) {
                r.enabled = false;
                hiddenByUs.Add(r);
            }
    }

    protected override void OnActivate(GameObject go) {
        foreach (var fsm in disabledByUs)
            if (fsm)
                fsm.enabled = true;
        disabledByUs.Clear();

        foreach (var r in hiddenByUs)
            if (r)
                r.enabled = true;
        hiddenByUs.Clear();

        var hk = HeroController.UnsafeInstance;
        var wasInert = !hk.enabled;
        hk.enabled = true;

        // Bench Control relinquished him on sitting, and its Get Up regains control of whoever is "Hero" then
        if (!wasInert || PlayerData.instance.atBench) return;
        hk.RegainControl();
        hk.StartAnimationControl();
        go.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Dynamic;
    }
}
