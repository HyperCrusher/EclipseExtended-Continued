using System;
using BepInEx;
using R2API;
using R2API.ContentManagement;
using RoR2;

namespace EclipseExtendedContinued;

[BepInPlugin(Guid, Name, Version)]
[BepInDependency(DifficultyAPI.PluginGUID)]
[BepInDependency(LanguageAPI.PluginGUID)]
[BepInDependency(PrefabAPI.PluginGUID)]
[BepInDependency(R2APIContentManager.PluginGUID)]
[BepInDependency(RecalculateStatsAPI.PluginGUID)]
[BepInIncompatibility("com.groovesalad.EclipseExtended")]
public class Plugin : BaseUnityPlugin {
    const string Guid = "EclipseExtendedContinued";
    const string Name = "EclipseExtendedContinued";
    const string Version = "0.1.0";

    void Awake() {
        EclipseLevel[] levels = {
            new ExtraBossWave { Number = 9 },
            new EarlyElites { Number = 10 },
            new MoreBosses { Number = 11 },
            new Blindness { Number = 12 },
            new DamageFalloff { Number = 13 },
            new FastElites { Number = 14 },
            new EmptyChests { Number = 15 },
            new PermanentDamage { Number = 16 },
        };

        try {
            foreach (EclipseLevel level in levels) {
                level.LoadIcons();
                level.Hook();
            }

            Unlocks.Hook();
            Menu.Hook(levels);
            Difficulties.Add(levels);
        } catch (Exception error) {
            Logger.LogError($"Mod disabled. If the game just updated, that is probably why.\n{error}");
            return;
        }

        Logger.LogInfo($"Eclipse now goes up to {EclipseRun.maxEclipseLevel}");
    }
}
