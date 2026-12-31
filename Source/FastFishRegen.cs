using HarmonyLib;
using RimWorld;
using Verse;
using UnityEngine;

namespace FastFishRegen;

public class FastFishRegen : Mod
{
    public static FastFishSettings settings;

    public FastFishRegen(ModContentPack content) : base(content)
    {
        settings = GetSettings<FastFishSettings>();
        new Harmony("DoTan.FastFishRegen").PatchAll(typeof(FastFishRegen).Assembly);
    }

    public override string SettingsCategory() => "Fast Fish Regen";

    public override void DoSettingsWindowContents(Rect inRect)
    {
        var listing = new Listing_Standard();
        listing.Begin(inRect);
        listing.Label("DoTan_FFR_Speed".Translate(settings.Multiplier.ToString("0.##")));
        float raw = listing.Slider(settings.regenFactor, FastFishSettings.Vanilla, FastFishSettings.Maximum);
        settings.regenFactor = (float)System.Math.Round(raw, 3);
        listing.Gap(10f);
        if (listing.ButtonText("DoTan_FFR_Vanilla".Translate()))
            settings.regenFactor = FastFishSettings.Vanilla;
        if (listing.ButtonText("DoTan_FFR_Default".Translate()))
            settings.regenFactor = FastFishSettings.Default;
        listing.Gap(10f);
        listing.Label("DoTan_FFR_Help".Translate());
        listing.End();
    }
}

public class FastFishSettings : ModSettings
{
    public const float Vanilla = 0.025f, Default = 0.4f, Maximum = 2f;
    // Preserve the original setting key and units across upgrades.
    public float regenFactor = Default;
    public float Multiplier => regenFactor / Vanilla;

    public override void ExposeData()
    {
        base.ExposeData();
        Scribe_Values.Look(ref regenFactor, "regenFactor", Default);
        regenFactor = float.IsFinite(regenFactor)
            ? System.Math.Clamp(regenFactor, Vanilla, Maximum) : Default;
    }
}

[HarmonyPatch(typeof(GameConditionManager), nameof(GameConditionManager.FishPopulationOffsetFactorPerDay))]
public static class Patch_FishPopulationOffsetFactorPerDay
{
    [HarmonyPostfix, HarmonyPriority(Priority.Last)]
    public static void Postfix(ref float __result, GameCondition culprit)
    {
        if (culprit != null || __result <= 0f)
            return;

        __result *= FastFishRegen.settings?.Multiplier ?? (FastFishSettings.Default / FastFishSettings.Vanilla);
    }
}
