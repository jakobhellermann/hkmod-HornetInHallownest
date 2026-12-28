extern alias Silksong;
using System;
using HornetInHallownest.Core;
using UnityEngine;
using SHeroBox = Silksong::HeroBox;
using SHeroController = Silksong::HeroController;
using SHazard = Silksong::GlobalEnums.HazardType;
using SSide = Silksong::GlobalEnums.CollisionSide;
using SDmgFlags = Silksong::GlobalEnums.DamagePropertyFlags;

namespace HornetInHallownest.Modules;

// TODO: check if this can be simplified

// Make HK enemies/hazards deal contact damage to Hornet. Her HeroBox is Silksong's: its FSMUtility scans the isolated
// Silksong PlayMaker and its GetComponent<DamageHero> resolves the Silksong type, so HK's "damages_hero" FSM / HK
// DamageHero are invisible and she walks through HK damagers unharmed. Read HK's side here and route it through her own
// TakeDamage (which keeps her i-frame gating). HeroBox only exists on Hornet, so this fires only for her.
public sealed class ContactDamageModule : ModuleBase {
    public override string Id => "contact-damage";

    public override void Initialize() {
        Detour(typeof(SHeroBox), nameof(SHeroBox.CheckForDamage), OnCheckForDamage, typeof(GameObject));
    }

    private void OnCheckForDamage(Action<SHeroBox, GameObject> orig, SHeroBox self, GameObject other) {
        orig(self, other);
        if (!other || !self) return;
        if (!HeroSwitch.HornetActive) return;
        try {
            var dmg = 0;
            var ssHazard = SHazard.ENEMY;
            // HK damages via a "damages_hero" FSM (most hazards) or a plain DamageHero component (enemies/beams).
            if (FSMUtility.ContainsFSM(other, "damages_hero")) {
                var fsm = FSMUtility.LocateFSM(other, "damages_hero");
                dmg = FSMUtility.GetInt(fsm, "damageDealt");
                var hkHazard = FSMUtility.GetInt(fsm, "hazardType");
                if (ShadowDashModule.ShadeDashActive && IsShadeDashAllowed(other)) return;
                if (hkHazard >= 2) ssHazard = MapHazard(hkHazard);
            }
            else {
                var damageHero = other.GetComponent<DamageHero>();
                if (damageHero && damageHero.enabled) {
                    if (ShadowDashModule.ShadeDashActive && (damageHero.shadowDashHazard || IsShadeDashAllowed(other))) return;
                    dmg = damageHero.damageDealt;
                    if (damageHero.hazardType >= 2) ssHazard = MapHazard(damageHero.hazardType);
                }
            }

            // Isma's zeroes damageDealt
            if (ssHazard == SHazard.ACID && dmg == 0) SwimModule.NotifyInAcid(other);
            if (dmg <= 0) return;

            var hc = SHeroController.instance;
            if (hc == null) return;

            // Knight-height collider toggle shrinks her terrain collider but not her tall HeroBox hurtbox, so skip a
            // hazard touching only the hurtbox above her (now shorter) body. Hazards only; enemy combat keeps the full
            // hurtbox.
            if (HornetSpawner.KnightHeightCollider && ssHazard != SHazard.ENEMY) {
                var body = HornetSpawner.TerrainCollider;
                if (body != null && !TouchesBody(other, body)) return;
            }

            var side = other.transform.position.x > self.transform.position.x ? SSide.right : SSide.left;
            // TODO: use lethal death animation if appropriate
            // NonLethal: routes a fatal hit through Die(nonLethal), which skips the lethal corpse/cocoon block
            // but still reaches the PlayerDead handoff DeathModule intercepts.
            SilksongCompat.TakeDamage(hc, other, side, dmg, ssHazard, SDmgFlags.NonLethal);
        } catch (Exception e) {
            LogError(e.Message);
        }
    }

    // A hazard can span a room with several colliders, such as Crystal Peak's "Cave Spikes Invis".
    private static bool TouchesBody(GameObject hazard, Collider2D body) {
        foreach (var col in hazard.GetComponents<Collider2D>())
            if (col.enabled && col.Distance(body).isOverlapped)
                return true;
        return false;
    }

    // Allowlist for specific attacks that are impossible to dodge and are balanced around shade cloak.
    private static bool IsShadeDashAllowed(GameObject go) {
        var t = go.transform;

        // traitor lord shockwave
        if (t.name == "hurtbox"
            && t.parent
            && t.parent.name == "slash_core"
            && t.parent.parent
            && t.parent.parent.name.StartsWith("mega_mantis_tall_slash", StringComparison.Ordinal)) {
            return true;
        }

        // radiance beam
        if (t.name == "Radiant Beam R(Clone)") {
            return true;
        }

        // pure vessel's dagger fan
        if (t.name == "Shot HK Shadow(Clone)") {
            return true;
        }

        return false;
    }

    private static SHazard MapHazard(int hkHazard) {
        return hkHazard switch {
            2 => SHazard.SPIKES,
            3 => SHazard.ACID,
            4 => SHazard.LAVA,
            5 => SHazard.PIT,
            _ => SHazard.ENEMY
        };
    }
}
