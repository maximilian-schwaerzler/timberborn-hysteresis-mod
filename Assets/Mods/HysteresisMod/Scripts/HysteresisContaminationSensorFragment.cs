using System.Collections.Generic;
using Timberborn.AutomationBuildingsUI;
using Timberborn.CoreUI;
using Timberborn.Localization;
using UnityEngine.UIElements;

namespace HysteresisMod {
  internal class HysteresisContaminationSensorFragment
      : HysteresisFragment<HysteresisContaminationSensor> {

    private readonly ContaminationSensorFragment _vanillaFragment;

    public HysteresisContaminationSensorFragment(VisualElementLoader visualElementLoader,
                                                 ILoc loc,
                                                 ContaminationSensorFragment vanillaFragment)
        : base(visualElementLoader, loc) {
      _vanillaFragment = vanillaFragment;
    }

    protected override IEnumerable<VisualElement> GetVanillaThresholdControls() {
      yield return _vanillaFragment._modeDropdown;
      yield return _vanillaFragment._thresholdLabel;
      yield return _vanillaFragment._thresholdSlider;
    }

    protected override string FormatValue(float value) {
      return FormatPercent(value);
    }

  }
}
