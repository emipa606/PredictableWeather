using System;
using System.Collections.Generic;
using System.Reflection;
using RimWorld;
using UnityEngine;
using Verse;

namespace PredictableWeather.UI;

public class ForecastWindow : Window
{
    private const float MinWindowSize = 60f;

    private static readonly FieldInfo CurrentWeatherDuration = typeof(WeatherDecider).GetField("curWeatherDuration",
        BindingFlags.NonPublic | BindingFlags.Instance) ?? throw new MissingFieldException(
        typeof(WeatherDecider).FullName,
        "curWeatherDuration");

    private readonly WindowResizer hoverResizer = new() { minWindowSize = new Vector2(MinWindowSize, MinWindowSize) };
    private readonly Map map;

    private bool hasShown;

    private Rect lastSavedRect;

    public ForecastWindow(Map map)
    {
        this.map = map;
        doCloseButton = false;
        doCloseX = false;
        closeOnClickedOutside = false;
        absorbInputAroundWindow = false;
        preventCameraMotion = false;
        resizeable = false;
        forcePause = false;
        draggable = true;
    }

    public sealed override Vector2 InitialSize
    {
        get
        {
            var settings = PredictableWeatherMod.instance?.Settings;
            if (settings is { forecastWindowWidth: >= 0f, forecastWindowHeight: >= 0f })
            {
                return new Vector2(settings.forecastWindowWidth, settings.forecastWindowHeight);
            }

            var level = ForecastResearch.GetAvailableLevel(map);
            var days = PredictableWeatherMod.instance?.Settings?.forecastDays ?? 7;
            float panels;
            switch (level)
            {
                case 0:
                    panels = 1f;
                    break;
                case < 3:
                    panels = 2f;
                    break;
                default:
                    panels = ForecastResearch.GetForecastTicks(level, days) / (float)GenDate.TicksPerDay;
                    break;
            }

            return new Vector2(Math.Max(200f, 100f + (64f * panels)), 120f);
        }
    }

    protected override float Margin => 6f;

    // The default recenters the window on resolution change, so keep the current rect instead
    protected override void SetInitialSizeAndPosition()
    {
        if (!hasShown)
        {
            var settings = PredictableWeatherMod.instance?.Settings;
            var size = InitialSize;
            var width = Math.Min(Math.Max(MinWindowSize, size.x), Verse.UI.screenWidth);
            var height = Math.Min(Math.Max(MinWindowSize, size.y), Verse.UI.screenHeight);
            var savedX = settings?.forecastWindowX ?? -1f;
            var savedY = settings?.forecastWindowY ?? -1f;
            var initialX = savedX >= 0f ? savedX : Verse.UI.screenWidth - width - 60f;
            var initialY = savedY >= 0f ? savedY : 40f;
            windowRect = new Rect(Mathf.Clamp(initialX, 0f, Math.Max(0f, Verse.UI.screenWidth - width)),
                Mathf.Clamp(initialY, 0f, Math.Max(0f, Verse.UI.screenHeight - height)), width, height);
            return;
        }

        var w = Math.Min(windowRect.width, Verse.UI.screenWidth);
        var h = Math.Min(windowRect.height, Verse.UI.screenHeight);
        var x = Mathf.Clamp(windowRect.x, 0f, Math.Max(0f, Verse.UI.screenWidth - w));
        var y = Mathf.Clamp(windowRect.y, 0f, Math.Max(0f, Verse.UI.screenHeight - h));
        windowRect = new Rect(x, y, w, h);
    }

    public override void PreOpen()
    {
        base.PreOpen();
        hasShown = true;
        lastSavedRect = windowRect;
    }

    public override void PostOpen()
    {
        base.PostOpen();
        // Saving right away means the default placement is only used the very first time.
        SaveRect();
        SetOpenState(true);
    }

    private static void SetOpenState(bool open)
    {
        var mod = PredictableWeatherMod.instance;
        var settings = mod?.Settings;
        if (mod == null || settings == null || settings.forecastWindowOpen == open)
        {
            return;
        }

        settings.forecastWindowOpen = open;
        mod.WriteSettings();
    }

    private void SaveRect()
    {
        var mod = PredictableWeatherMod.instance;
        var settings = mod?.Settings;
        if (mod == null || settings == null)
        {
            return;
        }

        lastSavedRect = windowRect;
        settings.forecastWindowX = windowRect.x;
        settings.forecastWindowY = windowRect.y;
        settings.forecastWindowWidth = windowRect.width;
        settings.forecastWindowHeight = windowRect.height;
        mod.WriteSettings();
    }

    protected override void LateWindowOnGUI(Rect inRect)
    {
        base.LateWindowOnGUI(inRect);
        var hovered = Mouse.IsOver(windowRect.AtZero());
        if (hovered && Widgets.CloseButtonFor(windowRect.AtZero()))
        {
            Close();
        }

        var previousColor = GUI.color;
        try
        {
            if (!hovered)
            {
                var hiddenColor = previousColor;
                hiddenColor.a = 0f;
                GUI.color = hiddenColor;
            }

            // Process every event to preserve resize drags outside the window; only hide its drawing.
            windowRect = hoverResizer.DoResizeControl(windowRect);
        }
        finally
        {
            GUI.color = previousColor;
        }

        // Save once a drag or resize has finished, so the position survives quitting or loading a save.
        if (Event.current.type == EventType.Repaint && !Input.GetMouseButton(0) && windowRect != lastSavedRect)
        {
            SaveRect();
        }
    }

    public override void DoWindowContents(Rect inRect)
    {
        hasShown = true;
        const float padding = 3f;

        var level = ForecastResearch.GetAvailableLevel(map);
        var showTimeline = level >= 3;
        var targetTicks =
            ForecastResearch.GetForecastTicks(level, PredictableWeatherMod.instance.Settings.forecastDays);
        var currentWeather = map.weatherManager.curWeather ?? WeatherDefOf.Clear;
        var remaining = 0;
        if (level > 0)
        {
            if (CurrentWeatherDuration.GetValue(map.weatherDecider) is not int duration)
            {
                throw new InvalidOperationException("Predictable Weather could not read the current weather duration.");
            }

            remaining = Math.Max(0, duration - map.weatherManager.curWeatherAge);
        }

        var segments = new List<(WeatherDef weather, int durationTicks)>();

        if (!showTimeline)
        {
            segments.Add((currentWeather, remaining));
            if (level > 0)
            {
                var next = map.GetComponent<MapComponent_PredictableWeather>()?.PeekNextForecastEntry();
                if (next != null)
                {
                    if (next.weather == currentWeather)
                    {
                        segments[0] = (currentWeather, remaining + next.durationTicks);
                    }
                    else
                    {
                        segments.Add((next.weather, next.durationTicks));
                    }
                }
            }
        }
        else
        {
            var raw = map.GetComponent<MapComponent_PredictableWeather>()?.GetForecastEntries() ?? [];
            var acc = Math.Min(remaining, targetTicks);
            if (acc > 0)
            {
                segments.Add((currentWeather, acc));
            }

            foreach (var e in raw)
            {
                if (acc >= targetTicks)
                {
                    break;
                }

                var take = Math.Min(e.durationTicks, targetTicks - acc);
                if (take <= 0)
                {
                    break;
                }

                if (segments.Count > 0 && segments[^1].weather == e.weather)
                {
                    var last = segments[^1];
                    segments[^1] = (last.weather, last.durationTicks + take);
                }
                else
                {
                    segments.Add((e.weather, take));
                }

                acc += take;
            }

            if (segments.Count == 0)
            {
                throw new InvalidOperationException(
                    "Predictable Weather has no weather entries to display in the forecast.");
            }
        }

        // Use window-relative sizes with safe minimums
        var contentWidth = Math.Max(1f, inRect.width - (padding * 2f));
        var x0 = inRect.x + padding;

        const float scaleRectHeight = 20f;
        const float minRectH = 1f;
        var footerHeight = showTimeline ? scaleRectHeight : 0f;
        var rectH = Math.Max(minRectH, inRect.height - (padding * 2f) - footerHeight);
        var rectY = inRect.y + padding;

        var totalTicksDisplayed = showTimeline ? targetTicks : 1f;
        var pixelsPerTick = contentWidth / totalTicksDisplayed;

        var offset = 0f;
        for (var segmentIndex = 0; segmentIndex < segments.Count; segmentIndex++)
        {
            var seg = segments[segmentIndex];
            // Equal-width early panels must not disclose the next weather's duration.
            var w = showTimeline ? seg.durationTicks * pixelsPerTick : contentWidth / segments.Count;
            var r = new Rect(x0 + offset, rectY, w, rectH);
            Widgets.DrawWindowBackground(r);

            var generic = level == 1 && segmentIndex > 0;
            var texKey = generic
                ? ForecastResearch.GetGenericWeatherKey(seg.weather.favorability)
                : seg.weather?.defName ?? "Any";
            var label = generic
                ? $"PrWh.{texKey}".Translate().ToString()
                : (seg.weather?.LabelCap ?? seg.weather?.defName ?? "?").ToString();
            var tex = PredictableWeather.GetWeatherTexture(texKey);

            if (tex != null)
            {
                var pad = Mathf.Min(r.width * 0.04f, 3f);
                var tr = new Rect(r.x + pad, r.y + pad, Math.Max(1f, r.width - (pad * 2f)),
                    Math.Max(1f, r.height - (pad * 2f)));
                try
                {
                    Widgets.DrawTextureFitted(tr, tex, 1f);
                }
                catch
                {
                    GUI.BeginGroup(r);
                    Text.Anchor = TextAnchor.UpperCenter;
                    if (r.width >= r.height * 0.6f)
                    {
                        Widgets.Label(new Rect(0, r.height * 0.08f, r.width, r.height * 0.25f), label);
                    }

                    Text.Anchor = TextAnchor.UpperLeft;
                    GUI.EndGroup();
                }
            }
            else
            {
                GUI.BeginGroup(r);
                Text.Anchor = TextAnchor.UpperCenter;
                if (r.width >= r.height * 0.6f)
                {
                    Widgets.Label(new Rect(0, r.height * 0.08f, r.width, r.height * 0.25f), label);
                }

                Text.Anchor = TextAnchor.UpperLeft;
                GUI.EndGroup();
            }

            if (Mouse.IsOver(r))
            {
                var tip = label;
                if (level >= 2 || level == 1 && segmentIndex == 0)
                {
                    tip += "\n" + "PrWh.Duration".Translate(seg.durationTicks.ToStringTicksToPeriod());
                }

                if (ForecastResearch.Level > level)
                {
                    tip += "\n" + (level == 2 ? "PrWh.ForecastNeedsStation" : "PrWh.ForecastNeedsServer").Translate();
                }

                TooltipHandler.TipRegion(r, tip);
            }

            offset += w;
        }

        if (!showTimeline)
        {
            return;
        }

        // Draw timescale under rectangles with day boundaries aligned to 0h and centered day numbers
        var longitude = Find.WorldGrid.LongLatOf(map.Tile).x;
        var localOffset = GenDate.LocalTicksOffsetFromLongitude(longitude);
        var startTick = GenTicks.TicksAbs + localOffset; // local time
        var endTick = startTick + (long)totalTicksDisplayed;
        var ticksPerDay = GenDate.TicksPerDay;

        // compute the floor boundary at or before startTick so intervals align to day starts (0h)
        var firstBoundary = startTick / ticksPerDay * ticksPerDay;

        var boundaries = new List<long>();
        for (var t = firstBoundary; t <= endTick + ticksPerDay; t += ticksPerDay)
        {
            boundaries.Add(t);
        }

        var scaleY = rectY + rectH;
        var scaleRect = new Rect(x0, scaleY, contentWidth, scaleRectHeight);

        // iterate intervals between consecutive boundaries
        for (var i = 0; i < boundaries.Count - 1; i++)
        {
            var left = boundaries[i];
            var right = boundaries[i + 1];

            var xLeft = x0 + ((left - startTick) * pixelsPerTick);
            var xRight = x0 + ((right - startTick) * pixelsPerTick);

            // draw vertical separator for this left boundary if within visible content area
            if (xLeft >= x0 - 1f && xLeft <= x0 + contentWidth + 1f)
            {
                Widgets.DrawLineVertical(xLeft, rectY + rectH, scaleRect.y + scaleRect.height);
            }

            // compute label value for the day that starts at 'left' (this will match DayOfQuadrum at currentTick for the first interval)
            var dayNum = (GenDate.DayOfQuadrum(left - localOffset + (ticksPerDay / 2), longitude) + 1).ToString();
            var visibleLeft = Math.Max(x0, xLeft);
            var visibleRight = Math.Min(x0 + contentWidth, xRight);
            const float labelW = 20f;
            if (!(visibleRight - visibleLeft >= labelW))
            {
                continue;
            }

            var midX = (visibleLeft + visibleRight) * 0.5f;
            Widgets.Label(new Rect(midX - (labelW / 2f), scaleRect.y, labelW, 20f), dayNum);
        }
    }

    public override void PostClose()
    {
        base.PostClose();
        try
        {
            SaveRect();
        }
        catch
        {
            // ignored
        }

        // PostClose only runs when the window is actually closed, not when the game is quit or another save is loaded.
        SetOpenState(false);
    }
}