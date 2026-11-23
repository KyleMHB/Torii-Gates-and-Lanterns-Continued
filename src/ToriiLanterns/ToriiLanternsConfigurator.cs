using Bindito.Core;
using Timberborn.BlueprintSystem;
using Timberborn.Illumination;
using Timberborn.TemplateInstantiation;
using UnityEngine;

namespace ToriiLanterns;

// The log line confirms in Player.log that the mod's code loaded into the game scene.
[Context("Game")]
internal class ToriiLanternsConfigurator : Configurator
{
    protected override void Configure()
    {
        Debug.Log("ToriiLanterns: configurator loaded");
        Bind<WindSwingAnimatorSettings>().AsSingleton();
        Bind<NightfallWaveLight>().AsTransient();
        Bind<WindSway>().AsTransient();
        MultiBind<TemplateModule>().ToProvider(ProvideTemplateModule).AsSingleton();
        MultiBind<IBlueprintModifierProvider>().To<ModdableToolGroupsModifierProvider>().AsSingleton();
    }

    private static TemplateModule ProvideTemplateModule()
    {
        var builder = new TemplateModule.Builder();
        // The same chain as the vanilla night-time light controller, so the lantern gets an Illuminator either way.
        builder.AddDecorator<ToriiNightfallWaveSpec, NightfallWaveLight>();
        builder.AddDecorator<NightfallWaveLight, Illuminator>();
        builder.AddDecorator<ToriiWindSwaySpec, WindSway>();
        return builder.Build();
    }
}

// Mod Settings lists a mod's settings in the main menu only if its owner is bound there too.
[Context("MainMenu")]
internal class ToriiLanternsMainMenuConfigurator : Configurator
{
    protected override void Configure()
    {
        Bind<WindSwingAnimatorSettings>().AsSingleton();
    }
}
