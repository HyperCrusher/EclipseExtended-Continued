using System;
using R2API;
using RoR2;
using UnityEngine;

namespace EclipseExtendedContinued;

static class Difficulties {
    static EclipseLevel levelEight;
    static EclipseLevel[] levels;

    public static void Add(EclipseLevel newLevelEight, EclipseLevel[] newLevels) {
        levelEight = newLevelEight;
        levels = newLevels;

        foreach (EclipseLevel level in levels) {
            if (DifficultyAPI.difficultyDefinitions.ContainsKey(level.Index))
                throw new InvalidOperationException($"Another mod already uses the slot Eclipse {level.Number} needs.");
        }

        Color color = ColorCatalog.GetColor(ColorCatalog.ColorIndex.HardDifficulty);

        foreach (EclipseLevel level in levels) {
            DifficultyDef difficulty = new DifficultyDef(
                3f, level.NameToken, "", level.DescriptionToken, color, "mn", true);
            difficulty.iconSprite = level.Icon;
            difficulty.foundIconSprite = true;

            DifficultyAPI.difficultyDefinitions[level.Index] = difficulty;
        }

        On.RoR2.RuleDef.FromDifficulty += FinishRule;
        EclipseRun.maxEclipseLevel = levels[^1].Number;
    }

    static RuleDef FinishRule(On.RoR2.RuleDef.orig_FromDifficulty orig) {
        RuleDef rule = orig();
        FixOrder(rule);

        foreach (EclipseLevel level in levels) {
            RuleChoiceDef choice = rule.choices.Find(x => x.difficultyIndex == level.Index);

            string name = level.Index.ToString();

            choice.localName = name;
            choice.globalName = $"{rule.globalName}.{name}";
            choice.excludeByDefault = true;
        }

        EclipseArtifact.Find();

        AddText();
        Language.onCurrentLanguageChanged += AddText;

        return rule;
    }

    static void AddText() {
        string language = Language.currentLanguageName;
        string levelEightName = Language.GetString("ECLIPSE_8_NAME");

        string description = Language.GetString("ECLIPSE_7_DESCRIPTION") + DescriptionLine(levelEight);
        LanguageAPI.Add(levelEight.DescriptionToken, description, language);

        foreach (EclipseLevel level in levels) {
            description += DescriptionLine(level);

            LanguageAPI.Add(level.NameToken, levelEightName.Replace("8", level.Number.ToString()), language);
            LanguageAPI.Add(level.DescriptionToken, level.Quote + description, language);
        }

        EclipseArtifact.AddText(description, language);
    }

    static string DescriptionLine(EclipseLevel level) =>
        $"<style=cSub>\n<mspace=0.5em>({level.Number})</mspace> {level.Description}</style>";

    static void FixOrder(RuleDef rule) {
        for (int i = 0; i < rule.choices.Count; i++)
            rule.choices[i].localIndex = i;
    }
}
