using Timberborn.AutomationBuildings;
using Timberborn.DuplicationSystem;

namespace HysteresisMod {
  /// <summary>Hysteresis for the vanilla <see cref="ScienceCounter"/> (science points).</summary>
  public class HysteresisScienceCounter : HysteresisSensor,
                                          IDuplicable<HysteresisScienceCounter> {

    private ScienceCounter _counter;

    public override float MinThreshold => 0f;

    public override float MaxThreshold => float.MaxValue;

    public override bool IsInteger => true;

    protected override string SaveKeyName => "HysteresisScienceCounter";

    protected override float DefaultBandWidth => 100f;

    protected override float VanillaThreshold => _counter.Threshold;

    protected override NumericComparisonMode VanillaMode => _counter.Mode;

    public override void Awake() {
      _counter = GetComponent<ScienceCounter>();
      base.Awake();
    }

    public override bool TryGetValue(out float value) {
      value = _counter.SampledSciencePoints;
      return true;
    }

    public void DuplicateFrom(HysteresisScienceCounter source) {
      DuplicateFromBase(source);
    }

    protected override void SampleWithoutOutput() {
      _counter.SampledSciencePoints = _counter._scienceService.SciencePoints;
    }

    protected override void VanillaSample() {
      _counter.Sample();
    }

    protected override void VanillaUpdateOutputState() {
      _counter.UpdateOutputState();
    }

  }
}
