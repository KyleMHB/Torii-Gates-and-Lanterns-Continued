using System.Collections.Generic;
using System.Linq;
using Timberborn.BaseComponentSystem;
using Timberborn.BlockSystem;
using Timberborn.Common;
using Timberborn.EntitySystem;
using Timberborn.TemplateSystem;
using Timberborn.TimeSystem;
using Timberborn.WindSystem;
using UnityEngine;

namespace ToriiLanterns;

// Sways a finished building's hanging parts with the wind: as in the original, each node turns toward the wind, leans
// away from it and swings across it. The original wrote that as an absolute world rotation, losing the building's
// orientation and each node's modelled pose; here the turn is applied on top of the node's rest rotation in its parent's
// frame, so it follows the building's orientation and strips on any building lean about the same across-wind axis.
// Update runs only while the building is finished and the setting is on; turning the setting off returns the nodes to rest.
internal class WindSway : BaseComponent, IAwakableComponent, IUpdatableComponent, IInitializableEntity, IFinishedStateListener
{
    private sealed class Node
    {
        public Transform Transform;
        public Quaternion Rest;
        public float Speed;
        public float Phase;
        public float Amplitude;
        public float Tilt;
    }

    private readonly WindService _windService;
    private readonly NonlinearAnimationManager _nonlinearAnimationManager;
    private readonly WindSwingAnimatorSettings _settings;
    private readonly List<Node> _nodes = new();

    private ToriiWindSwaySpec _spec;
    private bool _finished;

    public WindSway(WindService windService, NonlinearAnimationManager nonlinearAnimationManager, WindSwingAnimatorSettings settings)
    {
        _windService = windService;
        _nonlinearAnimationManager = nonlinearAnimationManager;
        _settings = settings;
    }

    public void Awake()
    {
        _spec = GetComponent<ToriiWindSwaySpec>();
        DisableComponent();
    }

    public void InitializeEntity()
    {
        // The gate's spec names #Finished because its TimbermeshSpec sits directly on #Finished (the original's #Finished/Model).
        // FindChildTransform throws when the child is missing; a blueprint naming the wrong parent should cost only the sway.
        var parent = GameObject.GetAllChildren().FirstOrDefault(c => c.name == _spec.Parent);
        if (parent == null)
        {
            Debug.LogError($"[ToriiLanterns] {GetComponent<TemplateSpec>()?.TemplateName ?? Name}: wind sway parent {_spec.Parent} not found, so nothing sways");
            return;
        }
        foreach (var child in parent.GetAllChildren().Where(c => c.name.StartsWith(_spec.NodePrefix)))
        {
            _nodes.Add(new Node
            {
                Transform = child.transform,
                Rest = child.transform.localRotation,
                Speed = _spec.Speed * Random.Range(0.8f, 1.2f),
                Phase = Random.Range(0f, 2f * Mathf.PI),
                Amplitude = _spec.Amplitude,
            });
        }
    }

    // Deleting a finished building also exits the finished state, so the subscription never outlives the building.
    public void OnEnterFinishedState()
    {
        _finished = true;
        _settings.WindSwingEnabledSetting.ValueChanged += OnSettingChanged;
        Refresh();
    }

    public void OnExitFinishedState()
    {
        _finished = false;
        _settings.WindSwingEnabledSetting.ValueChanged -= OnSettingChanged;
        Refresh();
    }

    private void OnSettingChanged(object sender, bool enabled) => Refresh();

    private void Refresh()
    {
        if (_finished && _settings.WindSwingEnabledSetting.Value)
        {
            EnableComponent();
            return;
        }
        DisableComponent();
        foreach (var node in _nodes)
        {
            node.Transform.localRotation = node.Rest;
            node.Tilt = 0f;
            node.Amplitude = _spec.Amplitude;
        }
    }

    public void Update()
    {
        // Animation time, as vanilla wind animators use: it stops while paused and grows slower than game speed.
        float deltaTime = Time.deltaTime * _nonlinearAnimationManager.SpeedMultiplier;
        float strength = EffectiveStrength();
        // The angle convention of vanilla WindRotationAnimator, so sway agrees with weathervanes and windmills.
        Quaternion toWind = Quaternion.Euler(0f, Vector2.SignedAngle(Vector2.down, _windService.WindDirection), 0f);
        float targetAmplitude = Mathf.Lerp(_spec.Amplitude, _spec.MaxAmplitude, strength);
        float settle = Mathf.Clamp01(deltaTime * 2f);
        foreach (var node in _nodes)
        {
            node.Tilt = Mathf.Lerp(node.Tilt, strength * _spec.MaxTilt, settle);
            node.Amplitude = Mathf.Lerp(node.Amplitude, targetAmplitude, settle);
            // Phase advances rather than being read from the clock, so a change in wind speed does not jump the swing.
            node.Phase = Mathf.Repeat(node.Phase + deltaTime * node.Speed * (1f + strength), 2f * Mathf.PI);
            float swing = Mathf.Sin(node.Phase) * node.Amplitude * strength;
            // Face the wind, then lean and swing about the axis across it, as the original did.
            Quaternion worldSway = toWind * Quaternion.AngleAxis(node.Tilt, Vector3.left) * Quaternion.AngleAxis(swing, Vector3.right);
            Quaternion parentRotation = node.Transform.parent.rotation;
            node.Transform.localRotation = Quaternion.Inverse(parentRotation) * worldSway * parentRotation * node.Rest;
        }
    }

    // Wind strength from 0 to 1, rescaled so the threshold counts as calm.
    private float EffectiveStrength()
    {
        float strength = Mathf.Min(_windService.WindStrength, 1f);
        if (strength <= _spec.Threshold) return 0f;
        return (strength - _spec.Threshold) / (1f - _spec.Threshold);
    }
}
