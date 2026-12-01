extern alias Silksong;
using System;
using HornetInHallownest.Core;
using UnityEngine;
using SHeroController = Silksong::HeroController;
using SSide = Silksong::GlobalEnums.CollisionSide;
using SHazard = Silksong::GlobalEnums.HazardType;
using SDmgFlags = Silksong::GlobalEnums.DamagePropertyFlags;

namespace HornetInHallownest.Modules;

public sealed class LoreAccurateHornetModule : ModuleBase {
    public override string Id => "lore-accurate-hornet";

    public override void Initialize() {
        Detour(typeof(SHeroController),
            "TakeDamage",
            OnTakeDamage,
            typeof(GameObject),
            typeof(SSide),
            typeof(int),
            typeof(SHazard),
            typeof(SDmgFlags));
    }

    private static void OnTakeDamage(
        Action<SHeroController, GameObject, SSide, int, SHazard, SDmgFlags> orig,
        SHeroController self,
        GameObject source,
        SSide side,
        int damage,
        SHazard hazard,
        SDmgFlags damageFlags
    ) {
        if (HornetInHallownest.LoadedInstance?.GlobalSettings.LoreAccurateHornet == true
            && self == HornetSpawner.Hornet
            && damage > 0) {
            damage *= 2;
        }

        orig(self, source, side, damage, hazard, damageFlags);
    }
}
