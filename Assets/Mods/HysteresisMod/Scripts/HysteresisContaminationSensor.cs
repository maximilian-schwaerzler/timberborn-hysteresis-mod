using Timberborn.AutomationBuildings;
using Timberborn.Common;
using Timberborn.DuplicationSystem;

namespace HysteresisMod {
  /// <summary>Hysteresis for the vanilla <see cref="ContaminationSensor"/> (0–100 %).</summary>
  public class HysteresisContaminationSensor : HysteresisSensor,
                                               IDuplicable<HysteresisContaminationSensor> {

    private ContaminationSensor _sensor;

    public override float MinThreshold => 0f;

    public override float MaxThreshold => 1f;

    public override float Step => ContaminationSensor.Precision;

    protected override string SaveKeyName => "HysteresisContaminationSensor";

    protected override float DefaultBandWidth => 0.05f;

    protected override float VanillaThreshold =>
        Numbers.RoundToPrecision(_sensor.Threshold, ContaminationSensor.Precision);

    protected override NumericComparisonMode VanillaMode => _sensor.Mode;

    public override void Awake() {
      _sensor = GetComponent<ContaminationSensor>();
      base.Awake();
    }

    public override bool TryGetValue(out float value) {
      value = _sensor.SampledContamination ?? 0f;
      return _sensor.SampledContamination.HasValue;
    }

    public void DuplicateFrom(HysteresisContaminationSensor source) {
      DuplicateFromBase(source);
    }

    protected override void SampleWithoutOutput() {
      _sensor.SampledContamination = _sensor.HasWaterBelow(out var floor)
          ? _sensor.GetContamination(floor)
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
