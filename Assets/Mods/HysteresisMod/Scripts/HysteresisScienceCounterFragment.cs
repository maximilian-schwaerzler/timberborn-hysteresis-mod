using System.Collections.Generic;
using Timberborn.AutomationBuildingsUI;
using Timberborn.CoreUI;
using Timberborn.Localization;
using UnityEngine.UIElements;

namespace HysteresisMod {
  internal class HysteresisScienceCounterFragment
      : HysteresisFragment<HysteresisScienceCounter> {

    private readonly ScienceCounterFragment _vanillaFragment;

    public HysteresisScienceCounterFragment(VisualElementLoader visualElementLoader, ILoc loc,
                                            ScienceCounterFragment vanillaFragment)
        : base(visualElementLoader, loc) {
      _vanillaFragment = vanillaFragment;
    }

    protected override IEnumerable<VisualElement> GetVanillaThresholdControls() {
      yield return _vanillaFragment._modeDropdown;
      yield return _vanillaFragment._threshold;
    }

    protected override string FormatValue(float value) {
      return FormatCount(value);
    }

  }
}
