using Timberborn.AutomationBuildings;
using Timberborn.DuplicationSystem;

namespace HysteresisMod {
  /// <summary>
  /// Hysteresis for the vanilla <see cref="DepthSensor"/>. Thresholds are absolute water
  /// heights, like vanilla; the UI shows them relative to the floor.
  /// </summary>
  public class HysteresisDepthSensor : HysteresisSensor,
                                       IDuplicable<HysteresisDepthSensor> {

    private DepthSensor _depthSensor;

    public DepthSensor DepthSensor => _depthSensor;

    public override float MinThreshold => _depthSensor.MinThreshold;

    public override float MaxThreshold => _depthSensor.MaxThreshold;

    public override float Step => 0.05f;

    public override float DisplayOffset => _depthSensor.MinThreshold;

    public override float? DisplayValue => _depthSensor.Depth;

    protected override string SaveKeyName => "HysteresisDepthSensor";

    protected override float DefaultBandWidth => 0.5f;

    protected override float VanillaThreshold => _depthSensor.Threshold;

    protected override NumericComparisonMode VanillaMode => _depthSensor.Mode;

    public override void Awake() {
      _depthSensor = GetComponent<DepthSensor>();
      base.Awake();
    }

    public override bool TryGetValue(out float value) {
      value = _depthSensor._sampledWaterHeight;
      return true;
    }

    public void DuplicateFrom(HysteresisDepthSensor source) {
      DuplicateFromBase(source);
    }

    protected override void AdjustDuplicatedThresholds(HysteresisSensor source) {
      var sourceSensor = (HysteresisDepthSensor) source;
      if (!sourceSensor.HasRawThresholds) {
        return;
      }
      // Heights are absolute, so keep the band at the same height above this sensor's floor.
      var floor = _depthSensor.GetCurrentFloor();
      SetRawThresholds(floor + sourceSensor.OnThreshold - sourceSensor.DisplayOffset,
                       floor + sourceSensor.OffThreshold - sourceSensor.DisplayOffset);
    }

    protected override void SampleWithoutOutput() {
      _depthSensor._sampledWaterHeight =
          _depthSensor._threadSafeWaterMap.WaterHeightOrFloor(_depthSensor.SensorCoordinates);
      _depthSensor._sampledFloor = _depthSensor.GetCurrentFloor();
    }

    protected override void VanillaSample() {
      _depthSensor.Sample();
    }

    protected override void VanillaUpdateOutputState() {
      _depthSensor.UpdateOutputState();
    }

  }
}
