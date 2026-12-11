using Mlie;
using UnityEngine;
using Verse;

namespace PredictableWeather;

[StaticConstructorOnStartup]
internal class PredictableWeatherMod : Mod
{
    /// <summary>
    ///     The instance of the settings to be read by the mod
    /// </summary>
    public static PredictableWeatherMod instance;

    private static string currentVersion;

    /// <summary>
    ///     Constructor
    /// </summary>
    /// <param name="content"></param>
    public PredictableWeatherMod(ModContentPack content) : base(content)
    {
        instance = this;
        Settings = GetSettings<PredictableWeatherSettings>();
        currentVersion = VersionFromManifest.GetVersionFromModMetaData(content.ModMetaData);
    }

    /// <summary>
    ///     The instance-settings for the mod
    /// </summary>
    internal PredictableWeatherSettings Settings { get; }

    /// <summary>
    ///     The title for the mod-settings
    /// </summary>
    /// <returns></returns>
    public override string SettingsCategory()
    {
        return "Predictable Weather";
    }

    /// <summary>
    ///     The settings-window
    ///     For more info: https://rimworldwiki.com/wiki/Modding_Tutorials/ModSettings
    /// </summary>
    /// <param name="inRect"></param>
    public override void DoSettingsWindowContents(Rect inRect)
    {
        var listing_Standard = new Listing_Standard();
        listing_Standard.Begin(inRect);

        Settings.forecastDays = (int)listing_Standard.SliderLabeled(
            "PrWh.MaxForecastDays".Translate(Settings.forecastDays),
            Settings.forecastDays, 1f, 30f);
        listing_Standard.Label("PrWh.ResearchHorizon".Translate());

        // Reset window position
        if (listing_Standard.ButtonText("Reset forecast window position", widthPct: 0.5f))
        {
            Settings.forecastWindowX = -1f;
            Settings.forecastWindowY = -1f;
            WriteSettings();
        }

        if (currentVersion != null)
        {
            listing_Standard.Gap();
            GUI.contentColor = Color.gray;
            listing_Standard.Label("PrWh.CurrentModVersion".Translate(currentVersion));
            GUI.contentColor = Color.white;
        }

        listing_Standard.End();
    }
}