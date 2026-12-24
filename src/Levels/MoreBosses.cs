using System.Collections.Generic;
using RoR2;
using UnityEngine;

namespace EclipseExtendedContinued;

class MoreBosses : EclipseLevel {
    readonly Dictionary<SpawnCard, CharacterSpawnCard> cheapSpawns = new Dictionary<SpawnCard, CharacterSpawnCard>();

    public override string Description =>
        "Natural Boss Encounters: <style=cIsHealth>+200%</style>";

    public override void Hook() {
        On.RoR2.DirectorCardCategorySelection.GenerateDirectorCardWeightedSelection += AddCheapBosses;
    }

    WeightedSelection<DirectorCard> AddCheapBosses(
        On.RoR2.DirectorCardCategorySelection.orig_GenerateDirectorCardWeightedSelection orig,
        DirectorCardCategorySelection self) {
        WeightedSelection<DirectorCard> cards = orig(self);

        if (!IsActive)
            return cards;

        int count = cards.Count;

        for (int i = 0; i < count; i++) {
            WeightedSelection<DirectorCard>.ChoiceInfo choice = cards.GetChoice(i);

            if (!IsBoss(choice.value.spawnCard))
                continue;

            cards.AddChoice(MakeCheap(choice.value), choice.weight);

            // the teleporter picks its boss from these, so don't remove them
            cards.ModifyChoiceWeight(i, choice.weight * 0.0001f);
        }

        return cards;
    }

    static bool IsBoss(SpawnCard spawn) {
        if (spawn is not CharacterSpawnCard)
            return false;

        GameObject body = spawn.prefab.GetComponent<CharacterMaster>().bodyPrefab;
        return body.GetComponent<CharacterBody>().isChampion;
    }

    DirectorCard MakeCheap(DirectorCard card) {
        if (!cheapSpawns.TryGetValue(card.spawnCard, out CharacterSpawnCard cheapSpawn)) {
            cheapSpawn = (CharacterSpawnCard)Object.Instantiate(card.spawnCard);
            cheapSpawn.name = $"{card.spawnCard.name}Cheap";
            cheapSpawn.directorCreditCost /= 3;
            cheapSpawn.forbiddenAsBoss = true;
            cheapSpawns[card.spawnCard] = cheapSpawn;
        }

        return new DirectorCard {
            spawnCard = cheapSpawn,
            selectionWeight = card.selectionWeight,
            spawnDistance = card.spawnDistance,
            preventOverhead = card.preventOverhead,
            minimumStageCompletions = card.minimumStageCompletions,
            requiredUnlockableDef = card.requiredUnlockableDef,
            forbiddenUnlockableDef = card.forbiddenUnlockableDef,
            isExclusivelyElite = card.isExclusivelyElite,
            eliteDef = card.eliteDef,
        };
    }
}
