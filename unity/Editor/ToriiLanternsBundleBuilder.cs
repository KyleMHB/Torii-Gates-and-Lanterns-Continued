using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace ToriiLanterns.BundleTools {
  // Batch-mode entry points for tools/build_bundle.py. The runner lays out the project: the game's Shaders.zip under
  // Shaders/ (outside any Editor folder, so the compiled shader graph goes into the bundle) and the original mod's
  // textures, with their .meta import settings, under Textures/.
  public static class ToriiLanternsBundleBuilder {

    private const string Root = "Assets/ToriiLanterns";
    private const string ShaderPath = Root + "/Shaders/EnvironmentURP.shadergraph";
    private const string TexturesDir = Root + "/Textures";
    // The game's AssetPathHelper keeps what follows "Resources/" and lowercases it, so these load as
    // "custommaterial/<name>" and "buildings/decorations/lantern/lights/<name>".
    private const string MaterialsDir = Root + "/AssetBundles/Resources/CustomMaterial";
    private const string LightsDir = Root + "/AssetBundles/Resources/Buildings/Decorations/Lantern/Lights";
    private const string BundleBaseName = "ToriiLanterns";

    private static readonly Color WarmLight = new(0.972549f, 0.8125054f, 0.22352937f, 1f);
    private static readonly Color RedLight = new(0.972549f, 0.34509805f, 0.22352937f, 1f);

    // Plain classes rather than records: Unity's profile lacks the IsExternalInit type that records need.
    private sealed class MaterialDefinition {
      public readonly string Name;
      public readonly Color Color;
      public readonly Dictionary<string, string> Textures;

      public MaterialDefinition(string name, Color color, Dictionary<string, string> textures) {
        Name = name;
        Color = color;
        Textures = textures;
      }
    }

    private sealed class LightDefinition {
      public readonly string Name;
      public readonly Vector3 Position;
      public readonly Vector3 Scale;
      public readonly Color Color;
      public readonly float Intensity;
      public readonly float Range;
      public readonly float SpotAngle;
      public readonly float InnerSpotAngle;

      public LightDefinition(string name, Vector3 position, Vector3 scale, Color color, float intensity, float range,
                             float spotAngle, float innerSpotAngle) {
        Name = name;
        Position = position;
        Scale = scale;
        Color = color;
        Intensity = intensity;
        Range = range;
        SpotAngle = spotAngle;
        InnerSpotAngle = innerSpotAngle;
      }
    }

    // Values from docs/research/original-mod-inventory.md, sections 1.3 and 5.4. Only properties the EnvironmentURP
    // graph declares are set; the original's _BumpScale, _Parallax, _ParallaxMap, _Glossiness and _Cull belonged to
    // stale Standard/Lit slots that the graph does not read.
    private static readonly MaterialDefinition[] Materials = {
        new("PaperLantern", Color.white, new() {
            ["_MainTex"] = "WIndowsAtlasPaper_D", ["_BumpMap"] = "Paper_N.Folktails",
            ["_AmbientOcclusion"] = "WIndowsAtlas_AO", ["_LightingMap"] = "WIndowsAtlas_E" }),
        new("PaperLanternRed", Color.white, new() {
            ["_MainTex"] = "LanternRed_D", ["_BumpMap"] = "Paper_N.Folktails", ["_LightingMap"] = "LanternRed_E" }),
        new("FactionLogoTorii", Color.white, new() {
            ["_MainTex"] = "FactionLogo", ["_BumpMap"] = "FactionLogo_N", ["_AmbientOcclusion"] = "FactionLogo_AO" }),
        new("HugeToriiMetal", new Color(0.621f, 0.507f, 0.537f, 1f), new() {
            ["_MainTex"] = "BaseMetal_D2", ["_BumpMap"] = "BaseMetal_N", ["_AmbientOcclusion"] = "BaseMetal_AO",
            ["_MetallicGlossMap"] = "BaseMetal_M" }),
    };

    private static readonly LightDefinition[] Lights = {
        new("IndoorLanternLight", new(0.494f, 0.265f, 0.119f), Vector3.one * 1.6666665f, WarmLight, 0.2f, 1f,
            120.40833f, 39.282547f),
        new("StreetLanternLight", new(0.499f, 0.607f, 0.165f), Vector3.one, WarmLight, 0.5f, 1f, 160.03073f,
            41.61328f),
        new("GardenLanternLight", new(0.499f, 1.14f, 0.113f), Vector3.one, WarmLight, 0.5f, 1.4f, 160.03073f,
            41.61328f),
        new("ModernLantern1Light", new(0.499f, 1.469f, 0.379f), Vector3.one, WarmLight, 0.8f, 2f, 65.97604f, 0f),
        new("ModernLantern2Light", new(0.499f, 1.469f, 0.379f), Vector3.one, WarmLight, 0.8f, 2f, 65.97604f, 0f),
        new("PaperLanternLight", new(0.566f, 0.919f, 1.497f), Vector3.one, RedLight, 0.3f, 1.4f, 179f, 0f),
    };

    private static readonly (BuildTarget Target, string Suffix)[] Targets = {
        (BuildTarget.StandaloneWindows64, "_win"),
        (BuildTarget.StandaloneOSX, "_mac"),
    };

    public static void Build() {
      var outputDir = GetArgument("-toriiOutput");
      var assetPaths = CreateMaterials().Concat(CreateLightPrefabs()).ToArray();
      AssetDatabase.SaveAssets();
      foreach (var (target, suffix) in Targets) {
        var targetDir = Path.Combine(outputDir, suffix.TrimStart('_'));
        Directory.CreateDirectory(targetDir);
        var build = new AssetBundleBuild {
            assetBundleName = BundleBaseName + suffix,
            assetNames = assetPaths,
        };
        var manifest = BuildPipeline.BuildAssetBundles(targetDir, new[] { build },
                                                       BuildAssetBundleOptions.ChunkBasedCompression
                                                       | BuildAssetBundleOptions.StrictMode, target);
        if (manifest == null) {
          throw new InvalidOperationException($"Bundle build failed for {target}");
        }
        Debug.Log($"[ToriiLanterns] Built {BundleBaseName}{suffix} for {target} in {targetDir}");
      }
    }

    // Loads each built bundle back and logs what the game will see. The _mac bundle is only checked for existence,
    // because a macOS bundle cannot be loaded by the Windows editor.
    public static void Inspect() {
      var outputDir = GetArgument("-toriiOutput");
      Debug.Log($"[ToriiLanterns] Graphics device: {SystemInfo.graphicsDeviceType}");
      var macBundle = Path.Combine(outputDir, "mac", (BundleBaseName + "_mac").ToLowerInvariant());
      Debug.Log($"[ToriiLanterns] mac bundle exists: {File.Exists(macBundle)} ({macBundle})");
      var winBundle = Path.Combine(outputDir, "win", (BundleBaseName + "_win").ToLowerInvariant());
      var bundle = AssetBundle.LoadFromFile(winBundle);
      if (bundle == null) {
        throw new InvalidOperationException($"Could not load {winBundle}");
      }
      try {
        foreach (var assetName in bundle.GetAllAssetNames()) {
          Debug.Log($"[ToriiLanterns] asset {assetName} -> game path {GamePath(assetName)}");
        }
        foreach (var material in bundle.LoadAllAssets<Material>()) {
          LogMaterial(material);
        }
        foreach (var prefab in bundle.LoadAllAssets<GameObject>()) {
          LogPrefab(prefab);
        }
      } finally {
        bundle.Unload(true);
      }
    }

    private static IEnumerable<string> CreateMaterials() {
      var shader = AssetDatabase.LoadAssetAtPath<Shader>(ShaderPath)
                   ?? throw new InvalidOperationException($"Shader not found at {ShaderPath}");
      Directory.CreateDirectory(MaterialsDir);
      foreach (var definition in Materials) {
        var material = new Material(shader) { name = definition.Name };
        material.SetColor("_Color", definition.Color);
        foreach (var entry in definition.Textures) {
          var property = entry.Key;
          var textureName = entry.Value;
          var texturePath = $"{TexturesDir}/{textureName}.png";
          var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(texturePath)
                        ?? throw new InvalidOperationException($"Texture not found at {texturePath}");
          if (!material.HasProperty(property)) {
            throw new InvalidOperationException($"{shader.name} has no {property}");
          }
          material.SetTexture(property, texture);
        }
        var path = $"{MaterialsDir}/{definition.Name}.mat";
        AssetDatabase.DeleteAsset(path);
        AssetDatabase.CreateAsset(material, path);
        yield return path;
      }
    }

    private static IEnumerable<string> CreateLightPrefabs() {
      Directory.CreateDirectory(LightsDir);
      foreach (var definition in Lights) {
        // TemplateAttachments overwrites the attached root's local position and rotation with the blueprint's, so
        // the root stays at identity and the light sits on a child with the original's local transform.
        var root = new GameObject(definition.Name);
        var child = new GameObject("SpotLight");
        child.transform.SetParent(root.transform, false);
        child.transform.SetLocalPositionAndRotation(definition.Position, Quaternion.Euler(90f, 0f, 0f));
        child.transform.localScale = definition.Scale;
        var light = child.AddComponent<Light>();
        light.type = LightType.Spot;
        light.color = definition.Color;
        light.intensity = definition.Intensity;
        light.range = definition.Range;
        light.spotAngle = definition.SpotAngle;
        light.innerSpotAngle = definition.InnerSpotAngle;
        light.shadows = LightShadows.None;
        light.renderMode = LightRenderMode.ForcePixel;
        light.lightmapBakeType = LightmapBakeType.Realtime;
        if (!child.TryGetComponent<UniversalAdditionalLightData>(out _)) {
          child.AddComponent<UniversalAdditionalLightData>();
        }
        var path = $"{LightsDir}/{definition.Name}.prefab";
        PrefabUtility.SaveAsPrefabAsset(root, path);
        UnityEngine.Object.DestroyImmediate(root);
        yield return path;
      }
    }

    private static void LogMaterial(Material material) {
      var shader = material.shader;
      var textures = string.Join(", ", shader == null
          ? Array.Empty<string>()
          : Enumerable.Range(0, shader.GetPropertyCount())
              .Where(i => shader.GetPropertyType(i) == ShaderPropertyType.Texture)
              .Select(i => shader.GetPropertyName(i))
              .Select(p => $"{p}={(material.GetTexture(p) is { } t ? t.name : "-")}"));
      Debug.Log($"[ToriiLanterns] material {material.name}: shader '{shader?.name}', "
                + $"supported {shader != null && shader.isSupported}, passes {material.passCount}, "
                + $"_Color {material.GetColor("_Color")}, textures [{textures}]");
    }

    private static void LogPrefab(GameObject prefab) {
      foreach (var light in prefab.GetComponentsInChildren<Light>(true)) {
        var t = light.transform;
        Debug.Log($"[ToriiLanterns] prefab {prefab.name} root {prefab.transform.localPosition} "
                  + $"{prefab.transform.localEulerAngles}: light '{light.name}' {light.type} "
                  + $"pos {t.localPosition.ToString("F3")} euler {t.localEulerAngles.ToString("F1")} "
                  + $"color {light.color} intensity {light.intensity} range {light.range} "
                  + $"spot {light.spotAngle} inner {light.innerSpotAngle} shadows {light.shadows} "
                  + $"renderMode {light.renderMode} enabled {light.enabled} "
                  + $"components [{string.Join(", ", light.GetComponents<Component>().Select(c => c.GetType().Name))}]");
      }
    }

    // The same rule as the game's AssetPathHelper.NormalizeAssetPath.
    private static string GamePath(string assetName) {
      var path = assetName.Replace('\\', '/').ToLowerInvariant();
      var index = path.IndexOf("/resources/", StringComparison.Ordinal);
      if (index >= 0) {
        path = path.Substring(index + "/resources/".Length);
      }
      return Path.ChangeExtension(path, null);
    }

    private static string GetArgument(string name) {
      var args = Environment.GetCommandLineArgs();
      var index = Array.IndexOf(args, name);
      if (index < 0 || index + 1 >= args.Length) {
        throw new ArgumentException($"Missing {name} <path>");
      }
      return args[index + 1];
    }

  }
}
