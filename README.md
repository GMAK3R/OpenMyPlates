# OpenMyPlates

SPT 5.0 client plugin.

Normally, double-clicking an armored rig opens its magazine/storage slots (the "Open" action),
and the window that shows its armor plates is reached via right-click -> "Inspect".
OpenMyPlates flips that around.

## Behavior

- **Double-click** an armored rig (stash grid or equipment slot) -> opens the Inspect window
  (3D preview, spec panel and armor plate slots) instead of the rig's container window.
- **Right-click** an armored rig -> the context menu lists **OPEN** first, above INSPECT.
- Plain (non-armored) rigs keep vanilla behavior.
- Right-click behavior on Body armor, helmets and everything else is untouched.
- Works in the player's inventory, hideout stash and scav inventory, in the lobby and in raid.
- In-game toggle: press **F12** (BepInEx ConfigurationManager) -> **OpenMyPlates** -> `General / Enabled`.
  When disabled, both the double-click behavior and the context menu go back to vanilla immediately
  (no restart needed).

## Install

Drop `OpenMyPlates.dll` directly into:

`<SPT>\BepInEx\plugins\`

(No subfolder or extra files needed. Requires SPT 5.0 - the client is IL2CPP from this version on,
so 4.x builds of this plugin will not load.)

## Build

Requires the .NET 10 SDK and an SPT 5.0 install. The game assemblies and SPT's client modules come
from NuGet (`EscapeFromTushonka.GameLibs`, `SPTushonka.Modules`, `BepInEx.Unity.IL2CPP`), so the
install is only needed for the optional deploy step below.

```
cd src
dotnet build -c Release -p:SPTPath="C:\SPTarkov-5.0.0"
```

or copy the DLL straight into the plugins folder after building:

```
dotnet build -c Release -p:SPTPath="C:\SPTarkov-5.0.0" -p:DeployToSPT=true
```

The mod version lives in one place, `<ModVersion>` in `src/OpenMyPlates.csproj`; it feeds both the
assembly version and the `[BepInPlugin]` version string.

## What changed for SPT 5.0

The 4.1 build derived from `BaseUnityPlugin` and patched everything with `Harmony.PatchAll`. SPT 5.0
runs the game on IL2CPP next to a .NET 10 runtime, so:

- The plugin derives from `BasePlugin` and patches in `Load()` with SPT's `ModulePatch` classes.
- `ItemView.OnClick` alone is no longer enough: 5.0 added an override on `GridItemView` (which
  `SlotItemView` inherits), so the double-click patch exists for both.
- The right-click order no longer reorders the `AllInteractions` getter. In 5.0 that getter is a
  one-line field read whose native body is shared with unrelated getters, which makes it unsafe to
  detour; the static interaction list it returns is swapped for an Open-first copy around
  `ItemUiContext.ShowContextMenu` instead, and swapped back before the menu returns.
- `ItemView.ItemUiContext` is a property in 5.0 (it was a protected field in 4.1), and
  `ItemUiContext.ShowContextMenu` takes the click position as a second argument.
