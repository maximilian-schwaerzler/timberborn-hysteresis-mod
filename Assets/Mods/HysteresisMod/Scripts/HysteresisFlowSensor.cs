using Timberborn.AutomationBuildings;
using Timberborn.Common;
using Timberborn.DuplicationSystem;

namespace HysteresisMod {
  /// <summary>Hysteresis for the vanilla <see cref="FlowSensor"/> (water flow in m³/s).</summary>
  public class HysteresisFlowSensor : HysteresisSensor,
                                      IDuplicable<HysteresisFlowSensor> {

    private FlowSensor _sensor;

    public override float MinThreshold => 0f;

    public override float MaxThreshold => _sensor.MaxThreshold;

    public override float Step => FlowSensor.Precision;

    protected override string SaveKeyName => "HysteresisFlowSensor";

    protected override float DefaultBandWidth => 0.2f;

    protected override float VanillaThreshold =>
        Numbers.RoundToPrecision(_sensor.Threshold, FlowSensor.Precision);

    protected override NumericComparisonMode VanillaMode => _sensor.Mode;

    public override void Awake() {
      _sensor = GetComponent<FlowSensor>();
      base.Awake();
    }

    public override bool TryGetValue(out float value) {
      value = _sensor.SampledFlow ?? 0f;
      return _sensor.SampledFlow.HasValue;
    }

    public void DuplicateFrom(HysteresisFlowSensor source) {
      DuplicateFromBase(source);
    }

    protected override void SampleWithoutOutput() {
      _sensor.SampledFlow = _sensor.HasWaterBelow(out var floor)
          ? _sensor.GetFlow(floor)
          : null;
    }

    protected override void VanillaSample() {
      _sensor.Sample();
    }

    protected override void VanillaUpdateOutputState() {
      _sensor.UpdateOutputState();
    }

  }
}
