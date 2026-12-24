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

        c.GotoNext(
            MoveType.After,
            x => x.MatchCallvirt<Run>("get_selectedDifficulty"),
            x => x.MatchLdcI4((int)DifficultyIndex.Eclipse8));

        c.Index--;
        c.Remove();
        c.Emit(OpCodes.Ldc_I4, (int)Index);
    }
}
