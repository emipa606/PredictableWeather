using Verse;

namespace PredictableWeather;

public class PlaceWorker_CalculationServer : PlaceWorker
{
    public override AcceptanceReport AllowsPlacing(BuildableDef checkingDef, IntVec3 loc, Rot4 rot, Map map,
        Thing thingToIgnore = null, Thing thing = null)
    {
        return Building_CalculationServer.IsIndoors(loc, map)
            ? AcceptanceReport.WasAccepted
            : "PrWh.ServerNeedsIndoors".Translate();
    }
}