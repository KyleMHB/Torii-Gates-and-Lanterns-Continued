using System.Collections.Generic;
using System.Linq;
using TimberbornDevTests;

namespace ToriiLanterns.DevTests;

public class ToriiLanternsHarness : HarnessSettings
{
    // Every batch, in RunAll order. Built once so OnBatchEnd reaches the instances the runner ran.
    private readonly Batch[] batches =
    {
        new LanternTracerBatch("Folktails"),
        new LanternTracerBatch("IronTeeth"),
        new LanternsBatch("Folktails"),
        new LanternsBatch("IronTeeth"),
        new NightfallWaveBatch(),
        new ToriiGatesBatch("Folktails"),
        new ToriiGatesBatch("IronTeeth"),
        new HugeToriiGatesBatch("Folktails"),
        new HugeToriiGatesBatch("IronTeeth"),
        new WindSwayBatch("Folktails"),
        new WindSwayBatch("IronTeeth"),
    };

    public override string DisplayName => "Torii Gates and Lanterns";
    // The manifest Id and the configurator's log prefix; the display name alone would miss errors that name only the Id.
    public override string ErrorMarker => "ToriiLanterns";
    public override bool FailOnModErrors => true;

    // Batches that load a save another run wrote, so they stay out of RunAll.
    private readonly Batch[] followUps =
    {
        new LanternsLoadedAtNightBatch("Folktails"),
        new LanternsLoadedAtNightBatch("IronTeeth"),
        new ShowcaseBatch(fromSave: true),
        new ShowcaseBatch(fromSave: false),
        new LocalisationBatch(),
    };

    public override IEnumerable<Batch> CreateBatches() => batches.Concat(followUps);

    public override IEnumerable<string> RunAll => batches.Select(b => b.Id);

    // A sway batch changes the player's Mod Settings value; put it back however the batch ended.
    public override void OnBatchEnd()
    {
        foreach (var sway in batches.OfType<WindSwayBatch>()) sway.RestorePlayerSetting();
        foreach (var showcase in followUps.OfType<ShowcaseBatch>()) showcase.Restore();
        foreach (var localisation in followUps.OfType<LocalisationBatch>()) localisation.Restore();
    }
}
