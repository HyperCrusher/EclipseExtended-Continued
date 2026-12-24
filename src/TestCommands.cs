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

    [ConCommand(commandName = "list_spawns", helpText = "Lists the enemies this stage can spawn, with the cost and chance of each.")]
    static void ListSpawns(ConCommandArgs args) {
        if (!ClassicStageInfo.instance)
            throw new ConCommandException("Start a run first.");

        WeightedSelection<DirectorCard> cards = ClassicStageInfo.instance.monsterSelection;

        for (int i = 0; i < cards.Count; i++) {
            WeightedSelection<DirectorCard>.ChoiceInfo choice = cards.GetChoice(i);
            float chance = choice.weight / cards.GetTotalWeight();
            Debug.Log($"{choice.value.spawnCard.name}: costs {choice.value.cost}, chance {chance:P0}");
        }
    }

    [ConCommand(commandName = "goto_teleporter", helpText = "Drops you onto this stage's teleporter.")]
    static void GoToTeleporter(ConCommandArgs args) {
        CharacterBody body = args.GetSenderBody();

        if (!TeleporterInteraction.instance)
            throw new ConCommandException("This stage has no teleporter.");

        Vector3 aboveTeleporter = TeleporterInteraction.instance.transform.position + Vector3.up * 5f;
        TeleportHelper.TeleportBody(body, aboveTeleporter, forceOutOfVehicle: true);
    }
}
#endif
