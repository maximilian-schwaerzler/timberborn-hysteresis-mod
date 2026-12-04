using Timberborn.Automation;
using Timberborn.AutomationBuildings;
using Timberborn.BaseComponentSystem;
using Timberborn.EntitySystem;
using Timberborn.Persistence;
using Timberborn.WorldPersistence;
using UnityEngine;

namespace HysteresisMod {
  /// <summary>
  /// Shared hysteresis logic for vanilla sensors that compare one measured value with one
  /// threshold. When enabled, the output switches on when the value reaches the "switch on"
  /// threshold and only switches off again once it reaches the "switch off" threshold; in
  /// between it keeps its last state. When disabled, the vanilla sensor runs unchanged.
  /// <para>
  /// Some sensors measure different units depending on their mode (e.g. the Power Meter's
  /// horsepower vs. battery percentage). Each unit gets its own pair of thresholds, called a
  /// channel, just like the vanilla sensors keep separate thresholds per unit.
  /// </para>
  /// </summary>
  public abstract class HysteresisSensor : BaseComponent,
                                           IAwakableComponent,
                                           IInitializableEntity,
                                           IPersistentEntity {

    private static readonly PropertyKey<bool> EnabledKey = new("Enabled");
    private static readonly PropertyKey<bool> LatchedStateKey = new("LatchedState");
    private static readonly PropertyKey<bool> StartStateKey = new("StartState");

    private Automator _automator;
    private float?[] _rawOnThresholds;
    private float?[] _rawOffThresholds;
    private ComponentKey _componentKey;

    public bool HysteresisEnabled { get; private set; }

    /// <summary>The output state the band currently holds.</summary>
    public bool LatchedState { get; private set; }

    /// <summary>
    /// State the band takes when hysteresis is switched on or reset while the value is
    /// inside the band. Outside the band the thresholds decide immediately.
    /// </summary>
    public bool StartState { get; private set; }

    /// <summary>Threshold at which the output switches on (current channel).</summary>
    public float OnThreshold => ClampThreshold(_rawOnThresholds[Channel] ?? VanillaThreshold);

    /// <summary>Threshold at which the output switches off (current channel).</summary>
    public float OffThreshold => ClampThreshold(_rawOffThresholds[Channel] ?? VanillaThreshold);

    /// <summary>On above, off below (e.g. a drain pump).</summary>
    public bool IsRising => OnThreshold > OffThreshold;

    /// <summary>On below, off above (e.g. a refill pump).</summary>
    public bool IsFalling => OnThreshold < OffThreshold;

    /// <summary>True when the measured value lies strictly inside the band.</summary>
    public bool IsHolding {
      get {
        if (!TryGetValue(out var value)) {
          return false;
        }
        return IsRising && value < OnThreshold && value > OffThreshold
               || IsFalling && value > OnThreshold && value < OffThreshold;
      }
    }

    /// <summary>Name of the component in the save file.</summary>
    protected abstract string SaveKeyName { get; }

    /// <summary>Number of threshold pairs (units) this sensor needs.</summary>
    protected virtual int ChannelCount => 1;

    /// <summary>Threshold pair used by the sensor's current mode.</summary>
    public virtual int Channel => 0;

    /// <summary>Lowest threshold allowed in the current channel.</summary>
    public abstract float MinThreshold { get; }

    /// <summary>Highest threshold allowed in the current channel.</summary>
    public abstract float MaxThreshold { get; }

    /// <summary>True when the current channel counts whole numbers (number field in the UI).</summary>
    public virtual bool IsInteger => false;

    /// <summary>Slider step for non-integer channels.</summary>
    public virtual float Step => 0.01f;

    /// <summary>Subtracted from values and thresholds before they are shown to the player.</summary>
    public virtual float DisplayOffset => 0f;

    /// <summary>Value shown in the readout and as the slider marker.</summary>
    public virtual float? DisplayValue => TryGetValue(out var value) ? value : null;

    /// <summary>Default width of the band when hysteresis is first switched on.</summary>
    protected abstract float DefaultBandWidth { get; }

    /// <summary>The vanilla single threshold of the current channel.</summary>
    protected abstract float VanillaThreshold { get; }

    /// <summary>The vanilla comparison mode.</summary>
    protected abstract NumericComparisonMode VanillaMode { get; }

    /// <summary>
    /// Reads the last sampled measurement for the current channel. Returns false when there
    /// is nothing to measure (no water, no district); the output is then off, like vanilla.
    /// </summary>
    public abstract bool TryGetValue(out float value);

    /// <summary>Same sampling as the vanilla Sample(), without its output update.</summary>
    protected abstract void SampleWithoutOutput();

    /// <summary>Calls the vanilla Sample() (used while hysteresis is off).</summary>
    protected abstract void VanillaSample();

    /// <summary>Calls the vanilla output update (used when hysteresis is switched off).</summary>
    protected abstract void VanillaUpdateOutputState();

    public virtual void Awake() {
      _automator = GetComponent<Automator>();
      _rawOnThresholds = new float?[ChannelCount];
      _rawOffThresholds = new float?[ChannelCount];
      _componentKey = new ComponentKey(SaveKeyName);
    }

    public void InitializeEntity() {
      // The Automator calls Sample() on its sampling transmitter every automation tick and
      // after loading. Routing that call through us lets us decide the output state without
      // patching game code.
      _automator._samplingTransmitter = new SamplingInterceptor(this);
    }

    public void SetHysteresisEnabled(bool value) {
      if (HysteresisEnabled == value) {
        return;
      }
      HysteresisEnabled = value;
      if (value) {
        EnsureThresholds();
        LatchedState = StartState;
        UpdateOutputState();
      } else {
        VanillaUpdateOutputState();
      }
    }

    public void SetStartState(bool value) {
      StartState = value;
    }

    /// <summary>Forces the held output back to the start state (like Memory's Reset).</summary>
    public void ResetLatch() {
      LatchedState = StartState;
      Reevaluate();
    }

    public void SetOnThreshold(float value) {
      EnsureThresholds();
      _rawOnThresholds[Channel] = value;
      Reevaluate();
    }

    public void SetOffThreshold(float value) {
      EnsureThresholds();
      _rawOffThresholds[Channel] = value;
      Reevaluate();
    }

    /// <summary>
    /// Re-applies the band to the last sampled value. Vanilla code sets the output directly in
    /// a few places (mode or good changes, district changes); this puts our state back.
    /// </summary>
    public void Reevaluate() {
      if (HysteresisEnabled) {
        UpdateOutputState();
      }
    }

    public void Save(IEntitySaver entitySaver) {
      var saver = entitySaver.GetComponent(_componentKey);
      saver.Set(EnabledKey, HysteresisEnabled);
      for (var channel = 0; channel < ChannelCount; channel++) {
        if (_rawOnThresholds[channel].HasValue) {
          saver.Set(OnThresholdKey(channel), _rawOnThresholds[channel].Value);
        }
        if (_rawOffThresholds[channel].HasValue) {
          saver.Set(OffThresholdKey(channel), _rawOffThresholds[channel].Value);
        }
      }
      saver.Set(LatchedStateKey, LatchedState);
      saver.Set(StartStateKey, StartState);
    }

    public void Load(IEntityLoader entityLoader) {
      if (!entityLoader.TryGetComponent(_componentKey, out var loader)) {
        return;
      }
      if (loader.Has(EnabledKey)) {
        HysteresisEnabled = loader.Get(EnabledKey);
      }
      for (var channel = 0; channel < ChannelCount; channel++) {
        var onKey = OnThresholdKey(channel);
        if (loader.Has(onKey)) {
          _rawOnThresholds[channel] = loader.Get(onKey);
        }
        var offKey = OffThresholdKey(channel);
        if (loader.Has(offKey)) {
          _rawOffThresholds[channel] = loader.Get(offKey);
        }
      }
      if (loader.Has(LatchedStateKey)) {
        LatchedState = loader.Get(LatchedStateKey);
      }
      if (loader.Has(StartStateKey)) {
        StartState = loader.Get(StartStateKey);
      }
    }

    /// <summary>Copies the settings of another sensor of the same kind (copy settings tool).</summary>
    protected void DuplicateFromBase(HysteresisSensor source) {
      HysteresisEnabled = source.HysteresisEnabled;
      StartState = source.StartState;
      for (var channel = 0; channel < ChannelCount; channel++) {
        _rawOnThresholds[channel] = source._rawOnThresholds[channel];
        _rawOffThresholds[channel] = source._rawOffThresholds[channel];
      }
      AdjustDuplicatedThresholds(source);
      LatchedState = StartState;
      Reevaluate();
    }

    /// <summary>Lets a sensor translate copied thresholds, e.g. relative to its own floor.</summary>
    protected virtual void AdjustDuplicatedThresholds(HysteresisSensor source) {
    }

    /// <summary>Sets the raw thresholds of the current channel without updating the output.</summary>
    protected void SetRawThresholds(float? on, float? off) {
      _rawOnThresholds[Channel] = on;
      _rawOffThresholds[Channel] = off;
    }

    protected bool HasRawThresholds => _rawOnThresholds[Channel].HasValue
                                       || _rawOffThresholds[Channel].HasValue;

    private void Sample() {
      if (!HysteresisEnabled) {
        VanillaSample();
        return;
      }
      SampleWithoutOutput();
      UpdateOutputState();
    }

    private void UpdateOutputState() {
      EnsureThresholds();
      if (!TryGetValue(out var value)) {
        _automator.SetState(false);
        return;
      }
      var on = OnThreshold;
      var off = OffThreshold;
      if (on > off) {
        if (value >= on) {
          LatchedState = true;
        } else if (value <= off) {
          LatchedState = false;
        }
      } else if (on < off) {
        if (value <= on) {
          LatchedState = true;
        } else if (value >= off) {
          LatchedState = false;
        }
      } else {
        // Equal thresholds: behave like the vanilla single threshold.
        LatchedState = VanillaMode.Evaluate(value, on);
      }
      _automator.SetState(LatchedState);
    }

    /// <summary>Gives the current channel a default band the first time it is used.</summary>
    private void EnsureThresholds() {
      var channel = Channel;
      if (_rawOnThresholds[channel].HasValue && _rawOffThresholds[channel].HasValue) {
        return;
      }
      var threshold = VanillaThreshold;
      var fallingMode = VanillaMode is NumericComparisonMode.Less
                            or NumericComparisonMode.LessOrEqual;
      var on = _rawOnThresholds[channel] ?? threshold;
      _rawOnThresholds[channel] = ClampThreshold(on);
      _rawOffThresholds[channel] ??= ClampThreshold(fallingMode ? on + DefaultBandWidth
                                                        : on - DefaultBandWidth);
    }

    private float ClampThreshold(float value) {
      var clamped = Mathf.Clamp(value, MinThreshold, MaxThreshold);
      return IsInteger ? Mathf.Round(clamped) : clamped;
    }

    private static PropertyKey<float> OnThresholdKey(int channel) {
      return new PropertyKey<float>(channel == 0 ? "OnThreshold" : "OnThreshold" + channel);
    }

    private static PropertyKey<float> OffThresholdKey(int channel) {
      return new PropertyKey<float>(channel == 0 ? "OffThreshold" : "OffThreshold" + channel);
    }

    private class SamplingInterceptor : ISamplingTransmitter {

      private readonly HysteresisSensor _owner;

      public SamplingInterceptor(HysteresisSensor owner) {
        _owner = owner;
      }

      public void Sample() {
        _owner.Sample();
      }

    }

  }
}
