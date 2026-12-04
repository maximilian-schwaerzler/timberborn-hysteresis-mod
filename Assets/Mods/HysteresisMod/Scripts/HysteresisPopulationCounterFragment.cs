using System.Collections.Generic;
using Timberborn.AutomationBuildingsUI;
using Timberborn.CoreUI;
using Timberborn.Localization;
using UnityEngine.UIElements;

namespace HysteresisMod {
  internal class HysteresisPopulationCounterFragment
      : HysteresisFragment<HysteresisPopulationCounter> {

    private readonly PopulationCounterFragment _vanillaFragment;

    public HysteresisPopulationCounterFragment(VisualElementLoader visualElementLoader, ILoc loc,
                                               PopulationCounterFragment vanillaFragment)
        : base(visualElementLoader, loc) {
      _vanillaFragment = vanillaFragment;
    }

    protected override IEnumerable<VisualElement> GetVanillaThresholdControls() {
      yield return _vanillaFragment._comparisonModeDropdown;
      yield return _vanillaFragment._threshold;
    }

    protected override string FormatValue(float value) {
      return FormatCount(value);
    }

  }
}
