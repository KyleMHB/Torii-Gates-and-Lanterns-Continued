using System.Collections.Generic;
using System.Linq;
using Timberborn.BaseComponentSystem;
using Timberborn.BlockSystem;
using Timberborn.Illumination;
using Timberborn.MapStateSystem;
using Timberborn.SingletonSystem;
using Timberborn.TimeSystem;
using UnityEngine;

namespace ToriiLanterns;

// Replaces the vanilla night-time light controller on a lantern: at nightfall the lantern waits its place in the wave,
// then fades in; at dawn it waits a random moment, then fades out. The Illuminator is on while any toggle is on, so a
// lantern carrying this must not also carry NightTimeLightControllerSpec.
internal class NightfallWaveLight : BaseComponent, IAwakableComponent, IUpdatableComponent, IFinishedStateListener
{
    private enum Phase { Idle, WaitingToFadeIn, FadingIn, WaitingToFadeOut, FadingOut }

    private readonly EventBus _eventBus;
    private readonly IDayNightCycle _dayNightCycle;
    private readonly MapSize _mapSize;

    private Illuminator _illuminator;
    private IlluminatorToggle _toggle;
    // Each attached light with its modelled intensity. IlluminatorLightObjects only switches lights on and off, so the
    // fade scales their intensity here. Empty when the lantern has no light objects.
    private List<(Light Light, float BaseIntensity)> _lights;
    private Phase _phase;
    // When the current phase began, in scaled game time, so waits and fades stop while the game is paused.
    private float _startedAt;
    private float _delay;
    private float _strength = 1f;
    private float _fadeOutFrom;

    public NightfallWaveLight(EventBus eventBus, IDayNightCycle dayNightCycle, MapSize mapSize)
    {
        _eventBus = eventBus;
        _dayNightCycle = dayNightCycle;
        _mapSize = mapSize;
    }

    public void Awake()
    {
        _illuminator = GetComponent<Illuminator>();
        // Update runs only while a wave or fade is in progress.
        DisableComponent();
    }

    // Also runs when a save loads a finished lantern, so a lantern loaded or finished at night lights at once.
    public void OnEnterFinishedState()
    {
        // One toggle for the lantern's life: a fresh toggle per finish would leave the old one's turned-on count behind.
        _toggle ??= _illuminator.CreateToggle();
        // Finished-state listeners run after every component's InitializeEntity, so the light objects are filled by now.
        _lights ??= CollectLights();
        _eventBus.Register(this);
        SnapTo(_dayNightCycle.IsNighttime);
    }

    public void OnExitFinishedState()
    {
        _eventBus.Unregister(this);
        SnapTo(false);
    }

    [OnEvent]
    public void OnNighttimeStart(NighttimeStartEvent nighttimeStartEvent)
    {
        var coordinates = GetComponent<BlockObject>().Coordinates;
        Begin(Phase.WaitingToFadeIn, NightfallWaveTiming.NightfallDelay(new Vector2Int(coordinates.x, coordinates.y), _mapSize.TerrainSize2D));
    }

    [OnEvent]
    public void OnDaytimeStart(DaytimeStartEvent daytimeStartEvent)
    {
        Begin(Phase.WaitingToFadeOut, NightfallWaveTiming.DawnDelay());
    }

    public void Update()
    {
        // Elapsed from a timestamp, not summed deltaTime: a lantern whose Update already runs (the paper lantern's sway)
        // gets one in the frame the event fired, and that frame's deltaTime, up to half a second when a fast-speed time
        // jump reaches nightfall, would start it early.
        float elapsed = Time.time - _startedAt;
        switch (_phase)
        {
            case Phase.WaitingToFadeIn when elapsed >= _delay:
                // Strength first: TurnOn applies the stored strength, so the other order flashes at full for a frame.
                ApplyStrength(0f);
                _toggle.TurnOn();
                Begin(Phase.FadingIn, 0f);
                break;
            case Phase.WaitingToFadeOut when elapsed >= _delay:
                // Dawn may have come part-way through a fade-in, so fade down from the strength reached, not from full.
                _fadeOutFrom = _strength;
                Begin(Phase.FadingOut, 0f);
                break;
            case Phase.FadingIn:
                float fadedIn = Mathf.Clamp01(elapsed / NightfallWaveTiming.FadeSeconds);
                ApplyStrength(fadedIn);
                if (fadedIn >= 1f) SnapTo(true);
                break;
            case Phase.FadingOut:
                float progress = Mathf.Clamp01(elapsed / NightfallWaveTiming.FadeSeconds);
                ApplyStrength(NightfallWaveTiming.FadeOutStrength(_fadeOutFrom, progress));
                if (progress >= 1f) SnapTo(false);
                break;
        }
    }

    private void Begin(Phase phase, float delay)
    {
        _phase = phase;
        _delay = delay;
        _startedAt = Time.time;
        EnableComponent();
    }

    // Ends any wave or fade with the light fully on or off. Strength and light intensity go back to full either way, so
    // the next switch-on that does not fade is not stuck dim.
    private void SnapTo(bool on)
    {
        _phase = Phase.Idle;
        ApplyStrength(1f);
        _toggle?.Toggle(on);
        DisableComponent();
    }

    private void ApplyStrength(float strength)
    {
        _strength = strength;
        _illuminator.SetStrength(strength);
        if (_lights == null) return;
        foreach (var (light, baseIntensity) in _lights) light.intensity = baseIntensity * strength;
    }

    private List<(Light, float)> CollectLights()
    {
        var lightObjects = GetComponent<IlluminatorLightObjects>();
        var spec = GetComponent<IlluminatorLightObjectsSpec>();
        if (lightObjects == null || spec == null) return new List<(Light, float)>();
        return spec.AttachmentIds.SelectMany(id => lightObjects.GetLights(id)).Select(l => (l, l.intensity)).ToList();
    }
}
