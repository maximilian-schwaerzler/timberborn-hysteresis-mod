using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Timberborn.BaseComponentSystem;
using Timberborn.CoreUI;
using Timberborn.EntityPanelSystem;
using Timberborn.Localization;
using Timberborn.UIFormatters;
using UnityEngine;
using UnityEngine.UIElements;

namespace HysteresisMod {
  /// <summary>
  /// Entity panel fragment shown with a vanilla sensor's controls. It reuses the game's own
  /// UXML templates (lever toggle, sensor slider, number field, reset button) so the controls
  /// match the game style. While hysteresis is on, the vanilla comparison and threshold
  /// controls are taken out of the panel and the band controls are shown instead.
  /// </summary>
  internal abstract class HysteresisFragment<TSensor> : IEntityPanelFragment
      where TSensor : HysteresisSensor {

    private static readonly string ToggleTemplate = "Game/EntityPanel/LeverFragment";
    private static readonly string ToggleName = "SpringReturn";
    private static readonly string SliderTemplate = "Game/EntityPanel/WaterSensorFragment";
    private static readonly string NumberTemplate = "Game/EntityPanel/ScienceCounterFragment";
    private static readonly string ResetTemplate = "Game/EntityPanel/ResettableEvaluatorFragment";
    private static bool _hierarchyLogged;

    private readonly VisualElementLoader _visualElementLoader;
    private readonly List<RemovedElement> _removedVanillaControls = new();
    protected readonly ILoc Loc;

    private TSensor _sensor;
    private VisualElement _root;
    private Toggle _toggle;
    private VisualElement _bandRoot;
    private ThresholdRow _onRow;
    private ThresholdRow _offRow;

    protected HysteresisFragment(VisualElementLoader visualElementLoader, ILoc loc) {
      _visualElementLoader = visualElementLoader;
      Loc = loc;
    }

    protected TSensor Sensor => _sensor;

    /// <summary>Vanilla controls replaced by the band while hysteresis is on.</summary>
    protected abstract IEnumerable<VisualElement> GetVanillaThresholdControls();

    /// <summary>Formats a value of the sensor's current channel, with its unit.</summary>
    protected abstract string FormatValue(float value);

    public VisualElement InitializeFragment() {
      _root = new VisualElement();

      var toggleRoot = _visualElementLoader.LoadVisualElement(ToggleTemplate);
      _toggle = toggleRoot.Q<Toggle>(ToggleName);
      Isolate(toggleRoot, _toggle);
      _toggle.text = Loc.T("Hysteresis.Toggle");
      _toggle.RegisterValueChangedCallback(evt => _sensor?.SetHysteresisEnabled(evt.newValue));
      _root.Add(toggleRoot);

      _bandRoot = new VisualElement();
      _root.Add(_bandRoot);
      _onRow = CreateThresholdRow(value => _sensor?.SetOnThreshold(value));
      _offRow = CreateThresholdRow(value => _sensor?.SetOffThreshold(value));
      _bandRoot.Add(_onRow.Root);
      _bandRoot.Add(_offRow.Root);

      var resetRoot = _visualElementLoader.LoadVisualElement(ResetTemplate);
      // Memory-style pair of red buttons: force the held output ON or OFF.
      var resetOnButton = resetRoot.Q<Button>("Reset");
      resetOnButton.text = Loc.T("Hysteresis.ResetToOn");
      resetOnButton.RegisterCallback<ClickEvent>(_ => _sensor?.ResetLatch(true));
      var resetOffButton = resetRoot.Q<Button>("ResetAll");
      resetOffButton.text = Loc.T("Hysteresis.ResetToOff");
      resetOffButton.RegisterCallback<ClickEvent>(_ => _sensor?.ResetLatch(false));
      resetOffButton.ToggleDisplayStyle(true);
      resetRoot.ToggleDisplayStyle(true);
      _bandRoot.Add(resetRoot);

      LogHierarchyOnce(toggleRoot, _onRow.Root, resetRoot);
      _root.ToggleDisplayStyle(false);
      return _root;
    }

    public void ShowFragment(BaseComponent entity) {
      _sensor = entity.GetComponent<TSensor>();
      if (_sensor) {
        _toggle.SetValueWithoutNotify(_sensor.HysteresisEnabled);
        _onRow.Slider.SetStepWithoutNotify(_sensor.Step);
        _offRow.Slider.SetStepWithoutNotify(_sensor.Step);
      }
    }

    public void ClearFragment() {
      _sensor = null;
      RestoreVanillaControls();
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
      if (!enabled) {
        RestoreVanillaControls();
        return;
      }
      RemoveVanillaControls();
      // Vanilla mode/good/district changes set the output directly; put the band's state back.
      _sensor.Reevaluate();

      var on = Display(_sensor.OnThreshold);
      var off = Display(_sensor.OffThreshold);
      UpdateRow(_onRow, _sensor.OnThreshold, Loc.T("Hysteresis.SwitchOnAt", on));
      UpdateRow(_offRow, _sensor.OffThreshold, Loc.T("Hysteresis.SwitchOffAt", off));

      var output = Loc.T(_sensor.LatchedState ? "Hysteresis.OutputOn" : "Hysteresis.OutputOff");
      if (_sensor.IsHolding) {
        output = Loc.T("Hysteresis.Holding", output);
      }
      var displayValue = _sensor.DisplayValue;
      var now = displayValue.HasValue ? Display(displayValue.Value) : "-";
      _onRow.TopLabel.text = Loc.T("Hysteresis.Readout", now, output);
      _offRow.TopLabel.text = _sensor.IsRising
          ? Loc.T("Hysteresis.HintRising", on, off)
          : _sensor.IsFalling
              ? Loc.T("Hysteresis.HintFalling", on, off)
              : Loc.T("Hysteresis.HintSingle");
    }

    protected string FormatWithUnit(string unitLocKey, float value, string format) {
      return Loc.T(unitLocKey, value.ToString(format, CultureInfo.InvariantCulture));
    }

    protected string FormatPercent(float value) {
      return FormatWithUnit(UnitFormatter.PercentUnitLocKey, Mathf.Round(value * 100f), "F0");
    }

    protected static string FormatCount(float value) {
      return Mathf.RoundToInt(value).ToString(CultureInfo.InvariantCulture);
    }

    private string Display(float value) {
      return FormatValue(value - _sensor.DisplayOffset);
    }

    private void UpdateRow(ThresholdRow row, float threshold, string label) {
      row.ThresholdLabel.text = label;
      var isInteger = _sensor.IsInteger;
      row.Slider.ToggleDisplayStyle(!isInteger);
      // Toggle the whole template copy: its frame would otherwise show as an empty box.
      row.FieldRoot.ToggleDisplayStyle(isInteger);
      if (isInteger) {
        row.Field.SetValueWithoutNotify(Mathf.RoundToInt(threshold));
        return;
      }
      row.Slider.UpdateValuesWithoutNotify(threshold, _sensor.MinThreshold, _sensor.MaxThreshold);
      var marker = _sensor.DisplayValue;
      if (marker.HasValue) {
        row.Slider.SetMarker(marker.Value);
      } else {
        row.Slider.ClearMarker();
      }
    }

    private ThresholdRow CreateThresholdRow(System.Action<float> onChanged) {
      var root = _visualElementLoader.LoadVisualElement(SliderTemplate);
      var row = new ThresholdRow {
          Root = root,
          TopLabel = root.Q<Label>("Measurement"),
          ThresholdLabel = root.Q<Label>("ThresholdLabel"),
          Slider = root.Q<PreciseSlider>("ThresholdSlider"),
      };
      row.Slider.SetValueChangedCallback(value => onChanged(value));
      root.Q<VisualElement>("Mode")?.ToggleDisplayStyle(false);
      root.ToggleDisplayStyle(true);

      var numberRoot = _visualElementLoader.LoadVisualElement(NumberTemplate);
      row.Field = numberRoot.Q<IntegerField>("Threshold");
      Isolate(numberRoot, row.Field);
      row.Field.label = string.Empty;
      row.Field.isDelayed = true;
      row.Field.RegisterValueChangedCallback(evt => onChanged(evt.newValue));
      row.FieldRoot = numberRoot;
      numberRoot.ToggleDisplayStyle(false);
      row.Slider.parent.Add(numberRoot);
      return row;
    }

    private void RemoveVanillaControls() {
      if (_removedVanillaControls.Count > 0) {
        return;
      }
      foreach (var element in GetVanillaThresholdControls()) {
        var parent = element?.parent;
        if (parent != null) {
          _removedVanillaControls.Add(new RemovedElement(element, parent, parent.IndexOf(element)));
        }
      }
      // Remove after recording, so the recorded indices are the original ones.
      foreach (var removed in _removedVanillaControls) {
        removed.Element.RemoveFromHierarchy();
      }
    }

    private void RestoreVanillaControls() {
      if (_removedVanillaControls.Count == 0) {
        return;
      }
      _removedVanillaControls.Sort((a, b) => a.Index.CompareTo(b.Index));
      foreach (var removed in _removedVanillaControls) {
        removed.Parent.Insert(Mathf.Min(removed.Index, removed.Parent.childCount), removed.Element);
      }
      _removedVanillaControls.Clear();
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

    private class ThresholdRow {

      public VisualElement Root;
      public Label TopLabel;
      public Label ThresholdLabel;
      public PreciseSlider Slider;
      public IntegerField Field;
      public VisualElement FieldRoot;

    }

    private readonly struct RemovedElement {

      public readonly VisualElement Element;
      public readonly VisualElement Parent;
      public readonly int Index;

      public RemovedElement(VisualElement element, VisualElement parent, int index) {
        Element = element;
        Parent = parent;
        Index = index;
      }

    }

  }
}
