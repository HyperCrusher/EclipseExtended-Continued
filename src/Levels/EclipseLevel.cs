using System.IO;
using RoR2;
using UnityEngine;

namespace EclipseExtendedContinued;

abstract class EclipseLevel {
    public int Number;
    public Sprite Icon;
    public Sprite GoldIcon;
    public Sprite DarkIcon;

    public abstract string Description { get; }
    public virtual string Quote => "";

    public bool IsActive => Run.instance && (Run.instance.selectedDifficulty >= Index || EclipseArtifact.IsEnabled);
    public DifficultyIndex Index => EclipseRun.GetEclipseDifficultyIndex(Number);
    public string NameToken => $"GROOVYECLIPSE_{Number}_NAME"; // Inferno looks for this prefix
    public string DescriptionToken => $"ECLIPSE_{Number}_DESCRIPTION";

    public virtual void Hook() {
    }

    public void LoadIcons() {
        Icon = LoadIcon($"e{Number}.png");
        GoldIcon = LoadIcon($"e{Number}gold.png");
        DarkIcon = LoadIcon($"e{Number}dark.png");
    }

    static Sprite LoadIcon(string name) {
        using Stream file = typeof(EclipseLevel).Assembly.GetManifestResourceStream(name);
        using MemoryStream png = new MemoryStream();
        file.CopyTo(png);

        Texture2D texture = new Texture2D(2, 2);
        texture.LoadImage(png.ToArray());

        return Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f));
    }
}
