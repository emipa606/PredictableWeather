using System;
using HarmonyLib;
using RimWorld;
using Verse;

namespace PredictableWeather.HarmonyPatches;

[HarmonyPatch(typeof(WeatherDecider), nameof(WeatherDecider.StartInitialWeather))]
internal static class WeatherDecider_StartInitialWeather
{
    public static bool Prefix(WeatherDecider __instance, Map ___map, ref int ___curWeatherDuration)
    {
        if (PredictableWeather.CallOriginal)
        {
            return true;
        }

        if (TutorSystem.TutorialMode && __instance.ClearWeatherAllowed)
        {
            return true;
        }

        var forced = __instance.ForcedWeather;
        if (forced != null)
        {
            return true;
        }

        try
        {
            if (___map?.components.Find(c => c is MapComponent_PredictableWeather) is not
                MapComponent_PredictableWeather comp)
            {
                return true;
            }

            var entry = comp.PeekNextForecastEntry();
            if (entry?.weather == null)
            {
                return true;
            }

            var consumed = comp.GetNextForecastEntry();
            if (consumed == null)
            {
                return true;
            }

            ___map.weatherManager.curWeather = consumed.weather;

            try
            {
                var nextPeek = comp.PeekNextForecastEntry();
                ___map.weatherManager.lastWeather =
                    nextPeek is { weather: not null } ? nextPeek.weather : consumed.weather;
            }
            catch
            {
                ___map.weatherManager.lastWeather = consumed.weather;
            }

            ___curWeatherDuration = consumed.durationTicks;
            ___map.weatherManager.curWeatherAge = Rand.Range(0, Math.Max(1, ___curWeatherDuration));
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