using System;
using HarmonyLib;
using RimWorld;
using Verse;

namespace PredictableWeather.HarmonyPatches;

[HarmonyPatch(typeof(WeatherDecider), nameof(WeatherDecider.StartNextWeather))]
internal static class WeatherDecider_StartNextWeather
{
    public static bool Prefix(WeatherDecider __instance, Map ___map, ref int ___curWeatherDuration)
    {
        if (PredictableWeather.CallOriginal)
        {
            return true;
        }

        if (___map == null)
        {
            return true;
        }

        if (__instance.ForcedWeather != null)
        {
            return true;
        }

        try
        {
            if (___map.components.Find(c => c is MapComponent_PredictableWeather) is not MapComponent_PredictableWeather
                comp)
            {
                return true;
            }

            var entry = comp.GetNextForecastEntry();
            if (entry?.weather == null)
            {
                return true;
            }

            ___map.weatherManager.TransitionTo(entry.weather);
            ___curWeatherDuration = entry.durationTicks;
            ___map.weatherManager.curWeatherAge = 0;
            ___map.weatherManager.ResetSkyTargetLerpCache();

            comp.EnsureForecastLength();
            return false;
        }
        catch (Exception)
        {
            return true;
        }
    }
}