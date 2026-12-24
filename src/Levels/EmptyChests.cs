using R2API;
using RoR2;
using RoR2.Audio;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace EclipseExtendedContinued;

class EmptyChests : EclipseLevel {
    GameObject smoke;
    NetworkSoundEventDef emptySound;
    float emptyChance;

    public override string Description =>
        "Chests are <style=cIsHealth>increasingly empty</style>";

    public override void Hook() {
        Stage.onServerStageBegin += UpdateEmptyChance;
        On.RoR2.ChestBehavior.ItemDrop += LeaveSomeEmpty;

        GameObject smokescreen = Addressables.LoadAssetAsync<GameObject>("RoR2/Junk/Bandit/SmokescreenEffect.prefab").WaitForCompletion();

        smoke = smokescreen.InstantiateClone("EmptyChestSmoke", registerNetwork: false);
        smoke.GetComponent<VFXAttributes>().vfxPriority = VFXAttributes.VFXPriority.Always;
        Object.DestroyImmediate(smoke.transform.Find("SlamDown").gameObject);

        ContentAddition.AddEffect(smoke);

        emptySound = ScriptableObject.CreateInstance<NetworkSoundEventDef>();
        emptySound.name = "EmptyChestSound";
        emptySound.eventName = "Play_UI_insufficient_funds";

        ContentAddition.AddNetworkSoundEventDef(emptySound);
    }

    void UpdateEmptyChance(Stage stage) {
        emptyChance = ChanceAt(Run.instance.difficultyCoefficient);

        if (IsActive)
            Debug.Log($"Chests on this stage have a {emptyChance:P1} chance to be empty");
    }

    static float ChanceAt(float difficulty) => Mathf.Min(0.025f * Mathf.Pow(difficulty, 0.75f), 0.45f);

    void LeaveSomeEmpty(On.RoR2.ChestBehavior.orig_ItemDrop orig, ChestBehavior self) {
        if (!IsActive) {
            orig(self);
            return;
        }

        if (self.rng.nextNormalizedFloat >= emptyChance) {
            orig(self);
            return;
        }

        Vector3 dropDirection = Vector3.up * self.dropUpVelocityStrength + self.dropTransform.forward * self.dropForwardVelocityStrength;

        EffectData puff = new EffectData {
            origin = self.dropTransform.position + Vector3.up * 1.5f,
            rotation = Quaternion.LookRotation(dropDirection)
        };

        EffectManager.SpawnEffect(smoke, puff, transmit: true);
        EntitySoundManager.EmitSoundServer(emptySound.index, self.gameObject);
    }
}
