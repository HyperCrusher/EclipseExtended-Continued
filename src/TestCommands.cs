#if DEBUG
using System.Collections.Generic;
using RoR2;
using UnityEngine;

[assembly: HG.Reflection.SearchableAttribute.OptIn]

namespace EclipseExtendedContinued;

static class TestCommands {
    [ConCommand(commandName = "eclipse_level", helpText = "Puts your current survivor on this Eclipse level. One past the last means all beaten.")]
    static void SetEclipseLevel(ConCommandArgs args) {
        int level = args.GetArgInt(0);
        int allBeaten = EclipseRun.maxEclipseLevel + 1;

        if (level < EclipseRun.minEclipseLevel || level > allBeaten)
            throw new ConCommandException($"Pick a level from {EclipseRun.minEclipseLevel} to {allBeaten}.");

        UserProfile profile = LocalUserManager.GetFirstLocalUser().userProfile;
        SurvivorDef survivor = profile.GetSurvivorPreference();
        List<UnlockableDef> unlocks = EclipseRun.GetEclipseLevelUnlockablesForSurvivor(survivor);

        for (int i = 0; i < unlocks.Count; i++) {
            if (EclipseRun.minUnlockableEclipseLevel + i <= level) {
                profile.GrantUnlockable(unlocks[i]);
            } else {
                profile.RevokeUnlockable(unlocks[i]);
                profile.achievementsList.Remove(unlocks[i].cachedName);
            }
        }

        Debug.Log($"{profile.name}: {survivor.cachedName} is now on Eclipse {level}");
    }
}
#endif
