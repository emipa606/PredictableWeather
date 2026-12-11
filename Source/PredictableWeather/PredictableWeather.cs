using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace PredictableWeather;

[StaticConstructorOnStartup]
public static class PredictableWeather
{
    public static bool CallOriginal;

    public static readonly MethodInfo ChooseNextWeatherMethodInfo =
        AccessTools.Method(typeof(WeatherDecider), "ChooseNextWeather");

    // Shared texture cache for weather icons used by the UI
    private static readonly Dictionary<string, Texture2D> WeatherTextureCache = new();

    static PredictableWeather()
    {
        new Harmony("Mlie.PredictableWeather").PatchAll(Assembly.GetExecutingAssembly());
    }

    /// <summary>
    ///     Get a cached texture for a weather def name. Falls back to UI/Weather/Any when not found.
    /// </summary>
    public static Texture2D GetWeatherTexture(string defName)
    {
        defName ??= "Any";

        if (WeatherTextureCache.TryGetValue(defName, out var cached))
        {
            return cached;
        }

        Texture2D tex = null;
        try
        {
            tex = ContentFinder<Texture2D>.Get($"UI/Weather/{defName}", false);
        }
        catch
        {
            tex = null;
        }

        if (tex == null && defName != "Any")
        {
            try
            {
                tex = ContentFinder<Texture2D>.Get("UI/Weather/Any", false);
            }
            catch
            {
                tex = null;
            }
        }

        // Cache the result (maybe null) so we don't repeatedly probe ContentFinder
        WeatherTextureCache[defName] = tex;
        return tex;
    }

    public static string CurrentGameDateTime()
    {
        try
        {
            long ticks = Find.TickManager.TicksGame;
            var day = (int)(ticks / GenDate.TicksPerDay);
            var hour = (int)(ticks % GenDate.TicksPerDay / (GenDate.TicksPerDay / 24));
            return $"Day {day} {hour:00}:00";
        }
        catch
        {
            return "[no-time]";
        }
    }
}