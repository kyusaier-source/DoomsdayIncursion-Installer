# Doomsday Incursion — One-Button Installer

[- 25 SCORE] DOOMSDAY INCURSION! TRY IF YOU DARE ENOUGH TO WITNESS THE SCENE!

A Chaos Mod-style GTA V Legacy event: two 400m planets (Earth + incursion
world) edge-collide in a rain/thunder storm, grind for 30 seconds, then both
explode. 2-minute sequence, one trigger key: **F7** (gift-safe lockout while
running, auto-ends and unlocks at 2:00).

## Requirements
- GTA V **Legacy Edition** (PC), story mode only — never GTA Online
- Script Hook V + Community Script Hook V .NET **3.1.0**
- OpenIV (first-time setup only)

## Download the installer
1. Go to the **Actions** tab → latest green **Build Doomsday Incursion
   Installer** run → **Artifacts** → download **DoomsdayIncursion_Installer**.
2. Unzip and run `DoomsdayIncursion_Installer.exe`.
   (Windows SmartScreen may warn about an unsigned exe: More info → Run anyway.)

## Install (one button)
1. The installer auto-detects your GTA V folder (or click Browse to pick it).
2. Click **INSTALL**. It backs up anything it replaces, installs the script
   (`scripts/DoomsdayIncursion.3.cs` + `.ini`) and the planet DLC pack
   (`mods/update/x64/dlcpacks/doomsdayplanets/dlc.rpf`).

## First-timers only: one-time OpenIV step
GTA only loads the planet pack if it is registered inside
`mods/update/update.rpf`. No installer can edit inside an .rpf — do this once:

1. Open **OpenIV**, enable **Edit mode**.
2. Go to `mods > update > update.rpf > common > data > dlclist.xml`,
   right-click → Edit, and add this line **inside** `<Paths>`, just before
   `</Paths>`:
   ```xml
   <Item>dlcpacks:/doomsdayplanets/</Item>
   ```
3. In the same folder open `extratitleupdatedata.meta`, and add this inside
   `<Mounts>`:
   ```xml
   <Item><deviceName>dlc_doomsdayplanets</deviceName><datFile>dlcpacks:/doomsdayplanets/dlc.rpf</datFile></Item>
   ```
4. Save both files. (The installer also writes these exact lines to
   `DoomsdayIncursion_OPENIV_SNIPPETS.txt` in your GTA folder.)

Already did this before / updating? Skip it — install is literally one button.

## Play
1. Launch GTA V story mode.
2. Press **F7**. Witness the scene. (F7 is ignored while the event runs, so
   double gifts can't cancel or restart it.)
3. Reload scripts anytime with **F4** console → `Reload()`.

## Uninstall
Run the installer and click **UNINSTALL** — it removes the mod and restores
your backups.

## Troubleshooting
- Orange "fallback spheres" notice: planet pack not loading — re-check the
  OpenIV step above (dlclist entry must be inside `<Paths>`).
- Compile errors: make sure the script is named `DoomsdayIncursion.3.cs`
  (the `.3` selects the SHVDN v3 API) and SHVDN is 3.1.0.
- Send `ScriptHookVDotNet.log` from your GTA folder when reporting bugs.
