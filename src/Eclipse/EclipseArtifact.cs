using R2API;
using RoR2;

namespace EclipseExtendedContinued;

static class EclipseArtifact {
    const string DescriptionToken = "ECLIPSE_ARTIFACT_DESCRIPTION";

    static ArtifactDef artifact;

    public static bool IsEnabled =>
        artifact && RunArtifactManager.instance && RunArtifactManager.instance.IsArtifactEnabled(artifact);

    public static void Find() {
        artifact = ArtifactCatalog.FindArtifactDef("ARTIFACT_ZETECLIFACT");
        if (artifact)
            artifact.descriptionToken = DescriptionToken;
    }

    public static void AddText(string description, string language) {
        string levelList = description.Substring(description.IndexOf("<style=cSub>"));
        LanguageAPI.Add(DescriptionToken, $"Enables all Eclipse modifiers.{levelList}", language);
    }
}
