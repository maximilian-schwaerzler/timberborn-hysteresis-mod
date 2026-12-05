# Changelog

## 1.0.0 (2026-12-05)

First public release on mod.io and the Steam Workshop.

- Hysteresis option (separate "Switch on at" and "Switch off at" thresholds) for every automation sensor with a threshold: Depth Sensor, Contamination Sensor, Flow Sensor, Power Meter, Resource Counter, Population Counter and Science Counter.
- The order of the two thresholds sets the direction (on when high, or on when low). Equal values behave like a vanilla single threshold.
- Live readout of the current value and output, with "(holding)" while the value is between the thresholds.
- "Reset to ON" and "Reset to OFF" buttons to force the held output into a known state.
- Separate threshold bands per unit for the Power Meter (power / Battery %) and Resource Counter (stock / Fill rate).
- Green and red band markers on the water while a Depth Sensor is selected.
- Settings are saved with the game and copied when a sensor is duplicated.
- English and German translations.
