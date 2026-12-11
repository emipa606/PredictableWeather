using System;
using System.Linq;
using RimWorld;
using Verse;

namespace PredictableWeather;

[DefOf]
internal static class ForecastResearch
{
    public static ResearchProjectDef PrWh_WeatherPrediction;
    public static ResearchProjectDef PrWh_WeatherForecasting;
    public static ResearchProjectDef PrWh_WeatherCalculations;
    public static ResearchProjectDef PrWh_WeatherSimulations;

    static ForecastResearch()
    {
        DefOfHelper.EnsureInitializedInCtor(typeof(ForecastResearch));
    }

    public static int Level
    {
        get
        {
            if (PrWh_WeatherSimulations.IsFinished)
            {
                return 4;
            }

            if (PrWh_WeatherCalculations.IsFinished)
            {
                return 3;
            }

            if (PrWh_WeatherForecasting.IsFinished)
            {
                return 2;
            }

            return PrWh_WeatherPrediction.IsFinished ? 1 : 0;
        }
    }

    public static int GetAvailableLevel(Map map)
    {
        if (DebugSettings.godMode)
        {
            return 4;
        }

        var level = Level;
        if (level < 3)
        {
            return level;
        }

        var buildings = map.listerBuildings.allBuildingsColonist;
        if (!buildings.OfType<Building_WeatherStation>().Any(station => station.Operational))
        {
            return 2;
        }

        return level == 4 && !buildings.OfType<Building_CalculationServer>().Any(server => server.Operational)
            ? 3
            : level;
    }

    public static int GetForecastTicks(int level, int maxDays)
    {
        var ticks = Math.Max(1, Math.Min(30, maxDays)) * GenDate.TicksPerDay;
        if (level >= 4)
        {
            return ticks;
        }

        return level == 3 ? ticks / 3 : 0;
    }

    public static string GetGenericWeatherKey(Favorability favorability)
    {
        return favorability switch
        {
            Favorability.VeryBad or Favorability.Bad => "GenericBad",
            Favorability.Neutral => "GenericNeutral",
            Favorability.Good or Favorability.VeryGood => "GenericGood",
            _ => throw new ArgumentOutOfRangeException(nameof(favorability), favorability, null)
        };
    }
}