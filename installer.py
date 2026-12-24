#!/usr/bin/env python3
"""
Doomsday Incursion - one-button installer (GTA V Legacy, SHVDN 3.1.0)
Dark doomsday-themed tkinter GUI + headless --self-test mode.

Honest limits: dlclist.xml and extratitleupdatedata.meta normally live
INSIDE mods/update/update.rpf, which this installer cannot edit. If loose
copies exist it edits them (with backups); otherwise it writes exact
ready-to-paste snippets + OpenIV steps to a text file and says so in the log.
It never claims a step succeeded unless it actually did it.
"""
import argparse
import os
import re
import shutil
import sys
import tempfile
from datetime import datetime
from pathlib import Path

APP_NAME = "Doomsday Incursion Installer"
MOD_VERSION = "v4.8"
SCRIPT_NAME = "DoomsdayIncursion.3.cs"
OLD_SCRIPT_NAME = "DoomsdayIncursion.cs"   # plain .cs = SHVDN v2 API, must go
INI_NAME = "DoomsdayIncursion.ini"
DLC_NAME = "doomsdayplanets"

DLCLIST_SNIPPET = "        <Item>dlcpacks:/doomsdayplanets/</Item>"
EXTRA_SNIPPET = (
    "        <Item>\n"
    "            <deviceName>dlc_doomsdayplanets</deviceName>\n"
    "            <datFile>dlcpacks:/doomsdayplanets/dlc.rpf</datFile>\n"
    "        </Item>"
)

COMMON_GTA_PATHS = [
    r"C:\Program Files\Rockstar Games\Grand Theft Auto V",
    r"C:\Program Files (x86)\Steam\steamapps\common\Grand Theft Auto V",
    r"D:\SteamLibrary\steamapps\common\Grand Theft Auto V",
    r"E:\SteamLibrary\steamapps\common\Grand Theft Auto V",
    r"C:\Program Files\Epic Games\GTAV",
    r"D:\Epic Games\GTAV",
    r"C:\AMMAR\GTA",
]


def payload_dir() -> Path:
    """Payload location: PyInstaller bundle (_MEIPASS) or next to this file."""
    base = getattr(sys, "_MEIPASS", None)
    if base:
        return Path(base) / "payload"
    return Path(__file__).resolve().parent / "payload"


def looks_like_gta(path: Path) -> bool:
    return (path / "GTA5.exe").exists() or (path / "PlayGTAV.exe").exists()


def detect_gta_folder():
    """Registry (Windows, guarded) then common paths. Returns Path or None."""
    if sys.platform.startswith("win"):
        try:
            import winreg
            keys = [
                (winreg.HKEY_LOCAL_MACHINE,
                 r"SOFTWARE\WOW6432Node\Rockstar Games\Grand Theft Auto V",
                 "InstallFolder"),
                (winreg.HKEY_LOCAL_MACHINE,
                 r"SOFTWARE\Rockstar Games\Grand Theft Auto V",
                 "InstallFolder"),
                (winreg.HKEY_LOCAL_MACHINE,
                 r"SOFTWARE\WOW6432Node\Valve\Steam", "InstallPath"),
            ]
            for hive, sub, value in keys:
                try:
                    with winreg.OpenKey(hive, sub) as k:
                        val, _ = winreg.QueryValueEx(k, value)
                    p = Path(val)
                    if "Steam" in sub:
                        p = p / "steamapps" / "common" / "Grand Theft Auto V"
                    if looks_like_gta(p):
                        return p
                except OSError:
                    continue
        except ImportError:
            pass
    for raw in COMMON_GTA_PATHS:
        p = Path(raw)
        if looks_like_gta(p):
            return p
    return None


class Installer:
    def __init__(self, gta_dir: Path, log):
        self.gta = Path(gta_dir)
        self.log = log
        self.payload = payload_dir()
        stamp = datetime.now().strftime("%Y%m%d_%H%M%S")
        self.backup_dir = self.gta / "DoomsdayIncursion_backups" / stamp
        self.state_file = self.gta / "DoomsdayIncursion_backups" / "last_install.txt"

    # ---------- helpers ----------
    def _backup(self, src: Path):
        if src.exists():
            dest = self.backup_dir / src.relative_to(self.gta)
            dest.parent.mkdir(parents=True, exist_ok=True)
            shutil.copy2(src, dest)
            self.log(f"Backed up {src.relative_to(self.gta)}")

    def _find_loose(self, filename, candidates):
        for rel in candidates:
            p = self.gta / rel
            if p.exists():
                return p
        return None

    # ---------- install ----------
    def install(self) -> bool:
        ok = True
        manual_steps = []
        self.log(f"=== Installing Doomsday Incursion {MOD_VERSION} ===")
        self.log(f"GTA V folder: {self.gta}")
        if not looks_like_gta(self.gta):
            self.log("WARNING: GTA5.exe not found in that folder - "
                     "continuing anyway (self-test / custom layout).")
        self.backup_dir.mkdir(parents=True, exist_ok=True)

        # 1) Script + ini -> scripts/
        scripts_dir = self.gta / "scripts"
        scripts_dir.mkdir(parents=True, exist_ok=True)
        for name in (SCRIPT_NAME, INI_NAME):
            src = self.payload / "scripts" / name
            if not src.exists():
                self.log(f"ERROR: payload missing scripts/{name} - cannot install script.")
                ok = False
                continue
            self._backup(scripts_dir / name)
            shutil.copy2(src, scripts_dir / name)
            self.log(f"Installed scripts/{name}")
        old = scripts_dir / OLD_SCRIPT_NAME
        if old.exists():
            self._backup(old)
            old.unlink()
            self.log(f"Removed old {OLD_SCRIPT_NAME} (plain .cs loads the wrong SHVDN API)")

        # 2) DLC pack (only if payload dlc.rpf was supplied)
        dlc_src = self.payload / DLC_NAME / "dlc.rpf"
        dlc_dest = (self.gta / "mods" / "update" / "x64" / "dlcpacks"
                    / DLC_NAME / "dlc.rpf")
        if dlc_src.exists():
            dlc_dest.parent.mkdir(parents=True, exist_ok=True)
            self._backup(dlc_dest)
            shutil.copy2(dlc_src, dlc_dest)
            self.log(f"Installed DLC pack: mods/update/x64/dlcpacks/{DLC_NAME}/dlc.rpf")
        else:
            self.log("DLC pack NOT installed: payload/doomsdayplanets/dlc.rpf is missing.")
            self.log("  -> Supply your working dlc.rpf (see README) and re-run, "
                     "or copy it manually to:")
            self.log(f"     {dlc_dest}")
            manual_steps.append(
                f"Copy your working dlc.rpf to {dlc_dest} "
                "(custom Earth planets need it; without it the script uses fallback spheres).")
            ok = False

        # 3) dlclist.xml / extratitleupdatedata.meta - loose files only
        dlclist = self._find_loose("dlclist.xml", [
            "mods/update/update.rpf/common/data/dlclist.xml",
            "mods/update/common/data/dlclist.xml",
            "common/data/dlclist.xml",
        ])
        if dlclist:
            text = dlclist.read_text(encoding="utf-8", errors="ignore")
            if "dlcpacks:/doomsdayplanets/" in text:
                self.log("dlclist.xml already contains doomsdayplanets entry.")
            elif "</Paths>" in text:
                self._backup(dlclist)
                dlclist.write_text(
                    text.replace("</Paths>", DLCLIST_SNIPPET + "\n    </Paths>", 1),
                    encoding="utf-8")
                self.log(f"Added doomsdayplanets entry to loose {dlclist.relative_to(self.gta)}")
            else:
                self.log("dlclist.xml found but no </Paths> tag - not edited.")
                manual_steps.append("Add dlclist snippet manually (see snippets file).")
                ok = False
        else:
            self.log("dlclist.xml not found as a loose file (it lives inside update.rpf).")
            manual_steps.append(
                "OpenIV: mods/update/update.rpf > common/data/dlclist.xml (Edit mode), "
                "add the dlclist snippet just before </Paths> (see snippets file).")

        extra = self._find_loose("extratitleupdatedata.meta", [
            "mods/update/update.rpf/common/data/extratitleupdatedata.meta",
            "mods/update/common/data/extratitleupdatedata.meta",
            "common/data/extratitleupdatedata.meta",
        ])
        if extra:
            text = extra.read_text(encoding="utf-8", errors="ignore")
            if "dlc_doomsdayplanets" in text:
                self.log("extratitleupdatedata.meta already contains the mount entry.")
            elif "</Mounts>" in text:
                self._backup(extra)
                extra.write_text(
                    text.replace("</Mounts>", EXTRA_SNIPPET + "\n    </Mounts>", 1),
                    encoding="utf-8")
                self.log(f"Added mount entry to loose {extra.relative_to(self.gta)}")
            else:
                self.log("extratitleupdatedata.meta found but no </Mounts> tag - not edited.")
                manual_steps.append("Add extratitleupdatedata snippet manually (see snippets file).")
                ok = False
        else:
            self.log("extratitleupdatedata.meta not found as a loose file (inside update.rpf).")
            manual_steps.append(
                "OpenIV: mods/update/update.rpf > common/data/extratitleupdatedata.meta "
                "(Edit mode), add the mount snippet inside <Mounts> (see snippets file).")

        # 4) Snippets file (always, so the manual step is copy-paste)
        snippet_file = self.gta / "DoomsdayIncursion_OPENIV_SNIPPETS.txt"
        snippet_file.write_text(self._snippets_text(manual_steps), encoding="utf-8")
        self.log(f"Wrote {snippet_file.name} with exact OpenIV snippets/steps.")

        self.state_file.parent.mkdir(parents=True, exist_ok=True)
        self.state_file.write_text(str(self.backup_dir), encoding="utf-8")
        self.log(f"Backups saved to: {self.backup_dir}")

        if manual_steps:
            self.log("--- MANUAL STEPS STILL NEEDED ---")
            for i, step in enumerate(manual_steps, 1):
                self.log(f"{i}. {step}")
            self.log("Script is installed; finish the steps above, then launch "
                     "story mode and press F7.")
        else:
            self.log("All steps done. Launch story mode and press F7. Witness the scene.")
        return ok and not manual_steps

    def _snippets_text(self, manual_steps):
        lines = [
            "DOOMSDAY INCURSION - OpenIV snippets",
            "====================================",
            "",
            "1) dlclist.xml",
            "   OpenIV > mods/update/update.rpf > common/data/dlclist.xml",
            "   Enable Edit mode, paste this line just BEFORE </Paths>:",
            "",
            DLCLIST_SNIPPET,
            "",
            "2) extratitleupdatedata.meta",
            "   OpenIV > mods/update/update.rpf > common/data/extratitleupdatedata.meta",
            "   Enable Edit mode, paste this INSIDE <Mounts> ... </Mounts>:",
            "",
            EXTRA_SNIPPET,
            "",
            "3) DLC pack location:",
            f"   mods/update/x64/dlcpacks/{DLC_NAME}/dlc.rpf",
            "",
        ]
        if manual_steps:
            lines += ["Manual steps reported by installer:"] + \
                     [f"- {s}" for s in manual_steps] + [""]
        lines += ["Story mode only. Never GTA Online.", ""]
        return "\n".join(lines)

    # ---------- uninstall ----------
    def uninstall(self) -> bool:
        self.log("=== Uninstalling Doomsday Incursion ===")
        removed = []
        for rel in [f"scripts/{SCRIPT_NAME}", f"scripts/{INI_NAME}",
                    f"mods/update/x64/dlcpacks/{DLC_NAME}/dlc.rpf",
                    "DoomsdayIncursion_OPENIV_SNIPPETS.txt"]:
            p = self.gta / rel
            if p.exists():
                p.unlink()
                removed.append(rel)
                self.log(f"Removed {rel}")
        # Restore latest backup (script/ini/dlclist/extra/dlc) if present
        restored = 0
        backup_root = self.gta / "DoomsdayIncursion_backups"
        latest = None
        if self.state_file.exists():
            cand = Path(self.state_file.read_text(encoding="utf-8").strip())
            if cand.exists():
                latest = cand
        if latest is None and backup_root.exists():
            dirs = sorted(d for d in backup_root.iterdir() if d.is_dir())
            latest = dirs[-1] if dirs else None
        if latest:
            for src in latest.rglob("*"):
                if src.is_file():
                    dest = self.gta / src.relative_to(latest)
                    dest.parent.mkdir(parents=True, exist_ok=True)
                    shutil.copy2(src, dest)
                    restored += 1
                    self.log(f"Restored {src.relative_to(latest)} from backup")
        if not removed and not restored:
            self.log("Nothing to uninstall (no installed files or backups found).")
            return False
        self.log("Uninstall done. NOTE: dlclist/extratitle entries added inside "
                 "update.rpf via OpenIV must be removed there manually.")
        return True


# ----------------------------------------------------------------------
# GUI
# ----------------------------------------------------------------------
def run_gui():
    import tkinter as tk
    from tkinter import filedialog, scrolledtext

    BG, PANEL, FG, ACCENT, RED = "#0b0e1a", "#141a2e", "#e8ecff", "#ffb347", "#ff4d4d"
    root = tk.Tk()
    root.title(f"{APP_NAME} {MOD_VERSION}")
    root.geometry("760x560")
    root.configure(bg=BG)

    tk.Label(root, text="DOOMSDAY INCURSION", bg=BG, fg=RED,
             font=("Segoe UI", 26, "bold")).pack(pady=(18, 0))
    tk.Label(root, text="[- 25 SCORE]  TRY IF YOU DARE ENOUGH TO WITNESS THE SCENE!",
             bg=BG, fg=ACCENT, font=("Segoe UI", 10, "bold")).pack(pady=(2, 14))

    path_var = tk.StringVar()
    detected = detect_gta_folder()
    if detected:
        path_var.set(str(detected))

    row = tk.Frame(root, bg=BG)
    row.pack(fill="x", padx=20)
    tk.Label(row, text="GTA V folder:", bg=BG, fg=FG,
             font=("Segoe UI", 11)).pack(side="left")
    entry = tk.Entry(row, textvariable=path_var, bg=PANEL, fg=FG,
                     insertbackground=FG, font=("Segoe UI", 11))
    entry.pack(side="left", fill="x", expand=True, padx=8)

    def browse():
        chosen = filedialog.askdirectory(title="Select your GTA V folder")
        if chosen:
            path_var.set(chosen)
    tk.Button(row, text="Browse...", command=browse, bg=PANEL, fg=FG,
              font=("Segoe UI", 11)).pack(side="right")

    log_box = scrolledtext.ScrolledText(root, bg="#05070f", fg="#b8ffc8",
                                        font=("Consolas", 10), height=16)
    log_box.pack(fill="both", expand=True, padx=20, pady=14)

    def log(msg):
        log_box.insert("end", str(msg) + "\n")
        log_box.see("end")
        root.update_idletasks()

    if detected:
        log(f"Auto-detected GTA V: {detected}")
    else:
        log("GTA V folder not auto-detected - use Browse to pick it.")
    if not (payload_dir() / DLC_NAME / "dlc.rpf").exists():
        log("NOTE: payload dlc.rpf not bundled - script will install, "
            "planet DLC pack step will be reported as manual (see README).")

    def do(action):
        gta = Path(path_var.get().strip())
        if not str(gta):
            log("ERROR: pick your GTA V folder first.")
            return
        inst = Installer(gta, log)
        try:
            getattr(inst, action)()
        except Exception as exc:  # never crash silently
            log(f"ERROR: {exc!r}")

    btns = tk.Frame(root, bg=BG)
    btns.pack(pady=(0, 18))
    tk.Button(btns, text="INSTALL", command=lambda: do("install"),
              bg=RED, fg="white", font=("Segoe UI", 16, "bold"),
              width=18, height=2).pack(side="left", padx=10)
    tk.Button(btns, text="UNINSTALL", command=lambda: do("uninstall"),
              bg=PANEL, fg=FG, font=("Segoe UI", 16, "bold"),
              width=18, height=2).pack(side="left", padx=10)
    root.mainloop()


# ----------------------------------------------------------------------
# Headless self-test against a fake GTA folder
# ----------------------------------------------------------------------
def self_test() -> int:
    failures = []

    def check(cond, label):
        print(("PASS" if cond else "FAIL") + f": {label}")
        if not cond:
            failures.append(label)

    with tempfile.TemporaryDirectory(prefix="fake_gta_") as tmp:
        gta = Path(tmp)
        (gta / "GTA5.exe").write_bytes(b"fake")
        (gta / "scripts").mkdir()
        (gta / "scripts" / OLD_SCRIPT_NAME).write_text("// old v2 script")
        (gta / "scripts" / INI_NAME).write_text("; thao's old ini")
        # loose dlclist/extra so the edit path is exercised
        data = gta / "mods" / "update" / "common" / "data"
        data.mkdir(parents=True)
        (data / "dlclist.xml").write_text(
            "<Paths>\n        <Item>dlcpacks:/mpbiker/</Item>\n    </Paths>\n")
        (data / "extratitleupdatedata.meta").write_text(
            "<Mounts>\n    </Mounts>\n")

        logs = []
        inst = Installer(gta, logs.append)
        inst.install()
        check((gta / "scripts" / SCRIPT_NAME).exists(), "script copied to scripts/")
        check((gta / "scripts" / INI_NAME).exists(), "ini copied to scripts/")
        check(not (gta / "scripts" / OLD_SCRIPT_NAME).exists(), "old plain .cs removed")
        check("dlcpacks:/doomsdayplanets/" in (data / "dlclist.xml").read_text(),
              "dlclist entry added to loose file")
        check("dlc_doomsdayplanets" in (data / "extratitleupdatedata.meta").read_text(),
              "extratitle mount added to loose file")
        check((gta / "DoomsdayIncursion_OPENIV_SNIPPETS.txt").exists(),
              "snippets file generated")
        backups = list((gta / "DoomsdayIncursion_backups").rglob("*"))
        check(any(p.name == INI_NAME for p in backups), "old ini backed up")
        dlc_payload = payload_dir() / DLC_NAME / "dlc.rpf"
        if dlc_payload.exists():
            check((gta / "mods/update/x64/dlcpacks/doomsdayplanets/dlc.rpf").exists(),
                  "dlc.rpf installed from payload")
        else:
            check(any("dlc.rpf is missing" in m for m in logs),
                  "missing dlc.rpf honestly reported")

        logs.clear()
        inst2 = Installer(gta, logs.append)
        inst2.uninstall()
        check(not (gta / "scripts" / SCRIPT_NAME).exists(), "uninstall removed script")
        check((gta / "scripts" / INI_NAME).read_text() == "; thao's old ini",
              "uninstall restored backed-up ini")
        check("dlcpacks:/doomsdayplanets/" not in (data / "dlclist.xml").read_text(),
              "uninstall restored original dlclist")

    print("SELF-TEST:", "ALL PASS" if not failures else f"{len(failures)} FAILURE(S)")
    return 0 if not failures else 1


def main():
    parser = argparse.ArgumentParser(description=APP_NAME)
    parser.add_argument("--self-test", action="store_true",
                        help="headless test against a fake GTA folder")
    parser.add_argument("--install", metavar="GTA_DIR",
                        help="headless install into GTA_DIR")
    parser.add_argument("--uninstall", metavar="GTA_DIR",
                        help="headless uninstall from GTA_DIR")
    args = parser.parse_args()
    if args.self_test:
        return self_test()
    if args.install:
        return 0 if Installer(Path(args.install), print).install() else 2
    if args.uninstall:
        return 0 if Installer(Path(args.uninstall), print).uninstall() else 2
    run_gui()
    return 0


if __name__ == "__main__":
    sys.exit(main())
