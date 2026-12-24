using R2API;
using RoR2;

namespace EclipseExtendedContinued;

class FastElites : EclipseLevel {
    public override string Description =>
        "Elite Enemy Attack Speed: <style=cIsHealth>+60%</style>";

    public override void Hook() {
        RecalculateStatsAPI.GetStatCoefficients += SpeedUpElites;
    }

    void SpeedUpElites(CharacterBody sender, RecalculateStatsAPI.StatHookEventArgs args) {
        if (!IsActive)
            return;

        if (!sender.isElite || sender.teamComponent.teamIndex != TeamIndex.Monster)
            return;

        args.baseAttackSpeedAdd += 0.6f;
    }
}
