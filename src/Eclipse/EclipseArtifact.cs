using R2API;
using RoR2;

namespace EclipseExtendedContinued;

static class EclipseArtifact {
    const string DescriptionToken = "ECLIPSE_ARTIFACT_DESCRIPTION";

    static ArtifactDef artifact;

    public static bool IsEnabled =>
        artifact && RunArtifactManager.instance && RunArtifactManager.instance.IsArtifactEnabled(artifact);

    public static void Find(string lastLevelDescription) {
        artifact = ArtifactCatalog.FindArtifactDef("ARTIFACT_ZETECLIFACT");
        if (!artifact)
            return;

        string levelList = lastLevelDescription.Substring(lastLevelDescription.IndexOf("<style=cSub>"));

        LanguageAPI.Add(DescriptionToken, $"Enables all Eclipse modifiers.{levelList}");
        artifact.descriptionToken = DescriptionToken;
    }
}
