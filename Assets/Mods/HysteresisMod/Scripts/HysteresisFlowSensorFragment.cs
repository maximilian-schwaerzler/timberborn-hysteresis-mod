using System.Collections.Generic;
using Timberborn.AutomationBuildingsUI;
using Timberborn.CoreUI;
using Timberborn.Localization;
using Timberborn.UIFormatters;
using UnityEngine.UIElements;

namespace HysteresisMod {
  internal class HysteresisFlowSensorFragment : HysteresisFragment<HysteresisFlowSensor> {

    private readonly FlowSensorFragment _vanillaFragment;

    public HysteresisFlowSensorFragment(VisualElementLoader visualElementLoader, ILoc loc,
                                        FlowSensorFragment vanillaFragment)
        : base(visualElementLoader, loc) {
      _vanillaFragment = vanillaFragment;
    }

    protected override IEnumerable<VisualElement> GetVanillaThresholdControls() {
      yield return _vanillaFragment._modeDropdown;
      yield return _vanillaFragment._thresholdLabel;
      yield return _vanillaFragment._thresholdSlider;
    }

    protected override string FormatValue(float value) {
      return FormatWithUnit(UnitFormatter.FlowUnitLocKey, value, "F2");
    }

  }
}
