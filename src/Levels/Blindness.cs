using System;
using System.Collections.Generic;
using System.Linq;
using MonoMod.Cil;
using RoR2;
using UnityEngine;

namespace EclipseExtendedContinued;

class Blindness : EclipseLevel {
    const float FadeSeconds = 0.4f;

    readonly HashSet<CharacterBody> blindAllies = new HashSet<CharacterBody>();

    public override string Description =>
        "Allies outside the Teleporter zone are <style=cIsHealth>blinded</style>";

    public override void Hook() {
        RoR2Application.onFixedUpdate += FindBlindAllies;
        On.RoR2.CharacterBody.RecalculateStats += LimitVision;
        CharacterBody.onBodyDestroyGlobal += body => blindAllies.Remove(body);
        IL.RoR2.PostProcessing.VisionLimitEffect.LateUpdate += SlowDownFade;
    }

    void FindBlindAllies() {
        if (!IsActive)
            return;

        foreach (TeamComponent ally in TeamComponent.GetTeamMembers(TeamIndex.Player)) {
            CharacterBody body = ally.body;
            if (!body)
                continue;

            bool isBlind = IsOutside(body);
            if (isBlind == blindAllies.Contains(body))
                continue;

            if (isBlind)
                blindAllies.Add(body);
            else
                blindAllies.Remove(body);

            body.MarkAllStatsDirty();
        }
    }

    static bool IsOutside(CharacterBody body) {
        List<HoldoutZoneController> zones = InstanceTracker.GetInstancesList<HoldoutZoneController>();
        return zones.Count > 0 && !zones.Any(x => x.IsBodyInChargingRadius(body));
    }

    void LimitVision(On.RoR2.CharacterBody.orig_RecalculateStats orig, CharacterBody self) {
        orig(self);

        if (!IsActive)
            return;

        if (blindAllies.Contains(self))
            self.visionDistance = Mathf.Min(self.visionDistance, 45f);
    }

    void SlowDownFade(ILContext il) {
        ILCursor c = new ILCursor(il);

        c.GotoNext(MoveType.After, x => x.MatchLdcR4(4000f));
        c.EmitDelegate<Func<float, float>>(x => IsActive ? 400f : x);

        c.GotoNext(MoveType.After, x => x.MatchLdcR4(0.2f));
        c.EmitDelegate<Func<float, float>>(x => IsActive ? FadeSeconds : x);

        c.GotoNext(MoveType.After, x => x.MatchLdcR4(0.2f));
        c.EmitDelegate<Func<float, float>>(x => IsActive ? FadeSeconds : x);
    }
}
