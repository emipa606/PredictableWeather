using System.Linq;
using RimWorld;
using Verse;

namespace PredictableWeather;

internal static class ForecastGenerator
{
    public static ForecastEntry GenerateForecastForMap(Map map)
    {
        // Be defensive: during save/load the map's Tile or world may not be available yet.
        try
        {
            if (map == null || Find.World == null || map.Tile < 0 || map.Tile >= Find.WorldGrid.TilesCount)
            {
                return new ForecastEntry(WeatherDefOf.Clear, GenDate.TicksPerDay);
            }

            // Safe to use the game's chooser via reflection now
            PredictableWeather.CallOriginal = true;
            var chosen = (WeatherDef)PredictableWeather.ChooseNextWeatherMethodInfo.Invoke(map.weatherDecider, null);
            PredictableWeather.CallOriginal = false;

            var duration = chosen?.durationRange.RandomInRange ?? GenDate.TicksPerDay;
            return new ForecastEntry(chosen, duration);
        }
        catch
        {
            // Fallback: pick a weather that fits current outdoor temp if possible, else Clear
            try
            {
                var temp = 0f;
                try
                {
                    temp = map.mapTemperature.OutdoorTemp;
                }
                catch
                {
                    return new ForecastEntry(WeatherDefOf.Clear, GenDate.TicksPerDay);
                }

                var list = DefDatabase<WeatherDef>.AllDefsListForReading.Where(w => w.temperatureRange.Includes(temp))
                    .ToList();
                var chosen = list.Any() ? list.RandomElement() : WeatherDefOf.Clear;
                var duration = chosen?.durationRange.RandomInRange ?? GenDate.TicksPerDay;
                return new ForecastEntry(chosen, duration);
            }
            catch
            {
                return new ForecastEntry(WeatherDefOf.Clear, GenDate.TicksPerDay);
            }
        }
    }
}