using BepInEx;

namespace EclipseExtendedContinued;

[BepInPlugin(Guid, Name, Version)]
[BepInIncompatibility("com.groovesalad.EclipseExtended")]
public class Plugin : BaseUnityPlugin {
    const string Guid = "EclipseExtendedContinued";
    const string Name = "EclipseExtendedContinued";
    const string Version = "0.1.0";

    void Awake() {
        Logger.LogInfo($"{Name} {Version} loaded");
    }
}
