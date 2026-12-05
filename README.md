# Sensor Hysteresis for Timberborn

[![Steam Workshop](https://img.shields.io/badge/Steam_Workshop-Subscribe-1b2838?logo=steam)](https://steamcommunity.com/sharedfiles/filedetails/?id=3850870162)
[![mod.io](https://img.shields.io/badge/mod.io-Download-07c1d8)](https://mod.io/g/timberborn/m/sensor-hysteresis)

A Timberborn mod that adds **hysteresis** (separate switch-on and switch-off thresholds) to automation sensors.

A vanilla sensor has one threshold, so a pump wired to a Depth Sensor flickers on and off every time the water crosses that line. With hysteresis, the output switches on at one level and only switches off again at a second level. Between the two it keeps its last state, so your pumps, floodgates and valves run in calm, full cycles.

![Depth Sensor with hysteresis: green switch-on and red switch-off markers on the water, panel holding the output ON](docs/images/hero-depth-sensor.jpg)

## Features

Hysteresis is available on every automation sensor that has a threshold:

| Sensor | Threshold controls |
| --- | --- |
| Depth Sensor | Sliders |
| Contamination Sensor | Sliders |
| Flow Sensor | Sliders |
| Power Meter | Number fields (sliders in Battery % mode) |
| Resource Counter | Number fields (sliders in Fill rate mode) |
| Population Counter | Number fields |
| Science Counter | Number fields |

- **Hysteresis toggle** on each sensor's panel. When it is off, the sensor behaves exactly like vanilla.
- **"Switch on at" and "Switch off at" thresholds.** Their order sets the direction:
  - *Switch on* above *switch off*: on when the value is high, off when it is low (for example a drain pump).
  - *Switch on* below *switch off*: on when the value is low, off when it is high (for example a refill pump).
  - Equal values behave like a normal single threshold.
- **Live readout** of the current value and output, with "(holding)" shown while the value is between the thresholds.
- **"Reset to ON" and "Reset to OFF" buttons** that force the held output into a known state, like the vanilla Memory building.
- **Separate bands per unit.** The Power Meter keeps one band for power and another for Battery %, and the Resource Counter one for stock and another for Fill rate, so switching modes doesn't scramble your settings.
- **Vanilla controls stay visible**, such as the good, mode, district and "include inputs" options.
- **Band markers on the water** for the Depth Sensor while it is selected: green at the switch-on level, red at the switch-off level.
- Settings are **saved with your game** and **copied when you duplicate** a sensor.
- English and German text.

### Screenshots

| Depth Sensor (holding) | Contamination Sensor |
| --- | --- |
| ![Depth Sensor panel holding inside the band](docs/images/panel-depth-sensor-holding.png) | ![Contamination Sensor panel with hysteresis sliders](docs/images/panel-contamination-sensor.png) |
| **Power Meter** | **Resource Counter** |
| ![Power Meter panel with hysteresis number fields](docs/images/panel-power-meter.png) | ![Resource Counter panel with hysteresis number fields](docs/images/panel-resource-counter.png) |

## Installation

Requires Timberborn 1.0 or later.

**Steam:** subscribe on the [Steam Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3850870162).

**mod.io:** subscribe on [mod.io](https://mod.io/g/timberborn/m/sensor-hysteresis), or through the in-game mod browser.

**Manually:** download the files from mod.io (or build the mod yourself, see below) and copy the `HysteresisMod` folder into `Documents/Timberborn/Mods`.

Then start Timberborn and enable **Sensor Hysteresis** in the Mod Manager.

## Usage

1. Select a sensor and tick **Hysteresis** in its panel.
2. Set **Switch on at** and **Switch off at**. Their order decides which way the band works (see Features).
3. If the value is already between the thresholds, press **Reset to ON** or **Reset to OFF** to choose the starting output.
4. Wire the sensor to your buildings as usual.

Example: to keep a reservoir between 1.0 m and 2.5 m with a refill pump, set the Depth Sensor's *Switch on at* to 1.0 m and *Switch off at* to 2.5 m. The pump starts when the water drops to 1.0 m and keeps running until it reaches 2.5 m.

## Building from source

This repository is a fork of the official [Timberborn Modding Tools](https://github.com/mechanistry/timberborn-modding) Unity project by Mechanistry. The mod lives in [`Assets/Mods/HysteresisMod`](Assets/Mods/HysteresisMod); the other folders under `Assets/Mods` are the upstream example mods.

1. Install **Unity 6000.5.11f1** through Unity Hub, with the **Windows Build Support** and **Mac Build Support** modules.
2. Clone this repository and add it to Unity Hub. Before opening it, add `-disable-assembly-updater` to the project's command line arguments.
3. Open the project and run **Timberborn → Import Timberborn DLLs and assets**, pointing it at your Timberborn installation. The imported files go to `Assets/Plugins` and are not committed.
4. Open **Timberborn → Show Mod Builder**, tick **HysteresisMod** and click **Build**. The mod is written to `Documents/Timberborn/Mods`.

For details on the modding tools, see the [official modding wiki](https://github.com/mechanistry/timberborn-modding/wiki), in particular [Unity setup](https://github.com/mechanistry/timberborn-modding/wiki/Unity-setup) and [Mod Builder](https://github.com/mechanistry/timberborn-modding/wiki/Mod-Builder).

## Credits and license

Built on the [Timberborn Modding Tools](https://github.com/mechanistry/timberborn-modding) by Mechanistry, released under the MIT License. See [LICENSE](LICENSE).
