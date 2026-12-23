using System;
using R2API;
using RoR2;
using UnityEngine;

namespace EclipseExtendedContinued;

static class Difficulties {
    static EclipseLevel[] levels;

    public static void Add(EclipseLevel[] newLevels) {
        levels = newLevels;

        foreach (EclipseLevel level in levels) {
            if (DifficultyAPI.difficultyDefinitions.ContainsKey(level.Index))
                throw new InvalidOperationException($"Another mod already uses the slot Eclipse {level.Number} needs.");
        }

        Color color = ColorCatalog.GetColor(ColorCatalog.ColorIndex.HardDifficulty);

        foreach (EclipseLevel level in levels) {
            DifficultyDef difficulty = new DifficultyDef(
                3f, level.NameToken, "", level.DescriptionToken, color, "mn", true);
            difficulty.iconSprite = level.LoadIcon();
            difficulty.foundIconSprite = true;

            DifficultyAPI.difficultyDefinitions[level.Index] = difficulty;
            LanguageAPI.Add(level.NameToken, $"Eclipse ({level.Number})");
        }

        On.RoR2.RuleDef.FromDifficulty += FinishRule;
        EclipseRun.maxEclipseLevel = levels[^1].Number;
    }

    static RuleDef FinishRule(On.RoR2.RuleDef.orig_FromDifficulty orig) {
        RuleDef rule = orig();
        string description = Language.GetString("ECLIPSE_8_DESCRIPTION");

        FixOrder(rule);

        foreach (EclipseLevel level in levels) {
            RuleChoiceDef choice = rule.choices.Find(x => x.difficultyIndex == level.Index);

            string name = level.Index.ToString();

            choice.localName = name;
            choice.globalName = $"{rule.globalName}.{name}";
            choice.excludeByDefault = true;

            description += $"<style=cSub>\n<mspace=0.5em>({level.Number})</mspace> {level.Description}</style>";
            LanguageAPI.Add(level.DescriptionToken, description);
        }

        return rule;
    }

    static void FixOrder(RuleDef rule) {
        for (int i = 0; i < rule.choices.Count; i++)
            rule.choices[i].localIndex = i;
    }
}
