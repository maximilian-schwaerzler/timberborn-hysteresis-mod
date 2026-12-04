using System.Collections.Generic;
using Timberborn.AutomationBuildingsUI;
using Timberborn.CoreUI;
using Timberborn.Localization;
using Timberborn.UIFormatters;
using UnityEngine.UIElements;

namespace HysteresisMod {
  internal class HysteresisPowerMeterFragment : HysteresisFragment<HysteresisPowerMeter> {

    private readonly PowerMeterFragment _vanillaFragment;

    public HysteresisPowerMeterFragment(VisualElementLoader visualElementLoader, ILoc loc,
                                        PowerMeterFragment vanillaFragment)
        : base(visualElementLoader, loc) {
      _vanillaFragment = vanillaFragment;
    }

    protected override IEnumerable<VisualElement> GetVanillaThresholdControls() {
      // The measurement (supply/demand/surplus/battery) dropdown stays; only the comparison
      // and threshold controls are replaced by the band.
      yield return _vanillaFragment._comparisonModeDropdown;
      yield return _vanillaFragment._intThresholdField;
      yield return _vanillaFragment._percentThresholdLabel;
      yield return _vanillaFragment._percentThresholdSlider;
    }

    protected override string FormatValue(float value) {
      return Sensor.PowerMeter.IsPercentThreshold
          ? FormatPercent(value)
          : FormatWithUnit(UnitFormatter.PowerUnitLocKey, value, "F0");
    }

  }
}
