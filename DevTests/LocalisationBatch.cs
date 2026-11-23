using System.Collections.Generic;
using System.IO;
using System.Linq;
using Timberborn.BlockSystem;
using Timberborn.Localization;
using Timberborn.SelectionSystem;
using TimberbornDevTests;
using UnityEngine;

namespace ToriiLanterns.DevTests;

// Ticket 09: the spot check in every language the mod ships. It switches the game's language in place, as the language box
// does before its reload, reads the mod's text and photographs a selected lantern and gate, then puts the player's language
// back. The screenshots are for a human to read; the case checks only that every key resolves.
public class LocalisationBatch : Batch
{
    private static readonly string[] Languages = { "enUS", "jaJP", "ruRU", "deDE", "zhCN" };

    // One lantern, one gate, a need and the setting, as TESTING.md's localisation test names them.
    private static readonly string[] Keys =
    {
        "minorunara.Lantern.PaperLantern.DisplayName",
        "minorunara.Lantern.PaperLantern.Description",
        "minorunara.Lantern.PaperLantern.Flavor",
        "minorunara.ToriiGates.TreatedToriiGate.DisplayName",
        "minorunara.ToriiGates.TreatedToriiGate.Description",
        "minorunara.ToriiGates.TreatedToriiGate.Flavor",
        "minorunara.ToriiGates.GorgeousToriiGateNeed.DisplaynameLocKey",
        "minorunara.ToriiGatesLantern.SettingsHeader",
        "minorunara.ToriiGatesLantern.SettingsDiscription",
        "minorunara.ToriiGatesLantern.SettingsTooltip",
    };

    private ILocalizationService service;
    private string playerLanguage;

    public override string Id => "localisation";
    public override string Faction => "Folktails";

    public override IReadOnlyList<PlannedCase> Plan { get; } = new[]
    {
        new PlannedCase("loc.every-language-resolves", Levels.PlayerWorkflow),
        new PlannedCase("loc.no-load-errors", Levels.Mechanical),
    };

    public override IEnumerable<Wait> Segment(int index, BatchContext ctx)
    {
        var c = ctx.Begin("loc.every-language-resolves");
        var lantern = CaseHelpers.PlaceUnlockedAndSupplied(ctx, c, "PaperLantern.Folktails");
        var gate = CaseHelpers.PlaceUnlockedAndSupplied(ctx, c, "TreatedToriiGate.Folktails");
        var built = Wait.Until(() => lantern.IsFinished && gate.IsFinished, 48f);
        yield return built;
        c.Step(!built.TimedOut, "beavers finish the paper lantern and the Treated gate");

        service = ctx.Get<ILocalizationService>();
        playerLanguage = service.CurrentLanguage;
        c.Observe("player's language", playerLanguage);
        var available = service.AvailableLanguages.Select(l => l.LocalizationCode).ToList();
        var loc = ctx.Get<ILoc>();
        var selection = ctx.Get<EntitySelectionService>();
        string dir = Path.Combine(ctx.Request.RunDir, "localisation");
        Directory.CreateDirectory(dir);

        Dictionary<string, string> english = null;
        foreach (string language in Languages)
        {
            if (!c.Step(available.Contains(language), $"the game offers {language}")) continue;
            service.Load(language);
            var text = Keys.ToDictionary(k => k, k => loc.T(k));
            english ??= text;
            foreach (var pair in text) c.Observe($"{language} {pair.Key}", pair.Value);
            c.Step(text.Values.All(v => !string.IsNullOrWhiteSpace(v) && !v.StartsWith("minorunara.")),
                $"every spot-check key has {language} text, not a raw key");
            if (language != "enUS")
            {
                var sameAsEnglish = text.Where(p => p.Value == english[p.Key]).Select(p => p.Key).ToList();
                c.Observe($"{language} lines identical to English", sameAsEnglish.Count == 0 ? "none" : string.Join(", ", sameAsEnglish));
                c.Step(sameAsEnglish.Count == 0, $"no {language} spot-check line falls back to English");
            }
            foreach (var (name, building) in new[] { ("lantern", (BlockObject)lantern), ("gate", gate) })
            {
                selection.Unselect();
                yield return Wait.Frames(2);
                selection.SelectAndFocusOn(building);
                yield return Wait.Frames(10);
                ScreenCapture.CaptureScreenshot(Path.Combine(dir, $"{language}-{name}.png"));
                yield return Wait.Frames(3);
            }
        }
        selection.Unselect();
        Restore();
        c.Conclude();

        c = ctx.Begin("loc.no-load-errors");
        CaseHelpers.CheckNoLoadErrors(c);
        c.Conclude();
    }

    // Loading a language in place does not write the player's setting, so only the running game needs putting back.
    public void Restore()
    {
        if (service != null && playerLanguage != null && service.CurrentLanguage != playerLanguage) service.Load(playerLanguage);
    }
}
