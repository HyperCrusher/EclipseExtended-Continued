using System.Collections.Generic;
using System.Linq;
using RoR2;
using UnityEngine;

namespace EclipseExtendedContinued;

class EarlyElites : EclipseLevel {
    List<EliteDef> weakElites;

    public override string Description =>
        "Powerful elites <style=cIsHealth>appear earlier</style>";

    public override void Hook() {
        On.RoR2.CombatDirector.EliteTierDef.GetRandomAvailableEliteDef += AddStrongElites;
    }

    EliteDef AddStrongElites(
        On.RoR2.CombatDirector.EliteTierDef.orig_GetRandomAvailableEliteDef orig,
        CombatDirector.EliteTierDef self,
        Xoroshiro128Plus rng) {
        if (!IsActive)
            return orig(self, rng);

        if (Run.instance.stageClearCount == 0 || Run.instance.loopClearCount > 0)
            return orig(self, rng);

        if (!self.eliteTypes.Contains(RoR2Content.Elites.Fire))
            return orig(self, rng);

        weakElites ??= CombatDirector.eliteTiers
            .Where(x => x.eliteTypes.Contains(RoR2Content.Elites.Poison))
            .SelectMany(x => x.eliteTypes)
            .Where(x => x)
            .Select(Weaken)
            .ToList();

        return rng.NextElementUniform(self.eliteTypes.Concat(weakElites).Where(x => x && x.IsAvailable()).ToList());
    }

    static EliteDef Weaken(EliteDef elite) {
        EliteDef weak = Object.Instantiate(elite);
        weak.name = elite.name + "Weak";
        weak.eliteIndex = elite.eliteIndex;
        weak.healthBoostCoefficient = 5.5f;
        weak.damageBoostCoefficient = 2.5f;
        return weak;
    }
}
