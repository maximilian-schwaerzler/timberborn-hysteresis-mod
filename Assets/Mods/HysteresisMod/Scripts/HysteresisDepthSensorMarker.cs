using Timberborn.AutomationBuildingsUI;
using Timberborn.BaseComponentSystem;
using Timberborn.BlockSystem;
using Timberborn.Rendering;
using Timberborn.SelectionSystem;
using UnityEngine;

namespace HysteresisMod {
  /// <summary>
  /// While a Depth Sensor with hysteresis is selected, replaces the vanilla blue threshold
  /// marker on the water with two markers: green at "switch on", red at "switch off".
  /// </summary>
  public class HysteresisDepthSensorMarker : BaseComponent,
                                             IAwakableComponent,
                                             IUpdatableComponent,
                                             ISelectionListener {

    private static readonly Color OnColor = new(0.2f, 0.85f, 0.2f);
    private static readonly Color OffColor = new(0.9f, 0.2f, 0.2f);
    private static readonly float MarkerYOffset = 0.02f;

    private readonly MarkerDrawerFactory _markerDrawerFactory;
    private HysteresisDepthSensor _sensor;
    private DepthSensorMarker _vanillaMarker;
    private BlockObject _blockObject;
    private MeshDrawer _onDrawer;
    private MeshDrawer _offDrawer;

    public HysteresisDepthSensorMarker(MarkerDrawerFactory markerDrawerFactory) {
      _markerDrawerFactory = markerDrawerFactory;
    }

    public void Awake() {
      _sensor = GetComponent<HysteresisDepthSensor>();
      _vanillaMarker = GetComponent<DepthSensorMarker>();
      _blockObject = GetComponent<BlockObject>();
      _onDrawer = _markerDrawerFactory.CreateTileDrawer(OnColor);
      _offDrawer = _markerDrawerFactory.CreateTileDrawer(OffColor);
      DisableComponent();
    }

    public void Update() {
      if (!_sensor.HysteresisEnabled) {
        if (_vanillaMarker && !_vanillaMarker.Enabled) {
          _vanillaMarker.EnableComponent();
        }
        return;
      }
      if (_vanillaMarker && _vanillaMarker.Enabled) {
        _vanillaMarker.DisableComponent();
      }
      var coordinates = _sensor.DepthSensor.SensorCoordinates;
      var tile = new Vector3Int(coordinates.x, coordinates.y, 0);
      _offDrawer.DrawAtCoordinates(tile, _sensor.OffThreshold + MarkerYOffset);
      _onDrawer.DrawAtCoordinates(tile, _sensor.OnThreshold + MarkerYOffset);
    }

    public void OnSelect() {
      if (!_blockObject.IsPreview) {
        EnableComponent();
      }
    }

    public void OnUnselect() {
      DisableComponent();
    }

  }
}
