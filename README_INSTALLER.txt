DOOMSDAY INCURSION - ONE-BUTTON INSTALLER (v4.8)
================================================

WHAT IT IS
----------
A small Windows app (DoomsdayIncursion_Installer.exe) with two big buttons:
INSTALL and UNINSTALL. It auto-detects your GTA V folder (registry + common
Steam/Epic/Rockstar paths) or lets you Browse to it.

BEFORE BUILDING: THE ONE FILE THAO MUST SUPPLY
----------------------------------------------
payload/doomsdayplanets/dlc.rpf

Copy your WORKING planet pack from your PC:
  <GTA V>\mods\update\x64\dlcpacks\doomsdayplanets\dlc.rpf
into this folder's payload\doomsdayplanets\ BEFORE building the exe.
That dlc.rpf was built by you in CodeWalker/OpenIV and confirmed working
in-game; we don't have a copy, so it cannot be bundled until you supply it.
Without it the installer still installs the script, but clearly reports the
planet DLC pack as a manual step (fallback spheres in-game until installed).

HOW TO BUILD THE EXE (pick one)
-------------------------------
Option A - on your Windows PC:
  1. Install Python 3 from python.org (tick "Add Python to PATH").
  2. Double-click build_exe.bat in this folder.
  3. Result: dist\DoomsdayIncursion_Installer.exe (single file, payload inside).

Option B - GitHub Actions (no local Python needed):
  1. Push this installer folder to a repo (e.g. under kyusaier-source),
     keeping .github/workflows/build-installer.yml at the repo root level
     (if the installer is a subfolder, adjust the workflow paths).
  2. Actions tab > "Build Doomsday Incursion Installer" > Run workflow.
  3. Download the DoomsdayIncursion_Installer artifact (the .exe).
  Note: nothing has been pushed for you - this is ready when you are.

WHAT INSTALL DOES
-----------------
1. Backs up anything it will touch (existing script/ini, dlc.rpf, loose
   dlclist/extratitle files) into:
     <GTA V>\DoomsdayIncursion_backups\<timestamp>\
2. Copies DoomsdayIncursion.3.cs + DoomsdayIncursion.ini into <GTA V>\scripts\
   and removes an old plain DoomsdayIncursion.cs if present (wrong SHVDN API).
3. If payload dlc.rpf was bundled, copies it to:
     <GTA V>\mods\update\x64\dlcpacks\doomsdayplanets\dlc.rpf
4. dlclist.xml / extratitleupdatedata.meta: edited automatically ONLY if
   loose copies exist. Normally they live INSIDE mods\update\update.rpf,
   which this installer cannot edit - in that case it logs the exact OpenIV
   steps and writes DoomsdayIncursion_OPENIV_SNIPPETS.txt into your GTA
   folder with ready-to-paste lines:
     - dlclist.xml: <Item>dlcpacks:/doomsdayplanets/</Item> before </Paths>
     - extratitleupdatedata.meta: dlc_doomsdayplanets mount inside <Mounts>
   The log never claims a step succeeded unless it actually did.

WHAT UNINSTALL DOES
-------------------
Removes the installed script/ini, dlc.rpf and snippets file, then restores
the latest backup (your previous script/ini/dlclist/etc.). Entries you added
inside update.rpf via OpenIV must be removed there manually - the uninstall
log reminds you.

HONEST LIMITS
-------------
- update.rpf internals (dlclist.xml, extratitleupdatedata.meta) need OpenIV
  unless loose copies exist. That is the one remaining manual step, with
  copy-paste snippets provided.
- Requires Script Hook V + Community Script Hook V .NET 3.1.0 already
  installed (script filename .3.cs targets the v3 API).
- Story mode only. Never GTA Online.
- After install: launch story mode, press F7. F7 is locked while the
  2-minute event runs; it auto-ends and unlocks at 2:00.
  Reload scripts in-game with F4 console > Reload().

HEADLESS USE / TESTING
----------------------
  python installer.py --self-test          fake-GTA install/uninstall test
  python installer.py --install "D:\...\Grand Theft Auto V"
  python installer.py --uninstall "D:\...\Grand Theft Auto V"
