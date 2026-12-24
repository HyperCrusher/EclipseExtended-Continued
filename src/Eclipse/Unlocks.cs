using System.Collections.Generic;
using System.Linq;
using RoR2;

namespace EclipseExtendedContinued;

static class Unlocks {
    static readonly HashSet<string> newUnlocks = new HashSet<string>();

    public static void Hook() {
        On.RoR2.RoR2Content.CreateEclipseUnlockablesForSurvivor += CreateUnlocks;
        On.RoR2.UserProfile.OnLogin += Restore;
        UserProfile.onUnlockableGranted += Backup;
    }

    static UnlockableDef[] CreateUnlocks(
        On.RoR2.RoR2Content.orig_CreateEclipseUnlockablesForSurvivor orig,
        SurvivorDef survivorDef, int minEclipseLevel, int maxEclipseLevel) {
        UnlockableDef[] unlocks = orig(survivorDef, minEclipseLevel, EclipseRun.maxEclipseLevel);
        int vanillaCount = maxEclipseLevel - minEclipseLevel + 1;

        foreach (UnlockableDef unlock in unlocks.Skip(vanillaCount))
            newUnlocks.Add(unlock.cachedName);

        return unlocks;
    }

    static void Backup(UserProfile profile, UnlockableDef unlock) {
        if (!newUnlocks.Contains(unlock.cachedName))
            return;

        if (profile.achievementsList.Contains(unlock.cachedName))
            return;

        profile.achievementsList.Add(unlock.cachedName);
        profile.RequestEventualSave();
    }

    static void Restore(On.RoR2.UserProfile.orig_OnLogin orig, UserProfile self) {
        orig(self);

        foreach (string name in self.achievementsList.Where(newUnlocks.Contains).ToArray())
            self.GrantUnlockable(UnlockableCatalog.GetUnlockableDef(name));
    }
}
