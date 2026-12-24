using RoR2;
using RoR2.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EclipseExtendedContinued;

static class Menu {
    static EclipseLevel[] levels;

    public static void Hook(EclipseLevel[] newLevels) {
        levels = newLevels;
        On.RoR2.UI.EclipseRunScreenController.Awake += AddNewLevels;
    }

    static void AddNewLevels(On.RoR2.UI.EclipseRunScreenController.orig_Awake orig, EclipseRunScreenController self) {
        orig(self);

        Transform mainPanel = self.transform.Find("Main Panel");

        LanguageTextMeshController intro = mainPanel
            .Find("GenericMenuButtonPanel/Description")
            .GetComponent<LanguageTextMeshController>();
        intro.token = Language.GetString(intro.token).Replace(">8", $">{EclipseRun.maxEclipseLevel}");

        RectTransform rightPanel = (RectTransform)mainPanel.Find("RightPanel");
        rightPanel.anchorMin = new Vector2(rightPanel.anchorMin.x, 0f);
        rightPanel.anchorMax = new Vector2(rightPanel.anchorMax.x, 1f);
        rightPanel.anchoredPosition = new Vector2(rightPanel.anchoredPosition.x, 0f);
        rightPanel.sizeDelta = new Vector2(rightPanel.sizeDelta.x, 0f);

        LanguageTextMeshController description = self.eclipseDifficultyDescription;
        description.GetComponent<LayoutElement>().minHeight = 390f;
        description.GetComponent<TMP_Text>().fontSizeMin = 16f;

        Transform medalPanel = rightPanel.Find("MedalPanel");
        medalPanel.GetComponent<VerticalLayoutGroup>().childForceExpandHeight = false;

        Transform newRow = Object.Instantiate(medalPanel.Find("HorizontalLayout"), medalPanel);
        EclipseDifficultyMedalDisplay[] medals = newRow.GetComponentsInChildren<EclipseDifficultyMedalDisplay>();

        for (int i = 0; i < levels.Length; i++) {
            medals[i].eclipseLevel = levels[i].Number;
            medals[i].unearnedSprite = levels[i].DarkIcon;
            medals[i].incompleteSprite = levels[i].Icon;
            medals[i].completeSprite = levels[i].GoldIcon;
            medals[i].Refresh();
        }
    }
}
