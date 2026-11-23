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
    private Phase _phase;
    private float _elapsed;
    private float _delay;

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
        _elapsed += Time.deltaTime;
        switch (_phase)
        {
            case Phase.WaitingToFadeIn when _elapsed >= _delay:
                // Strength first: TurnOn applies the stored strength, so the other order flashes at full for a frame.
                _illuminator.SetStrength(0f);
                _toggle.TurnOn();
                Begin(Phase.FadingIn, 0f);
                break;
            case Phase.WaitingToFadeOut when _elapsed >= _delay:
                Begin(Phase.FadingOut, 0f);
                break;
            case Phase.FadingIn:
                float fadedIn = Mathf.Clamp01(_elapsed / NightfallWaveTiming.FadeSeconds);
                _illuminator.SetStrength(fadedIn);
                if (fadedIn >= 1f) SnapTo(true);
                break;
            case Phase.FadingOut:
                float fadedOut = Mathf.Clamp01(_elapsed / NightfallWaveTiming.FadeSeconds);
                _illuminator.SetStrength(1f - fadedOut);
                if (fadedOut >= 1f) SnapTo(false);
                break;
        }
    }

    private void Begin(Phase phase, float delay)
    {
        _phase = phase;
        _delay = delay;
        _elapsed = 0f;
        EnableComponent();
    }

    // Ends any wave or fade with the light fully on or off. Strength goes back to full either way, so the next switch-on
    // that does not fade is not stuck dim.
    private void SnapTo(bool on)
    {
        _phase = Phase.Idle;
        _illuminator.SetStrength(1f);
        _toggle?.Toggle(on);
        DisableComponent();
    }
}
