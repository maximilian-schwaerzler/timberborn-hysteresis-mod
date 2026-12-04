using System;
using Timberborn.AutomationBuildings;
using Timberborn.DuplicationSystem;
using Timberborn.GameDistricts;

namespace HysteresisMod {
  /// <summary>
  /// Hysteresis for the vanilla <see cref="ResourceCounter"/>. Stock level (a count) and fill
  /// rate (a percentage) each have their own band, like vanilla.
  /// </summary>
  public class HysteresisResourceCounter : HysteresisSensor,
                                           IDuplicable<HysteresisResourceCounter> {

    private const int StockChannel = 0;
    private const int FillRateChannel = 1;

    private ResourceCounter _counter;
    private DistrictBuilding _districtBuilding;

    public ResourceCounter ResourceCounter => _counter;

    public bool IsFillRate => _counter.Mode == ResourceCounterMode.FillRate;

    public override int Channel => IsFillRate ? FillRateChannel : StockChannel;

    public override float MinThreshold => 0f;

    public override float MaxThreshold => IsFillRate ? 1f : float.MaxValue;

    public override bool IsInteger => !IsFillRate;

    protected override int ChannelCount => 2;

    protected override string SaveKeyName => "HysteresisResourceCounter";

    protected override float DefaultBandWidth => IsFillRate ? 0.2f : 20f;

    protected override float VanillaThreshold =>
        IsFillRate ? _counter.FillRateThreshold : _counter.Threshold;

    protected override NumericComparisonMode VanillaMode => _counter.ComparisonMode;

    public override void Awake() {
      _counter = GetComponent<ResourceCounter>();
      _districtBuilding = GetComponent<DistrictBuilding>();
      base.Awake();
      // Vanilla re-samples and sets its own output on district changes. Our handlers are
      // added after the vanilla ones, so they run afterwards and put the band's state back.
      _districtBuilding.ReassignedInstantDistrict += OnReassignedDistrict;
      _districtBuilding.ReassignedConstructionDistrict += OnReassignedDistrict;
    }

    public override bool TryGetValue(out float value) {
      value = IsFillRate ? _counter.SampledFillRate : _counter.SampledResourceCount;
      return _districtBuilding.GetInstantOrConstructionDistrict() != null;
    }

    public void DuplicateFrom(HysteresisResourceCounter source) {
      DuplicateFromBase(source);
    }

    protected override void SampleWithoutOutput() {
      var district = _districtBuilding.GetInstantOrConstructionDistrict();
      var count = _counter._samplingResourcesService.GetSampledResourceCount(district,
                                                                             _counter.GoodId);
      if (IsFillRate) {
        _counter.SampledFillRate = count.FillRate;
      } else {
        _counter.SampledResourceCount = _counter.IncludeInputs
            ? count.AllStock
            : count.AvailableStock;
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
