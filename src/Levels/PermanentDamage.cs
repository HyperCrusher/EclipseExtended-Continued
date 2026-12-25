using System;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using RoR2;

namespace EclipseExtendedContinued;

class PermanentDamage : EclipseLevel {
    public override string Quote =>
        "\"You only celebrate in the light... because I allow it.\" \n\n";

    public override string Description =>
        "Allies receive <style=cIsHealth>permanent damage</style>";

    public override void Hook() {
        IL.RoR2.HealthComponent.TakeDamageProcess += ChangeLevel;
    }

    void ChangeLevel(ILContext il) {
        ILCursor c = new ILCursor(il);
        ILLabel skip = null;

        c.GotoNext(
            MoveType.After,
            x => x.MatchLdcI4((int)DifficultyIndex.Eclipse8),
            x => x.MatchBlt(out skip));

        c.EmitDelegate<Func<bool>>(() => IsActive || Run.instance.selectedDifficulty < DifficultyIndex.Eclipse8);
        c.Emit(OpCodes.Brfalse, skip);
    }
}
