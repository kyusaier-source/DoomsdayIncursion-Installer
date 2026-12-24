# Doomsday Incursion — Change List

Every update/change to the mod gets listed here, newest first, with that version's downloadable zip kept in `DoomsdayIncursion_versions/`.
Subaru maintains this list; thao just asks and it's updated.

## Current version: v4.8 (2026-12-25)
Download: `DoomsdayIncursion_versions/DoomsdayIncursion_v4.8.zip`
Status: planet-explosion finale, awaiting thao's in-game test.

### v4.8 changes (2026-12-25)
- **Both planets explode at ~1:55**: stacked orbital/fireball/alien FX at both centers + seam, triple dust rings, 8x lightning, shake 2.0, debris barrage, planets deleted, aftermath to 2:00.
- Replace script + .ini; DLC pack unchanged.

## Previous version: v4.7.2 (2026-12-25)
Download: `DoomsdayIncursion_versions/DoomsdayIncursion_v4.7.2.zip`
Status: compile fix, awaiting thao's in-game test.

### v4.7.2 changes (2026-12-25)
- **Compile fix**: `Weather.Rain` -> `Weather.Raining` (SHVDN 3.1.0 enum, line 418). Same v4.7 features.
- Replace script + .ini; DLC pack unchanged.

## Previous version: v4.7.1 (2026-12-25)
Download: `DoomsdayIncursion_versions/DoomsdayIncursion_v4.7.1.zip`
Status: compile fix, awaiting thao's in-game test.

### v4.7.1 changes (2026-12-25)
- **Compile fix**: removed duplicate `_nextLightningAt` field (1 error at line 165). Same v4.7 features.
- Replace script + .ini; DLC pack unchanged.

## Previous version: v4.7 (2026-12-25)
Download: `DoomsdayIncursion_versions/DoomsdayIncursion_v4.7.zip`
Status: longer collision + storm, awaiting thao's in-game test.

### v4.7 changes (2026-12-25)
- **Longer collision, still 2:00**: phases compressed; contact at 1:30, 30-second edge-grind finale to 2:00.
- **Rain + thunder** from collision approach (1:05): light Rain weather (visibility kept) + lightning every ~2-4s through the grind.
- Replace script + .ini; DLC pack unchanged.

## Previous version: v4.6 (2026-12-25)
Download: `DoomsdayIncursion_versions/DoomsdayIncursion_v4.6.zip`
Status: crazy-collision finale, awaiting thao's in-game test.

### v4.6 changes (2026-12-25)
- **Crazy collision finale** (verified via preview): 6x lightning, shake 1.6, 24 horizon explosions, stacked orbital/fireball/alien FX at seam, triple dust rings, 45-meteor barrage, bigger shockwave.
- Replace script + .ini; DLC pack unchanged.

## Previous version: v4.5 (2026-12-25)
Download: `DoomsdayIncursion_versions/DoomsdayIncursion_v4.5.zip`
Status: tamed-orange finale, awaiting thao's in-game test.

### v4.5 changes (2026-12-25)
- **Orange filter tamed** (thao: good but too strong): hell timecycle halved to 0.25/0.3/0.35, ExplosionJosh3 yellow filter shortened to 900ms impact flash.
- Replace script + .ini; DLC pack unchanged.

## Previous version: v4.4 (2026-12-25)
Download: `DoomsdayIncursion_versions/DoomsdayIncursion_v4.4.zip`
Status: edge-collision update, awaiting thao's in-game test.

### v4.4 changes (2026-12-25)
- **Both planets 400m** (a little bigger, verified via preview).
- **Edge collision grind**: Earth much higher left, red lower right; rims smash and grind, centers stop offset (no pass-through).
- Replace script + .ini; DLC pack unchanged.

## Previous version: v4.3 (2026-12-25)
Download: `DoomsdayIncursion_versions/DoomsdayIncursion_v4.3.zip`
Status: equal-size side collision, awaiting thao's in-game test.

### v4.3 changes (2026-12-25)
- **Both planets 360m** (Earth shrunk to match red; verified via preview).
- **Side collision, meet at same time**: Earth left+higher, red right+lower, equal distance/speed, simultaneous arrival.
- Replace script + .ini; DLC pack unchanged.

## Previous version: v4.2 (2026-12-25)
Download: `DoomsdayIncursion_versions/DoomsdayIncursion_v4.2.zip`
Status: side-to-side diagonal update, awaiting thao's in-game test.

### v4.2 changes (2026-12-25)
- **Side-to-side diagonal collision** (thao chose side-to-side preview over front-to-back): Earth left+higher, red planet right+lower, converging center-frame.
- **Red planet smaller**: 480m -> 360m (`IncursionDiameter` ini dial); Earth stays 480m.
- Replace script + .ini; DLC pack unchanged.

## Previous version: v4.1.1 (2026-12-25)
Download: `DoomsdayIncursion_versions/DoomsdayIncursion_v4.1.1.zip`
Status: compile fix, awaiting thao's in-game test.

### v4.1.1 changes (2026-12-25)
- **Compile fix**: v4.1 comment swallowed SpawnPlanet model argument (2 errors at lines 1103/1105). Removed stray comments.
- 480m sideways collision unchanged. Replace script + .ini.

## Previous version: v4.1 (2026-12-25)
Download: `DoomsdayIncursion_versions/DoomsdayIncursion_v4.1.zip`
Status: bigger/sideways update, awaiting thao's in-game test. (Custom Earth planets confirmed loading after v4.0.2 fix.)

### v4.1 changes (2026-12-25)
- **Bigger planets**: diameter 320m -> 480m (thao: a bit small; verified before build).
- **Sideways collision**: separation axis rotated to depth - Earth farther/higher, incursion closer/lower, converging center-frame instead of side-by-side.
- Replace script + .ini only; DLC pack unchanged.

## Previous version: v4.0.2 fix (2026-12-24)
Download: `DoomsdayIncursion_versions/DoomsdayIncursion_v4.0.2_fix.zip`
Status: DLC pack structure fix, awaiting thao's retest. (v4.0.1 ran but custom models not found -> fallback spheres.)

### v4.0.2 changes (2026-12-24)
- **DLC pack fix**: corrected setup2.xml (GROUP_STARTUP changeset group), content.xml (nested `doomsdayplanets.rpf` RPF_FILE + DLC_ITYP_REQUEST for ytyp inside it), models/ytyp move into nested rpf, plus extratitleupdatedata.meta device mount entry.
- No script/model changes.

## Previous version: v4.0.1 (2026-12-24)
Download: `DoomsdayIncursion_versions/DoomsdayIncursion_v4.0.1.zip`
Status: packaging fix, awaiting thao's CodeWalker import test.

### v4.0.1 changes (2026-12-24)
- **YTD import fix** (thao error: "Texture file not found ...models\doomsday_earth\doomsday_earth_diff.dds"): CodeWalker expects DDS textures in a subfolder named after the texture dictionary. Package now includes `models/doomsday_earth/doomsday_earth_diff.dds` and `models/doomsday_incursion/doomsday_incursion_diff.dds`.
- No script/model changes.

## Previous version: v4.0 (2026-12-24)
Download: `DoomsdayIncursion_versions/DoomsdayIncursion_v4.0.zip`
Status: custom Earth planet props built, awaiting thao's CodeWalker conversion + in-game test.

### v4.0 changes (2026-12-24)
- **Real Earth planet** (thao: "exactly planet earth not bowling ball or other stuff"; verified before build): custom sphere prop `doomsday_earth` wrapped in a real Blue Marble Earth texture (2048x1024, continents/oceans/clouds) + `doomsday_incursion` crimson molten world. No more asteroid/soccer/bowling stand-ins.
- Ships as CodeWalker XML (.ydr.xml/.ytd.xml/.ytyp.xml, schema from CodeWalker source) + DDS textures + add-on DLC pack templates (content.xml/setup2.xml). One-time conversion on thao's PC: CodeWalker Import XML -> binaries, OpenIV dlc.rpf in mods/update/x64/dlcpacks/doomsdayplanets/, dlclist.xml line. Full steps in README.
- Script spawns custom models, falls back to vanilla spheres with on-screen notice if DLC pack missing (mod still runs).
- Everything else unchanged: F7 gift lockout, 2 minutes, 320m planets, clear night, cinematic collision POV, VFX/SFX, brightness dials.

## Previous version: v3.14 (2026-12-24)
Download: `DoomsdayIncursion_versions/DoomsdayIncursion_v3.14.zip`
Status: diameter restore, awaiting thao's in-game test.

### v3.14 changes (2026-12-24)
- **Diameter restored 220m -> 320m** (thao: size was good before; verified before build). Separation widened to 700m for 320m planets.
- Keeps v3.13 bowling-ball sphere + clear night.
- Replace `DoomsdayIncursion.3.cs` + `.ini`. Everything else unchanged.

## Previous version: v3.13 (2026-12-24)
Download: `DoomsdayIncursion_versions/DoomsdayIncursion_v3.13.zip`
Status: visibility/framing fix, awaiting thao's in-game test.

### v3.13 changes (2026-12-24)
- **No more soccer ball** (thao screenshot; verified before build): planet model soccer ball -> dark glossy bowling-ball sphere.
- **Framing**: diameter 320m -> 220m, separation 760m -> 520m, distance ~700m; both whole planets fit in frame.
- **Visibility**: weather ThunderStorm -> Clear night (no fog wash); timecycle keeps doomsday dark.
- Replace `DoomsdayIncursion.3.cs` + `.ini`. Everything else unchanged.

## Previous version: v3.12 (2026-12-24)
Download: `DoomsdayIncursion_versions/DoomsdayIncursion_v3.12.zip`
Status: round-planet update, awaiting thao's in-game test.

### v3.12 changes (2026-12-24)
- **Round planets** (verified before build): planet model asteroid -> smooth sphere prop (perfect circle), Earth blue-green glow one side, crimson other side. Note: sphere texture is not continents; true Earth texture needs custom model.
- **Smaller + farther**: diameter 550m -> 320m, distance ~380m -> ~620m, height up, separation widened so whole planets fit in frame.
- Replace `DoomsdayIncursion.3.cs` + `.ini`.
- Everything else unchanged.

## Previous version: v3.11 (2026-12-24)
Download: `DoomsdayIncursion_versions/DoomsdayIncursion_v3.11.zip`
Status: fog/brightness-dial update, awaiting thao's in-game test.

### v3.11 changes (2026-12-24)
- **Clear storm weather** (verified before build): event weather Halloween (heavy fog, hid planets / whiteout) -> ThunderStorm dark storm night.
- **Brightness dials in .ini**: `GlowStrength=1.0` and `TimecycleStrength=1.0` multipliers, tune live without rebuilds.
- Replace `DoomsdayIncursion.3.cs` + `.ini` in scripts folder.
- Everything else unchanged: F7 gift lockout, 2 minutes, 550m planets, cinematic collision POV, VFX/SFX.

## Previous version: v3.10 (2026-12-24)
Download: `DoomsdayIncursion_versions/DoomsdayIncursion_v3.10.zip`
Status: brightness fix, awaiting thao's in-game test. (v3.9 compiled and ran.)

### v3.10 changes (2026-12-24)
- **Brightness fix** (thao screenshot: screen blown out white; verified before build): planet glow strength cut to ~1/4, spot light range/intensity reduced, `DrugsMichaelAliensFight` postfx removed, Arena storm/hell timecycle strengths capped at 0.25-0.65.
- Replace `DoomsdayIncursion.3.cs` in scripts folder.
- Everything else unchanged.

## Previous version: v3.9 (2026-12-24)
Download: `DoomsdayIncursion_versions/DoomsdayIncursion_v3.9.zip`
Status: compile fix round 2, awaiting thao's in-game test.

### v3.9 changes (2026-12-24)
- **Compile fix round 2** (thao screenshot: 26 errors down to 1; he said fix it): `Model.GetDimensions` does not exist in SHVDN 3.1.0 v3 API. Replaced with `GET_MODEL_DIMENSIONS` native (0x03E8D3D5F549087A) via OutputArgument.
- Replace `DoomsdayIncursion.3.cs` in scripts folder (keep .ini).
- Everything else unchanged.

## Previous version: v3.8 (2026-12-24)
Download: `DoomsdayIncursion_versions/DoomsdayIncursion_v3.8.zip`
Status: compile fix, awaiting thao's in-game test.

### v3.8 changes (2026-12-24)
- **Compile fix** (thao sent ScriptHookVDotNet.log with 26 errors; verified before build): SHVDN 3.1.0 compiles plain `.cs` against the old v2 API. Script renamed `DoomsdayIncursion.cs` -> **`DoomsdayIncursion.3.cs`** so it uses the v3 API it was written for. No code changes needed.
- IMPORTANT: delete old `DoomsdayIncursion.cs` from scripts folder, copy in `DoomsdayIncursion.3.cs` + `.ini`.
- Everything else unchanged: F7 gift lockout, 2 minutes, 550m planets, cinematic collision POV, VFX/SFX, 128x128 moon / 512x512 starfield.

## Previous version: v3.7 (2026-12-24)
Download: `DoomsdayIncursion_versions/DoomsdayIncursion_v3.7.zip`
Status: built, awaiting thao's in-game test.

### v3.7 changes (2026-12-24)
- **Texture sizes** (thao verified before build): `moon-new.dds` resized 1024x1024 -> **128x128**, `starfield.dds` resized 2048x1024 -> **512x512**.
- Same images as v3.6 (dramatic cracked lunar moon, subtle sky); script unchanged apart from version label.
- Note: moon detail will look softer at 128x128.
- Reinstall both DDS in OpenIV: `mods > x64a.rpf > textures > skydome.ytd`.

## Previous version: v3.6 (2026-12-24)
Download: `DoomsdayIncursion_versions/DoomsdayIncursion_v3.6.zip`
Status: built, awaiting thao's in-game test.

### v3.6 changes (2026-12-24)
- **Proper dramatic moon** (thao caught it: old texture was Earth; verified before build): new `moon-new.dds` is a gray cratered lunar surface with dark maria and glowing molten cracks — no continents/oceans/clouds.
- Subtle sky from v3.4/v3.5 kept.
- Reinstall `moon-new.dds` in OpenIV: `mods > x64a.rpf > textures > skydome.ytd`.
- Script unchanged apart from version label.

## Previous version: v3.5 (2026-12-24)
Download: `DoomsdayIncursion_versions/DoomsdayIncursion_v3.5.zip`
Status: built, awaiting thao's in-game test.

### v3.5 changes (2026-12-24)
- **Dramatic moon restored** (thao verified before build): subtle gray moon didn't look good, so `moon-new.dds` is back to the cracked molten Earth-moon, always-on.
- **Subtle sky kept** from v3.4.
- Reinstall textures in OpenIV: `mods > x64a.rpf > textures > skydome.ytd` (moon-new.dds at minimum).
- Script unchanged apart from version label.

## Previous version: v3.4 (2026-12-24)
Download: `DoomsdayIncursion_versions/DoomsdayIncursion_v3.4.zip`
Status: built, awaiting thao's in-game test.

### v3.4 changes (2026-12-24)
- **Subtle always-on sky** (thao chose this option, verified before build): researched runtime texture swapping — no such mod/native exists; sky textures are permanent replacements. So textures were toned down instead.
- New `starfield.dds`: natural night sky, soft stars, faint violet horizon tint, no planets/nebula drama.
- New `moon-new.dds`: normal-looking gray moon with very faint warm cracks.
- During F7 the night lock-in + hell timecycle + 550m 3D planets still deliver full doomsday.
- Reinstall both textures in OpenIV: `mods > x64a.rpf > textures > skydome.ytd`.
- Script unchanged apart from version label.

## Previous version: v3.3 (2026-12-24)
Download: `DoomsdayIncursion_versions/DoomsdayIncursion_v3.3.zip`
Status: built, awaiting thao's in-game test.

### v3.3 changes (2026-12-24)
- **Sky texture fix** (thao spotted it, verified before build): new `starfield.dds` is a pure crimson/violet nebula + stars + debris streaks with **no painted planets** — previously the sky texture's two planets duplicated the real 3D planets (four planets total). Now the 3D planets are the only planets.
- `moon-new.dds` cracked molten moon kept.
- Reinstall textures in OpenIV: `mods > x64a.rpf > textures > skydome.ytd`, replace starfield.dds.
- Everything else unchanged: F7 gift lockout, 2 minutes, 550m planets, cinematic collision POV, VFX/SFX.

## Previous version: v3.2 (2026-12-24)
Download: `DoomsdayIncursion_versions/DoomsdayIncursion_v3.2.zip`
Status: built, awaiting thao's in-game test.

### v3.2 changes (2026-12-24)
- **Sky-covering planets** (thao verified before build): diameter 300m → **550m** each, brought closer (450m → 380m) and lower (300m → 240m) so they loom over the whole sky; separation widened (620m → 220m) for a clean collision.
- `PlanetDiameter` cap raised to 900; still tunable in `.ini`.
- Risk noted: higher pop-out chance at huge scale (frustum culling); dial to ~450m if seen.
- Everything else unchanged: F7 gift lockout, 2 minutes, cinematic collision POV, VFX/SFX.

## Previous version: v3.1 (2026-12-24)
Download: `DoomsdayIncursion_versions/DoomsdayIncursion_v3.1.zip`
Status: built, awaiting thao's in-game test.

### v3.1 changes (2026-12-24)
- **Cinematic collision POV** (thao verified before build): wide/long cinema look ONLY during Collision phase + finale (1:27–2:00), not the full duration. Thick anamorphic letterbox bars ease in, camera FOV widens (+18° default), then eases back to normal at auto-end.
- Config: `CinematicCollision=true`, `CinematicBarHeight=0.14`, `CinematicFovBoost=18`.
- Note: FOV widening applies via the rendering camera handle; on builds/view modes where that's a no-op, the letterbox still gives the cinema frame.
- Everything else unchanged: F7 gift lockout, 2 minutes, 3D planets, VFX/SFX.

## Previous version: v3 (2026-12-24)
Download: `DoomsdayIncursion_versions/DoomsdayIncursion_v3.zip`
Status: built, awaiting thao's in-game test.

### v3 changes (2026-12-24)
- **Gift lockout**: F7 only starts the event. While running, F7 is ignored (double TikTok gifts can't cancel/restart/stack it). Auto-ends at 2:00 and unlocks for the next gift. Locked message throttled so gift spam doesn't flood the screen.
- **One button only: F7**. Removed Shift+F9 finale, F10 barrage, F11 gravity, F6 EMP, NumPad0 random chaos — everything fires automatically.
- **Duration: 2 minutes** (was 90s, before that ~3.5 min). Phases: 0:00 Arrival → 0:20 Fracture → 0:53 Gravity → 1:27 Collision → 1:52 finale → 2:00 auto-end.
- **Real 3D planets**: two ~300m physical planet spheres (memory-scaled asteroid props, matrix layout validated, native-size fallback with on-screen note) that rotate, descend, converge and collide in the northern sky; follow the player while driving.
- **Insane VFX**: orbital blast at collision point, alien portal energy, meteor fire trails, impact fireballs, dust shockwave rings, EMP bursts, pulsing crimson/violet glow lighting.
- **SFX layers**: deep rumble bed, warning klaxons on phase changes, meteor whooshes, EMP zaps, debris crashes, layered collision booms.
- Config additions: `Enable3DPlanets`, `PlanetDiameter=300`, `EnableVfx`, `EnableSfx`, `SequenceSeconds=120`, `Toggle=F7`.

### v2 changes (2026-12-24)
Download: `DoomsdayIncursion_versions/DoomsdayIncursion_v2.zip`
- Rebuilt as a proper Chaos Mod-style cinematic **event** mod (thao: "actual mod, massive and cinematic, trigger/toggleable"), not just sky textures.
- 5-phase sequence with letterbox title cards, Halloween storm → hell timecycle, meteor rain, gravity pulses, EMP blackout, NPC panic, shockwaves, slow-mo collision finale, sustain chaos.
- Hotkeys at the time: F9 toggle, Shift+F9 finale, F10/F11/F6/NumPad0 triggers (all removed in v3).
- Compressed build-up from ~3.5 min → 90s at thao's request ("3 minutes is a bit too long"), denser meteor rain, `SequenceSeconds` config added.
- `.ini` config + README added.

### v1 (2026-12-24)
Download: `DoomsdayIncursion_versions/DoomsdayIncursion_v1.zip`
- First build: two-planet incursion sky textures (`starfield.dds`, `moon-new.dds` for skydome.ytd) + simple F9 storm/lightning/tremor script.
- Superseded by v2/v3 after thao clarified he wanted an actual massive cinematic event mod.

## Pending / next
- thao in-game test of v3.7; if broken, send `ScriptHookVDotNet.log` or screenshot of any on-screen fallback message.
- If planet scaling validation fails or planets pop out (frustum culling), options: lower `PlanetDiameter` to ~200, or custom planet model route.
