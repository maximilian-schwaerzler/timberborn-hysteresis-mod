using System.Text;
using Timberborn.AutomationBuildingsUI;
using Timberborn.BaseComponentSystem;
using Timberborn.CoreUI;
using Timberborn.EntityPanelSystem;
using Timberborn.Localization;
using UnityEngine;
using UnityEngine.UIElements;

namespace HysteresisMod {
  /// <summary>
  /// Entity panel fragment shown under the vanilla Depth Sensor controls. It reuses the game's
  /// own UXML templates (lever toggle, water sensor slider) so the controls match the game style.
  /// </summary>
  internal class HysteresisDepthSensorFragment : IEntityPanelFragment {

    private static readonly float ThresholdStep = 0.05f;
    private static readonly string ToggleTemplate = "Game/EntityPanel/LeverFragment";
    private static readonly string ToggleName = "SpringReturn";
    private static readonly string SliderTemplate = "Game/EntityPanel/WaterSensorFragment";
    private static readonly string ResetTemplate = "Game/EntityPanel/ResettableEvaluatorFragment";

    private readonly VisualElementLoader _visualElementLoader;
    private readonly ILoc _loc;
    private readonly DepthSensorFragment _depthSensorFragment;

    private HysteresisDepthSensor _sensor;
    private VisualElement _root;
    private Toggle _toggle;
    private VisualElement _bandRoot;
    private Label _readout;
    private Label _onLabel;
    private PreciseSlider _onSlider;
    private Label _hint;
    private Label _offLabel;
    private PreciseSlider _offSlider;
    private Toggle _startStateToggle;
    private static bool _hierarchyLogged;

    public HysteresisDepthSensorFragment(VisualElementLoader visualElementLoader,
                                         ILoc loc,
                                         DepthSensorFragment depthSensorFragment) {
      _visualElementLoader = visualElementLoader;
      _loc = loc;
      _depthSensorFragment = depthSensorFragment;
    }

    public VisualElement InitializeFragment() {
      _root = new VisualElement();

      var toggleRoot = _visualElementLoader.LoadVisualElement(ToggleTemplate);
      _toggle = toggleRoot.Q<Toggle>(ToggleName);
      Isolate(toggleRoot, _toggle);
      _toggle.text = _loc.T("Hysteresis.Toggle");
      _toggle.RegisterValueChangedCallback(evt => _sensor?.SetHysteresisEnabled(evt.newValue));
      _root.Add(toggleRoot);

      _bandRoot = new VisualElement();
      _root.Add(_bandRoot);
      var onRoot = CreateSliderRow(out _readout, out _onLabel, out _onSlider,
                                   value => _sensor?.SetOnThreshold(value));
      var offRoot = CreateSliderRow(out _hint, out _offLabel, out _offSlider,
                                    value => _sensor?.SetOffThreshold(value));
      _bandRoot.Add(onRoot);
      _bandRoot.Add(offRoot);

      var startStateRoot = _visualElementLoader.LoadVisualElement(ToggleTemplate);
      _startStateToggle = startStateRoot.Q<Toggle>(ToggleName);
      Isolate(startStateRoot, _startStateToggle);
      _startStateToggle.text = _loc.T("Hysteresis.StartState");
      _startStateToggle.RegisterValueChangedCallback(evt => _sensor?.SetStartState(evt.newValue));
      _bandRoot.Add(startStateRoot);

      var resetRoot = _visualElementLoader.LoadVisualElement(ResetTemplate);
      var resetButton = resetRoot.Q<Button>("Reset");
      resetButton.RegisterCallback<ClickEvent>(_ => _sensor?.ResetLatch());
      resetRoot.Q<Button>("ResetAll")?.ToggleDisplayStyle(false);
      resetRoot.ToggleDisplayStyle(true);
      _bandRoot.Add(resetRoot);

      LogHierarchyOnce(toggleRoot, onRoot, resetRoot);
      _root.ToggleDisplayStyle(false);
      return _root;
    }

    public void ShowFragment(BaseComponent entity) {
      _sensor = entity.GetComponent<HysteresisDepthSensor>();
      if (_sensor) {
        _toggle.SetValueWithoutNotify(_sensor.HysteresisEnabled);
      }
    }

    public void ClearFragment() {
      _sensor = null;
      SetVanillaControlsVisible(true);
      _root.ToggleDisplayStyle(false);
    }

    public void UpdateFragment() {
      _root.ToggleDisplayStyle(_sensor);
      if (!_sensor) {
        return;
      }
      var enabled = _sensor.HysteresisEnabled;
      _toggle.SetValueWithoutNotify(enabled);
      _bandRoot.ToggleDisplayStyle(enabled);
      SetVanillaControlsVisible(!enabled);
      if (!enabled) {
        return;
      }
      _startStateToggle.SetValueWithoutNotify(_sensor.StartState);
      var depthSensor = _sensor.DepthSensor;
      float min = depthSensor.MinThreshold;
      var max = depthSensor.MaxThreshold;
      var depth = depthSensor.Depth;

      _onLabel.text = _loc.T("Hysteresis.SwitchOnAt", Format(_sensor.OnThresholdFromFloor));
      _onSlider.UpdateValuesWithoutNotify(_sensor.OnThreshold, min, max);
      _onSlider.SetMarker(depth);
      _offLabel.text = _loc.T("Hysteresis.SwitchOffAt", Format(_sensor.OffThresholdFromFloor));
      _offSlider.UpdateValuesWithoutNotify(_sensor.OffThreshold, min, max);
      _offSlider.SetMarker(depth);

      var output = _loc.T(_sensor.LatchedState ? "Hysteresis.OutputOn" : "Hysteresis.OutputOff");
      if (_sensor.IsHolding) {
        output = _loc.T("Hysteresis.Holding", output);
      }
      _readout.text = _loc.T("Hysteresis.Readout", Format(depthSensor.DepthFromFloor), output);
      _hint.text = _sensor.IsRising
          ? _loc.T("Hysteresis.HintRising", Format(_sensor.OnThresholdFromFloor),
                   Format(_sensor.OffThresholdFromFloor))
          : _sensor.IsFalling
              ? _loc.T("Hysteresis.HintFalling", Format(_sensor.OnThresholdFromFloor),
                       Format(_sensor.OffThresholdFromFloor))
              : _loc.T("Hysteresis.HintSingle");
    }

    private VisualElement CreateSliderRow(out Label topLabel, out Label thresholdLabel,
                                          out PreciseSlider slider,
                                          System.Action<float> onChanged) {
      var row = _visualElementLoader.LoadVisualElement(SliderTemplate);
      topLabel = row.Q<Label>("Measurement");
      thresholdLabel = row.Q<Label>("ThresholdLabel");
      slider = row.Q<PreciseSlider>("ThresholdSlider");
      slider.SetStepWithoutNotify(ThresholdStep);
      slider.SetValueChangedCallback(value => onChanged(value));
      row.Q<VisualElement>("Mode")?.ToggleDisplayStyle(false);
      row.ToggleDisplayStyle(true);
      return row;
    }

    private void SetVanillaControlsVisible(bool visible) {
      _depthSensorFragment._modeDropdown?.ToggleDisplayStyle(visible);
      _depthSensorFragment._thresholdLabel?.ToggleDisplayStyle(visible);
      _depthSensorFragment._thresholdSlider?.ToggleDisplayStyle(visible);
    }

    private static string Format(float value) {
      return value.ToString("F2");
    }

    /// <summary>Hides everything in <paramref name="root"/> except the path to <paramref name="keep"/>.</summary>
    private static void Isolate(VisualElement root, VisualElement keep) {
      var current = keep;
      while (current != null && current != root) {
        var parent = current.parent;
        if (parent == null) {
          break;
        }
        foreach (var sibling in parent.Children()) {
          if (sibling != current) {
            sibling.ToggleDisplayStyle(false);
          }
        }
        current = parent;
      }
      root.ToggleDisplayStyle(true);
    }

    private static void LogHierarchyOnce(params VisualElement[] roots) {
      if (_hierarchyLogged) {
        return;
      }
      _hierarchyLogged = true;
      var builder = new StringBuilder("[HysteresisMod] UI template hierarchy:\n");
      foreach (var root in roots) {
        AppendHierarchy(builder, root, 0);
      }
      Debug.Log(builder.ToString());
    }

    private static void AppendHierarchy(StringBuilder builder, VisualElement element, int depth) {
      builder.Append(' ', depth * 2)
          .Append(element.GetType().Name)
          .Append(" #").Append(element.name)
          .Append(" .").Append(string.Join(" .", element.GetClasses()))
          .Append('\n');
      foreach (var child in element.Children()) {
        AppendHierarchy(builder, child, depth + 1);
      }
    }

  }
}
