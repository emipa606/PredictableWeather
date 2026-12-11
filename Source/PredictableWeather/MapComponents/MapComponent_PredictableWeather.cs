using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace PredictableWeather;

public class MapComponent_PredictableWeather : MapComponent
{
    private List<ForecastEntry> forecastQueue = [];

    public MapComponent_PredictableWeather(Map map) : base(map)
    {
    }

    public override void ExposeData()
    {
        base.ExposeData();
        Scribe_Collections.Look(ref forecastQueue, "PredictableWeather_forecastQueue", LookMode.Deep);

        if (Scribe.mode != LoadSaveMode.PostLoadInit)
        {
            return;
        }

        forecastQueue ??= [];
    }

    /// <summary>
    ///     Returns and consumes the next forecast entry. Returns null if none available.
    /// </summary>
    public ForecastEntry GetNextForecastEntry()
    {
        forecastQueue ??= [];

        if (!forecastQueue.Any())
        {
            EnsureForecastLength();
        }

        if (!forecastQueue.Any())
        {
            return null;
        }

        var next = forecastQueue[0];
        forecastQueue.RemoveAt(0);

        var totalDays = forecastQueue.Sum(e => (double)e.durationTicks) / GenDate.TicksPerDay;
        if (totalDays < PredictableWeatherMod.instance.Settings.forecastDays)
        {
            EnsureForecastLength();
        }

        return next;
    }

    /// <summary>
    ///     Ensure the forecast covers at least the configured number of days.
    ///     Each ForecastEntry provides durationTicks; generate until totalDays >= configured days.
    /// </summary>
    public void EnsureForecastLength()
    {
        var totalDays = 0.0;
        if (forecastQueue is { Count: > 0 })
        {
            totalDays = forecastQueue.Sum(e => (double)e.durationTicks / GenDate.TicksPerDay);
        }

        var safety = 0;
        while (totalDays < PredictableWeatherMod.instance.Settings.forecastDays && safety < 200)
        {
            var entry = ForecastGenerator.GenerateForecastForMap(map);
            forecastQueue?.Add(entry);
            totalDays += (double)entry.durationTicks / GenDate.TicksPerDay;
            safety++;
        }
    }

    /// <summary>
    ///     Clear and regenerate forecasts immediately.
    /// </summary>
    public void RegenerateAll()
    {
        forecastQueue.Clear();
        EnsureForecastLength();
    }

    // Expose entries for UI
    public List<ForecastEntry> GetForecastEntries()
    {
        forecastQueue ??= [];
        EnsureForecastLength();

        return forecastQueue;
    }

    // Peek next forecast entry without consuming it. Generates on demand if empty.
    public ForecastEntry PeekNextForecastEntry()
    {
        forecastQueue ??= [];

        if (!forecastQueue.Any())
        {
            EnsureForecastLength();
        }

        return !forecastQueue.Any() ? null : forecastQueue[0];
    }
}