using RoR2;

namespace EclipseExtendedContinued;

static class MithrixHealth {
    public static void Hook() {
        CharacterBody.onBodyAwakeGlobal += RaiseHealth;
    }

    static void RaiseHealth(CharacterBody body) {
        if (!Run.instance || !BrotherKarmaUtils.IsBrotherStrict(body))
            return;

        if (Run.instance.selectedDifficulty < DifficultyIndex.Eclipse1 && !EclipseArtifact.IsEnabled)
            return;

        if (body.baseMaxHealth < 1400f) {
            body.baseMaxHealth = 1400f;
            body.levelMaxHealth = 420f;
        }
    }
}
