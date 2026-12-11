using System.Linq;
using PredictableWeather.UI;
using RimWorld.Planet;
using Verse;

namespace PredictableWeather;

public class PredictableWeatherWorldComponent : WorldComponent
{
    private bool pendingReopen;

    public PredictableWeatherWorldComponent(World world) : base(world)
    {
    }

    // The open state is stored in the mod settings, so it applies to both new and loaded games.
    public override void FinalizeInit(bool fromLoad)
    {
        base.FinalizeInit(fromLoad);
        pendingReopen = PredictableWeatherMod.instance?.Settings?.forecastWindowOpen ?? false;
    }

    // Reopen from the update loop so the current map and window stack are ready after loading.
    public override void WorldComponentUpdate()
    {
        base.WorldComponentUpdate();
        if (!pendingReopen || Current.ProgramState != ProgramState.Playing || LongEventHandler.ShouldWaitForEvent)
        {
            return;
        }

        var map = Find.CurrentMap;
        if (map == null)
        {
            return;
        }

        pendingReopen = false;
        if (!Find.WindowStack.Windows.Any(w => w is ForecastWindow))
        {
            Find.WindowStack.Add(new ForecastWindow(map));
        }
    }
}