using ModSettings.Core;
using Timberborn.Modding;
using Timberborn.SettingsSystem;

namespace ToriiLanterns;

// Mod Settings stores each value under "ModSetting.<ModId>.<owner class>.<property>", so the class and property keep the
// original's names: a player's saved choice carries over. The loc keys are the original's, misspelling included.
// Public for the Dev Tests assembly.
public class WindSwingAnimatorSettings : ModSettingsOwner
{
    public WindSwingAnimatorSettings(ISettings settings, ModSettingsOwnerRegistry modSettingsOwnerRegistry, ModRepository modRepository)
        : base(settings, modSettingsOwnerRegistry, modRepository)
    {
    }

    public ModSetting<bool> WindSwingEnabledSetting { get; } = new(
        true,
        ModSettingDescriptor.CreateLocalized("minorunara.ToriiGatesLantern.SettingsDiscription")
            .SetLocalizedTooltip("minorunara.ToriiGatesLantern.SettingsTooltip"));

    public override string HeaderLocKey => "minorunara.ToriiGatesLantern.SettingsHeader";
    public override int Order => 10;
    // The original could only be changed from the main menu; sway reacts at once, so it can be changed in game too.
    public override ModSettingsContext ChangeableOn => ModSettingsContext.MainMenu | ModSettingsContext.Game;
    protected override string ModId => "ToriiLanterns";
}
