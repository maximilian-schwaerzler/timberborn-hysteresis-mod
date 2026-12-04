using Timberborn.AutomationBuildings;
using Timberborn.DuplicationSystem;

namespace HysteresisMod {
  /// <summary>
  /// Hysteresis for the vanilla <see cref="PowerMeter"/>. Supply, demand and surplus share a
  /// horsepower band; battery charge level has its own percentage band, like vanilla.
  /// </summary>
  public class HysteresisPowerMeter : HysteresisSensor,
                                      IDuplicable<HysteresisPowerMeter> {

    private const int PowerChannel = 0;
    private const int BatteryChannel = 1;

    private PowerMeter _powerMeter;

    public PowerMeter PowerMeter => _powerMeter;

    public override int Channel => _powerMeter.IsPercentThreshold ? BatteryChannel : PowerChannel;

    public override float MinThreshold => _powerMeter.Mode switch {
        PowerMeterMode.BatteryChargeLevel => 0f,
        PowerMeterMode.Surplus => float.MinValue,
        _ => 0f,
    };

    public override float MaxThreshold => _powerMeter.IsPercentThreshold ? 1f : float.MaxValue;

    public override bool IsInteger => !_powerMeter.IsPercentThreshold;

    protected override int ChannelCount => 2;

    protected override string SaveKeyName => "HysteresisPowerMeter";

    protected override float DefaultBandWidth => _powerMeter.IsPercentThreshold ? 0.2f : 100f;

    protected override float VanillaThreshold => _powerMeter.IsPercentThreshold
        ? _powerMeter.PercentThreshold
        : _powerMeter.IntThreshold;

    protected override NumericComparisonMode VanillaMode => _powerMeter.ComparisonMode;

    public override void Awake() {
      _powerMeter = GetComponent<PowerMeter>();
      base.Awake();
    }

    public override bool TryGetValue(out float value) {
      _powerMeter.UpdateMeasurement();
      value = _powerMeter.IsPercentThreshold
          ? _powerMeter.PercentMeasurement
          : _powerMeter.IntMeasurement;
      return true;
    }

    public void DuplicateFrom(HysteresisPowerMeter source) {
      DuplicateFromBase(source);
    }

    protected override void SampleWithoutOutput() {
      var graph = _powerMeter.GetGraph();
      _powerMeter._sampledPowerSupply = graph?.PowerSupply ?? 0;
      _powerMeter._sampledPowerDemand = graph?.PowerDemand ?? 0;
      _powerMeter._sampledBatteryChargeLevel = graph?.BatteryChargeLevel ?? 0f;
    }

    protected override void VanillaSample() {
      _powerMeter.Sample();
    }

    protected override void VanillaUpdateOutputState() {
      _powerMeter.UpdateState();
    }

  }
}
