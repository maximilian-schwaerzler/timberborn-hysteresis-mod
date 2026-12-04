using System;
using Timberborn.AutomationBuildings;
using Timberborn.DuplicationSystem;
using Timberborn.GameDistricts;

namespace HysteresisMod {
  /// <summary>Hysteresis for the vanilla <see cref="PopulationCounter"/> (a count).</summary>
  public class HysteresisPopulationCounter : HysteresisSensor,
                                             IDuplicable<HysteresisPopulationCounter> {

    private PopulationCounter _counter;
    private DistrictBuilding _districtBuilding;

    public override float MinThreshold => 0f;

    public override float MaxThreshold => float.MaxValue;

    public override bool IsInteger => true;

    protected override string SaveKeyName => "HysteresisPopulationCounter";

    protected override float DefaultBandWidth => 5f;

    protected override float VanillaThreshold => _counter.Threshold;

    protected override NumericComparisonMode VanillaMode => _counter.ComparisonMode;

    public override void Awake() {
      _counter = GetComponent<PopulationCounter>();
      _districtBuilding = GetComponent<DistrictBuilding>();
      base.Awake();
      // Vanilla re-samples and sets its own output on district changes; ours run afterwards.
      _districtBuilding.ReassignedInstantDistrict += OnReassignedDistrict;
      _districtBuilding.ReassignedConstructionDistrict += OnReassignedDistrict;
    }

    public override bool TryGetValue(out float value) {
      value = _counter._sampledPopulationData != null ? _counter.GetMeasurement() : 0;
      return true;
    }

    public void DuplicateFrom(HysteresisPopulationCounter source) {
      DuplicateFromBase(source);
    }

    protected override void SampleWithoutOutput() {
      if (_counter.GlobalMode) {
        _counter._sampledPopulationData = _counter._samplingPopulationService.GlobalPopulationData;
      } else {
        var district = _districtBuilding.GetInstantOrConstructionDistrict();
        _counter._sampledPopulationData = district
            ? _counter._samplingPopulationService.GetDistrictData(district)
            : _counter._emptyPopulationData;
      }
    }

    protected override void VanillaSample() {
      _counter.Sample();
    }

    protected override void VanillaUpdateOutputState() {
      _counter.UpdateOutputState();
    }

    private void OnReassignedDistrict(object sender, EventArgs e) {
      Reevaluate();
    }

  }
}
