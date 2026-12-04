using System.Collections.Generic;
using Timberborn.AutomationBuildingsUI;
using Timberborn.CoreUI;
using Timberborn.Localization;
using Timberborn.UIFormatters;
using UnityEngine.UIElements;

namespace HysteresisMod {
  internal class HysteresisDepthSensorFragment : HysteresisFragment<HysteresisDepthSensor> {

    private readonly DepthSensorFragment _vanillaFragment;

    public HysteresisDepthSensorFragment(VisualElementLoader visualElementLoader, ILoc loc,
                                         DepthSensorFragment vanillaFragment)
        : base(visualElementLoader, loc) {
      _vanillaFragment = vanillaFragment;
    }

    protected override IEnumerable<VisualElement> GetVanillaThresholdControls() {
      yield return _vanillaFragment._modeDropdown;
      yield return _vanillaFragment._thresholdLabel;
      yield return _vanillaFragment._thresholdSlider;
    }

    protected override string FormatValue(float value) {
      return FormatWithUnit(UnitFormatter.DistanceUnitLocKey, value, "F2");
    }

  }
}
