using Bindito.Core;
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
        Bind<NightfallWaveLight>().AsTransient();
        MultiBind<TemplateModule>().ToProvider(ProvideTemplateModule).AsSingleton();
    }

    private static TemplateModule ProvideTemplateModule()
    {
        var builder = new TemplateModule.Builder();
        // The same chain as the vanilla night-time light controller, so the lantern gets an Illuminator either way.
        builder.AddDecorator<ToriiNightfallWaveSpec, NightfallWaveLight>();
        builder.AddDecorator<NightfallWaveLight, Illuminator>();
        return builder.Build();
    }
}
