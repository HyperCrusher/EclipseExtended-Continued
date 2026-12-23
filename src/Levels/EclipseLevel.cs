using System.IO;
using RoR2;
using UnityEngine;

namespace EclipseExtendedContinued;

abstract class EclipseLevel {
    public int Number;

    public abstract string Description { get; }

    public DifficultyIndex Index => EclipseRun.GetEclipseDifficultyIndex(Number);
    public string NameToken => $"ECLIPSE_{Number}_NAME";
    public string DescriptionToken => $"ECLIPSE_{Number}_DESCRIPTION";

    public Sprite LoadIcon() {
        using Stream file = typeof(EclipseLevel).Assembly.GetManifestResourceStream($"e{Number}.png");
        using MemoryStream png = new MemoryStream();
        file.CopyTo(png);

        Texture2D texture = new Texture2D(2, 2);
        texture.LoadImage(png.ToArray());

        return Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f));
    }
}
