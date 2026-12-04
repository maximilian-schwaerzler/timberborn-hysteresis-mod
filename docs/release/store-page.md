# Store page texts for Sensor Hysteresis 1.0.0

Copy-paste material for mod.io and the Steam Workshop. Images are in this folder and in `docs/images`.

## Files

| Use | File | Notes |
| --- | --- | --- |
| mod.io logo | `thumbnail-1280x720.jpg` | 16:9, 145 KB (mod.io: min 512x288, max 8 MB) |
| Steam Workshop preview | `Assets/Mods/HysteresisMod/Root/thumbnail.jpg` (same 16:9 image) | Built into the mod as `thumbnail.jpg`; the in-game upload panel picks it up. Must stay under 1 MB. |
| Square alternative | `thumbnail-square-640.jpg` | Swap in as `Root/thumbnail.jpg` if you prefer a square Steam tile. |
| Gallery screenshots | `docs/images/hero-depth-sensor.jpg`, `docs/images/panel-*.png` | Add on mod.io's media tab and Steam's "Add/edit images" page after uploading. |
| mod.io upload | `~/Timberborn/Mods/HysteresisMod.zip` | Produced by a clean build with ZIP enabled. |

## Name

Sensor Hysteresis (read from `manifest.json`; the Steam upload panel cannot change it)

## Summary (EN, 168 characters, for mod.io's 200-character summary)

Adds separate switch-on and switch-off thresholds to every automation sensor, so pumps, floodgates and valves run in calm, full cycles instead of flickering on and off.

## Summary (DE)

Fügt allen Automatisierungssensoren getrennte Ein- und Ausschaltschwellen hinzu, damit Pumpen, Schleusen und Ventile in ruhigen, vollen Zyklen laufen statt ständig zu flackern.

## Tags

- **Steam Workshop:** Mod · Update 1.1 · Quality of life · Buildings
- **mod.io:** Addon type: Mod · Compatibility: Update 1.1 · Type: QoL · Official or unofficial: Official pipeline

Only Update 1.1 is tested (game 1.1.2.9). The manifest allows 1.0 and later; add the Update 1.0 tag only after testing on 1.0.

## Long description (EN, Markdown, for mod.io)

A vanilla sensor has one threshold, so a pump wired to a Depth Sensor flickers on and off every time the water crosses that line. **Sensor Hysteresis** gives each sensor a second threshold: the output switches on at one value and only switches off again at another. Between the two it keeps its last state.

**Works with every threshold sensor:** Depth Sensor, Contamination Sensor, Flow Sensor, Power Meter, Resource Counter, Population Counter and Science Counter.

**Features**

- A **Hysteresis** checkbox on each sensor. Off means exactly vanilla behaviour.
- **Switch on at** and **Switch off at**. Their order sets the direction: on when high (drain pump) or on when low (refill pump).
- Live readout of the current value and output, with "(holding)" while inside the band.
- **Reset to ON** / **Reset to OFF** buttons to set the held output.
- Separate bands per unit for the Power Meter (power / Battery %) and Resource Counter (stock / Fill rate).
- Green and red markers on the water show the band while a Depth Sensor is selected.
- Saved with your game and copied when you duplicate a sensor.
- English and German.

**Example:** keep a reservoir between 1.0 m and 2.5 m. Set *Switch on at* to 1.0 m and *Switch off at* to 2.5 m and wire the sensor to a pump. The pump starts at 1.0 m and runs until the water reaches 2.5 m.

Can be added to existing saves. Source code and issues: https://github.com/maximilian-schwaerzler/timberborn-hysteresis-mod

## Long description (EN, Steam BBCode)

```
A vanilla sensor has one threshold, so a pump wired to a Depth Sensor flickers on and off every time the water crosses that line. [b]Sensor Hysteresis[/b] gives each sensor a second threshold: the output switches on at one value and only switches off again at another. Between the two it keeps its last state.

[b]Works with every threshold sensor:[/b] Depth Sensor, Contamination Sensor, Flow Sensor, Power Meter, Resource Counter, Population Counter and Science Counter.

[h2]Features[/h2]
[list]
[*] A [b]Hysteresis[/b] checkbox on each sensor. Off means exactly vanilla behaviour.
[*] [b]Switch on at[/b] and [b]Switch off at[/b]. Their order sets the direction: on when high (drain pump) or on when low (refill pump).
[*] Live readout of the current value and output, with "(holding)" while inside the band.
[*] [b]Reset to ON[/b] / [b]Reset to OFF[/b] buttons to set the held output.
[*] Separate bands per unit for the Power Meter (power / Battery %) and Resource Counter (stock / Fill rate).
[*] Green and red markers on the water show the band while a Depth Sensor is selected.
[*] Saved with your game and copied when you duplicate a sensor.
[*] English and German.
[/list]

[b]Example:[/b] keep a reservoir between 1.0 m and 2.5 m. Set [i]Switch on at[/i] to 1.0 m and [i]Switch off at[/i] to 2.5 m and wire the sensor to a pump. The pump starts at 1.0 m and runs until the water reaches 2.5 m.

Can be added to existing saves. Source code and issues: [url=https://github.com/maximilian-schwaerzler/timberborn-hysteresis-mod]GitHub[/url]
```

## Lange Beschreibung (DE, Steam BBCode)

Steam erlaubt eine eigene deutsche Beschreibung pro Sprache (auf der Workshop-Seite unter "Beschreibung bearbeiten" die Sprache wechseln). Auf mod.io einfach unter die englische Beschreibung setzen.

```
Ein normaler Sensor hat nur einen Schwellwert. Eine Pumpe an einem Tiefensensor schaltet deshalb jedes Mal ein und aus, wenn das Wasser diese Linie kreuzt. [b]Sensor Hysteresis[/b] gibt jedem Sensor einen zweiten Schwellwert: Der Ausgang schaltet bei einem Wert ein und erst bei einem anderen wieder aus. Dazwischen behält er seinen letzten Zustand.

[b]Funktioniert mit allen Sensoren mit Schwellwert:[/b] Tiefensensor, Kontaminierungssensor, Durchlaufsensor, Energiemesser, Ressourcenzähler, Bevölkerungszähler und Wissenschaftszähler.

[h2]Funktionen[/h2]
[list]
[*] Ein Kästchen [b]Hysterese[/b] an jedem Sensor. Ausgeschaltet verhält sich der Sensor genau wie im Grundspiel.
[*] [b]Einschalten bei[/b] und [b]Ausschalten bei[/b]. Ihre Reihenfolge bestimmt die Richtung: an bei hohem Wert (Abpumpen) oder an bei niedrigem Wert (Auffüllen).
[*] Live-Anzeige von Messwert und Ausgang, mit "(hält)", solange der Wert zwischen den Schwellen liegt.
[*] Knöpfe [b]Auf AN zurücksetzen[/b] / [b]Auf AUS zurücksetzen[/b], um den gehaltenen Zustand festzulegen.
[*] Getrennte Schwellen je Einheit für Energiemesser (Leistung / Batterie %) und Ressourcenzähler (Bestand / Füllstand).
[*] Grüne und rote Markierungen auf dem Wasser zeigen den Bereich, solange ein Tiefensensor ausgewählt ist.
[*] Wird mit dem Spielstand gespeichert und beim Duplizieren eines Sensors übernommen.
[*] Deutsch und Englisch.
[/list]

[b]Beispiel:[/b] Ein Becken soll zwischen 1,0 m und 2,5 m bleiben. [i]Einschalten bei[/i] auf 1,0 m, [i]Ausschalten bei[/i] auf 2,5 m stellen und den Sensor mit einer Pumpe verbinden. Die Pumpe startet bei 1,0 m und läuft, bis das Wasser 2,5 m erreicht.

Kann in bestehende Spielstände eingebaut werden. Quellcode und Fehlermeldungen: [url=https://github.com/maximilian-schwaerzler/timberborn-hysteresis-mod]GitHub[/url]
```

## Changelog entry (for mod.io file notes and Steam change notes)

1.0.0: First public release. Hysteresis for Depth, Contamination and Flow Sensors, Power Meter, and Resource, Population and Science Counters, with live readout, Reset to ON/OFF buttons, Depth Sensor band markers, and English and German text.

## Upload steps

### Steam Workshop (in game)

1. Close Unity's batch build and start Timberborn through Steam.
2. Main menu → **Mod Manager** → upload panel, select **Sensor Hysteresis**.
3. Check the thumbnail preview, paste the English BBCode description, set visibility (start with **Hidden** or **Friends only** to check the page, then switch to Public), and choose the tags.
4. Accept the Workshop terms if asked, then **Upload**. This writes `workshop_data.json` into `~/Timberborn/Mods/HysteresisMod`; keep it (clean builds preserve it) so later uploads update the same item.
5. On the Workshop page: add the gallery screenshots and the German description.

### mod.io (website)

1. Sign in at https://mod.io/g/timberborn and choose **Add mod**.
2. Name *Sensor Hysteresis*, logo `thumbnail-1280x720.jpg`, summary and description from above, tags.
3. Upload `~/Timberborn/Mods/HysteresisMod.zip` as the file, version `1.0.0`, changelog from above.
4. Add the screenshots, then publish.

Rebuild the ZIP *before* the Steam upload, or rebuild after it without `workshop_data.json`: a ZIP built after the Steam upload includes that file.
