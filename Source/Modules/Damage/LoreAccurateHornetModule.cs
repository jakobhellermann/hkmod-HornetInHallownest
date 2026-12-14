extern alias Silksong;
using HornetInHallownest.Core;
using SHeroController = Silksong::HeroController;

namespace HornetInHallownest.Modules;

public sealed class LoreAccurateHornetModule : ModuleBase {
    public override string Id => "lore-accurate-hornet";

    public override void Initialize() {
        RewriteParameter<SHeroController, int>("TakeDamage", "damageAmount", OnTakeDamage);
    }

    private static int OnTakeDamage(SHeroController self, int damage) {
        if (HornetInHallownest.LoadedInstance?.GlobalSettings.LoreAccurateHornet == true
            && self == HornetSpawner.Hornet
            && damage > 0) {
            return damage * 2;
        }

        return damage;
    }
}
