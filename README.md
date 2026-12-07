# OpenMyPlates

SPT 4.1.6 client plugin.

Normally, double-clicking an armored rig opens its magazine/storage slots (the "Open" action).
The window that shows the rig's armor plates is reached via right-click -> "Inspect".
This plugin makes a left double-click on an armored rig open that Inspect window instead.

## Behavior

- Left double-click an armored rig (stash grid or equipment slot) -> opens the Inspect window
  (3D preview, spec panel and armor plate slots) instead of the rig's container window.
- Plain (non-armored) rigs keep vanilla behavior (their storage opens as usual).
- Right-click/context menu behavior is untouched.
- Works in the player's inventory, hideout stash and scav inventory, in the lobby and in raid.
- In-game toggle: press **F12** (BepInEx ConfigurationManager) -> **OpenMyPlates** -> `General / Enabled`.
  Changes take effect immediately, no restart needed.

## Install

Drop `OpenMyPlates.dll` directly into:

`<SPT>\BepInEx\plugins\`

(No subfolder or extra files needed.)

## Build

Requires the .NET SDK (4.7.2 targeting pack) and an SPT 4.1.6 install.

```
cd src
dotnet build -c Release /p:SPTPath="G:\Games\SPTarkov-4.1.6"
```

or deploy the DLL straight into the plugins folder:

```
dotnet build -c Release /p:SPTPath="G:\Games\SPTarkov-4.1.6" /p:DeployToSPT=true
```
