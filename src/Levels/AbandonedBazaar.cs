using System.Linq;
using RoR2;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Networking;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.SceneManagement;

namespace EclipseExtendedContinued;

class AbandonedBazaar : EclipseLevel {
    MusicTrackDef music;
    PostProcessProfile gloom;

    public override string Description =>
        "The Bazaar Between Time is <style=cIsHealth>abandoned</style>";

    public override void Hook() {
        music = Addressables.LoadAssetAsync<MusicTrackDef>("RoR2/Base/Common/MusicTrackDefs/muSong08.asset").WaitForCompletion();
        gloom = Addressables.LoadAssetAsync<PostProcessProfile>("RoR2/Base/title/PostProcessing/ppSceneArenaCleared.asset").WaitForCompletion();

        On.RoR2.BazaarController.OnStartServer += BazaarController_OnStartServer;
        SceneManager.activeSceneChanged += ChangeMood;
    }

    void BazaarController_OnStartServer(On.RoR2.BazaarController.orig_OnStartServer orig, BazaarController self) {
        orig(self);

        if (!IsActive)
            return;

        Transform store = GameObject.Find("HOLDER: Store").transform;
        Transform newtTrigger = store.Find("HOLDER: Store Platforms/ShopkeeperPosition/SpawnShopkeeperTrigger");
        Transform frozenArtificer = store.Find("HOLDER: Store Platforms/LockedMage");
        Transform lunarShop = store.Find("LunarShop");

        newtTrigger.gameObject.SetActive(false);
        NetworkServer.Destroy(frozenArtificer.gameObject);

        foreach (PurchaseInteraction itemOrRecycler in lunarShop.GetComponentsInChildren<PurchaseInteraction>(includeInactive: true))
            NetworkServer.Destroy(itemOrRecycler.gameObject);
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
