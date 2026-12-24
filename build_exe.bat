@echo off
REM Build DoomsdayIncursion_Installer.exe (single file, windowed)
REM Run this on Windows from the installer folder.
setlocal
cd /d %~dp0

python --version >nul 2>&1
if errorlevel 1 (
  echo Python not found. Install Python 3 from python.org ^(tick "Add to PATH"^) and retry.
  pause
  exit /b 1
)

if not exist payload\doomsdayplanets\dlc.rpf (
  echo WARNING: payload\doomsdayplanets\dlc.rpf is missing.
  echo The exe will still build, but planet DLC install will be a manual step.
  echo Copy your working dlc.rpf there first for a true one-button install.
  echo.
)

python -m pip install --upgrade pyinstaller
if errorlevel 1 goto :fail

python -m PyInstaller --noconfirm --clean --onefile --windowed ^
  --name DoomsdayIncursion_Installer ^
  --add-data "payload;payload" ^
  installer.py
if errorlevel 1 goto :fail

echo.
echo Done: dist\DoomsdayIncursion_Installer.exe
pause
exit /b 0

:fail
echo Build failed - see messages above.
pause
exit /b 1
