using System.Collections;
using RoR2;
using UnityEngine;
using UnityEngine.Networking;

namespace EclipseExtendedContinued;

class ExtraBossWave : EclipseLevel {
    CombatSquad waitingSquad;

    public override string Description =>
        "Teleporter Boss Waves: <style=cIsHealth>+1</style>";

    public override void Hook() {
        On.RoR2.TeleporterInteraction.ChargingState.OnEnter += ChargingState_OnEnter;
        On.RoR2.TeleporterInteraction.UpdateMonstersClear += TeleporterInteraction_UpdateMonstersClear;
        On.RoR2.CombatSquad.TriggerDefeat += CombatSquad_TriggerDefeat;
        On.RoR2.CombatSquad.FixedUpdate += CombatSquad_FixedUpdate;
        On.RoR2.BossGroup.OnMemberDiscovered += BossGroup_OnMemberDiscovered;
    }

    void ChargingState_OnEnter(On.RoR2.TeleporterInteraction.ChargingState.orig_OnEnter orig, TeleporterInteraction.ChargingState self) {
        orig(self);

        if (!IsActive || !NetworkServer.active)
            return;

        TeleporterInteraction teleporter = self.teleporterInteraction;
        if (teleporter.bossDirector)
            teleporter.StartCoroutine(RunSecondWave(teleporter));
    }

    IEnumerator RunSecondWave(TeleporterInteraction teleporter) {
        CombatSquad bosses = teleporter.bossGroup.combatSquad;
        waitingSquad = bosses;

        yield return new WaitUntil(() => teleporter.chargeFraction >= 0.5f);
        SpawnBosses(teleporter);

        yield return new WaitForSeconds(1f);
        waitingSquad = null;
        bosses.TriggerDefeatIfEmptyServer();
    }

    static void SpawnBosses(TeleporterInteraction teleporter) {
        CombatDirector director = teleporter.bossDirector;
        float creditsPerStack = Mathf.Max(director.overrideCost, 600f * Mathf.Sqrt(Run.instance.compensatedDifficultyCoefficient));

        director.enabled = true;
        director.hasStartedWave = false;
        director.monsterCredit += creditsPerStack * (1 + teleporter.shrineBonusStacks + teleporter.hexBonusStacks);
        director.currentSpawnTarget = teleporter.gameObject;
        director.SetNextSpawnAsBoss();
    }

    void TeleporterInteraction_UpdateMonstersClear(On.RoR2.TeleporterInteraction.orig_UpdateMonstersClear orig, TeleporterInteraction self) {
        orig(self);

        if (self.bossGroup.combatSquad == waitingSquad)
            self.monstersCleared = false;
    }

    void CombatSquad_TriggerDefeat(On.RoR2.CombatSquad.orig_TriggerDefeat orig, CombatSquad self) {
        if (self != waitingSquad)
            orig(self);
    }

    void CombatSquad_FixedUpdate(On.RoR2.CombatSquad.orig_FixedUpdate orig, CombatSquad self) {
        if (self == waitingSquad && self.memberCount == 0)
            return;

        orig(self);
    }

    void BossGroup_OnMemberDiscovered(On.RoR2.BossGroup.orig_OnMemberDiscovered orig, BossGroup self, CharacterMaster memberMaster) {
        TeleporterInteraction teleporter = TeleporterInteraction.instance;

        if (IsActive && !self.enabled && teleporter && teleporter.bossGroup == self) {
            self.bossMemoryCount = 0;
            self.ResetBossBar();
        }

        orig(self, memberMaster);
    }
}
