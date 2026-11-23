using System;
using System.Collections.Generic;
using System.Linq;
using Timberborn.BlueprintSystem;
using UnityEngine;

namespace ToriiLanterns;

// Optional compatibility with Moddable Tool Groups (Workshop 3612110827): with it loaded, the lanterns and gates move
// out of Decoration into two sub-groups inside it. The game deserializes blueprints strictly, so a shipped blueprint
// naming that mod's specs would throw without it; the specs are added here instead, only when its assembly is loaded.
// Without it the two groups have no buildings, and the vanilla bottom bar hides empty groups.
internal class ModdableToolGroupsModifierProvider : IBlueprintModifierProvider
{
    private const string AssemblyName = "ConfigurableToolGroups";
    private const string ParentGroupId = "Decoration";

    private static readonly Dictionary<string, string[]> TemplatesByGroupFile = new()
    {
        ["blockobjecttoolgroup.toriilanterns.lanterns"] = new[]
        {
            "IndoorLantern.FolkTails",
            "StreetLantern.Folktails",
            "GardenLantern.Folktails",
            "ModernLantern1.Folktails",
            "ModernLantern2.Folktails",
            "PaperLantern.Folktails",
        },
        ["blockobjecttoolgroup.toriilanterns.toriigates"] = new[]
        {
            "PrimitiveToriiGate.Folktails",
            "SimpleToriiGate.Folktails",
            "DemoToriiGate.Folktails",
            "TreatedToriiGate.Folktails",
            "IronToriiGate.IronTeeth",
            "HugeToriiGate.IronTeeth",
            "HugeToriiGate.Folktails",
        },
    };

    private readonly bool _enabled = AppDomain.CurrentDomain.GetAssemblies()
        .Any(assembly => assembly.GetName().Name == AssemblyName);

    public ModdableToolGroupsModifierProvider()
    {
        if (_enabled)
        {
            Debug.Log("ToriiLanterns: Moddable Tool Groups found, using the Lanterns and Torii Gates sub-groups");
        }
    }

    public string ModifierName => "ToriiLanterns Moddable Tool Groups compatibility";

    public IEnumerable<string> GetModifiers(string blueprintPath)
    {
        if (!_enabled)
        {
            yield break;
        }
        foreach (var (groupFile, templates) in TemplatesByGroupFile)
        {
            // Compared loosely: the bundle path's case and extension aren't something this mod controls.
            if (blueprintPath.IndexOf(groupFile, StringComparison.OrdinalIgnoreCase) >= 0)
            {
                Debug.Log($"ToriiLanterns: nesting {blueprintPath} under {ParentGroupId}");
                yield return CreateModifier(templates);
            }
        }
    }

    // DoNotIncludePlaceableToolGroup keeps each building out of Decoration itself, where it would otherwise appear twice.
    private static string CreateModifier(IEnumerable<string> templates)
    {
        var templateList = string.Join(", ", templates.Select(template => $"\"{template}\""));
        return "{"
               + $"\"ParentToolGroupSpec\": {{ \"ParentIds\": [\"{ParentGroupId}\"] }}, "
               + $"\"ToolGroupChildrenSpec\": {{ \"ChildrenToolsTemplateNames\": [{templateList}], "
               + "\"DoNotIncludePlaceableToolGroup\": true }"
               + "}";
    }
}
