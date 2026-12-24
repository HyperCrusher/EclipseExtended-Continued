using RoR2;
using RoR2.Projectile;
using UnityEngine;
using UnityEngine.Networking;

namespace EclipseExtendedContinued;

class DamageFalloff : EclipseLevel {
    float hitStrength = 1f;
    float numberStrength = 1f;

    public override string Description =>
        "Ally Damage Over Range: <style=cIsHealth>-50%</style>";

    public override void Hook() {
        On.RoR2.HealthComponent.TakeDamage += HealthComponent_TakeDamage;
        On.RoR2.DamageDealtMessage.Serialize += DamageDealtMessage_Serialize;
        On.RoR2.DamageDealtMessage.Deserialize += DamageDealtMessage_Deserialize;
        On.RoR2.HealthComponent.HandleDamageDealt += HealthComponent_HandleDamageDealt;
        On.RoR2.DamageColor.FindColor += DamageColor_FindColor;
    }

    void HealthComponent_TakeDamage(On.RoR2.HealthComponent.orig_TakeDamage orig, HealthComponent self, DamageInfo damageInfo) {
        if (!IsActive) {
            orig(self, damageInfo);
            return;
        }

        float previous = hitStrength;
        hitStrength = FindStrength(damageInfo);
        damageInfo.damage *= hitStrength;

        orig(self, damageInfo);
        hitStrength = previous;
    }

    static float FindStrength(DamageInfo damageInfo) {
        if (TeamComponent.GetObjectTeam(damageInfo.attacker) != TeamIndex.Player)
            return 1f;

        if ((damageInfo.damageType.damageType & DamageType.DoT) != 0)
            return 1f;

        GameObject source = damageInfo.inflictor;
        if (!source || source.GetComponent<ProjectileSingleTargetImpact>())
            source = damageInfo.attacker;

        return DamageAtRange(Vector3.Distance(source.transform.position, damageInfo.position));
    }

    static float DamageAtRange(float distance) =>
        Mathf.Lerp(1f, 0.5f, Mathf.InverseLerp(10f, 60f, distance));

    void DamageDealtMessage_Serialize(On.RoR2.DamageDealtMessage.orig_Serialize orig, DamageDealtMessage self, NetworkWriter writer) {
        orig(self, writer);

        if (IsActive)
            writer.Write(hitStrength);
    }

    void DamageDealtMessage_Deserialize(On.RoR2.DamageDealtMessage.orig_Deserialize orig, DamageDealtMessage self, NetworkReader reader) {
        orig(self, reader);

        if (IsActive)
            numberStrength = reader.ReadSingle();
    }

    void HealthComponent_HandleDamageDealt(On.RoR2.HealthComponent.orig_HandleDamageDealt orig, NetworkMessage netMsg) {
        orig(netMsg);
        numberStrength = 1f;
    }

    Color DamageColor_FindColor(On.RoR2.DamageColor.orig_FindColor orig, DamageColorIndex colorIndex) =>
        orig(colorIndex) * numberStrength;
}
