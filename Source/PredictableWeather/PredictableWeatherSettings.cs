using Verse;

namespace PredictableWeather;

/// <summary>
///     Definition of the settings for the mod
/// </summary>
internal class PredictableWeatherSettings : ModSettings
{
    public int forecastDays = 7;
    public float forecastWindowHeight = -1f;
    public bool forecastWindowOpen = true;
    public float forecastWindowWidth = -1f;
    public float forecastWindowX = -1f;
    public float forecastWindowY = -1f;

    public override void ExposeData()
    {
        base.ExposeData();
        Scribe_Values.Look(ref forecastDays, "forecastDays", 7);
        Scribe_Values.Look(ref forecastWindowOpen, "forecastWindowOpen", true);
        Scribe_Values.Look(ref forecastWindowX, "forecastWindowX", -1f);
        Scribe_Values.Look(ref forecastWindowWidth, "forecastWindowWidth", -1f);
        Scribe_Values.Look(ref forecastWindowY, "forecastWindowY", -1f);
        Scribe_Values.Look(ref forecastWindowHeight, "forecastWindowHeight", -1f);
    }
}