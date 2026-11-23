"""Build the ToriiLanterns asset bundles headless with Unity.

Generates a small Unity project from the upstream modding kit's packages, project settings and URP assets, adds the
game's Shaders.zip, the original mod's material textures and unity/Editor/*.cs, then runs the editor in batch mode to
build toriilanterns_win and toriilanterns_mac and to log what the Windows bundle contains. The bundles land in
unity/Build/AssetBundles/ (ignored); the production build deploys them from there.

The kit itself is not built in: its sample mods and AssetsManagement scripts need the game's DLLs, and a compile
error stops batch mode before -executeMethod runs.

Paths come from the untracked Timberborn.local.props (environment variables of the same name override them):
  UnityEditorPath    Unity.exe of the game's Unity version (6000.5.11f1)
  ModdingKitPath     a clone of mechanistry/timberborn-modding at that version
  TimberbornPath     the game install, for StreamingAssets/Modding/Shaders.zip
  OriginalModPath    the read-only clone of the original mod (Assets/Mods/Lantern)
  BundleProjectPath  optional; where the generated Unity project lives (default: beside the kit)

Usage: python tools/build_bundle.py [build|inspect|all]   (default: all)
"""
from pathlib import Path
import filecmp
import os
import re
import shutil
import subprocess
import sys
import zipfile

ROOT = Path(__file__).resolve().parents[1]
LOCAL_PROPS = ROOT / "Timberborn.local.props"
EDITOR_SCRIPTS = ROOT / "unity" / "Editor"
COLLECTED = ROOT / "unity" / "Build" / "AssetBundles"
# Lowercase, as Unity names the bundles. The game adopts a bundle an earlier scene already loaded only when the file name
# equals AssetBundle.name; a differently cased file is loaded a second time and the game crashes on the duplicate.
BUNDLE_NAMES = {"win": "toriilanterns_win", "mac": "toriilanterns_mac"}

TEXTURES = [
    "WIndowsAtlasPaper_D", "Paper_N.Folktails", "WIndowsAtlas_AO", "WIndowsAtlas_E",
    "LanternRed_D", "LanternRed_E",
    "FactionLogo", "FactionLogo_N", "FactionLogo_AO",
    "BaseMetal_D2", "BaseMetal_N", "BaseMetal_AO", "BaseMetal_M",
]


def setting(name, default=None):
    if os.environ.get(name):
        return os.environ[name]
    if LOCAL_PROPS.is_file():
        match = re.search(rf"<{name}>(.*?)</{name}>", LOCAL_PROPS.read_text(encoding="utf-8"), re.S)
        if match:
            return match.group(1).strip()
    if default is not None:
        return default
    sys.exit(f"{name} not set: add <{name}> to {LOCAL_PROPS} or set the environment variable")


def copy_if_changed(source, destination):
    """Copies only changed files, so Unity does not reimport unchanged assets."""
    destination.parent.mkdir(parents=True, exist_ok=True)
    if not destination.exists() or not filecmp.cmp(source, destination, shallow=False):
        shutil.copy2(source, destination)


def copy_tree(source, destination):
    for path in source.rglob("*"):
        if path.is_file():
            copy_if_changed(path, destination / path.relative_to(source))


def prepare_project(project):
    kit = Path(setting("ModdingKitPath"))
    game = Path(setting("TimberbornPath"))
    original = Path(setting("OriginalModPath", r"E:\Coding\Timberborn\_research\timberborn-modding\Assets\Mods\Lantern"))
    for required in (kit / "ProjectSettings", game, original):
        if not required.exists():
            sys.exit(f"not found: {required}")

    copy_tree(kit / "ProjectSettings", project / "ProjectSettings")
    for name in ("manifest.json", "packages-lock.json"):
        copy_if_changed(kit / "Packages" / name, project / "Packages" / name)
    copy_tree(kit / "Assets" / "Rendering", project / "Assets" / "Rendering")
    copy_if_changed(kit / "Assets" / "Rendering.meta", project / "Assets" / "Rendering.meta")

    shaders = project / "Assets" / "ToriiLanterns" / "Shaders"
    shaders.mkdir(parents=True, exist_ok=True)
    with zipfile.ZipFile(game / "Timberborn_Data" / "StreamingAssets" / "Modding" / "Shaders.zip") as archive:
        for entry in archive.infolist():
            if entry.is_dir():
                continue
            target = shaders / entry.filename
            data = archive.read(entry)
            if not target.exists() or target.read_bytes() != data:
                target.parent.mkdir(parents=True, exist_ok=True)
                target.write_bytes(data)

    textures = project / "Assets" / "ToriiLanterns" / "Textures"
    source_textures = original / "AssetBundles" / "Resources" / "CustomMaterial"
    for name in TEXTURES:
        for suffix in (".png", ".png.meta"):
            copy_if_changed(source_textures / (name + suffix), textures / (name + suffix))

    editor = project / "Assets" / "ToriiLanterns" / "Editor"
    for script in EDITOR_SCRIPTS.glob("*.cs"):
        copy_if_changed(script, editor / script.name)


def run_unity(project, method, log, graphics):
    unity = setting("UnityEditorPath")
    args = [unity, "-batchmode", "-quit", "-projectPath", str(project), "-executeMethod", method,
            "-toriiOutput", str(project / "BundleOutput"), "-logFile", str(log)]
    if not graphics:
        args.insert(2, "-nographics")
    print(f"running {method}; log: {log}", flush=True)
    result = subprocess.run(args)
    lines = log.read_text(encoding="utf-8", errors="replace").splitlines() if log.exists() else []
    for line in lines:
        if "[ToriiLanterns]" in line:
            print(line[line.index("[ToriiLanterns]"):])
    if result.returncode != 0:
        errors = [line for line in lines if re.search(r"error|exception|aborting", line, re.I)]
        print("\n".join(errors[-30:]))
        sys.exit(f"Unity exited with {result.returncode}; see {log}")


def collect(project):
    COLLECTED.mkdir(parents=True, exist_ok=True)
    for platform, name in BUNDLE_NAMES.items():
        built = project / "BundleOutput" / platform / name
        if not built.is_file():
            sys.exit(f"missing bundle: {built}")
        # Windows keeps an existing file's case when overwriting it, so an older ToriiLanterns_win goes first.
        (COLLECTED / name).unlink(missing_ok=True)
        shutil.copy2(built, COLLECTED / name)
        print(f"collected {COLLECTED / name} ({built.stat().st_size} bytes)")


def main():
    step = sys.argv[1] if len(sys.argv) > 1 else "all"
    if step not in ("build", "inspect", "all"):
        sys.exit(__doc__)
    kit = Path(setting("ModdingKitPath"))
    project = Path(setting("BundleProjectPath", str(kit.parent / "toriilanterns-bundle-project")))
    logs = project / "Logs"
    logs.mkdir(parents=True, exist_ok=True)
    prepare_project(project)
    if step in ("build", "all"):
        run_unity(project, "ToriiLanterns.BundleTools.ToriiLanternsBundleBuilder.Build", logs / "build.log", False)
        collect(project)
    if step in ("inspect", "all"):
        # With graphics, so shader.isSupported reflects a real device rather than the null one.
        run_unity(project, "ToriiLanterns.BundleTools.ToriiLanternsBundleBuilder.Inspect", logs / "inspect.log", True)


if __name__ == "__main__":
    main()
