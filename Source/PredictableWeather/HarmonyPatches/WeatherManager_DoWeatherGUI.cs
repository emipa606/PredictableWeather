using System.Linq;
using HarmonyLib;
using PredictableWeather.UI;
using RimWorld;
using UnityEngine;
using Verse;

namespace PredictableWeather.HarmonyPatches;

[HarmonyPatch(typeof(WeatherManager), nameof(WeatherManager.DoWeatherGUI))]
internal static class WeatherManager_DoWeatherGUI
{
    public static void Postfix(Rect rect, Map ___map)
    {
        try
        {
            var clickable = new Rect(rect.x, rect.y, rect.width, rect.height);
            if (Mouse.IsOver(clickable))
            {
                TooltipHandler.TipRegion(clickable, "Click to show forecast");
            }

            if (!Widgets.ButtonInvisible(clickable))
            {
                return;
            }

            if (___map == null || Find.WindowStack.Windows.Any(w => w is ForecastWindow))
            {
                return;
            }

            Find.WindowStack.Add(new ForecastWindow(___map));
        }
        catch
        {
            // ignored
        }
    }
}