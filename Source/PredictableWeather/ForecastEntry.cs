using Verse;

namespace PredictableWeather;

public class ForecastEntry : IExposable
{
    /// <summary>
    ///     Duration in ticks for this forecast entry
    /// </summary>
    public int durationTicks;

    public WeatherDef weather;

    public ForecastEntry()
    {
    }

    public ForecastEntry(WeatherDef weather, int durationTicks)
    {
        this.weather = weather;
        this.durationTicks = durationTicks;
    }

    public void ExposeData()
    {
        Scribe_Defs.Look(ref weather, "weather");
        Scribe_Values.Look(ref durationTicks, "durationTicks");
    }
}