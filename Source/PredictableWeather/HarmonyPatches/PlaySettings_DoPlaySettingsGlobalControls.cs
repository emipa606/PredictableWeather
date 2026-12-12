using System.Linq;
using HarmonyLib;
using PredictableWeather.UI;
using RimWorld;
using UnityEngine;
using Verse;

namespace PredictableWeather.HarmonyPatches;

[StaticConstructorOnStartup]
[HarmonyPatch(typeof(PlaySettings), nameof(PlaySettings.DoPlaySettingsGlobalControls))]
internal static class PlaySettings_DoPlaySettingsGlobalControls
{
    private static readonly Texture2D ForecastIcon = CreateForecastIcon();

    private static Texture2D CreateForecastIcon()
    {
        const int size = 64;
        const int samples = 4;
        var texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
        {
            name = "PredictableWeatherForecastIcon",
            filterMode = FilterMode.Bilinear
        };
        var pixels = new Color32[size * size];
        for (var y = 0; y < size; y++)
        {
            for (var x = 0; x < size; x++)
            {
                var alpha = 0f;
                var shade = 0f;
                for (var sy = 0; sy < samples; sy++)
                {
                    for (var sx = 0; sx < samples; sx++)
                    {
                        var sample = ForecastIconSample(x + ((sx + 0.5f) / samples),
                            y + ((sy + 0.5f) / samples));
                        alpha += sample.a;
                        shade += sample.r * sample.a;
                    }
                }

                var value = alpha > 0f ? (byte)Mathf.RoundToInt(255f * shade / alpha) : (byte)0;
                pixels[(y * size) + x] = new Color32(value, value, value,
                    (byte)Mathf.RoundToInt(255f * alpha / (samples * samples)));
            }
        }

        texture.SetPixels32(pixels);
        texture.Apply();
        return texture;
    }

    private static Color ForecastIconSample(float x, float y)
    {
        var point = new Vector2(x, y);
        var center = new Vector2(18f, 46f);
        var distance = Vector2.Distance(point, center);
        var sun = distance <= 9f;
        var sunOutline = distance <= 11f;
        for (var i = 0; i < 8; i++)
        {
            var angle = i * Mathf.PI / 4f;
            var direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
            var along = Vector2.Dot(point - center, direction);
            var across = Mathf.Abs(Vector2.Dot(point - center, new Vector2(-direction.y, direction.x)));
            sun |= along >= 13f && along <= 17f && across <= 1f;
            sunOutline |= along >= 11f && along <= 19f && across <= 2.5f;
        }

        if (InCloud(point, 2f))
        {
            return new Color(0.7f, 0.7f, 0.7f, 1f);
        }

        if (InCloud(point, 0f))
        {
            return new Color(0.1f, 0.1f, 0.1f, 1f);
        }

        if (sun)
        {
            return new Color(0.85f, 0.85f, 0.85f, 1f);
        }

        return sunOutline ? new Color(0.1f, 0.1f, 0.1f, 1f) : Color.clear;
    }

    private static bool InCloud(Vector2 point, float inset)
    {
        return Vector2.Distance(point, new Vector2(22f, 21f)) <= 11f - inset ||
               Vector2.Distance(point, new Vector2(33f, 25f)) <= 13f - inset ||
               Vector2.Distance(point, new Vector2(45f, 20f)) <= 10f - inset ||
               (point.x >= 11f + inset && point.x <= 55f - inset &&
                point.y >= 11f + inset && point.y <= 21f);
    }

    public static void Postfix(WidgetRow row, bool worldView)
    {
        var map = Find.CurrentMap;
        if (worldView || map == null)
        {
            return;
        }

        var window = Find.WindowStack.Windows.OfType<ForecastWindow>().FirstOrDefault();
        var isOpen = window != null;
        row.ToggleableIcon(ref isOpen, ForecastIcon, "PrWh.ToggleForecast".Translate(),
            SoundDefOf.Mouseover_ButtonToggle);

        if (isOpen && window == null)
        {
            Find.WindowStack.Add(new ForecastWindow(map));
        }
        else if (!isOpen && window != null)
        {
            window.Close();
        }
    }
}