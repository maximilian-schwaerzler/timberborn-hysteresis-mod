using Timberborn.Automation;
using Timberborn.AutomationBuildings;
using Timberborn.BaseComponentSystem;
using Timberborn.DuplicationSystem;
using Timberborn.EntitySystem;
using Timberborn.Persistence;
using Timberborn.WorldPersistence;
using UnityEngine;

namespace HysteresisMod {
  /// <summary>
  /// Adds an optional hysteresis band to the vanilla <see cref="DepthSensor"/>.
  /// When enabled, the output switches on when the water reaches the "switch on" threshold
  /// and only switches off again once it reaches the "switch off" threshold; in between it
  /// keeps its last state. When disabled, the vanilla sensor runs completely unchanged.
  /// </summary>
  public class HysteresisDepthSensor : BaseComponent,
                                       IAwakableComponent,
                                       IInitializableEntity,
                                       IPersistentEntity,
                                       IDuplicable<HysteresisDepthSensor> {

    private static readonly ComponentKey HysteresisKey = new("HysteresisDepthSensor");
    private static readonly PropertyKey<bool> EnabledKey = new("Enabled");
    private static readonly PropertyKey<float> OnThresholdKey = new("OnThreshold");
    private static readonly PropertyKey<float> OffThresholdKey = new("OffThreshold");
    private static readonly PropertyKey<bool> LatchedStateKey = new("LatchedState");
    private static readonly PropertyKey<bool> StartStateKey = new("StartState");

    /// <summary>Default width of the band when hysteresis is first switched on.</summary>
    public static readonly float DefaultBandWidth = 0.5f;

    private DepthSensor _depthSensor;
    private Automator _automator;
    private float? _rawOnThreshold;
    private float? _rawOffThreshold;

    public bool HysteresisEnabled { get; private set; }

    /// <summary>The output state the band currently holds.</summary>
    public bool LatchedState { get; private set; }

    /// <summary>
    /// State the band takes when hysteresis is switched on or reset while the value is
    /// inside the band. Outside the band the thresholds decide immediately.
    /// </summary>
    public bool StartState { get; private set; }

    public DepthSensor DepthSensor => _depthSensor;

    /// <summary>Absolute water height at which the output switches on.</summary>
    public float OnThreshold => Clamp(_rawOnThreshold ?? _depthSensor.Threshold);

    /// <summary>Absolute water height at which the output switches off.</summary>
    public float OffThreshold => Clamp(_rawOffThreshold ?? _depthSensor.Threshold);

    public float OnThresholdFromFloor => OnThreshold - _depthSensor.MinThreshold;

    public float OffThresholdFromFloor => OffThreshold - _depthSensor.MinThreshold;

    /// <summary>On above, off below (e.g. a drain pump).</summary>
    public bool IsRising => OnThreshold > OffThreshold;

    /// <summary>On below, off above (e.g. a refill pump).</summary>
    public bool IsFalling => OnThreshold < OffThreshold;

    /// <summary>True when the measured value lies strictly inside the band.</summary>
    public bool IsHolding {
      get {
        var value = _depthSensor._sampledWaterHeight;
        return IsRising && value < OnThreshold && value > OffThreshold
               || IsFalling && value > OnThreshold && value < OffThreshold;
      }
    }

    public void Awake() {
      _depthSensor = GetComponent<DepthSensor>();
      _automator = GetComponent<Automator>();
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
        InitializeDefaultThresholds();
        LatchedState = StartState;
        UpdateOutputState();
      } else {
        _depthSensor.UpdateOutputState();
      }
    }

    public void SetStartState(bool value) {
      StartState = value;
    }

    /// <summary>Forces the held output back to the start state (like Memory's Reset).</summary>
    public void ResetLatch() {
      LatchedState = StartState;
      if (HysteresisEnabled) {
        UpdateOutputState();
      }
    }

    public void SetOnThreshold(float value) {
      _rawOnThreshold = value;
      if (HysteresisEnabled) {
        UpdateOutputState();
      }
    }

    public void SetOffThreshold(float value) {
      _rawOffThreshold = value;
      if (HysteresisEnabled) {
        UpdateOutputState();
      }
    }

    public void Save(IEntitySaver entitySaver) {
      var saver = entitySaver.GetComponent(HysteresisKey);
      saver.Set(EnabledKey, HysteresisEnabled);
      if (_rawOnThreshold.HasValue) {
        saver.Set(OnThresholdKey, _rawOnThreshold.Value);
      }
      if (_rawOffThreshold.HasValue) {
        saver.Set(OffThresholdKey, _rawOffThreshold.Value);
      }
      saver.Set(LatchedStateKey, LatchedState);
      saver.Set(StartStateKey, StartState);
    }

    public void Load(IEntityLoader entityLoader) {
      if (!entityLoader.TryGetComponent(HysteresisKey, out var loader)) {
        return;
      }
      if (loader.Has(EnabledKey)) {
        HysteresisEnabled = loader.Get(EnabledKey);
      }
      if (loader.Has(OnThresholdKey)) {
        _rawOnThreshold = loader.Get(OnThresholdKey);
      }
      if (loader.Has(OffThresholdKey)) {
        _rawOffThreshold = loader.Get(OffThresholdKey);
      }
      if (loader.Has(LatchedStateKey)) {
        LatchedState = loader.Get(LatchedStateKey);
      }
      if (loader.Has(StartStateKey)) {
        StartState = loader.Get(StartStateKey);
      }
    }

    public void DuplicateFrom(HysteresisDepthSensor source) {
      HysteresisEnabled = source.HysteresisEnabled;
      StartState = source.StartState;
      if (source._rawOnThreshold.HasValue || source._rawOffThreshold.HasValue) {
        var floor = _depthSensor.GetCurrentFloor();
        _rawOnThreshold = floor + source.OnThresholdFromFloor;
        _rawOffThreshold = floor + source.OffThresholdFromFloor;
      }
      LatchedState = StartState;
      if (HysteresisEnabled) {
        UpdateOutputState();
      }
    }

    private void Sample() {
      if (!HysteresisEnabled) {
        _depthSensor.Sample();
        return;
      }
      // Same sampling as DepthSensor.Sample(), minus its single-threshold output update.
      _depthSensor._sampledWaterHeight =
          _depthSensor._threadSafeWaterMap.WaterHeightOrFloor(_depthSensor.SensorCoordinates);
      _depthSensor._sampledFloor = _depthSensor.GetCurrentFloor();
      UpdateOutputState();
    }

    private void UpdateOutputState() {
      var value = _depthSensor._sampledWaterHeight;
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
        LatchedState = _depthSensor.Mode.Evaluate(value, on);
      }
      _automator.SetState(LatchedState);
    }

    private void InitializeDefaultThresholds() {
      if (_rawOnThreshold.HasValue && _rawOffThreshold.HasValue) {
        return;
      }
      var threshold = _depthSensor.Threshold;
      var mode = _depthSensor.Mode;
      var fallingMode = mode is NumericComparisonMode.Less or NumericComparisonMode.LessOrEqual;
      _rawOnThreshold = threshold;
      _rawOffThreshold = Clamp(fallingMode ? threshold + DefaultBandWidth
                                   : threshold - DefaultBandWidth);
    }

    private float Clamp(float value) {
      return Mathf.Clamp(value, _depthSensor.MinThreshold, _depthSensor.MaxThreshold);
    }

    private class SamplingInterceptor : ISamplingTransmitter {

      private readonly HysteresisDepthSensor _owner;

      public SamplingInterceptor(HysteresisDepthSensor owner) {
        _owner = owner;
      }

      public void Sample() {
        _owner.Sample();
      }

    }

  }
}
