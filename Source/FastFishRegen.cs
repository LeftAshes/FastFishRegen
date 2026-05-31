using HarmonyLib;
using RimWorld;
using Verse;
using UnityEngine;

namespace FastFishRegen
{
    // 1. 모드 초기화 및 하모니 패치 로드
    public class FastFishRegen : Mod
    {
        public static FastFishSettings settings;

        public FastFishRegen(ModContentPack content) : base(content)
        {
            settings = GetSettings<FastFishSettings>();
            var harmony = new Harmony("DoTan.FastFishRegen");
            harmony.PatchAll();
        }

        public override string SettingsCategory() => "Fast Fish Regen";

        // 설정 창 UI 구성
        public override void DoSettingsWindowContents(Rect inRect)
        {
            Listing_Standard listing = new Listing_Standard();
            listing.Begin(inRect);

            // 1. 현재 값 표시 라벨
            string labelText = (settings.regenFactor <= 0.025f)
                ? "Fish Regeneration Speed: Vanilla (0.025)"
                : $"Fish Regeneration Speed: {settings.regenFactor:0.000}";
            listing.Label(labelText);

            // 2. 슬라이더 (반올림 처리를 통해 0.001 단위로 매끄럽게 조절)
            float rawValue = listing.Slider(settings.regenFactor, 0.025f, 2.0f);
            settings.regenFactor = (float)System.Math.Round(rawValue, 3);

            // 3. 초기화 버튼
            if (listing.ButtonText("Reset to Default (0.4)"))
            {
                settings.regenFactor = 0.4f;
            }

            listing.Gap(10f);
            listing.Label("Note: Vanilla default is 0.025. Recommended default is 0.4.");

            listing.End();
            settings.Write();
        }
    }

    // 2. 설정 저장/불러오기 클래스
    public class FastFishSettings : ModSettings
    {
        public float regenFactor = 0.4f; // 초기값 0.4f

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref regenFactor, "regenFactor", 0.4f); // 로드 시 기본값 0.4f
        }
    }

    // 3. 패치 (하모니)
    [HarmonyPatch(typeof(GameConditionManager), nameof(GameConditionManager.FishPopulationOffsetFactorPerDay))]
    public static class Patch_FishPopulationOffsetFactorPerDay
    {
        [HarmonyPostfix]
        public static void Postfix(ref float __result, GameCondition culprit)
        {
            // 원본 조건이 없거나 결과값이 음수일 때 제외
            if (culprit != null || __result < 0f)
            {
                return;
            }

            // 설정값이 있으면 사용하고, 없으면 기본값 0.4f 사용
            __result = FastFishRegen.settings != null ? FastFishRegen.settings.regenFactor : 0.4f;
        }
    }
}