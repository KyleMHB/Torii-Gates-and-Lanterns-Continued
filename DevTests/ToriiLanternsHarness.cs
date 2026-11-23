using System.Collections.Generic;
using TimberbornDevTests;

namespace ToriiLanterns.DevTests;

public class ToriiLanternsHarness : HarnessSettings
{
    public override string DisplayName => "Torii Gates and Lanterns";
    // The manifest Id and the configurator's log prefix; the display name alone would miss errors that name only the Id.
    public override string ErrorMarker => "ToriiLanterns";
    public override bool FailOnModErrors => true;

    public override IEnumerable<Batch> CreateBatches()
    {
        yield return new LanternTracerBatch("Folktails");
        yield return new LanternTracerBatch("IronTeeth");
        yield return new NightfallWaveBatch();
        yield return new ToriiGatesBatch("Folktails");
        yield return new ToriiGatesBatch("IronTeeth");
        yield return new WindSwayBatch();
    }

    public override IEnumerable<string> RunAll
    {
        get
        {
            yield return LanternTracerBatch.IdFor("Folktails");
            yield return LanternTracerBatch.IdFor("IronTeeth");
            yield return NightfallWaveBatch.BatchId;
            yield return ToriiGatesBatch.IdFor("Folktails");
            yield return ToriiGatesBatch.IdFor("IronTeeth");
            yield return WindSwayBatch.BatchId;
        }
    }
}
