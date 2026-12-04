using System.Collections.Generic;
using Timberborn.AutomationBuildingsUI;
using Timberborn.CoreUI;
using Timberborn.Localization;
using UnityEngine.UIElements;

namespace HysteresisMod {
  internal class HysteresisResourceCounterFragment
      : HysteresisFragment<HysteresisResourceCounter> {

    private readonly ResourceCounterFragment _vanillaFragment;

    public HysteresisResourceCounterFragment(VisualElementLoader visualElementLoader, ILoc loc,
                                             ResourceCounterFragment vanillaFragment)
        : base(visualElementLoader, loc) {
      _vanillaFragment = vanillaFragment;
    }

    protected override IEnumerable<VisualElement> GetVanillaThresholdControls() {
      // Good, mode (fill rate/stock) and "include inputs" stay; the comparison and threshold
      // controls are replaced by the band.
      yield return _vanillaFragment._comparisonModeDropdown;
      yield return _vanillaFragment._threshold;
      yield return _vanillaFragment._fillRateLabel;
      yield return _vanillaFragment._fillRateSlider;
    }

    protected override string FormatValue(float value) {
      return Sensor.IsFillRate ? FormatPercent(value) : FormatCount(value);
    }

  }
}
