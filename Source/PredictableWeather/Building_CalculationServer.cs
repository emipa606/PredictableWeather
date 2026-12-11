using RimWorld;
using Verse;

namespace PredictableWeather;

public class Building_CalculationServer : Building
{
    public bool Operational => Spawned && Faction == Faction.OfPlayer && IsIndoors(Position, Map) &&
                               GetComp<CompPowerTrader>() is { PowerOn: true };

    public static bool IsIndoors(IntVec3 cell, Map map)
    {
        var room = cell.GetRoom(map);
        return cell.Roofed(map) && room is { TouchesMapEdge: false, UsesOutdoorTemperature: false };
    }

    public override string GetInspectString()
    {
        string status;
        if (!Spawned || !IsIndoors(Position, Map))
        {
            status = "PrWh.ServerNeedsIndoors";
        }
        else
        {
            status = GetComp<CompPowerTrader>() is { PowerOn: true } ? "PrWh.ServerOnline" : "PrWh.ServerNeedsPower";
        }

        var baseText = base.GetInspectString().TrimEnd();
        return baseText.NullOrEmpty() ? status.Translate().ToString() : baseText + "\n" + status.Translate();
    }
}