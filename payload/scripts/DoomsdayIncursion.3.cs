// ============================================================================
//  DOOMSDAY INCURSION v4.8 - Chaos-style cinematic two-planet collision event
//  GTA V Legacy Edition (PC, story mode) - Script Hook V .NET 3.1.0, C# 5
// ----------------------------------------------------------------------------
//  Drop DoomsdayIncursion.3.cs + DoomsdayIncursion.ini into your "scripts"
//  folder. Pair with the included planet sky textures (skydome.ytd).
//
//  HOTKEYS (configurable in the .ini):
//    F7          ONE-BUTTON TOGGLE: start / stop the whole incursion.
//                Everything (planets, meteors, gravity, EMP, finale,
//                sustain chaos) runs automatically from this one key.
//
//  THE SEQUENCE (F7, 2 minutes):
//    Phase 1  ARRIVAL    0:00-0:20  night falls, storm, planets appear
//    Phase 2  FRACTURE   0:20-0:53  meteor rain, panic, blackout flickers
//    Phase 3  GRAVITY    0:53-1:27  gravity pulses, low-gravity bursts
//    Phase 4  COLLISION  1:27-2:00  barrage, shockwaves, EMP, finale blast
//    Finale              1:52       collision blast, then auto-end at 2:00
//  GIFT LOCKOUT: once triggered, F7 is IGNORED until the 2 minutes end.
//  Double gifts / double presses cannot cancel or restart it.
//  Total scripted build-up: 120 seconds (SequenceSeconds in the .ini).
// ============================================================================

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using GTA;
using GTA.Math;
using GTA.Native;

public class DoomsdayIncursion : Script
{
    // Native hashes (called by hash: SHVDN 3.1 Hash enum names differ for
    // some of these, raw hashes always compile and hit the right native).
    private const ulong N_DRAW_RECT = 0x3A618A217E5154F0UL;
    private const ulong N_BLACKOUT = 0x1268615ACE24D504UL;          // SET_ARTIFICIAL_LIGHTS_STATE
    private const ulong N_TIMECYCLE = 0x2C933ABF17A1DF41UL;         // SET_TIMECYCLE_MODIFIER
    private const ulong N_TIMECYCLE_STR = 0x82E7FFCD5B2326B3UL;     // SET_TIMECYCLE_MODIFIER_STRENGTH
    private const ulong N_TIMECYCLE_CLEAR = 0x0F07E7745A236711UL;   // CLEAR_TIMECYCLE_MODIFIER
    private const ulong N_POSTFX_PLAY = 0x2206BF9A37B7F724UL;       // ANIMPOSTFX_PLAY
    private const ulong N_POSTFX_STOP = 0x068E835A1D0DC0E3UL;       // ANIMPOSTFX_STOP
    private const ulong N_START_ENTITY_FIRE = 0xF6A9D9708F6F23DFUL;
    private const ulong N_STOP_ENTITY_FIRE = 0x7F0DD2EBBB651AFFUL;
    private const ulong N_SET_GRAVITY_LEVEL = 0x740E14FAD5842351UL;
    private const ulong N_ADD_EXPLOSION = 0xE3AD2BDBAEE269ACUL;
    private const ulong N_FORCE_LIGHTNING = 0xF6062E089251C898UL;
    private const ulong N_SHAKE_CAM = 0xFD55E49555E017CFUL;
    private const ulong N_SET_CLOCK_TIME = 0x47C3B5848C3E45D8UL;
    private const ulong N_PAUSE_CLOCK = 0x4055E40BD2DBEC1DUL;
    private const ulong N_SET_WIND_SPEED = 0xEE09ECEDBABE47FCUL;
    // 3D planets / entity setup
    private const ulong N_SET_MISSION_ENTITY = 0xAD738C3085FE7E11UL;
    private const ulong N_SET_ENTITY_COLLISION = 0x1A9205C1B9EE827FUL;
    private const ulong N_SET_ENTITY_GRAVITY = 0x4A4722448F18EEF5UL;
    private const ulong N_SET_ENTITY_INVINCIBLE = 0x3882114BDE571AD4UL;
    private const ulong N_SET_ENTITY_LOD_DIST = 0x5927F96A78577363UL;
    private const ulong N_SET_ALWAYS_PRERENDER = 0xACAD101E1FB66689UL;
    private const ulong N_FREEZE_ENTITY = 0x428CA6DBD1094446UL;
    private const ulong N_SET_COORDS_NO_OFFSET = 0x239A3351AC1DA385UL;
    // PTFX particles
    private const ulong N_PTFX_REQUEST = 0xB80D8756B4668AB6UL;
    private const ulong N_PTFX_LOADED = 0x8702416E512EC454UL;
    private const ulong N_PTFX_REMOVE_ASSET = 0x5F61EBBE1A00F96DUL;
    private const ulong N_PTFX_USE_ASSET = 0x6C38AF3693A69A91UL;
    private const ulong N_PTFX_ONESHOT = 0x25129531F77B9ED3UL;
    private const ulong N_PTFX_LOOPED_COORD = 0xE184F4F0DC5910E7UL;
    private const ulong N_PTFX_LOOPED_ENTITY = 0x1AE42C1660FD6517UL;
    private const ulong N_PTFX_STOP_LOOPED = 0x8F75998877616996UL;
    private const ulong N_PTFX_SET_SCALE = 0xB44250AAA456492DUL;
    private const ulong N_PTFX_SET_FARCLIP = 0xDCB194B85EF7B541UL;
    private const ulong N_PTFX_REMOVE_RANGE = 0xDD19FA1C6D657305UL;
    // SFX
    private const ulong N_GET_SOUND_ID = 0x430386FE9BF80B45UL;
    private const ulong N_RELEASE_SOUND_ID = 0x353FC880830B88FAUL;
    private const ulong N_STOP_SOUND = 0xA3B0C41BA5CC0BB5UL;
    private const ulong N_PLAY_SOUND_FRONTEND = 0x67C540AA08E4A6F5UL;
    private const ulong N_PLAY_SOUND_COORD = 0x8D8686B622B88120UL;
    private const ulong N_UPDATE_SOUND_COORD = 0x7EC3C679D0E7E46BUL;
    private const ulong N_PREPARE_ALARM = 0x9D74AE343DB65533UL;
    private const ulong N_START_ALARM = 0x0355EF116C4C97B2UL;
    private const ulong N_STOP_ALARM = 0xA1CADDCD98415A41UL;
    private const ulong N_START_VEHICLE_ALARM = 0xB8FF7AB45305C345UL;
    // Glow lighting (per-frame)
    private const ulong N_DRAW_LIGHT_RANGE = 0xF2A1B2771A01DBD4UL;
    private const ulong N_DRAW_SPOT_LIGHT = 0xD0F64B265C8C8B33UL;
    // Cinematic collision POV
    private const ulong N_GET_RENDERING_CAM = 0x5234F9F10919EABAUL;
    private const ulong N_SET_CAM_FOV = 0xB13C14F66A00D047UL;
    private const ulong N_GET_CAM_FOV = 0xC3330A45CCCDB26AUL;

    private class Meteor
    {
        public Prop Prop;
        public int SpawnedAt;
        public int TrailFx;
    }

    // ---- Config (overridden by DoomsdayIncursion.ini) --------------------
    private Keys _keyToggle = Keys.F7; // the one and only button
    private float _intensity = 1.0f;
    private int _maxMeteors = 24;
    private bool _meteorDamage = true;
    private bool _letterbox = true;
    private bool _freezeClock = true;
    private bool _empRestartEngines = false;
    private int _sequenceSeconds = 120;
    private bool _enable3DPlanets = true;
    private float _planetDiameter = 400.0f;
    private float _incursionDiameter = 400.0f;
    private bool _enableVfx = true;
    private bool _enableSfx = true;
    private float _glowStrength = 1.0f;
    private float _timecycleStrength = 1.0f;
    private bool _cinematicCollision = true;
    private float _cinematicBarHeight = 0.14f;
    private float _cinematicFovBoost = 18.0f;
    // ----------------------------------------------------------------------

    private static readonly string[] RockModels = new string[]
    {
        "prop_rock_4_big", "prop_rock_4_big2", "prop_rock_4_a", "prop_rock_4_b",
        "prop_rock_4_c", "prop_rock_4_d", "prop_rock_4_e", "prop_rock_1_g",
        "prop_rock_1_h", "prop_rock_5_smash1", "prop_rock_5_smash2"
    };

    private readonly Random _random = new Random();
    private readonly List<Meteor> _meteors = new List<Meteor>();

    private bool _active;
    private int _startedAt;
    private int _phase;
    private int _phaseStartedAt;
    private int _lastLogicAt;
    private int _nextLightningAt;
    private int _nextTremorAt;
    private int _nextMeteorAt;
    private int _nextPanicAt;
    private int _nextGravityAt;
    private int _nextShockwaveAt;
    private int _nextChaosAt;
    private int _barrageQueue;
    private int _nextBarrageAt;
    private int _gravityThrowAt;      // 0 = no pending throw
    private Vector3 _gravityCenter;
    private int _lowGravityUntil;     // 0 = normal gravity
    private int _empUntil;            // 0 = no EMP blackout
    private int _slowMoUntil;         // 0 = normal time scale
    private int _letterboxUntil;
    private bool _finaleDone;
    private bool _planetsExploded;
    private Weather _previousWeather = Weather.Clear;
    private TimeSpan _previousTime = new TimeSpan(12, 0, 0);
    private bool _hasPreviousState;
    // 3D planets
    private Prop _planetA;
    private Prop _planetB;
    private Vector3 _planetABaseRight, _planetABaseForward, _planetABaseUp;
    private Vector3 _planetBBaseRight, _planetBBaseForward, _planetBBaseUp;
    private float _planetAScale = 1.0f;
    private float _planetBScale = 1.0f;
    private bool _planetScaleValid;
    private Vector3 _anchor;
    private bool _anchorSet;
    private int _nextPortalFxAt;
    private readonly List<int> _loopedFx = new List<int>();
    private int _rumbleSoundId = -1;
    private int _lastLockNoticeAt;
    private float _cinematicBlend;      // 0 = normal POV, 1 = full cinema
    private float _cinematicBaseFov;    // captured when collision starts
    private bool _cinematicFovCaptured;

    public DoomsdayIncursion()
    {
        LoadConfig();
        Interval = 0; // every frame (letterbox); logic is throttled inside
        Tick += OnTick;
        KeyDown += OnKeyDown;
        Aborted += OnAborted;
    }

    private void LoadConfig()
    {
        try
        {
            ScriptSettings cfg = ScriptSettings.Load("scripts\\DoomsdayIncursion.ini");
            _keyToggle = ParseKey(cfg.GetValue<string>("Keys", "Toggle", "F7"), Keys.F7);
            _intensity = cfg.GetValue<float>("Event", "Intensity", 1.0f);
            _maxMeteors = cfg.GetValue<int>("Event", "MaxMeteors", 24);
            _meteorDamage = cfg.GetValue<bool>("Event", "MeteorDamage", true);
            _letterbox = cfg.GetValue<bool>("Event", "Letterbox", true);
            _freezeClock = cfg.GetValue<bool>("Event", "FreezeClock", true);
            _empRestartEngines = cfg.GetValue<bool>("Event", "EmpRestartEngines", false);
            _sequenceSeconds = cfg.GetValue<int>("Event", "SequenceSeconds", 120);
            _enable3DPlanets = cfg.GetValue<bool>("Event", "Enable3DPlanets", true);
            _planetDiameter = cfg.GetValue<float>("Event", "PlanetDiameter", 400.0f);
            _incursionDiameter = cfg.GetValue<float>("Event", "IncursionDiameter", 400.0f);
            _enableVfx = cfg.GetValue<bool>("Event", "EnableVfx", true);
            _enableSfx = cfg.GetValue<bool>("Event", "EnableSfx", true);
            _glowStrength = cfg.GetValue<float>("Event", "GlowStrength", 1.0f);
            _timecycleStrength = cfg.GetValue<float>("Event", "TimecycleStrength", 1.0f);
            _cinematicCollision = cfg.GetValue<bool>("Event", "CinematicCollision", true);
            _cinematicBarHeight = cfg.GetValue<float>("Event", "CinematicBarHeight", 0.14f);
            _cinematicFovBoost = cfg.GetValue<float>("Event", "CinematicFovBoost", 18.0f);
        }
        catch (Exception)
        {
            // No ini / bad ini: defaults above are used.
        }
        if (_intensity < 0.2f) _intensity = 0.2f;
        if (_intensity > 3.0f) _intensity = 3.0f;
        if (_maxMeteors < 4) _maxMeteors = 4;
        if (_maxMeteors > 60) _maxMeteors = 60;
        if (_sequenceSeconds < 30) _sequenceSeconds = 30;
        if (_sequenceSeconds > 600) _sequenceSeconds = 600;
        if (_planetDiameter < 60.0f) _planetDiameter = 60.0f;
        if (_planetDiameter > 900.0f) _planetDiameter = 900.0f;
        if (_cinematicBarHeight < 0.0f) _cinematicBarHeight = 0.0f;
        if (_cinematicBarHeight > 0.25f) _cinematicBarHeight = 0.25f;
        if (_cinematicFovBoost < 0.0f) _cinematicFovBoost = 0.0f;
        if (_cinematicFovBoost > 40.0f) _cinematicFovBoost = 40.0f;
    }

    private Keys ParseKey(string name, Keys fallback)
    {
        try
        {
            return (Keys)Enum.Parse(typeof(Keys), name.Trim(), true);
        }
        catch (Exception)
        {
            return fallback;
        }
    }

    private static int Now()
    {
        return Environment.TickCount;
    }

    private float Rand(float min, float max)
    {
        return min + (float)_random.NextDouble() * (max - min);
    }

    private static float Dist(Vector3 a, Vector3 b)
    {
        float dx = a.X - b.X;
        float dy = a.Y - b.Y;
        float dz = a.Z - b.Z;
        return (float)Math.Sqrt(dx * dx + dy * dy + dz * dz);
    }

    // ======================================================================
    //  INPUT
    // ======================================================================
    private void OnKeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode != _keyToggle)
            return;

        // GIFT LOCKOUT: F7 only STARTS the incursion. While it is running,
        // further F7 presses (double gift, accidental press) are ignored
        // completely - they cannot stop, restart, or stack the event.
        // The event ends by itself when the duration is up, and only then
        // can F7 trigger it again.
        if (_active)
        {
            int now = Now();
            if (now - _lastLockNoticeAt > 3000)
            {
                _lastLockNoticeAt = now;
                int remainSec = (_sequenceSeconds * 1000 - (now - _startedAt)) / 1000;
                if (remainSec < 0) remainSec = 0;
                GTA.UI.Screen.ShowSubtitle("~r~Incursion already running~w~ - retrigger locked for " + remainSec + "s.", 2500);
            }
            return;
        }

        StartIncursion();
    }

    // ======================================================================
    //  SEQUENCE CONTROL
    // ======================================================================
    private void StartIncursion()
    {
        _previousWeather = World.Weather;
        _previousTime = World.CurrentTimeOfDay;
        _hasPreviousState = true;

        // Pre-load meteor rock models so spawns don't hitch mid-stream.
        for (int i = 0; i < RockModels.Length; i++)
        {
            Model m = new Model(RockModels[i]);
            if (m.IsValid && m.IsInCdImage)
                m.Request(250);
        }

        _active = true;
        _finaleDone = false;
        _planetsExploded = false;
        _cinematicBlend = 0.0f;
        _cinematicFovCaptured = false;
        _startedAt = Now();
        _nextLightningAt = Now() + 800;
        _nextTremorAt = Now() + 5000;
        _nextMeteorAt = Now() + _sequenceSeconds * 180;
        _nextPanicAt = Now() + _sequenceSeconds * 170;
        _nextGravityAt = Now() + _sequenceSeconds * 500;
        _nextShockwaveAt = Now() + _sequenceSeconds * 780;
        _nextChaosAt = Now() + _sequenceSeconds * 1050;

        Function.Call((Hash)N_SET_CLOCK_TIME, 23, 45, 0);
        if (_freezeClock)
            Function.Call((Hash)N_PAUSE_CLOCK, true);
        World.TransitionToWeather(Weather.Clear, 12.0f); // v4.8: clear night, no fog wash
        SetTimecycle("MP_Arena_theme_storm", 0.25f);
        Function.Call((Hash)N_FORCE_LIGHTNING);
        Function.Call((Hash)N_SHAKE_CAM, "SMALL_EXPLOSION_SHAKE", 0.3f);
        // v4.8: alien-fight postfx removed (washed out the screen)

        RequestPtfxAssets();
        if (_enable3DPlanets)
            SpawnPlanets();
        StartRumbleBed();
        PlayFrontend("10_SEC_WARNING", "HUD_MINI_GAME_SOUNDSET");
        SetPhase(1, "~r~PHASE 1 - ARRIVAL~w~  Something is entering our sky...");
        GTA.UI.Notification.Show("~r~DOOMSDAY INCURSION~w~ started - " + _sequenceSeconds + "s. Retrigger locked until it ends.");
    }

    private void StopIncursion(bool notify)
    {
        _active = false;
        _phase = 0;
        _barrageQueue = 0;
        _gravityThrowAt = 0;
        _letterboxUntil = 0;
        _cinematicBlend = 0.0f;
        _cinematicFovCaptured = false;

        ClearMeteors();
        RestoreWorld();

        if (notify)
            GTA.UI.Notification.Show("~g~Incursion ended.~w~ Earth survives... this time.");
    }

    private void RestoreWorld()
    {
        DeletePlanets();
        StopAllLoopedFx();
        StopRumbleBed();
        Function.Call((Hash)N_STOP_ALARM, "PORT_OF_LS_HEIST_FORT_ZANCUDO_ALARMS", true);
        Function.Call((Hash)N_SET_WIND_SPEED, -1.0f);
        Function.Call((Hash)N_SET_GRAVITY_LEVEL, 0);
        Function.Call((Hash)N_BLACKOUT, false);
        Function.Call((Hash)N_TIMECYCLE_CLEAR);
        StopPostFx("DrugsMichaelAliensFight");
        StopPostFx("DrugsMichaelAliensFightIn");
        StopPostFx("ExplosionJosh3");
        StopPostFx("FocusIn");
        Game.TimeScale = 1.0f;
        _lowGravityUntil = 0;
        _empUntil = 0;
        _slowMoUntil = 0;

        if (_freezeClock)
            Function.Call((Hash)N_PAUSE_CLOCK, false);
        if (_hasPreviousState)
        {
            World.TransitionToWeather(_previousWeather, 10.0f);
            World.CurrentTimeOfDay = _previousTime;
            _hasPreviousState = false;
        }
        else
        {
            World.TransitionToWeather(Weather.Clear, 10.0f);
        }
    }

    private void SetPhase(int phase, string subtitle)
    {
        _phase = phase;
        _phaseStartedAt = Now();
        _letterboxUntil = Now() + 8000;
        GTA.UI.Screen.ShowSubtitle(subtitle, 6000);
    }

    private void UpdatePhase(int elapsedMs)
    {
        int seqMs = _sequenceSeconds * 1000;
        int target;
        if (elapsedMs < seqMs * 15 / 120) target = 1;
        else if (elapsedMs < seqMs * 40 / 120) target = 2;
        else if (elapsedMs < seqMs * 65 / 120) target = 3;
        else if (elapsedMs < seqMs - 30000) target = 4;
        else target = 5;

        if (target == _phase)
            return;

        PlayFrontend("5_SEC_WARNING", "HUD_MINI_GAME_SOUNDSET");
        if (target == 2)
        {
            SetTimecycle("MP_Arena_theme_storm", 0.4f);
            SetPhase(2, "~r~PHASE 2 - FRACTURE~w~  The other Earth is breaking apart!");
            TriggerBarrage(10);
            TriggerPanic();
        }
        else if (target == 3)
        {
            SetTimecycle("MP_Arena_theme_hell", 0.25f);
            SetPhase(3, "~r~PHASE 3 - GRAVITY~w~  Two worlds, one gravity well!");
            TriggerGravityPulse();
        }
        else if (target == 4)
        {
            SetTimecycle("MP_Arena_theme_hell", 0.3f);
            World.TransitionToWeather(Weather.Raining, 8.0f);
            SetPhase(4, "~r~PHASE 4 - COLLISION~w~  IMPACT IMMINENT!");
            TriggerBarrage(24);
            TriggerEmp(8000);
            _nextPortalFxAt = Now();
        }
        else if (target == 5)
        {
            SetPhase(5, "~r~COLLISION FINALE~w~  Two worlds, one sky!");
            if (!_finaleDone)
                TriggerFinale();
        }
    }

    // ======================================================================
    //  TICK
    // ======================================================================
    private void OnTick(object sender, EventArgs e)
    {
        int now = Now();

        UpdateCinematicPov();
        if (_letterbox && now < _letterboxUntil && _cinematicBlend <= 0.01f)
            DrawLetterbox();

        UpdateMeteors(now);
        UpdateTimers(now);
        if (_active)
        {
            UpdatePlanets(now);
            DrawPlanetGlow(now);
            UpdateRumbleBed();
        }

        if (now - _lastLogicAt < 100)
            return;
        _lastLogicAt = now;

        // Barrage queue works even when the full sequence is off.
        if (_barrageQueue > 0 && now >= _nextBarrageAt)
        {
            SpawnMeteor();
            _barrageQueue--;
            _nextBarrageAt = now + (int)(Rand(150f, 450f) / _intensity);
        }

        if (!_active)
            return;

        Ped player = Game.Player.Character;
        if (player == null || !player.Exists())
            return;

        int elapsed = now - _startedAt;

        // Duration over: end automatically and unlock F7 for the next gift.
        if (elapsed >= _sequenceSeconds * 1000)
        {
            StopIncursion(true);
            return;
        }

        UpdatePhase(elapsed);

        // Both planets explode at 1:55, aftermath to 2:00.
        if (!_planetsExploded && elapsed >= _sequenceSeconds * 1000 - 5000)
            ExplodePlanets(player);

        // Pin the night, ramp wind + timecycle with phase.
        Function.Call((Hash)N_SET_CLOCK_TIME, 23, 45, 0);
        float wind = 3.0f + _phase * 1.8f * _intensity;
        if (wind > 12.0f) wind = 12.0f;
        Function.Call((Hash)N_SET_WIND_SPEED, wind);

        if (now >= _nextLightningAt)
        {
            Function.Call((Hash)N_FORCE_LIGHTNING);
            int gap = 8000 - _phase * 1200;
            if (gap < 1200) gap = 1200;
            _nextLightningAt = now + (int)(gap / _intensity) + _random.Next(0, 2000);
        }

        if (now >= _nextTremorAt)
        {
            Function.Call((Hash)N_SHAKE_CAM, "SMALL_EXPLOSION_SHAKE", 0.08f + _phase * 0.09f * _intensity);
            int gap = 14000 - _phase * 2000;
            if (gap < 3500) gap = 3500;
            _nextTremorAt = now + gap + _random.Next(0, 3000);
        }

        // Ambient meteor rain from Phase 2 onward.
        if (_phase >= 2 && now >= _nextMeteorAt)
        {
            SpawnMeteor();
            int gap = _phase >= 4 ? 600 : (_phase == 3 ? 1200 : 2000);
            _nextMeteorAt = now + (int)(gap / _intensity) + _random.Next(0, 1200);
        }

        // Blackout flickers during Fracture.
        if (_phase == 2 && _empUntil == 0 && _random.Next(0, 40) == 0)
        {
            Function.Call((Hash)N_BLACKOUT, true);
            _empUntil = now + _random.Next(300, 1200); // brief flicker, no EMP
        }

        if (_phase >= 2 && now >= _nextPanicAt)
        {
            TriggerPanic();
            _nextPanicAt = now + 25000 + _random.Next(0, 15000);
        }

        if (_phase >= 3 && now >= _nextGravityAt)
        {
            if (_random.Next(0, 2) == 0)
                TriggerGravityPulse();
            else
                TriggerLowGravity(7000);
            _nextGravityAt = now + (int)(20000 / _intensity) + _random.Next(0, 8000);
        }

        if (_phase >= 4 && now >= _nextShockwaveAt)
        {
            TriggerShockwave(player.Position, 70.0f, 14.0f * _intensity);
            _nextShockwaveAt = now + (int)(22000 / _intensity) + _random.Next(0, 8000);
        }

        // Rain + thunder as collision approaches (lightning flashes).
        if (_phase >= 4 && now >= _nextLightningAt)
        {
            Function.Call((Hash)N_FORCE_LIGHTNING);
            _nextLightningAt = now + 2200 + _random.Next(0, 2200);
        }

        // Alien portal energy at the planet collision point.
        if (_phase >= 4 && _enableVfx && now >= _nextPortalFxAt)
        {
            PlayFxAt("scr_rcbarry1", "scr_alien_teleport", CollisionPoint(), 6.0f);
            PlayFxAt("scr_rcbarry1", "scr_alien_impact", CollisionPoint(), 4.0f);
            _nextPortalFxAt = now + 2000;
        }

        // Sustain phase: Chaos Mod style random effects.
        if (_phase >= 5 && now >= _nextChaosAt)
        {
            TriggerRandomChaos();
            _nextChaosAt = now + (int)(7000 / _intensity) + _random.Next(0, 4000);
        }
    }

    private void UpdateTimers(int now)
    {
        if (_gravityThrowAt != 0 && now >= _gravityThrowAt)
        {
            _gravityThrowAt = 0;
            ThrowFromGravityCenter();
        }
        if (_lowGravityUntil != 0 && now >= _lowGravityUntil)
        {
            _lowGravityUntil = 0;
            Function.Call((Hash)N_SET_GRAVITY_LEVEL, 0);
            GTA.UI.Notification.Show("Gravity restored.");
        }
        if (_empUntil != 0 && now >= _empUntil)
        {
            _empUntil = 0;
            Function.Call((Hash)N_BLACKOUT, false);
            if (_empRestartEngines)
                SetNearbyEngines(true);
        }
        if (_slowMoUntil != 0 && now >= _slowMoUntil)
        {
            _slowMoUntil = 0;
            Game.TimeScale = 1.0f;
            StopPostFx("FocusIn");
            PlayPostFx("FocusOut", 0, false);
        }
    }

    private void DrawLetterbox()
    {
        DrawLetterbox(0.085f);
    }

    private void DrawLetterbox(float h)
    {
        if (h <= 0.001f) return;
        Function.Call((Hash)N_DRAW_RECT, 0.5f, h / 2f, 1.0f, h, 0, 0, 0, 255, false);
        Function.Call((Hash)N_DRAW_RECT, 0.5f, 1.0f - h / 2f, 1.0f, h, 0, 0, 0, 255, false);
    }

    private void SetTimecycle(string name, float strength)
    {
        Function.Call((Hash)N_TIMECYCLE, name);
        Function.Call((Hash)N_TIMECYCLE_STR, strength * _timecycleStrength);
    }

    private void PlayPostFx(string name, int duration, bool looped)
    {
        Function.Call((Hash)N_POSTFX_PLAY, name, duration, looped);
    }

    private void StopPostFx(string name)
    {
        Function.Call((Hash)N_POSTFX_STOP, name);
    }

    // ======================================================================
    //  EFFECTS - METEORS
    // ======================================================================
    private void TriggerBarrage(int count)
    {
        _barrageQueue += (int)(count * _intensity);
        PlayFrontend("Whoosh_1s_L_to_R", "MP_LOBBY_SOUNDS");
        GTA.UI.Notification.Show("~r~METEOR BARRAGE INCOMING!");
        Function.Call((Hash)N_FORCE_LIGHTNING);
    }

    private void SpawnMeteor()
    {
        Ped player = Game.Player.Character;
        if (player == null || !player.Exists())
            return;
        if (_meteors.Count >= _maxMeteors)
            return;

        Model model = new Model(RockModels[_random.Next(0, RockModels.Length)]);
        if (!model.IsValid || !model.IsInCdImage)
            return;
        if (!model.IsLoaded && !model.Request(500))
            return;

        Vector3 p = player.Position;
        double angle = _random.NextDouble() * Math.PI * 2.0;
        float radius = Rand(25f, 120f);
        Vector3 spawn = new Vector3(
            p.X + (float)Math.Cos(angle) * radius,
            p.Y + (float)Math.Sin(angle) * radius,
            p.Z + Rand(80f, 140f));
        // Aim at a ground point near (not exactly on) the player.
        Vector3 target = new Vector3(p.X + Rand(-60f, 60f), p.Y + Rand(-60f, 60f), p.Z);
        Vector3 dir = target - spawn;
        float len = Dist(dir, new Vector3(0f, 0f, 0f));
        if (len < 1.0f) return;
        dir = dir * (1.0f / len);

        Prop prop = World.CreateProp(model, spawn, new Vector3(Rand(0f, 360f), Rand(0f, 360f), Rand(0f, 360f)), true, false);
        if (prop == null || !prop.Exists())
            return;

        prop.Velocity = dir * Rand(45f, 75f) * _intensity;
        prop.IsInvincible = true;
        Function.Call<int>((Hash)N_START_ENTITY_FIRE, prop.Handle);

        Meteor meteor = new Meteor();
        meteor.Prop = prop;
        meteor.SpawnedAt = Now();
        meteor.TrailFx = _enableVfx ? PlayFxLoopedOnEntity("core", "sp_fire_trail_plane", prop, 2.5f) : 0;
        _meteors.Add(meteor);
    }

    private void UpdateMeteors(int now)
    {
        if (_meteors.Count == 0)
            return;
        Ped player = Game.Player.Character;
        float groundZ = (player != null && player.Exists()) ? player.Position.Z : 0.0f;

        for (int i = _meteors.Count - 1; i >= 0; i--)
        {
            Meteor meteor = _meteors[i];
            Prop prop = meteor.Prop;
            if (prop == null || !prop.Exists())
            {
                _meteors.RemoveAt(i);
                continue;
            }

            Vector3 pos = prop.Position;
            bool hitGround = pos.Z <= groundZ + 3.0f && prop.Velocity.Z < 0.0f;
            bool expired = now - meteor.SpawnedAt > 14000;
            if (hitGround || expired)
            {
                StopLoopedFx(meteor.TrailFx);
                ExplodeMeteor(prop, pos, player);
                _meteors.RemoveAt(i);
            }
        }
    }

    private void ExplodeMeteor(Prop prop, Vector3 pos, Ped player)
    {
        Function.Call((Hash)N_STOP_ENTITY_FIRE, prop.Handle);
        if (_enableVfx)
        {
            PlayFxAt("core", "exp_grd_petrol_pump", pos, 3.5f * _intensity);
            PlayFxAt("core", "ent_dst_dust", pos, 4.0f);
            if (_random.Next(0, 3) == 0)
                PlayFrontend("Crash", "DLC_HEIST_HACKING_SNAKE_SOUNDS");
        }

        bool nearPlayer = player != null && player.Exists()
            && Dist(pos, player.Position) < 16.0f;
        bool noDamage = !_meteorDamage || nearPlayer;

        // ADD_EXPLOSION(x,y,z,type,damageScale,audible,invisible,shake,noDamage)
        Function.Call((Hash)N_ADD_EXPLOSION,
            pos.X, pos.Y, pos.Z + 1.0f,
            4, 1.2f * _intensity, true, false, 0.35f, noDamage);
        Function.Call((Hash)N_SHAKE_CAM, "MEDIUM_EXPLOSION_SHAKE", 0.25f * _intensity);
        prop.Delete();
    }

    private void ClearMeteors()
    {
        for (int i = 0; i < _meteors.Count; i++)
        {
            Prop prop = _meteors[i].Prop;
            if (prop != null && prop.Exists())
            {
                StopLoopedFx(_meteors[i].TrailFx);
                Function.Call((Hash)N_STOP_ENTITY_FIRE, prop.Handle);
                prop.Delete();
            }
        }
        _meteors.Clear();
    }

    // ======================================================================
    //  EFFECTS - GRAVITY / SHOCKWAVE / EMP / PANIC / FINALE / CHAOS
    // ======================================================================
    private void TriggerGravityPulse()
    {
        Ped player = Game.Player.Character;
        if (player == null || !player.Exists())
            return;
        _gravityCenter = player.Position;
        GTA.UI.Notification.Show("~p~GRAVITY ANOMALY!");
        Function.Call((Hash)N_SHAKE_CAM, "JOLT_SHAKE", 0.6f);
        // v4.8: alien-fight postfx removed (too bright)
        if (_enableVfx)
        {
            PlayFxAt("scr_rcbarry1", "scr_alien_teleport", _gravityCenter, 5.0f);
            PlayFxAt("core", "env_dust_devil_urban_lrg", _gravityCenter, 4.0f);
        }
        PlayFrontend("EMP", "DLC_HALLOWEEN_FVJ_Sounds");

        float radius = 55.0f * _intensity;
        Vehicle[] vehicles = World.GetAllVehicles();
        for (int i = 0; i < vehicles.Length; i++)
        {
            Vehicle v = vehicles[i];
            if (v == null || !v.Exists()) continue;
            if (Dist(v.Position, _gravityCenter) > radius) continue;
            Vector3 vel = v.Velocity;
            v.Velocity = new Vector3(vel.X * 0.3f, vel.Y * 0.3f, Rand(9f, 15f) * _intensity);
            v.ApplyForce(new Vector3(0f, 0f, 0f), new Vector3(Rand(-2f, 2f), Rand(-2f, 2f), Rand(-2f, 2f)));
        }

        Ped[] peds = World.GetAllPeds();
        for (int i = 0; i < peds.Length; i++)
        {
            Ped ped = peds[i];
            if (ped == null || !ped.Exists() || ped == player) continue;
            if (!ped.IsAlive || !ped.IsHuman) continue;
            if (Dist(ped.Position, _gravityCenter) > radius) continue;
            ped.Ragdoll(4000);
            Vector3 vel = ped.Velocity;
            ped.Velocity = new Vector3(vel.X, vel.Y, Rand(7f, 12f) * _intensity);
        }

        _gravityThrowAt = Now() + 2600; // hold them up, then fling outward
    }

    private void ThrowFromGravityCenter()
    {
        Function.Call((Hash)N_SHAKE_CAM, "LARGE_EXPLOSION_SHAKE", 0.5f);
        TriggerShockwave(_gravityCenter, 65.0f * _intensity, 16.0f * _intensity);
    }

    private void TriggerShockwave(Vector3 center, float radius, float power)
    {
        Ped player = Game.Player.Character;
        GTA.UI.Notification.Show("~r~SHOCKWAVE!");
        if (_enableVfx)
            DustRing(center, radius * 0.7f, 18);
        PlayFrontend("MP_Impact", "WastedSounds");
        Function.Call((Hash)N_SHAKE_CAM, "LARGE_EXPLOSION_SHAKE", 0.7f);
        Function.Call((Hash)N_ADD_EXPLOSION,
            center.X, center.Y, center.Z + 6.0f,
            4, 0.5f, true, true, 0.6f, true); // invisible blast, no damage

        Vehicle[] vehicles = World.GetAllVehicles();
        for (int i = 0; i < vehicles.Length; i++)
        {
            Vehicle v = vehicles[i];
            if (v == null || !v.Exists()) continue;
            float dist = Dist(v.Position, center);
            if (dist > radius || dist < 0.5f) continue;
            Vector3 dir = v.Position - center;
            dir = dir * (1.0f / dist);
            float falloff = 1.0f - dist / radius;
            Vector3 vel = v.Velocity;
            v.Velocity = new Vector3(
                vel.X + dir.X * power * falloff,
                vel.Y + dir.Y * power * falloff,
                vel.Z + (4.0f + power * 0.35f) * falloff);
            v.ApplyForce(new Vector3(0f, 0f, 0f), new Vector3(Rand(-3f, 3f), Rand(-3f, 3f), Rand(-3f, 3f)));
        }

        Ped[] peds = World.GetAllPeds();
        for (int i = 0; i < peds.Length; i++)
        {
            Ped ped = peds[i];
            if (ped == null || !ped.Exists() || ped == player) continue;
            if (!ped.IsAlive || !ped.IsHuman) continue;
            float dist = Dist(ped.Position, center);
            if (dist > radius || dist < 0.5f) continue;
            Vector3 dir = ped.Position - center;
            dir = dir * (1.0f / dist);
            float falloff = 1.0f - dist / radius;
            ped.Ragdoll(3500);
            Vector3 vel = ped.Velocity;
            ped.Velocity = new Vector3(
                vel.X + dir.X * power * falloff,
                vel.Y + dir.Y * power * falloff,
                vel.Z + 6.0f * falloff);
        }
    }

    private void TriggerLowGravity(int durationMs)
    {
        // Preset levels: 0 normal, higher = lower gravity (approx.).
        Function.Call((Hash)N_SET_GRAVITY_LEVEL, 2);
        _lowGravityUntil = Now() + durationMs;
        GTA.UI.Notification.Show("~p~LOW GRAVITY - the other Earth is winning!");
        Function.Call((Hash)N_SHAKE_CAM, "SKY_DIVING_SHAKE", 0.4f);
    }

    private void TriggerEmp(int durationMs)
    {
        GTA.UI.Notification.Show("~b~EMP PULSE - BLACKOUT!");
        Function.Call((Hash)N_BLACKOUT, true);
        PlayPostFx("ExplosionJosh3", 900, false);
        Function.Call((Hash)N_SHAKE_CAM, "JOLT_SHAKE", 0.8f);
        PlayFrontend("EMP_Blast", "DLC_HEISTS_BIOLAB_FINALE_SOUNDS");
        PlayFrontend("Power_Down", "DLC_HEIST_HACKING_SNAKE_SOUNDS");
        if (_enableVfx)
        {
            Ped empPlayer = Game.Player.Character;
            if (empPlayer != null && empPlayer.Exists())
                PlayFxAt("veh_xs_vehicle_mods", "exp_xs_mine_emp", empPlayer.Position, 3.0f);
        }
        SetNearbyEngines(false);
        _empUntil = Now() + durationMs;
    }

    private void SetNearbyEngines(bool on)
    {
        Ped player = Game.Player.Character;
        if (player == null || !player.Exists())
            return;
        Vehicle[] vehicles = World.GetAllVehicles();
        for (int i = 0; i < vehicles.Length; i++)
        {
            Vehicle v = vehicles[i];
            if (v == null || !v.Exists()) continue;
            if (Dist(v.Position, player.Position) > 130.0f) continue;
            v.IsEngineRunning = on;
            v.AreLightsOn = on;
        }
    }

    private void TriggerPanic()
    {
        Ped player = Game.Player.Character;
        if (player == null || !player.Exists())
            return;
        Ped[] peds = World.GetAllPeds();
        int count = 0;
        for (int i = 0; i < peds.Length; i++)
        {
            Ped ped = peds[i];
            if (ped == null || !ped.Exists() || ped == player) continue;
            if (!ped.IsAlive || !ped.IsHuman) continue;
            if (Dist(ped.Position, player.Position) > 90.0f) continue;
            ped.Task.FleeFrom(player.Position, 12000);
            count++;
        }
        if (count > 0)
            GTA.UI.Notification.Show("~o~Panic in the streets!");
    }

    private void TriggerFinale()
    {
        Ped player = Game.Player.Character;
        if (player == null || !player.Exists())
            return;
        _finaleDone = true;
        _letterboxUntil = Now() + 15000;
        GTA.UI.Screen.ShowSubtitle("~r~COLLISION!~w~  Two Earths. One survivor.", 7000);
        SetTimecycle("MP_Arena_theme_hell", 0.35f);

        // Slow-mo hero moment.
        Game.TimeScale = 0.35f;
        _slowMoUntil = Now() + 3500;
        PlayPostFx("FocusIn", 0, false);
        PlayPostFx("ExplosionJosh3", 900, false);
        for (int li = 0; li < 6; li++) Function.Call((Hash)N_FORCE_LIGHTNING);
        Function.Call((Hash)N_SHAKE_CAM, "LARGE_EXPLOSION_SHAKE", 1.6f);

        // Ring of horizon explosions around the player.
        Vector3 p = player.Position;
        for (int i = 0; i < 24; i++)
        {
            double angle = (Math.PI * 2.0 / 24.0) * i;
            float radius = Rand(70f, 110f);
            Function.Call((Hash)N_ADD_EXPLOSION,
                p.X + (float)Math.Cos(angle) * radius,
                p.Y + (float)Math.Sin(angle) * radius,
                p.Z + Rand(5f, 30f),
                4, 1.5f, true, false, 0.5f, true); // noDamage: spectacle only
        }

        if (_enableVfx)
        {
            // The big one: orbital blast at the collision point + stacked fireballs.
            PlayFxAt("scr_xm_orbital", "scr_xm_orbital_blast", CollisionPoint(), 5.0f);
            PlayFxAt("core", "exp_grd_plane", CollisionPoint(), 14.0f);
            PlayFxAt("scr_rcbarry1", "scr_alien_impact", CollisionPoint(), 10.0f);
            Vector3 cp = CollisionPoint();
            for (int fi = 0; fi < 8; fi++)
                PlayFxAt("core", "exp_grd_petrol_pump",
                    cp + new Vector3(Rand(-90f, 90f), Rand(-40f, 40f), Rand(-70f, 70f)), 7.0f);
            DustRing(p, 60.0f, 24);
            DustRing(p, 110.0f, 36);
            DustRing(p, 170.0f, 48);
        }
        PlayFrontend("MP_Impact", "WastedSounds");
        PlayFrontend("BOATS_PLANES_HELIS_BOOM", "MP_LOBBY_SOUNDS");
        PlayFrontend("10_SEC_WARNING", "HUD_MINI_GAME_SOUNDSET");
        TriggerBarrage(45);
        TriggerShockwave(p, 110.0f, 24.0f * _intensity);
        TriggerEmp(6000);
    }

    private void ExplodePlanets(Ped player)
    {
        _planetsExploded = true;
        GTA.UI.Screen.ShowSubtitle("~r~BOTH WORLDS DESTROYED!~w~  Nothing survives an incursion.", 6000);
        Vector3[] spots = new Vector3[3];
        spots[0] = (_planetA != null && _planetA.Exists()) ? _planetA.Position : CollisionPoint();
        spots[1] = (_planetB != null && _planetB.Exists()) ? _planetB.Position : CollisionPoint();
        spots[2] = CollisionPoint();
        if (_enableVfx)
        {
            for (int i = 0; i < spots.Length; i++)
            {
                PlayFxAt("scr_xm_orbital", "scr_xm_orbital_blast", spots[i], 6.0f);
                PlayFxAt("core", "exp_grd_plane", spots[i], 16.0f);
                PlayFxAt("scr_rcbarry1", "scr_alien_impact", spots[i], 12.0f);
                for (int fi = 0; fi < 6; fi++)
                    PlayFxAt("core", "exp_grd_petrol_pump",
                        spots[i] + new Vector3(Rand(-110f, 110f), Rand(-50f, 50f), Rand(-90f, 90f)), 8.0f);
            }
            DustRing(player.Position, 80.0f, 32);
            DustRing(player.Position, 150.0f, 44);
            DustRing(player.Position, 230.0f, 56);
        }
        for (int li = 0; li < 8; li++) Function.Call((Hash)N_FORCE_LIGHTNING);
        Function.Call((Hash)N_SHAKE_CAM, "LARGE_EXPLOSION_SHAKE", 2.0f);
        PlayPostFx("ExplosionJosh3", 900, false);
        PlayFrontend("MP_Impact", "WastedSounds");
        PlayFrontend("BOATS_PLANES_HELIS_BOOM", "MP_LOBBY_SOUNDS");
        TriggerBarrage(35);
        TriggerShockwave(player.Position, 130.0f, 28.0f * _intensity);
        DeletePlanets();
    }

    private void TriggerRandomChaos()
    {
        int roll = _random.Next(0, 7);
        if (roll == 0) TriggerBarrage(14);
        else if (roll == 1) TriggerGravityPulse();
        else if (roll == 2) TriggerLowGravity(8000);
        else if (roll == 3) TriggerEmp(7000);
        else if (roll == 4)
        {
            Ped player = Game.Player.Character;
            if (player != null && player.Exists())
                TriggerShockwave(player.Position, 65.0f, 15.0f * _intensity);
        }
        else if (roll == 5)
        {
            GTA.UI.Notification.Show("~y~LIGHTNING STORM!");
            for (int i = 0; i < 5; i++)
                Function.Call((Hash)N_FORCE_LIGHTNING);
            TriggerPanic();
        }
        else
        {
            GTA.UI.Notification.Show("~r~DEBRIS RAIN!");
            TriggerBarrage(8);
            TriggerPanic();
        }
    }

    private void OnAborted(object sender, EventArgs e)
    {
        ClearMeteors();
        if (_active || _empUntil != 0 || _slowMoUntil != 0)
            RestoreWorld();
        _active = false;
    }

    // ======================================================================
    //  3D PLANETS - memory-scaled asteroid props (Chaos Mod technique)
    //  No scale native exists in single-player; we write the entity
    //  transform matrix directly, after validating its layout in memory.
    //  If validation fails we fall back to unscaled (still 3D) planets.
    // ======================================================================
    private static float ReadF(IntPtr addr, int offset)
    {
        byte[] b = new byte[4];
        Marshal.Copy(addr + offset, b, 0, 4);
        return BitConverter.ToSingle(b, 0);
    }

    private static void WriteF(IntPtr addr, int offset, float v)
    {
        byte[] b = BitConverter.GetBytes(v);
        Marshal.Copy(b, 0, addr + offset, 4);
    }

    private static void WriteRow(IntPtr addr, int offset, Vector3 v)
    {
        WriteF(addr, offset, v.X);
        WriteF(addr, offset + 4, v.Y);
        WriteF(addr, offset + 8, v.Z);
    }

    private static Vector3 ReadRow(IntPtr addr, int offset)
    {
        return new Vector3(ReadF(addr, offset), ReadF(addr, offset + 4), ReadF(addr, offset + 8));
    }

    private bool ValidateMatrixLayout(Prop prop)
    {
        try
        {
            IntPtr addr = prop.MemoryAddress;
            if (addr == IntPtr.Zero) return false;
            Vector3 right = ReadRow(addr, 0x60);
            Vector3 forward = ReadRow(addr, 0x70);
            Vector3 up = ReadRow(addr, 0x80);
            Vector3 pos = ReadRow(addr, 0x90);
            return Dist(right, prop.RightVector) < 0.05f
                && Dist(forward, prop.ForwardVector) < 0.05f
                && Dist(up, prop.UpVector) < 0.05f
                && Dist(pos, prop.Position) < 1.0f;
        }
        catch (Exception)
        {
            return false;
        }
    }

    private float PlanetScaleFor(Model model, float targetDiameter)
    {
        try
        {
            // Model.GetDimensions does not exist in SHVDN 3.1.0; use the
            // GET_MODEL_DIMENSIONS native (0x03E8D3D5F549087A, 3 params).
            OutputArgument minArg = new OutputArgument();
            OutputArgument maxArg = new OutputArgument();
            Function.Call((Hash)0x03E8D3D5F549087AUL, model.Hash, minArg, maxArg);
            Vector3 min = minArg.GetResult<Vector3>();
            Vector3 max = maxArg.GetResult<Vector3>();
            float diameter = Math.Max(max.X - min.X, Math.Max(max.Y - min.Y, max.Z - min.Z));
            if (diameter < 0.1f) diameter = 10.0f;
            return targetDiameter / diameter;
        }
        catch (Exception)
        {
            return 20.0f;
        }
    }

    private Prop SpawnPlanet(Vector3 pos, string customModel, float targetDiameter, out Vector3 baseRight, out Vector3 baseForward, out Vector3 baseUp, out float scale, out bool usedCustom)
    {
        // v4.8: real custom Earth/incursion planet props from dlcpacks/doomsdayplanets.
        // Falls back to vanilla spheres if the DLC pack is not installed, so the mod still runs.
        string[] candidates = new string[] { customModel, "stt_prop_stunt_bowling_ball", "prop_asteroid_01", "prop_rock_4_big" };
        usedCustom = false;
        baseRight = new Vector3(1f, 0f, 0f);
        baseForward = new Vector3(0f, 1f, 0f);
        baseUp = new Vector3(0f, 0f, 1f);
        scale = 1.0f;

        for (int i = 0; i < candidates.Length; i++)
        {
            Model model = new Model(candidates[i]);
            if (!model.IsValid || !model.IsInCdImage)
                continue;
            if (!model.IsLoaded && !model.Request(1000))
                continue;

            Prop prop = World.CreateProp(model, pos, false, false);
            if (prop == null || !prop.Exists())
                continue;

            Function.Call((Hash)N_SET_MISSION_ENTITY, prop.Handle, true, true);
            Function.Call((Hash)N_SET_ENTITY_COLLISION, prop.Handle, false, false);
            Function.Call((Hash)N_SET_ENTITY_GRAVITY, prop.Handle, false);
            Function.Call((Hash)N_SET_ENTITY_INVINCIBLE, prop.Handle, true);
            Function.Call((Hash)N_SET_ENTITY_LOD_DIST, prop.Handle, 2000);
            Function.Call((Hash)N_SET_ALWAYS_PRERENDER, prop.Handle, true);
            Function.Call((Hash)N_FREEZE_ENTITY, prop.Handle, true);

            usedCustom = (i == 0);
            baseRight = prop.RightVector;
            baseForward = prop.ForwardVector;
            baseUp = prop.UpVector;
            scale = PlanetScaleFor(model, targetDiameter);
            return prop;
        }
        return null;
    }

    private void SpawnPlanets()
    {
        Ped player = Game.Player.Character;
        if (player == null || !player.Exists())
            return;
        _anchor = player.Position;
        _anchorSet = true;

        Vector3 center = PlanetCenter(0.0f);
        bool customA, customB;
        _planetA = SpawnPlanet(center + new Vector3(-425f, 0f, 150f), "doomsday_earth", _planetDiameter,
            out _planetABaseRight, out _planetABaseForward, out _planetABaseUp, out _planetAScale, out customA);
        _planetB = SpawnPlanet(center + new Vector3(425f, 0f, -150f), "doomsday_incursion", _incursionDiameter,
            out _planetBBaseRight, out _planetBBaseForward, out _planetBBaseUp, out _planetBScale, out customB);
        if ((!customA || !customB) && _planetA != null && _planetB != null)
            GTA.UI.Notification.Show("~o~Custom planet models not found - fallback spheres. Install dlcpacks/doomsdayplanets (see README).~w~");

        _planetScaleValid = _planetA != null && _planetB != null
            && ValidateMatrixLayout(_planetA) && ValidateMatrixLayout(_planetB);

        if (_planetA != null && _planetB != null)
        {
            if (_planetScaleValid)
                GTA.UI.Notification.Show("~r~Two worlds detected.~w~ Look north, look up.");
            else
                GTA.UI.Notification.Show("~o~Planet scaling unavailable on this build - 3D planets at native size.~w~");
        }
    }

    private float SequenceProgress()
    {
        if (!_active) return 0.0f;
        float t = (Now() - _startedAt) / (float)(_sequenceSeconds * 1000);
        if (t < 0.0f) t = 0.0f;
        if (t > 1.0f) t = 1.0f;
        return t;
    }

    private Vector3 PlanetCenter(float progress)
    {
        // Planets hang to the north (+Y) and descend as they converge.
        float dist = _planetScaleValid ? (850.0f - 100.0f * progress) : 190.0f;
        float height = _planetScaleValid ? (380.0f - 60.0f * progress) : 115.0f;
        return _anchor + new Vector3(0f, dist, height);
    }

    private Vector3 CollisionPoint()
    {
        Ped player = Game.Player.Character;
        if (!_anchorSet)
        {
            if (player != null && player.Exists())
                return player.Position + new Vector3(0f, 200f, 150f);
            return new Vector3(0f, 0f, 200f);
        }
        return PlanetCenter(SequenceProgress());
    }

    private void ApplyPlanet(Prop prop, Vector3 pos, Vector3 baseRight, Vector3 baseForward, Vector3 baseUp, float scale, float spin)
    {
        if (prop == null || !prop.Exists())
            return;
        Function.Call((Hash)N_SET_COORDS_NO_OFFSET, prop.Handle, pos.X, pos.Y, pos.Z, false, false, false);
        if (!_planetScaleValid)
            return;
        try
        {
            IntPtr addr = prop.MemoryAddress;
            if (addr == IntPtr.Zero) return;
            float c = (float)Math.Cos(spin);
            float s = (float)Math.Sin(spin);
            WriteRow(addr, 0x60, (baseRight * c + baseForward * s) * scale);
            WriteRow(addr, 0x70, (baseForward * c - baseRight * s) * scale);
            WriteRow(addr, 0x80, baseUp * scale);
            WriteRow(addr, 0x90, pos);
        }
        catch (Exception)
        {
            _planetScaleValid = false;
        }
    }

    private void UpdatePlanets(int now)
    {
        if (_planetA == null && _planetB == null)
            return;
        Ped player = Game.Player.Character;
        if (player == null || !player.Exists())
            return;

        // Anchor follows the player smoothly so planets stay in frame.
        if (!_anchorSet || Dist(_anchor, player.Position) > 300.0f)
        {
            _anchor = player.Position;
            _anchorSet = true;
        }
        else
        {
            _anchor = _anchor + (player.Position - _anchor) * 0.02f;
        }

        float progress = SequenceProgress();
        float cp = progress / 0.75f; if (cp > 1.0f) cp = 1.0f;
        float ease = cp * cp * (3.0f - 2.0f * cp); // contact at 1:30, grind hold to 2:00
        float separation = _planetScaleValid
            ? 850.0f - 550.0f * ease      // 850m apart -> edge collision grind (both 400m, centers stop 300m apart)
            : 95.0f - 60.0f * ease;
        Vector3 center = PlanetCenter(progress);
        float spin = now * 0.00003f;

        ApplyPlanet(_planetA, center + new Vector3(-separation / 2f, 0f, 150f - 40f * ease),
            _planetABaseRight, _planetABaseForward, _planetABaseUp, _planetAScale, spin);
        ApplyPlanet(_planetB, center + new Vector3(separation / 2f, 0f, -150f + 40f * ease),
            _planetBBaseRight, _planetBBaseForward, _planetBBaseUp, _planetBScale, -spin * 0.7f);
    }

    private void DeletePlanets()
    {
        if (_planetA != null && _planetA.Exists()) _planetA.Delete();
        if (_planetB != null && _planetB.Exists()) _planetB.Delete();
        _planetA = null;
        _planetB = null;
        _anchorSet = false;
    }

    private void DrawPlanetGlow(int now)
    {
        Ped player = Game.Player.Character;
        if (player == null || !player.Exists())
            return;
        float pulse = 0.75f + 0.25f * (float)Math.Sin(now * 0.004);
        float strength = (0.5f + _phase * 0.3f) * pulse * _intensity * _glowStrength;
        Vector3 p = player.Position;

        // Crimson planet glow (east) + violet incursion glow (west),
        // placed near the player because script lights are range-limited.
        Function.Call((Hash)N_DRAW_LIGHT_RANGE, p.X + 45f, p.Y + 30f, p.Z + 40f, 255, 30, 40, 130.0f, strength);
        Function.Call((Hash)N_DRAW_LIGHT_RANGE, p.X - 45f, p.Y + 30f, p.Z + 40f, 50, 200, 180, 130.0f, strength); // Earth blue-green glow
        // Coloured pool of light from the collision point overhead.
        Function.Call((Hash)N_DRAW_SPOT_LIGHT, p.X, p.Y + 20f, p.Z + 70f, 0f, 0f, -1f,
            255, 60, 90, 90.0f, strength * 0.8f, 0.5f, 40.0f, 1.0f);
    }

    // ======================================================================
    //  PTFX VFX
    // ======================================================================
    private static readonly string[] PtfxDicts = new string[]
    {
        "core", "scr_xm_orbital", "scr_rcbarry1", "scr_indep_fireworks",
        "veh_xs_vehicle_mods", "scr_trevor3", "scr_mp_creator"
    };

    private void RequestPtfxAssets()
    {
        if (!_enableVfx) return;
        for (int i = 0; i < PtfxDicts.Length; i++)
            Function.Call((Hash)N_PTFX_REQUEST, PtfxDicts[i]);
    }

    private bool PtfxReady(string dict)
    {
        if (!_enableVfx) return false;
        bool loaded = Function.Call<bool>((Hash)N_PTFX_LOADED, dict);
        if (!loaded)
            Function.Call((Hash)N_PTFX_REQUEST, dict);
        return loaded;
    }

    private void PlayFxAt(string dict, string fx, Vector3 pos, float scale)
    {
        if (!PtfxReady(dict)) return;
        Function.Call((Hash)N_PTFX_USE_ASSET, dict);
        // START_PARTICLE_FX_NON_LOOPED_AT_COORD: 11 params
        Function.Call((Hash)N_PTFX_ONESHOT, fx, pos.X, pos.Y, pos.Z,
            0f, 0f, 0f, scale, false, false, false);
    }

    private int PlayFxLoopedOnEntity(string dict, string fx, Entity entity, float scale)
    {
        if (!PtfxReady(dict) || entity == null || !entity.Exists()) return 0;
        Function.Call((Hash)N_PTFX_USE_ASSET, dict);
        // START_PARTICLE_FX_LOOPED_ON_ENTITY: 12 params, returns handle
        int handle = Function.Call<int>((Hash)N_PTFX_LOOPED_ENTITY, fx, entity.Handle,
            0f, 0f, 0f, 0f, 0f, 0f, scale, false, false, false);
        if (handle != 0)
        {
            Function.Call((Hash)N_PTFX_SET_FARCLIP, handle, 2000.0f);
            _loopedFx.Add(handle);
        }
        return handle;
    }

    private void StopLoopedFx(int handle)
    {
        if (handle == 0) return;
        Function.Call((Hash)N_PTFX_STOP_LOOPED, handle, false);
        _loopedFx.Remove(handle);
    }

    private void StopAllLoopedFx()
    {
        for (int i = 0; i < _loopedFx.Count; i++)
            Function.Call((Hash)N_PTFX_STOP_LOOPED, _loopedFx[i], false);
        _loopedFx.Clear();
        Ped player = Game.Player.Character;
        if (player != null && player.Exists())
        {
            Vector3 p = player.Position;
            Function.Call((Hash)N_PTFX_REMOVE_RANGE, p.X, p.Y, p.Z, 300.0f);
        }
        for (int i = 0; i < PtfxDicts.Length; i++)
            Function.Call((Hash)N_PTFX_REMOVE_ASSET, PtfxDicts[i]);
    }

    private void DustRing(Vector3 center, float radius, int count)
    {
        for (int i = 0; i < count; i++)
        {
            double angle = Math.PI * 2.0 * i / count;
            Vector3 pos = new Vector3(
                center.X + (float)Math.Cos(angle) * radius,
                center.Y + (float)Math.Sin(angle) * radius,
                center.Z + 2.0f);
            PlayFxAt("core", "ent_dst_dust", pos, 5.0f);
        }
    }

    // ======================================================================
    //  SFX
    // ======================================================================
    private void PlayFrontend(string name, string set)
    {
        if (!_enableSfx) return;
        Function.Call((Hash)N_PLAY_SOUND_FRONTEND, -1, name, set, false);
    }

    private void StartRumbleBed()
    {
        if (!_enableSfx || _rumbleSoundId != -1) return;
        Ped player = Game.Player.Character;
        if (player == null || !player.Exists()) return;
        _rumbleSoundId = Function.Call<int>((Hash)N_GET_SOUND_ID);
        Vector3 p = player.Position;
        // PLAY_SOUND_FROM_COORD: 9 params. "Bed" wasted drone = deep rumble.
        Function.Call((Hash)N_PLAY_SOUND_COORD, _rumbleSoundId, "Bed",
            p.X, p.Y, p.Z + 60.0f, "WastedSounds", false, 1000, false);
    }

    private void UpdateRumbleBed()
    {
        if (_rumbleSoundId == -1) return;
        Ped player = Game.Player.Character;
        if (player == null || !player.Exists()) return;
        Vector3 p = player.Position;
        Function.Call((Hash)N_UPDATE_SOUND_COORD, _rumbleSoundId, p.X, p.Y, p.Z + 60.0f);
    }

    private void StopRumbleBed()
    {
        if (_rumbleSoundId == -1) return;
        Function.Call((Hash)N_STOP_SOUND, _rumbleSoundId);
        Function.Call((Hash)N_RELEASE_SOUND_ID, _rumbleSoundId);
        _rumbleSoundId = -1;
    }

    // ======================================================================
    //  CINEMATIC COLLISION POV - wide/long cinema look, collision only.
    //  Letterbox bars ease in + camera FOV widens during Collision phase
    //  and finale, then eases back out. Normal POV the rest of the time.
    // ======================================================================
    private void UpdateCinematicPov()
    {
        float target = (_active && _cinematicCollision && _phase >= 4) ? 1.0f : 0.0f;

        // Ease blend toward target (~1.5s in, ~1s out at 60fps).
        float step = target > _cinematicBlend ? 0.011f : 0.017f;
        if (_cinematicBlend < target)
            _cinematicBlend = Math.Min(target, _cinematicBlend + step);
        else if (_cinematicBlend > target)
            _cinematicBlend = Math.Max(target, _cinematicBlend - step);

        if (_cinematicBlend <= 0.001f)
        {
            _cinematicFovCaptured = false;
            return;
        }

        float ease = _cinematicBlend * _cinematicBlend * (3.0f - 2.0f * _cinematicBlend);

        // Thick anamorphic letterbox bars.
        if (_letterbox)
            DrawLetterbox(_cinematicBarHeight * ease);

        // Widen FOV on the rendering camera when a handle is available.
        // (In pure gameplay-cam mode this can be a no-op on some builds;
        // the letterbox still gives the cinema frame either way.)
        if (_cinematicFovBoost > 0.0f)
        {
            int cam = Function.Call<int>((Hash)N_GET_RENDERING_CAM);
            if (cam != 0 && cam != -1)
            {
                if (!_cinematicFovCaptured)
                {
                    _cinematicBaseFov = Function.Call<float>((Hash)N_GET_CAM_FOV, cam);
                    if (_cinematicBaseFov < 10.0f || _cinematicBaseFov > 130.0f)
                        _cinematicBaseFov = 50.0f;
                    _cinematicFovCaptured = true;
                }
                float fov = _cinematicBaseFov + _cinematicFovBoost * ease;
                if (fov > 130.0f) fov = 130.0f;
                Function.Call((Hash)N_SET_CAM_FOV, cam, fov);
            }
        }
    }
}
