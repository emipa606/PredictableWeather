using RimWorld;
using UnityEngine;
using Verse;

namespace PredictableWeather;

[StaticConstructorOnStartup]
public class Building_WeatherStation : Building
{
    private static readonly Material WindCupsMaterial = MaterialPool.MatFrom(
        "Things/Building/Weather/WeatherStationCups", ShaderDatabase.Cutout);

    private float windAngle;

    public bool Operational => Spawned && Faction == Faction.OfPlayer;

    protected override void Tick()
    {
        base.Tick();
        windAngle = (windAngle + (Mathf.Max(0f, Map.windManager.WindSpeed) * 2f)) % 360f;
    }

    protected override void DrawAt(Vector3 drawLoc, bool flip = false)
    {
        base.DrawAt(drawLoc, flip);
        var sensorPosition = drawLoc + new Vector3(0.16f, 0.04f, 0.39f);
        Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(sensorPosition,
            Quaternion.AngleAxis(windAngle, Vector3.up), new Vector3(0.28f, 1f, 0.28f)), WindCupsMaterial, 0);
    }

    public override string GetInspectString()
    {
        var baseText = base.GetInspectString().TrimEnd();
        var status = "PrWh.StationSelfPowered".Translate();
        return baseText.NullOrEmpty() ? status.ToString() : baseText + "\n" + status;
    }
}