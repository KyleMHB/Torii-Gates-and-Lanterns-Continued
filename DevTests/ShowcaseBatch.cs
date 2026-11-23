using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Timberborn.BaseComponentSystem;
using Timberborn.BlockObjectTools;
using Timberborn.BlockSystem;
using Timberborn.Buildings;
using Timberborn.CameraSystem;
using Timberborn.ConstructionSites;
using Timberborn.Coordinates;
using Timberborn.EntitySystem;
using Timberborn.GameDistricts;
using Timberborn.Goods;
using Timberborn.NaturalResources;
using Timberborn.ScienceSystem;
using Timberborn.TemplateSystem;
using Timberborn.TerrainSystem;
using Timberborn.TimeSystem;
using Timberborn.UILayoutSystem;
using Timberborn.WindSystem;
using TimberbornDevTests;
using UnityEngine;

namespace ToriiLanterns.DevTests;

// Not a test: stages a shrine street of the mod's buildings and saves stills and frame sequences for the Workshop page
// under <run>/showcase/. Kept out of RunAll, so the Full tier never runs it. Run it on its own: `run showcase`.
public class ShowcaseBatch : Batch
{
    public const string BatchId = "showcase";

    // The site: a flat rectangle, the street running along +x through its middle row.
    private const int SiteLength = 19, SiteWidth = 9, Mid = 4;
    private const int Fps = 30;

    private sealed record Piece(string Template, string Name, int X, int Y, Orientation Turn = Orientation.Cw0);

    // Small gates span the street (1x3 across y) every other tile, with lanterns on both sides between them; the paper
    // lantern arches over the entrance and the two Great gates close the street.
    private static readonly Piece[] Layout =
    {
        new("PaperLantern.Folktails", "paper-lantern", 0, Mid - 1),
        new("PrimitiveToriiGate.Folktails", "primitive-gate", 2, Mid - 1),
        new("SimpleToriiGate.Folktails", "simple-gate", 4, Mid - 1),
        new("DemoToriiGate.Folktails", "demo-gate", 6, Mid - 1),
        new("TreatedToriiGate.Folktails", "treated-gate", 8, Mid - 1),
        new("IronToriiGate.IronTeeth", "iron-gate", 10, Mid - 1),
        new("HugeToriiGate.Folktails", "great-wooden-gate", 12, Mid - 4),
        new("HugeToriiGate.IronTeeth", "great-metal-gate", 18, Mid - 4),
        new("StreetLantern.Folktails", "street-lantern", 3, Mid - 2),
        new("GardenLantern.Folktails", "garden-lantern", 3, Mid + 2),
        new("IndoorLantern.FolkTails", "indoor-lantern", 5, Mid - 2),
        new("ModernLantern1.Folktails", "modern-lantern-triangle", 5, Mid + 2),
        new("ModernLantern2.Folktails", "modern-lantern-square", 7, Mid - 2),
        new("StreetLantern.Folktails", "street-lantern-2", 7, Mid + 2),
        new("GardenLantern.Folktails", "garden-lantern-2", 9, Mid - 2),
        new("ModernLantern1.Folktails", "modern-lantern-triangle-2", 9, Mid + 2),
        new("ModernLantern2.Folktails", "modern-lantern-square-2", 11, Mid - 2),
        new("StreetLantern.Folktails", "street-lantern-3", 11, Mid + 2),
    };

    private UIVisibilityManager hiddenGui;
    private CameraService camera;
    private bool cameraWasFree;
    private WindSwingAnimatorSettings swaySettings;
    private bool? playerSway;
    private FrameGrabber grabber;

    // The player's own save with a street of the mod's buildings on it, looked up by name under Documents/Timberborn/Saves.
    // The runner loads a copy, so the save itself is never touched.
    public const string SaveName = "TEST MAP";

    // Every building the mod adds, by template name, and the name its shots are saved under.
    private static readonly Dictionary<string, string> ModBuildings = new(StringComparer.OrdinalIgnoreCase)
    {
        ["PaperLantern.Folktails"] = "paper-lantern",
        ["PrimitiveToriiGate.Folktails"] = "primitive-gate",
        ["SimpleToriiGate.Folktails"] = "simple-gate",
        ["DemoToriiGate.Folktails"] = "demo-gate",
        ["TreatedToriiGate.Folktails"] = "treated-gate",
        ["IronToriiGate.IronTeeth"] = "iron-gate",
        ["HugeToriiGate.Folktails"] = "great-wooden-gate",
        ["HugeToriiGate.IronTeeth"] = "great-metal-gate",
        ["StreetLantern.Folktails"] = "street-lantern",
        ["GardenLantern.Folktails"] = "garden-lantern",
        ["IndoorLantern.FolkTails"] = "indoor-lantern",
        ["ModernLantern1.Folktails"] = "modern-lantern-triangle",
        ["ModernLantern2.Folktails"] = "modern-lantern-square",
    };

    private readonly bool fromSave;

    // fromSave: shoot the street in the player's TEST MAP save; otherwise build one on Plains.
    public ShowcaseBatch(bool fromSave) => this.fromSave = fromSave;

    public override string Id => fromSave ? BatchId : BatchId + "-plains";
    public override string Map => "Plains";
    public override string Faction => "Folktails";
    public override TimeSpan WallLimit => TimeSpan.FromMinutes(40);

    public override string Fixture
    {
        get
        {
            if (!fromSave) return null;
            string saves = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Timberborn", "Saves");
            return Directory.Exists(saves)
                ? Directory.GetFiles(saves, SaveName + ".timber", SearchOption.AllDirectories).FirstOrDefault() ?? SaveName
                : SaveName;
        }
    }

    public override IReadOnlyList<PlannedCase> Plan { get; } = new[] { new PlannedCase("showcase.capture", Levels.Diagnostic) };

    public override IEnumerable<Wait> Segment(int index, BatchContext ctx)
    {
        var c = ctx.Begin("showcase.capture");
        string dir = Path.Combine(ctx.Request.RunDir, "showcase");
        Directory.CreateDirectory(dir);
        c.Evidence($"screen {Screen.width}x{Screen.height}");

        var placed = new Dictionary<string, BlockObject>();
        Vector3 streetGrid;
        Vector2 axis;
        float streetLength;
        if (fromSave)
        {
            // ---- Find the player's street --------------------------------------------------------------------------------------
            var found = ctx.Get<EntityRegistry>().Entities
                .Select(e => e.GetComponent<BlockObject>())
                .Where(b => b != null && b.IsFinished)
                .Select(b => (block: b, template: b.GetComponent<TemplateSpec>()?.TemplateName))
                .Where(x => x.template != null && ModBuildings.ContainsKey(x.template))
                .ToList();
            if (found.Count == 0)
            {
                c.SetupFailed($"no finished buildings from the mod in the {SaveName} save");
                yield break;
            }
            foreach (var group in found.GroupBy(x => ModBuildings[x.template]))
            {
                placed[group.Key] = group.First().block;
                int n = 2;
                foreach (var extra in group.Skip(1)) placed[$"{group.Key}-{n++}"] = extra.block;
            }
            var min = new Vector3Int(found.Min(x => x.block.Coordinates.x), found.Min(x => x.block.Coordinates.y), found.Min(x => x.block.Coordinates.z));
            var max = new Vector3Int(found.Max(x => x.block.Coordinates.x), found.Max(x => x.block.Coordinates.y), found.Max(x => x.block.Coordinates.z));
            bool alongX = max.x - min.x >= max.y - min.y;
            axis = alongX ? Vector2.right : Vector2.up;
            streetLength = (alongX ? max.x - min.x : max.y - min.y) + 1;
            streetGrid = new Vector3((min.x + max.x + 1) / 2f, (min.y + max.y + 1) / 2f, min.z + 1f);
            // Look from the small gates and lanterns toward the Great gates: from the other end the Great gates hide the rest.
            var great = found.Where(x => ModBuildings[x.template].StartsWith("great")).Select(x => x.block.Coordinates).ToList();
            if (great.Count > 0)
            {
                var greatAt = new Vector2((float)great.Average(g => g.x) + 0.5f, (float)great.Average(g => g.y) + 0.5f);
                if (Vector2.Dot(greatAt - new Vector2(streetGrid.x, streetGrid.y), axis) < 0) axis = -axis;
            }
            c.Evidence($"{found.Count} mod buildings from {min} to {max}: {string.Join(", ", placed.Keys.OrderBy(k => k))}");
            c.Evidence("missing: " + string.Join(", ", ModBuildings.Values.Distinct().Where(v => !placed.ContainsKey(v))));
        }
        else
        {
        // ---- Build the street ------------------------------------------------------------------------------------------------
        var origin = ctx.Get<DistrictCenterRegistry>().FinishedDistrictCenters.First().CenterCoordinates;
        File.WriteAllText(Path.Combine(dir, "heights.txt"), DumpHeights(ctx, origin, 45));
        if (!FindSite(ctx, origin, out var site))
        {
            c.SetupFailed($"no flat {SiteLength}x{SiteWidth} site within 45 cells of the district centre at {origin}");
            yield break;
        }
        c.Evidence($"district centre {origin}; site origin {site}");
        ClearSite(ctx, c, site);
        yield return Wait.Frames(3);

        foreach (var piece in Layout)
        {
            var b = PlaceAt(ctx, c, piece.Template, site + new Vector3Int(piece.X, piece.Y, 0), piece.Turn);
            if (b != null) placed[piece.Name] = b;
        }
        for (int x = 0; x < SiteLength; x++)
            PlaceAt(ctx, c, "Path", site + new Vector3Int(x, Mid, 0), Orientation.Cw0, quiet: true);
        var built = Wait.Until(() => placed.Values.All(b => b.IsFinished), 8f);
        yield return built;
        c.Evidence($"{placed.Values.Count(b => b.IsFinished)} of {Layout.Length} pieces finished: missing "
                   + string.Join(", ", Layout.Where(p => !placed.ContainsKey(p.Name)).Select(p => p.Name)));
        axis = Vector2.right;
        streetLength = SiteLength;
        streetGrid = site + new Vector3(SiteLength / 2f, Mid + 0.5f, 1f);
        }

        // ---- Presentation state ----------------------------------------------------------------------------------------------
        HideGui(ctx);
        camera = ctx.Get<CameraService>();
        cameraWasFree = camera.FreeMode;
        camera.FreeMode = true;
        swaySettings = ctx.Get<WindSwingAnimatorSettings>();
        playerSway = swaySettings.WindSwingEnabledSetting.Value;
        if (playerSway == false) swaySettings.WindSwingEnabledSetting.SetValue(true);
        ForceWind(ctx, 0.75f, new Vector2(0.6f, 0.8f));
        grabber = new GameObject("ToriiShowcaseGrabber").AddComponent<FrameGrabber>();
        Kit.Speed(ctx, 1f);

        Vector3 World(Vector3 grid) => CoordinateSystem.GridToWorld(grid);
        Vector3 street = World(streetGrid);

        // The heading that looks along the street toward its far end: measure where angles 0 and 90 face (grid x is world x,
        // grid y is world z), then solve for the street's axis.
        Vector2 Facing() => new Vector2(camera.Transform.forward.x, camera.Transform.forward.z).normalized;
        Aim(street, 0f, 20f, -1f);
        yield return Wait.Frames(3);
        var f0 = Facing();
        Aim(street, 90f, 20f, -1f);
        yield return Wait.Frames(3);
        var f90 = Facing();
        float along = Mathf.Repeat(Mathf.Atan2(Vector2.Dot(axis, f90), Vector2.Dot(axis, f0)) * Mathf.Rad2Deg, 360f);
        float H(float offset) => Mathf.Repeat(along + offset, 360f);
        // Camera distance is 32 * 1.3^zoom tiles; frame the whole street with a tile to spare.
        float streetZoom = Mathf.Clamp(Mathf.Log((streetLength + 2f) / 32f) / Mathf.Log(1.3f), -6f, 1.5f);
        c.Evidence($"camera facing at 0: {f0}, at 90: {f90}; street heading {along:0}; street zoom {streetZoom:0.0}");
        // All from the small-gate end or the sides; 0 looks straight down the street toward the Great gates.
        var streetAngles = new[] { 0f, 20f, -20f, 40f, -40f, 90f, -90f };
        // The middle of what the building draws, capped a few tiles up so the Great gates frame on their pillars.
        Vector3 Centre(string name)
        {
            var b = placed[name];
            var fallback = World((Vector3)b.Coordinates + new Vector3(0.5f, 0.5f, 0.5f));
            static bool Sane(Bounds x) =>
                !float.IsNaN(x.center.x) && !float.IsInfinity(x.center.x) && x.extents.magnitude > 0.01f && x.extents.magnitude < 15f;
            var renderers = b.GameObject.GetComponentsInChildren<MeshRenderer>()
                .Where(r => r.enabled && r.gameObject.activeInHierarchy && Sane(r.bounds)).ToList();
            if (renderers.Count == 0) return fallback;
            var bounds = renderers[0].bounds;
            foreach (var r in renderers.Skip(1)) bounds.Encapsulate(r.bounds);
            var centre = bounds.center;
            centre.y = Mathf.Min(centre.y, bounds.min.y + 2.5f);
            return Vector3.Distance(centre, fallback) < 12f ? centre : fallback;
        }

        // Camera distance is 32 * 1.3^zoom tiles: zoom -6 is about 6 tiles, -2 about 19, 0 about 32.
        float ItemZoom(string name) => name.StartsWith("great") ? -1.6f : name.Contains("gate") ? -4.6f : name == "paper-lantern" ? -4.8f : -5.8f;
        // The street is dense, so small pieces are shot from higher up to clear their neighbours.
        float ItemTilt(string name) => name.StartsWith("great") ? 12f : 26f;
        // One close-up per kind of building; repeats ("-2", "-3") stay in the street shots only.
        var items = placed.Keys.Where(k => !System.Text.RegularExpressions.Regex.IsMatch(k, @"-\d+$")).OrderBy(k => k).ToList();
        var cycle = ctx.Get<IDayNightCycle>();

        // ---- Daytime stills ----------------------------------------------------------------------------------------------------
        if (!cycle.IsDaytime || cycle.HoursToNextStartOf(TimeOfDay.Nighttime) < 3f)
        {
            float toDay = cycle.HoursToNextStartOf(TimeOfDay.Daytime) + 2f;
            cycle.JumpTimeInHours(toDay);
            c.Evidence($"jumped {toDay:0.00} h to two hours after sunrise");
            yield return Wait.Frames(10);
        }
        foreach (float o in streetAngles)
            foreach (float v in new[] { 10f, 18f })
                foreach (var w in Still(dir, $"day-street-a{Mathf.Repeat(o, 360f):0}-v{v:0}", street, H(o), v, streetZoom)) yield return w;
        foreach (var w in Still(dir, "day-overview", street, H(-55f), 45f, streetZoom + 1.4f)) yield return w;
        foreach (var name in items)
            foreach (float o in new[] { -30f, 30f })
                foreach (var w in Still(dir, $"day-{name}-a{Mathf.Repeat(o, 360f):0}", Centre(name), H(o), ItemTilt(name), ItemZoom(name)))
                    yield return w;

        // ---- Sway clips ------------------------------------------------------------------------------------------------------
        // Aim points are fixed before a clip: re-measuring a swaying model every frame makes the camera wobble with it.
        var paperAt = placed.ContainsKey("paper-lantern") ? Centre("paper-lantern") : street;
        var treatedAt = placed.ContainsKey("treated-gate") ? Centre("treated-gate") : street;
        if (placed.ContainsKey("paper-lantern"))
            foreach (var w in Clip(dir, "clip-sway-paper", 150, i => Aim(paperAt, H(30f), 20f, -5.0f))) yield return w;
        if (placed.ContainsKey("treated-gate"))
            foreach (var w in Clip(dir, "clip-sway-treated", 150, i => Aim(treatedAt, H(-30f), 20f, -4.6f))) yield return w;

        // ---- Nightfall wave --------------------------------------------------------------------------------------------------
        float toNight = cycle.HoursToNextStartOf(TimeOfDay.Nighttime) - cycle.SecondsToHours(2f);
        cycle.JumpTimeInHours(Mathf.Max(0f, toNight));
        // The wave takes up to 30 s to cross the map, so start recording just before it reaches this street and stop once the
        // last lantern here has faded in.
        var mapSize = ctx.Get<Timberborn.MapStateSystem.MapSize>().TerrainSize2D;
        var delays = placed.Values.Select(b => NightfallWaveTiming.NightfallDelay(new Vector2Int(b.Coordinates.x, b.Coordinates.y), mapSize)).ToList();
        float waveFirst = delays.Min(), waveLast = delays.Max();
        float preRoll = Mathf.Max(0f, 2f + waveFirst - 1.5f);
        int waveFrames = Mathf.Max(120, Mathf.CeilToInt((Mathf.Min(waveFirst, 1.5f) + waveLast - waveFirst + NightfallWaveTiming.FadeSeconds + 2f) * Fps));
        c.Evidence($"jumped {toNight:0.00} h to 2 s before nightfall; wave reaches the street {waveFirst:0.0}-{waveLast:0.0} s after nightfall; "
                   + $"recording {waveFrames} frames after {preRoll:0.0} s");
        Aim(street, H(-20f), 24f, streetZoom + 0.6f);
        float rollFrom = Time.time;
        yield return Wait.Until(() => Time.time - rollFrom >= preRoll, 2f);
        foreach (var w in Clip(dir, "clip-wave", waveFrames, i => Aim(street, H(-20f), 24f, streetZoom + 0.6f))) yield return w;

        // ---- Dusk stills (half an hour after nightfall) ------------------------------------------------------------------------
        yield return Wait.Hours(0.5f);
        foreach (float o in streetAngles)
            foreach (float v in new[] { 10f, 18f })
                foreach (var w in Still(dir, $"dusk-street-a{Mathf.Repeat(o, 360f):0}-v{v:0}", street, H(o), v, streetZoom)) yield return w;
        foreach (var name in items)
            foreach (var w in Still(dir, $"dusk-{name}", Centre(name), H(30f), ItemTilt(name), ItemZoom(name)))
                yield return w;

        // ---- Promo moves at dusk -----------------------------------------------------------------------------------------------
        Vector3 axis3 = new Vector3(axis.x, axis.y, 0f);
        foreach (var w in Clip(dir, "clip-dolly", 240, i =>
                     Aim(World(streetGrid + axis3 * Mathf.Lerp(-streetLength / 2f - 3f, streetLength / 6f, i / 240f)), H(0f), 10f, -3.2f)))
            yield return w;
        string orbitTarget = placed.ContainsKey("great-wooden-gate") ? "great-wooden-gate" : placed.ContainsKey("great-metal-gate") ? "great-metal-gate" : null;
        var orbitAt = orbitTarget != null ? Centre(orbitTarget) : street;
        if (orbitTarget != null)
            foreach (var w in Clip(dir, "clip-orbit-great", 240, i => Aim(orbitAt, H(Mathf.Lerp(-60f, 60f, i / 240f)), 12f, -1.4f)))
                yield return w;
        foreach (var w in Clip(dir, "clip-crane", 180, i => Aim(street, H(-15f), Mathf.Lerp(50f, 12f, i / 180f), Mathf.Lerp(streetZoom + 1.6f, streetZoom - 0.2f, i / 180f))))
            yield return w;

        // ---- Deep night stills -------------------------------------------------------------------------------------------------
        yield return Wait.Hours(3f);
        foreach (float o in streetAngles)
            foreach (var w in Still(dir, $"night-street-a{Mathf.Repeat(o, 360f):0}", street, H(o), 14f, streetZoom)) yield return w;
        foreach (var name in items.Where(n => n.Contains("lantern")))
            foreach (var w in Still(dir, $"night-{name}", Centre(name), H(30f), ItemTilt(name), ItemZoom(name)))
                yield return w;

        c.Pass();
    }

    // Restores what the batch changed outside the game world.
    public void Restore()
    {
        Time.captureFramerate = 0;
        if (grabber != null) UnityEngine.Object.Destroy(grabber.gameObject);
        grabber = null;
        if (hiddenGui != null && !hiddenGui.GUIVisible) ToggleGui(hiddenGui);
        hiddenGui = null;
        if (camera != null) camera.FreeMode = cameraWasFree;
        camera = null;
        if (playerSway is bool value && swaySettings != null) swaySettings.WindSwingEnabledSetting.SetValue(value);
        playerSway = null;
    }

    // ---- Camera and capture ------------------------------------------------------------------------------------------------

    private void Aim(Vector3 worldPoint, float horizontal, float vertical, float zoom)
    {
        camera.MoveTargetTo(worldPoint);
        camera.HorizontalAngle = horizontal;
        camera.VerticalAngle = vertical;
        camera.ZoomLevel = zoom;
    }

    private IEnumerable<Wait> Still(string dir, string name, Vector3 at, float horizontal, float vertical, float zoom)
    {
        Runner.Log("showcase still " + name);
        Aim(at, horizontal, vertical, zoom);
        yield return Wait.Frames(4);
        ScreenCapture.CaptureScreenshot(Path.Combine(dir, name + ".png"));
        yield return Wait.Frames(3);
    }

    // Records frames at a fixed 30 fps of game time: captureFramerate locks deltaTime, so slow encoding doesn't skip motion.
    private IEnumerable<Wait> Clip(string dir, string name, int frames, Action<int> move)
    {
        Runner.Log("showcase clip " + name);
        string clipDir = Path.Combine(dir, name);
        Directory.CreateDirectory(clipDir);
        move(0);
        yield return Wait.Frames(4);
        Time.captureFramerate = Fps;
        int i = 0;
        var wait = Wait.Until(() =>
        {
            if (i >= frames) return true;
            move(i);
            grabber.Next = Path.Combine(clipDir, $"{i:0000}.jpg");
            i++;
            return false;
        }, 24f);
        yield return wait;
        yield return Wait.Frames(2);
        Time.captureFramerate = 0;
    }

    private sealed class FrameGrabber : MonoBehaviour
    {
        public string Next;

        private void Start() => StartCoroutine(Grab());

        private IEnumerator Grab()
        {
            var endOfFrame = new WaitForEndOfFrame();
            while (true)
            {
                yield return endOfFrame;
                if (Next == null) continue;
                var tex = ScreenCapture.CaptureScreenshotAsTexture();
                File.WriteAllBytes(Next, tex.EncodeToJPG(92));
                Destroy(tex);
                Next = null;
            }
        }
    }

    private void HideGui(BatchContext ctx)
    {
        var gui = ctx.Get<UIVisibilityManager>();
        if (gui.GUIVisible) ToggleGui(gui);
        hiddenGui = gui;
    }

    // The game hides its GUI only through the ToggleGUI key; its toggle method is private.
    private static void ToggleGui(UIVisibilityManager gui) =>
        typeof(UIVisibilityManager).GetMethod("ToggleGUIVisibility", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(gui, null);

    // Forced wind stops the game changing it; strength and direction have private setters.
    private static void ForceWind(BatchContext ctx, float strength, Vector2 direction)
    {
        var wind = ctx.Get<WindService>();
        if (!wind.IsForcedWind) wind.ToggleForcedWind();
        typeof(WindService).GetProperty(nameof(WindService.WindStrength))!.SetValue(wind, strength);
        typeof(WindService).GetProperty(nameof(WindService.WindDirection))!.SetValue(wind, direction.normalized);
        ctx.Setup($"Developer forced the wind to {strength} toward {direction.normalized}");
    }

    // ---- Site and placement ------------------------------------------------------------------------------------------------

    // A flat land rectangle that no building stands on (trees and bushes are allowed and cleared later). Green, irrigated
    // land photographs far better than the dry plain, so the most moist cells win; distance from the centre breaks ties.
    private static bool FindSite(BatchContext ctx, Vector3Int origin, out Vector3Int site)
    {
        var terrain = ctx.Get<ITerrainService>();
        var blocks = ctx.Get<IBlockService>();
        var moisture = ctx.Get<Timberborn.SoilMoistureSystem.ISoilMoistureService>();
        site = default;
        float best = float.MinValue;
        for (int sx = origin.x - 45; sx <= origin.x + 45; sx++)
        for (int sy = origin.y - 45; sy <= origin.y + 45; sy++)
        {
            float dist = Vector2.Distance(new Vector2(sx + SiteLength / 2f, sy + SiteWidth / 2f), new Vector2(origin.x, origin.y));
            if (dist < 8f) continue;
            if (!terrain.Contains(new Vector2Int(sx, sy))) continue;
            int h = terrain.GetTerrainHeightBelow(new Vector3Int(sx, sy, terrain.MaxTerrainHeight));
            bool ok = true;
            int moist = 0;
            for (int x = sx; ok && x < sx + SiteLength; x++)
            for (int y = sy; ok && y < sy + SiteWidth; y++)
            {
                var cell = new Vector3Int(x, y, h);
                ok = terrain.Contains(new Vector2Int(x, y))
                     && terrain.GetTerrainHeightBelow(new Vector3Int(x, y, terrain.MaxTerrainHeight)) == h
                     && blocks.GetObjectsAt(cell).All(o => o.GetComponent<NaturalResource>() != null);
                if (ok && moisture.SoilIsMoist(cell)) moist++;
            }
            if (!ok) continue;
            float score = moist * 100f - dist;
            if (score <= best) continue;
            best = score;
            site = new Vector3Int(sx, sy, h);
        }
        if (best > float.MinValue) ctx.Setup($"site score {best:0} ({SiteLength * SiteWidth} cells)");
        return best > float.MinValue;
    }

    // Terrain height per cell relative to the district centre (0-9, '-' below, '+' far above), 'B' where a building stands.
    private static string DumpHeights(BatchContext ctx, Vector3Int origin, int radius)
    {
        var terrain = ctx.Get<ITerrainService>();
        var blocks = ctx.Get<IBlockService>();
        var moisture = ctx.Get<Timberborn.SoilMoistureSystem.ISoilMoistureService>();
        var sb = new System.Text.StringBuilder($"origin {origin}; top row y={origin.y + radius}, left column x={origin.x - radius}\n");
        for (int y = origin.y + radius; y >= origin.y - radius; y--)
        {
            for (int x = origin.x - radius; x <= origin.x + radius; x++)
            {
                if (!terrain.Contains(new Vector2Int(x, y))) { sb.Append(' '); continue; }
                int h = terrain.GetTerrainHeightBelow(new Vector3Int(x, y, terrain.MaxTerrainHeight));
                bool building = blocks.GetObjectsAt(new Vector3Int(x, y, h)).Any(o => o.GetComponent<NaturalResource>() == null);
                bool moist = moisture.SoilIsMoist(new Vector3Int(x, y, h));
                int rel = h - origin.z;
                // Moist cells use letters (a = the centre's level), dry ones digits.
                sb.Append(building ? 'B' : rel < 0 ? (moist ? '~' : '-') : rel < 10 ? (char)((moist ? 'a' : '0') + rel) : '+');
            }
            sb.Append('\n');
        }
        return sb.ToString();
    }

    private static void ClearSite(BatchContext ctx, CaseScope c, Vector3Int site)
    {
        // Plants on the site and in a margin around it, so trees don't stand between the low cameras and the street.
        const int margin = 8;
        var blocks = ctx.Get<IBlockService>();
        var terrain = ctx.Get<ITerrainService>();
        var entities = ctx.Get<EntityService>();
        var doomed = new HashSet<BlockObject>();
        for (int x = site.x - margin; x < site.x + SiteLength + margin; x++)
        for (int y = site.y - margin; y < site.y + SiteWidth + margin; y++)
        {
            if (!terrain.Contains(new Vector2Int(x, y))) continue;
            int h = terrain.GetTerrainHeightBelow(new Vector3Int(x, y, terrain.MaxTerrainHeight));
            foreach (var o in blocks.GetObjectsAt(new Vector3Int(x, y, h)))
                if (o.GetComponent<NaturalResource>() != null) doomed.Add(o);
        }
        foreach (var o in doomed) entities.Delete(o);
        c.Setup($"Developer removed {doomed.Count} plants from the site and an {margin}-tile margin");
    }

    private static BlockObject PlaceAt(BatchContext ctx, CaseScope c, string templateName, Vector3Int at, Orientation turn, bool quiet = false)
    {
        var template = ctx.Get<TemplateNameMapper>().GetTemplate(templateName);
        var buildingSpec = template.GetSpec<BuildingSpec>();
        var unlocking = ctx.Get<BuildingUnlockingService>();
        if (buildingSpec != null && !unlocking.Unlocked(buildingSpec)) unlocking.UnlockIgnoringCost(buildingSpec);
        var blockSpec = template.GetSpec<BlockObjectSpec>();
        var previewPlacer = ctx.Get<PreviewPlacerFactory>().Create(template.GetSpec<PlaceableBlockObjectSpec>());
        try
        {
            var candidate = new Placement(at, turn, FlipMode.Unflipped);
            var buildable = previewPlacer.GetBuildableCoordinates(new[] { candidate }).ToList();
            if (buildable.Count == 0)
            {
                if (!quiet) c.Evidence($"could not place {templateName} at {at}");
                return null;
            }
            ctx.Get<BlockObjectPlacerService>().GetMatchingPlacer(blockSpec).Place(new EntitySetup.Builder(blockSpec.Blueprint), buildable[0]);
        }
        finally
        {
            previewPlacer.HideAllPreviews();
        }
        var placed = ctx.Get<EntityRegistry>().Entities.Select(e => e.GetComponent<BlockObject>())
            .FirstOrDefault(b => b != null && b.Coordinates == at && b.GetComponent<TemplateSpec>()?.IsNamed(templateName) == true);
        if (placed == null)
        {
            if (!quiet) c.Evidence($"{templateName} at {at} was placed but not found");
            return null;
        }
        var site = placed.GetComponent<ConstructionSite>();
        if (site != null)
        {
            if (buildingSpec != null)
                foreach (var good in buildingSpec.BuildingCost)
                    site.Inventory.GiveExistingIgnoringCapacityReservation(new GoodAmount(good.Id, good.Amount));
            site.FinishNow();
        }
        return placed;
    }
}
