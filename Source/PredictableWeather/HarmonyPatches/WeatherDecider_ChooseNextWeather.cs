using System;
using HarmonyLib;
using RimWorld;
using Verse;

namespace PredictableWeather.HarmonyPatches;

[HarmonyPatch(typeof(WeatherDecider), "ChooseNextWeather")]
internal static class WeatherDecider_ChooseNextWeather
{
    public static bool Prefix(WeatherDecider __instance, ref WeatherDef __result, Map ___map)
    {
        if (PredictableWeather.CallOriginal)
        {
            return true;
        }

        if (TutorSystem.TutorialMode && __instance.ClearWeatherAllowed)
        {
            return true;
        }

        if (__instance.ForcedWeather != null)
        {
            return true;
        }

        try
        {
            if (___map?.components.Find(c => c is MapComponent_PredictableWeather) is not
                MapComponent_PredictableWeather
                comp)
            {
                return true;
            }

            var entry = comp.PeekNextForecastEntry();
            if (entry?.weather == null)
            {
                return true;
            }

            __result = entry.weather;


            return false;
        }
        catch (Exception ex)
        {
            Log.Error(
                $"PredictableWeather [{PredictableWeather.CurrentGameDateTime()}]: Exception in ChooseNextWeather_Prefix: {ex}");
            return true;
        }
    }
}