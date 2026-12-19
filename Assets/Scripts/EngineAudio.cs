using UnityEngine;

// Procedural heavy diesel truck engine sound: no audio files needed. Put it on the Player.
// Start of game: starter motor cranks, engine catches, revs once and settles to a slow, lumpy idle.
// W: revs up slowly through the gears (RPM climbs, drops at each shift, climbs again).
// S: one steady reverse tone, no gear changes.
// Out of fuel: the engine dies.
// Optional: drag real recordings into the "Real clips" slots to use them instead of the synth.
[RequireComponent(typeof(AudioSource))]
public class EngineAudio : MonoBehaviour
{
    const int PresetVersion = 2; // bump to push new defaults onto components already in the scene

    [Header("References (found on this object if left empty)")]
    [SerializeField] Driver driver;
    [SerializeField] FuelSystem fuelSystem;
    [SerializeField] VehicleBoost boost;

    [Header("Volume")]
    [SerializeField, Range(0f, 1f)] float masterVolume = 0.8f;
    [SerializeField, Range(0f, 1f)] float idleVolume = 0.6f;    // relative volume when idling
    [SerializeField, Range(0f, 1f)] float loadVolume = 1f;      // relative volume when accelerating

    [Header("Startup")]
    [SerializeField] bool playStartup = true;
    [SerializeField, Min(0f)] float crankDuration = 1.6f;       // starter motor time before the engine catches
    [SerializeField, Min(50f)] float crankRpm = 150f;
    [SerializeField, Min(0f)] float starterPitch = 90f;         // Hz of the starter motor whine
    [SerializeField, Min(0f)] float catchFlareRpm = 1000f;      // small rev when it catches
    [SerializeField, Min(0.05f)] float flareDuration = 0.5f;

    [Header("RPM (big diesel: low and narrow)")]
    [SerializeField, Min(100f)] float idleRpm = 600f;
    [SerializeField, Min(100f)] float shiftUpRpm = 1900f;       // shift to the next gear here
    [SerializeField, Min(100f)] float shiftDropRpm = 1300f;     // RPM right after a shift
    [SerializeField, Min(100f)] float topGearRpm = 2100f;       // cruising RPM in the last gear
    [SerializeField, Min(100f)] float reverseRpm = 1100f;       // steady RPM when holding S
    [SerializeField, Min(1f)] float fallRate = 450f;            // RPM per second when you let go

    [Header("Gears (W only)")]
    [SerializeField, Range(1, 12)] int gearCount = 6;
    [SerializeField, Min(1f)] float firstGearRiseRate = 550f;   // RPM per second in 1st gear (slow = heavy)
    [SerializeField, Range(0f, 1f)] float gearRiseFalloff = 0.3f; // each higher gear climbs this much slower
    [SerializeField, Min(0.05f)] float shiftDuration = 0.6f;    // trucks shift slowly
    [SerializeField, Min(1f)] float shiftDropRate = 2500f;      // how fast RPM falls during a shift
    [SerializeField, Range(0.1f, 1f)] float mudRiseFactor = 0.6f;   // climbs slower in mud
    [SerializeField, Min(1f)] float boostRiseFactor = 1.5f;         // climbs faster with nitro

    [Header("Diesel character")]
    [SerializeField, Range(2, 12)] int cylinders = 6;
    [SerializeField, Range(0f, 1f)] float roughness = 0.3f;     // uneven, lumpy firing
    [SerializeField, Min(20f)] float bodyResonance = 48f;       // Hz of the deep combustion thump
    [SerializeField, Range(0f, 1f)] float subRumble = 0.5f;     // very low crankshaft rumble
    [SerializeField, Range(0f, 1f)] float knock = 0.35f;        // diesel injector "clack"
    [SerializeField, Min(200f)] float knockPitch = 1100f;
    [SerializeField, Range(0f, 0.3f)] float turboWhistle = 0.04f; // faint turbo whine under load (0 = off)
    [SerializeField, Range(0.5f, 3f)] float drive = 1.2f;       // saturation
    [SerializeField, Min(50f)] float darkCutoff = 160f;         // low-pass at idle (Hz)
    [SerializeField, Min(50f)] float brightCutoff = 650f;       // low-pass at high RPM / load (Hz)

    [Header("Dynamics: always")]
    [SerializeField, Min(0f)] float rpmWobble = 25f;            // small random RPM drift so it never sounds flat
    [SerializeField, Min(0.01f)] float wobbleSpeed = 1.3f;
    [SerializeField, Range(0f, 0.5f)] float steeringLoad = 0.15f;   // extra strain while turning
    [SerializeField, Min(0f)] float steeringRpmDrop = 60f;

    [Header("Dynamics: mud")]
    [SerializeField, Min(0f)] float mudBogRpm = 220f;           // engine lugs down in mud
    [SerializeField, Range(0f, 1f)] float mudMisfire = 0.08f;   // chance a firing comes out weak (constant roughness)
    [SerializeField, Min(0f)] float mudStuttersPerSecond = 1.2f;    // short stumbling bursts
    [SerializeField, Range(0f, 1f)] float stutterStrength = 0.65f;  // misfire chance during a stutter
    [SerializeField, Min(0f)] float wheelSpinsPerSecond = 0.5f;     // sudden flare-ups when the wheels slip
    [SerializeField, Min(0f)] float wheelSpinRpm = 380f;

    [Header("Dynamics: water")]
    [SerializeField, Range(0f, 1f)] float waterMuffle = 0.55f;  // how much darker/muffled it gets in water
    [SerializeField, Min(0f)] float waterBogRpm = 120f;
    [SerializeField, Range(0f, 0.5f)] float waterStrain = 0.25f;

    [Header("Dynamics: nitro")]
    [SerializeField, Min(0f)] float nitroSurgeRpm = 450f;       // jump when the boost fires
    [SerializeField, Min(0f)] float nitroTurboBoost = 4f;       // turbo whine multiplier while boosting

    [Header("Dynamics: letting go of W")]
    [SerializeField, Min(0f)] float liftOffRpm = 1400f;         // above this, letting go triggers the effects below
    [SerializeField, Min(0f)] float engineBrakeDuration = 0.9f; // the truck "braaap" exhaust brake
    [SerializeField, Range(0f, 1f)] float engineBrakeStrength = 0.6f;
    [SerializeField] bool liftOffPops = true;                   // a few exhaust pops
    [SerializeField, Range(0f, 1f)] float popVolume = 0.5f;

    [Header("Real clips (optional: leave empty to use the synth)")]
    [SerializeField] AudioClip startupClip;   // plays once at the start
    [SerializeField] AudioClip idleClip;      // looping; pitched up with RPM
    [SerializeField, Min(0.1f)] float clipPitchAtTopRpm = 2f;

    [Header("Debug (read only)")]
    [SerializeField] int currentGear = 1;
    [SerializeField] float currentRpm;
    [SerializeField, HideInInspector] int presetVersion;

    enum State { Cranking, Catching, Running, Stalled }
    State state;
    float stateTime;
    bool shifting;
    float shiftTimer;
    float load;

    // Values shared with the audio thread.
    volatile float sharedRpm;
    volatile float sharedLoad;
    volatile float sharedVolume;
    volatile float sharedFiring;
    volatile float sharedStarter;
    volatile bool useSynth = true;
    volatile float sharedMisfire;
    volatile float sharedMuffle;
    volatile float sharedTurboBoost;
    volatile float sharedBrake;
    int popRequests; // changed with Interlocked

    // Dynamics state (main thread).
    float flareRpm;          // wheel spin / nitro surge, decays back to 0
    float stutterTimer;
    float brakeTimer;
    float lastInput;
    bool wasBoosting;
    float wobbleSeed;

    // Audio thread state.
    int sampleRate;
    float aRpm, aLoad, aVol, aFire, aStarter, aTurbo;
    float firePhase, crankPhase, starterPhase, turboPhase, pulseTime = 1f, pulseAmp = 1f;
    int cylinderIndex;
    readonly float[] cylinderStrength = new float[12];
    float lp1, lp2, knockLp, popLp;
    float aMuffle, aTurboBoost, aBrake;
    float popTime = 10f, popGap;
    uint rng = 0x9E3779B9u;

    AudioSource source;
    AudioSource startupSource;

    void OnValidate()
    {
        // Components added before this version keep old, buzzy values; push the heavy preset once.
        if (presetVersion < PresetVersion)
        {
            ApplyHeavyDieselPreset();
        }
    }

    [ContextMenu("Reset to Heavy Diesel Preset")]
    void ApplyHeavyDieselPreset()
    {
        masterVolume = 0.8f; idleVolume = 0.6f; loadVolume = 1f;
        crankDuration = 1.6f; crankRpm = 150f; starterPitch = 90f; catchFlareRpm = 1000f; flareDuration = 0.5f;
        idleRpm = 600f; shiftUpRpm = 1900f; shiftDropRpm = 1300f; topGearRpm = 2100f; reverseRpm = 1100f; fallRate = 450f;
        gearCount = 6; firstGearRiseRate = 550f; gearRiseFalloff = 0.3f; shiftDuration = 0.6f; shiftDropRate = 2500f;
        mudRiseFactor = 0.6f; boostRiseFactor = 1.5f;
        cylinders = 6; roughness = 0.3f; bodyResonance = 48f; subRumble = 0.5f; knock = 0.35f; knockPitch = 1100f;
        turboWhistle = 0.04f; drive = 1.2f; darkCutoff = 160f; brightCutoff = 650f;
        presetVersion = PresetVersion;
    }

    void Awake()
    {
        if (driver == null) driver = GetComponent<Driver>();
        if (fuelSystem == null) fuelSystem = GetComponent<FuelSystem>();
        if (boost == null) boost = GetComponent<VehicleBoost>();

        sampleRate = AudioSettings.outputSampleRate;

        // Each cylinder fires a little differently: that's the diesel "lope".
        System.Random random = new System.Random(1234);
        for (int i = 0; i < cylinderStrength.Length; i++)
        {
            cylinderStrength[i] = 1f + roughness * ((float)random.NextDouble() * 2f - 1f) * 0.6f;
        }

        source = GetComponent<AudioSource>();
        source.playOnAwake = false;
        source.loop = true;
        source.spatialBlend = 0f;

        useSynth = idleClip == null;
        source.clip = useSynth ? null : idleClip;

        if (startupClip != null)
        {
            startupSource = gameObject.AddComponent<AudioSource>();
            startupSource.playOnAwake = false;
            startupSource.spatialBlend = 0f;
            startupSource.clip = startupClip;
        }
    }

    void Start()
    {
        currentGear = 1;
        if (playStartup)
        {
            SetState(State.Cranking);
            currentRpm = crankRpm;
            if (startupSource != null)
            {
                startupSource.volume = masterVolume;
                startupSource.Play();
            }
        }
        else
        {
            SetState(State.Running);
            currentRpm = idleRpm;
        }
        aRpm = currentRpm;
        wobbleSeed = Random.Range(0f, 100f);
        source.Play();
    }

    void SetState(State next)
    {
        state = next;
        stateTime = 0f;
    }

    void Update()
    {
        float dt = Time.deltaTime;
        stateTime += dt;

        float firing = 1f;
        float starter = 0f;

        if (state != State.Stalled && fuelSystem != null && fuelSystem.IsOutOfFuel)
        {
            SetState(State.Stalled);
        }

        switch (state)
        {
            case State.Cranking:
                currentRpm = crankRpm;
                firing = 0.2f;   // compression puffs only
                starter = 1f;
                load = 0.3f;
                float crankTime = startupSource != null ? Mathf.Max(crankDuration, startupClip.length * 0.8f) : crankDuration;
                if (stateTime >= crankTime)
                {
                    SetState(State.Catching);
                }
                break;

            case State.Catching:
                bool flaring = stateTime < flareDuration;
                currentRpm = Mathf.MoveTowards(currentRpm, flaring ? catchFlareRpm : idleRpm, (flaring ? 2500f : fallRate) * dt);
                load = flaring ? 0.8f : 0.2f;
                if (!flaring && Mathf.Abs(currentRpm - idleRpm) < 10f)
                {
                    SetState(State.Running);
                }
                break;

            case State.Running:
                UpdateRunning(dt);
                break;

            case State.Stalled:
                currentRpm = Mathf.MoveTowards(currentRpm, 0f, 400f * dt);
                firing = Mathf.Clamp01(1f - stateTime / 1.5f);
                load = 0f;
                break;
        }

        float rpmOut = currentRpm;
        float loadOut = load;
        if (state == State.Running)
        {
            ApplyDynamics(dt, ref rpmOut, ref loadOut);
        }
        else
        {
            sharedMisfire = 0f;
            sharedMuffle = 0f;
            sharedBrake = 0f;
        }

        float loudness = masterVolume * Mathf.Lerp(idleVolume, loadVolume, loadOut);
        sharedRpm = rpmOut;
        sharedLoad = loadOut;
        sharedFiring = firing;
        sharedStarter = starter;
        sharedVolume = loudness;

        if (!useSynth)
        {
            // Real clip mode: pitch follows RPM.
            bool clipEngineOn = state == State.Running || state == State.Catching || (state == State.Stalled && firing > 0f);
            source.pitch = Mathf.Lerp(1f, clipPitchAtTopRpm, Mathf.InverseLerp(idleRpm, topGearRpm, rpmOut));
            source.volume = clipEngineOn ? loudness * firing : 0f;
        }
    }

    // Everything that makes the engine react to the world. Changes only the sound, never the driving.
    void ApplyDynamics(float dt, ref float rpm, ref float engineLoad)
    {
        float input = driver != null ? driver.MoveInput : 0f;
        bool moving = input != 0f;
        bool inMud = driver != null && driver.InMud;
        bool inWater = driver != null && driver.InWater;
        bool boosting = boost != null && boost.IsBoosting;

        // Small random drift.
        float wobble = (Mathf.PerlinNoise(wobbleSeed, Time.time * wobbleSpeed) * 2f - 1f) * rpmWobble;
        rpm += wobble * (moving ? 1.5f : 1f);

        // Turning adds strain.
        if (moving && driver.SteerInput != 0f)
        {
            engineLoad += steeringLoad;
            rpm -= steeringRpmDrop;
        }

        // Mud: lugging, misfires, stumbles and wheel-spin flare-ups.
        float misfire = 0f;
        if (inMud && moving)
        {
            float bog = Mathf.PerlinNoise(wobbleSeed + 50f, Time.time * 0.8f); // 0..1, slow
            rpm -= mudBogRpm * (0.5f + bog);
            engineLoad += 0.3f;
            misfire = mudMisfire;

            if (Random.value < mudStuttersPerSecond * dt)
            {
                stutterTimer = Random.Range(0.12f, 0.35f);
            }
            if (Random.value < wheelSpinsPerSecond * dt)
            {
                flareRpm = Mathf.Max(flareRpm, wheelSpinRpm * Random.Range(0.6f, 1f));
            }
        }
        if (stutterTimer > 0f)
        {
            stutterTimer -= dt;
            misfire = Mathf.Max(misfire, stutterStrength);
            rpm -= 120f;
        }

        // Water: muffled and strained.
        if (inWater)
        {
            engineLoad += waterStrain;
            if (moving) rpm -= waterBogRpm;
        }

        // Nitro: surge when it fires, turbo screams while it lasts.
        if (boosting && !wasBoosting)
        {
            flareRpm = Mathf.Max(flareRpm, nitroSurgeRpm);
        }
        wasBoosting = boosting;
        if (boosting) engineLoad += 0.2f;

        // Letting go of W at high RPM: exhaust brake + a few pops.
        if (lastInput > 0f && input <= 0f && currentRpm > liftOffRpm)
        {
            brakeTimer = engineBrakeDuration;
            if (liftOffPops)
            {
                System.Threading.Interlocked.Add(ref popRequests, Random.Range(2, 5));
            }
        }
        lastInput = input;
        float brake = 0f;
        if (brakeTimer > 0f)
        {
            brakeTimer -= dt;
            brake = engineBrakeStrength * Mathf.Clamp01(brakeTimer / engineBrakeDuration + 0.3f);
        }

        // Flares decay back down.
        rpm += flareRpm;
        flareRpm = Mathf.MoveTowards(flareRpm, 0f, 900f * dt);
        if (flareRpm > 50f) engineLoad += 0.3f;

        rpm = Mathf.Max(rpm, idleRpm * 0.6f);
        engineLoad = Mathf.Clamp01(engineLoad);

        sharedMisfire = misfire;
        sharedMuffle = inWater ? waterMuffle : 0f;
        sharedTurboBoost = boosting ? nitroTurboBoost : 0f;
        sharedBrake = brake;
    }

    void UpdateRunning(float dt)
    {
        float input = driver != null ? driver.MoveInput : 0f;

        if (input > 0f)
        {
            if (shifting)
            {
                shiftTimer -= dt;
                currentRpm = Mathf.MoveTowards(currentRpm, shiftDropRpm, shiftDropRate * dt);
                load = 0.1f; // off the throttle while the gear changes
                if (shiftTimer <= 0f)
                {
                    shifting = false;
                }
                return;
            }

            float rate = firstGearRiseRate / (1f + (currentGear - 1) * gearRiseFalloff);
            if (driver != null && driver.InMud) rate *= mudRiseFactor;
            if (boost != null && boost.IsBoosting) rate *= boostRiseFactor;

            if (currentGear < gearCount)
            {
                currentRpm = Mathf.MoveTowards(currentRpm, shiftUpRpm, rate * dt);
                if (currentRpm >= shiftUpRpm - 1f)
                {
                    currentGear++;
                    shifting = true;
                    shiftTimer = shiftDuration;
                }
            }
            else
            {
                currentRpm = Mathf.MoveTowards(currentRpm, topGearRpm, rate * dt);
            }
            load = 1f;
        }
        else if (input < 0f)
        {
            shifting = false;
            currentGear = 1;
            currentRpm = Mathf.MoveTowards(currentRpm, reverseRpm, firstGearRiseRate * dt);
            load = 0.6f;
        }
        else
        {
            shifting = false;
            currentRpm = Mathf.MoveTowards(currentRpm, idleRpm, fallRate * dt);
            load = 0.15f;
            if (currentRpm < idleRpm + 150f)
            {
                currentGear = 1;
            }
        }
    }

    // ---------- Audio thread ----------

    float Noise()
    {
        rng ^= rng << 13;
        rng ^= rng >> 17;
        rng ^= rng << 5;
        return (rng / (float)uint.MaxValue) * 2f - 1f;
    }

    void OnAudioFilterRead(float[] data, int channels)
    {
        if (!useSynth || sampleRate <= 0)
        {
            return;
        }

        const float TwoPi = Mathf.PI * 2f;
        float dt = 1f / sampleRate;

        float rpmTarget = sharedRpm;
        float loadTarget = sharedLoad;
        float volTarget = sharedVolume;
        float fireTarget = sharedFiring;
        float starterTarget = sharedStarter;
        float misfireChance = sharedMisfire;
        float muffleTarget = sharedMuffle;
        float turboBoostTarget = sharedTurboBoost;
        float brakeTarget = sharedBrake;

        for (int i = 0; i < data.Length; i += channels)
        {
            aRpm += (rpmTarget - aRpm) * 0.0008f;
            aLoad += (loadTarget - aLoad) * 0.0006f;
            aVol += (volTarget - aVol) * 0.001f;
            aFire += (fireTarget - aFire) * 0.0005f;
            aStarter += (starterTarget - aStarter) * 0.002f;
            aMuffle += (muffleTarget - aMuffle) * 0.0003f;
            aTurboBoost += (turboBoostTarget - aTurboBoost) * 0.0002f;
            aBrake += (brakeTarget - aBrake) * 0.002f;

            float rpm01 = Mathf.Clamp01((aRpm - idleRpm) / Mathf.Max(1f, topGearRpm - idleRpm));
            float crankHz = Mathf.Max(0f, aRpm) / 60f;
            float firingHz = crankHz * cylinders * 0.5f;   // four-stroke

            firePhase += firingHz * dt;
            if (firePhase >= 1f)
            {
                firePhase -= 1f;
                pulseTime = 0f;
                cylinderIndex = (cylinderIndex + 1) % cylinders;
                pulseAmp = cylinderStrength[cylinderIndex] * (1f + roughness * 0.25f * Noise());
                if (misfireChance > 0f && (Noise() * 0.5f + 0.5f) < misfireChance)
                {
                    pulseAmp *= 0.15f; // stumble
                }
            }
            pulseTime += dt;

            crankPhase += crankHz * 0.5f * dt;  // one cam turn = every cylinder once
            if (crankPhase >= 1f) crankPhase -= 1f;

            float noise = Noise();

            // Deep combustion thump: long, low and overlapping, so it becomes a rumble.
            float thumpEnv = Mathf.Exp(-pulseTime * 55f);
            float thump = thumpEnv * pulseAmp * Mathf.Sin(TwoPi * bodyResonance * pulseTime);
            float roar = Mathf.Exp(-pulseTime * 120f) * pulseAmp * noise * 0.35f;

            // Slow crankshaft rumble underneath.
            float sub = (Mathf.Sin(TwoPi * crankPhase) * 0.6f + Mathf.Sin(TwoPi * crankPhase * 2f) * 0.4f) * subRumble;

            // Exhaust brake rasp.
            float rasp = Mathf.Exp(-pulseTime * 220f) * pulseAmp * noise * aBrake * 1.2f;

            float body = (thump * (0.8f + 0.5f * aLoad) + roar * (0.4f + aLoad) + sub + rasp) * aFire;

            // Starter motor during cranking.
            starterPhase += starterPitch * dt;
            if (starterPhase >= 1f) starterPhase -= 1f;
            float starterWave = Mathf.Sin(TwoPi * starterPhase) + 0.3f * Mathf.Sin(TwoPi * 2f * starterPhase);
            float compression = 0.5f + 0.5f * Mathf.Sin(TwoPi * firePhase);
            float starter = (starterWave * compression * 0.5f + thumpEnv * noise * 0.4f) * aStarter;

            // Two low-pass stages: dark and heavy, opening a little with RPM and load.
            float cutoff = Mathf.Lerp(darkCutoff, brightCutoff, rpm01 * 0.5f + aLoad * 0.5f);
            cutoff *= 1f + aBrake * 1.5f;            // exhaust brake opens it up
            cutoff *= 1f - aMuffle * 0.6f;           // water muffles it
            float alpha = 1f - Mathf.Exp(-TwoPi * cutoff * dt);
            lp1 += (body + starter - lp1) * alpha;
            lp2 += (lp1 - lp2) * alpha;

            // Injector clack: a short metallic ping, softened so it isn't fizzy.
            float ping = Mathf.Exp(-pulseTime * 450f) * pulseAmp * Mathf.Sin(TwoPi * knockPitch * pulseTime);
            float knockAlpha = 1f - Mathf.Exp(-TwoPi * 1800f * dt);
            knockLp += (ping * knock * (0.4f + 0.6f * (1f - aLoad * 0.5f)) * aFire - knockLp) * knockAlpha;

            // Faint turbo whine that spools up under load.
            aTurbo += (aLoad * rpm01 - aTurbo) * 0.00005f;
            turboPhase += (1500f + 2500f * aTurbo) * dt;
            if (turboPhase >= 1f) turboPhase -= 1f;
            float turbo = Mathf.Sin(TwoPi * turboPhase) * turboWhistle * (aTurbo + 0.3f * aTurboBoost) * (1f + aTurboBoost) * aFire;
            turbo *= 1f - aMuffle * 0.7f;

            // Exhaust pops after letting go.
            popTime += dt;
            if (popTime > popGap && System.Threading.Volatile.Read(ref popRequests) > 0)
            {
                System.Threading.Interlocked.Decrement(ref popRequests);
                popTime = 0f;
                popGap = 0.06f + (Noise() * 0.5f + 0.5f) * 0.12f;
            }
            float pop = (Mathf.Sin(TwoPi * 65f * popTime) + noise * 0.8f) * Mathf.Exp(-popTime * 40f) * popVolume * aFire;
            float popAlpha = 1f - Mathf.Exp(-TwoPi * 900f * dt);
            popLp += (pop - popLp) * popAlpha;

            float output = (float)System.Math.Tanh((lp2 * 0.9f + knockLp * (1f - aMuffle * 0.6f) + turbo + popLp) * drive) * aVol;

            for (int c = 0; c < channels; c++)
            {
                data[i + c] = output;
            }
        }
    }
}
