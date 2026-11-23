using Bindito.Core;
using UnityEngine;

namespace ToriiLanterns;

// Empty for now: later tickets bind the wave and sway components here. The log line confirms in Player.log that the
// mod's code loaded into the game scene.
[Context("Game")]
internal class ToriiLanternsConfigurator : Configurator
{
    protected override void Configure()
    {
        Debug.Log("ToriiLanterns: configurator loaded");
    }
}
