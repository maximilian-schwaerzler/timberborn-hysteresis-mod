# Hysteresis for Timberborn

A Timberborn mod that adds **hysteresis** (separate switch-on and switch-off thresholds) to automation sensors.

A vanilla sensor has one threshold, so a pump wired to a Depth Sensor flickers on and off every time the water crosses that line. With hysteresis, the output switches on at one level and only switches off again at a second level. Between the two it keeps its last state, so your pumps, floodgates and valves run in calm, full cycles.

## Features

Currently supported: **Depth Sensor**.

- **Hysteresis toggle** on the Depth Sensor panel. When it is off, the sensor behaves exactly like vanilla.
- **"Switch on at" and "Switch off at" sliders.** Their order sets the direction:
  - *Switch on* above *switch off*: on when the water is high, off when it is low (for example a drain pump).
  - *Switch on* below *switch off*: on when the water is low, off when it is high (for example a refill pump).
  - Equal values behave like a normal single threshold.
- **Live readout** of the current depth and output, with "(holding)" shown while the water is between the thresholds.
- **Reset button** that forces the held output back to the start state, like the Memory building's Reset.
- **Start/reset state toggle** that chooses whether the output is ON or OFF when hysteresis is enabled or reset while the water is inside the band.
- **Band markers on the water** while the sensor is selected: green at the switch-on level, red at the switch-off level.
- Settings are **saved with your game** and **copied when you duplicate** a sensor.
- English and German text.

**Planned:** hysteresis for more of the game's automation sensors.

## Installation

Requires Timberborn 1.0 or later.

1. Download the latest release (or build the mod yourself, see below).
2. Copy the `HysteresisMod` folder into `Documents/Timberborn/Mods`.
3. Start Timberborn and enable **Hysteresis** in the Mod Manager.

## Usage

1. Select a Depth Sensor and tick **Hysteresis** in its panel.
2. Set **Switch on at** and **Switch off at**. The hint under the sliders tells you which way the band works.
3. Optionally pick the **start/reset state** and press **Reset** to apply it.
4. Wire the sensor to your buildings as usual.

Example: to keep a reservoir between 1.0 m and 2.5 m with a refill pump, set *Switch on at* 1.0 m and *Switch off at* 2.5 m. The pump starts when the water drops to 1.0 m and keeps running until it reaches 2.5 m.

## Building from source

This repository is a fork of the official [Timberborn Modding Tools](https://github.com/mechanistry/timberborn-modding) Unity project by Mechanistry. The mod lives in [`Assets/Mods/HysteresisMod`](Assets/Mods/HysteresisMod); the other folders under `Assets/Mods` are the upstream example mods.

1. Install **Unity 6000.5.11f1** through Unity Hub, with the **Windows Build Support** and **Mac Build Support** modules.
2. Clone this repository and add it to Unity Hub. Before opening it, add `-disable-assembly-updater` to the project's command line arguments.
3. Open the project and run **Timberborn → Import Timberborn DLLs and assets**, pointing it at your Timberborn installation. The imported files go to `Assets/Plugins` and are not committed.
4. Open **Timberborn → Show Mod Builder**, tick **HysteresisMod** and click **Build**. The mod is written to `Documents/Timberborn/Mods`.

For details on the modding tools, see the [official modding wiki](https://github.com/mechanistry/timberborn-modding/wiki), in particular [Unity setup](https://github.com/mechanistry/timberborn-modding/wiki/Unity-setup) and [Mod Builder](https://github.com/mechanistry/timberborn-modding/wiki/Mod-Builder).

## Credits and license

Built on the [Timberborn Modding Tools](https://github.com/mechanistry/timberborn-modding) by Mechanistry, released under the MIT License. See [LICENSE](LICENSE).
