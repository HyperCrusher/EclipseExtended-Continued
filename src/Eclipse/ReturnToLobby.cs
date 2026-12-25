using RoR2;
using UnityEngine.Networking;

namespace EclipseExtendedContinued;

static class ReturnToLobby {
    public static void Hook() {
        On.RoR2.EclipseRun.HandlePostRunDestination += LoadLobby;
    }

    static void LoadLobby(On.RoR2.EclipseRun.orig_HandlePostRunDestination orig, EclipseRun self) {
        if (!RoR2Application.isInMultiPlayer) {
            orig(self);
            return;
        }

        if (NetworkServer.active)
            NetworkManager.singleton.ServerChangeScene("lobby");
    }
}
