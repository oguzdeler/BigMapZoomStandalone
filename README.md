I made a new mod containing the feature, so this become obsolete and won't be updated.

[Tactical Map MFD](https://github.com/oguzdeler/TacticalMapMFD)


# Big Map Zoom Control (`BigMapZoomStandalone`)

A lightweight BepInEx 5 plugin for **Nuclear Option** that multiplies mouse-wheel zoom speed on the full-screen tactical map (`DynamicMap`). Designed especially for oversized custom maps where vanilla scroll-wheel zooming takes too many notches to zoom in or out.

## What It Does

- Hooks `DynamicMap.MapControls()` via Harmony.
- Multiplies the per-frame scroll-wheel zoom delta by a configurable factor (`Wheel Zoom Multiplier`, default `3.0x`, range `1.0x` – `200.0x`).
- Only activates when the full-screen map is maximized (`DynamicMap.mapMaximized`) and the mouse wheel is scrolled, clamping the resulting zoom level to the game's standard `1.0` – `40.0` bounds.
- Leaves all other camera, mini-map, and gameplay controls untouched.

## Configuration

A config file is generated at `BepInEx/config/com.nuclearoption.bigmapzoom.standalone.cfg` on first launch (and can be edited live in-game with BepInEx ConfigurationManager):

- **`Wheel Zoom Multiplier`** (default `3.0`, range `1.0` – `200.0`): Multiplier applied to each scroll-wheel notch while the full-screen map is open. Set to `1.0` for vanilla speed.

## Installation

1. Install **BepInEx 5 (Mono x64)** into your Nuclear Option game folder.
2. Download `BigMapZoomStandalone.dll` from the repository's **Releases** page.
3. Place `BigMapZoomStandalone.dll` into `Nuclear Option/BepInEx/plugins/BigMapZoomStandalone/`.

## Building from Source

```bash
dotnet build BigMapZoomStandalone.csproj -c Release /p:GameDir="/path/to/Nuclear Option"
```

The compiled DLL will be output to `bin/Release/BigMapZoomStandalone.dll`.

## AI Assistance Declaration

AI assistance was used for code optimization, build/release preparation, and documentation.

## License

Published under the [MIT License](LICENSE).
