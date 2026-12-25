using System.Collections;
using System.Linq;
using RoR2;
using ThreeEyedGames;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Networking;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.SceneManagement;

namespace EclipseExtendedContinued;

class AbandonedBazaar : EclipseLevel {
    MusicTrackDef music;
    PostProcessProfile gloom;
    Material dirt;
    GameObject redFlame;

    public override string Description =>
        "The Bazaar Between Time is <style=cIsHealth>abandoned</style>";

    public override void Hook() {
        music = Addressables.LoadAssetAsync<MusicTrackDef>("RoR2/Base/Common/MusicTrackDefs/muSong08.asset").WaitForCompletion();
        gloom = Addressables.LoadAssetAsync<PostProcessProfile>("RoR2/Base/title/PostProcessing/ppSceneArenaCleared.asset").WaitForCompletion();
        dirt = Addressables.LoadAssetAsync<Material>("RoR2/Base/bazaar/matBazaarDirtDecal.mat").WaitForCompletion();
        redFlame = Addressables.LoadAssetAsync<GameObject>("RoR2/Junk/Teleporter/TeleporterBeaconEffect.prefab").WaitForCompletion();

        On.RoR2.BazaarController.OnStartServer += BazaarController_OnStartServer;
        On.RoR2.PurchaseInteraction.Start += PurchaseInteraction_Start;
        On.RoR2.ShopTerminalBehavior.UpdatePickupDisplayAndAnimations += ShopTerminalBehavior_UpdatePickupDisplayAndAnimations;
        On.RoR2.EffectManager.SpawnEffect_GameObject_EffectData_bool += EffectManager_SpawnEffect;
        SceneManager.activeSceneChanged += ChangeMood;
    }

    void BazaarController_OnStartServer(On.RoR2.BazaarController.orig_OnStartServer orig, BazaarController self) {
        orig(self);

        if (!IsActive)
            return;

        Transform store = GameObject.Find("HOLDER: Store").transform;
        Transform newtTrigger = store.Find("HOLDER: Store Platforms/ShopkeeperPosition/SpawnShopkeeperTrigger");
        Transform frozenArtificer = store.Find("HOLDER: Store Platforms/LockedMage");

        newtTrigger.gameObject.SetActive(false);
        NetworkServer.Destroy(frozenArtificer.gameObject);
    }

    void PurchaseInteraction_Start(On.RoR2.PurchaseInteraction.orig_Start orig, PurchaseInteraction self) {
        orig(self);

        if (!IsActive || !BazaarController.instance || !NetworkServer.active)
            return;

        if (self.displayNameToken == "LUNAR_TERMINAL_NAME" || self.displayNameToken == "LUNAR_REROLL_NAME")
            NetworkServer.Destroy(self.gameObject);

        if (IsCauldron(self) || self.GetComponent<SeerStationController>())
            self.StartCoroutine(TryBreak(self));
    }

    static bool IsCauldron(PurchaseInteraction station) => station.displayNameToken == "BAZAAR_CAULDRON_NAME" || station.displayNameToken == "BAZAAR_BETTERCAULDRON_NAME";

    static IEnumerator TryBreak(PurchaseInteraction station) {
        yield return new WaitForSeconds(1f);

        bool isSeer = station.TryGetComponent(out SeerStationController seer);
        if (isSeer && seer.ReturnTargetSceneDefIndex() == -1)
            yield break;

        if (BazaarController.instance.rng.nextNormalizedFloat >= 0.5f)
            yield break;

        station.SetAvailable(false);

        if (isSeer)
            seer.SetTargetSceneDefIndex(-1);

        if (station.TryGetComponent(out ShopTerminalBehavior cauldron))
            cauldron.SetNoPickup();
    }

    void ShopTerminalBehavior_UpdatePickupDisplayAndAnimations(On.RoR2.ShopTerminalBehavior.orig_UpdatePickupDisplayAndAnimations orig, ShopTerminalBehavior self) {
        orig(self);

        if (!IsActive || !BazaarController.instance)
            return;

        if (!self.TryGetComponent(out PurchaseInteraction station) || !IsCauldron(station))
            return;

        if (station.available || !self.CurrentPickup().Equals(UniquePickup.none))
            return;

        foreach (Transform part in self.GetComponentsInChildren<Transform>()) {
            if (part.name.EndsWith("Effect"))
                part.gameObject.SetActive(false);
        }

        foreach (Decal decal in Object.FindObjectsOfType<Decal>()) {
            if (!decal.name.StartsWith("CauldronSplash"))
                continue;

            if (Vector3.Distance(decal.transform.position, self.transform.position) < 3f)
                decal.Material = dirt;
        }
    }

    void EffectManager_SpawnEffect(On.RoR2.EffectManager.orig_SpawnEffect_GameObject_EffectData_bool orig, GameObject effectPrefab, EffectData effectData, bool transmit) {
        if (IsActive && BazaarController.instance && effectPrefab == redFlame)
            return;

        orig(effectPrefab, effectData, transmit);
    }

    void ChangeMood(Scene oldScene, Scene newScene) {
        if (!IsActive)
            return;

        if (newScene.name != "bazaar")
            return;

        AddMusicAndGloom();

        Transform lights = GameObject.Find("HOLDER: Store/HOLDER: Lights").transform;

        FlickerLight baseLight = lights.Find("Base Light").GetComponent<FlickerLight>();
        baseLight.light.intensity *= 0.6f;
        baseLight.sinWaves[0].amplitude = 1f;

        Transform[] lanterns = lights.Cast<Transform>().Where(x => x.name.StartsWith("Bazaar_HangingLight")).ToArray();

        for (int i = 1; i < lanterns.Length; i += 2) {
            Transform lantern = lanterns[i].Find("HangingLightMesh");
            lantern.Find("Point Light").gameObject.SetActive(false);
            lantern.GetComponent<Renderer>().material.SetFloat("_FlowEmissionStrength", 0f);
        }

        foreach (GameObject root in newScene.GetRootGameObjects()) {
            foreach (Light light in root.GetComponentsInChildren<Light>(includeInactive: true)) {
                Transform lamp = light.transform.parent;
                if (!lamp || !lamp.name.StartsWith("Bazaar_Light"))
                    continue;

                light.gameObject.SetActive(false);
                lamp.Find("FireLODLevel/BlueFire").gameObject.SetActive(false);
            }
        }
    }

    void AddMusicAndGloom() {
        GameObject mood = new GameObject("AbandonedBazaarMood") { layer = LayerIndex.postProcess.intVal };
        mood.SetActive(false);

        MusicTrackOverride musicOverride = mood.AddComponent<MusicTrackOverride>();
        musicOverride.track = music;
        musicOverride.priority = 9999;

        PostProcessVolume volume = mood.AddComponent<PostProcessVolume>();
        volume.sharedProfile = gloom;
        volume.isGlobal = true;
        volume.priority = 2f;

        mood.SetActive(true);
    }
}
