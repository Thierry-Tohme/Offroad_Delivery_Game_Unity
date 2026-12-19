using UnityEngine;

// Drives the truck's particle systems. Put it on the Player and drag in child Particle Systems.
// Mud and water splashes only emit while the truck is MOVING inside a MudZone / WaterZone.
public class VehicleEffects : MonoBehaviour
{
    [Header("References (found on this object if left empty)")]
    [SerializeField] Driver driver;
    [SerializeField] VehicleBoost boost;
    [SerializeField] FuelSystem fuelSystem;

    [Header("Exhaust smoke (looping, always on while the engine runs)")]
    [SerializeField] ParticleSystem exhaustSmoke;
    [SerializeField, Min(0f)] float idleExhaustRate = 4f;    // particles per second when parked
    [SerializeField, Min(0f)] float driveExhaustRate = 14f;  // particles per second when driving

    [Header("Boost / nitro smoke")]
    [SerializeField] ParticleSystem boostSmoke;
    [SerializeField, Min(0)] int boostBurstCount = 40;       // one big puff when the boost fires
    [SerializeField, Min(0f)] float boostSmokeRate = 45f;    // heavy smoke while the boost lasts

    [Header("Surface splashes (looping)")]
    [SerializeField] ParticleSystem mudSplash;
    [SerializeField, Min(0f)] float mudSplashRate = 25f;
    [SerializeField] ParticleSystem waterSplash;
    [SerializeField, Min(0f)] float waterSplashRate = 30f;

    [Header("Bubble look for mud and water (replaces the smoke sprite when Play starts)")]
    [SerializeField] bool useBubbleLook = true;
    [SerializeField] Color mudColor = new Color(0.42f, 0.26f, 0.1f, 1f);
    [SerializeField] Color waterColor = new Color(0.35f, 0.7f, 1f, 0.9f);
    [SerializeField, Range(0.1f, 1f)] float bubbleMinSize = 0.4f; // smallest bubble, as a fraction of the biggest
    [SerializeField, Min(0.1f)] float bubbleSizeBoost = 2.5f;      // extra size on top of Mud Size / Water Size
    [SerializeField, Range(0f, 1f)] float bubbleOpacity = 1f;      // 1 = fully solid colour
    [SerializeField, Range(0f, 1f)] float bubbleFadeStart = 0.75f; // bubbles stay solid until this part of their life, then fade

    [Header("Front wheel splashes (copies of Mud/Water Splash, made when Play starts)")]
    [SerializeField] bool splashOnFrontWheels = true;
    // Right front wheel, in Player units. The truck is about 2.3 wide and 6.3 long,
    // so the front wheels sit near x = ±0.9, y = 2.0. The left wheel mirrors X.
    [SerializeField] Vector2 frontWheelPosition = new Vector2(0.9f, 2f);
    [SerializeField] int frontSortingOrder = 10000; // above the truck sprite (9999) so the splash isn't hidden under it

    [Header("Particle size (multiplies each system's Start Size)")]
    [SerializeField, Min(0.1f)] float exhaustSize = 2.5f;
    [SerializeField, Min(0.1f)] float boostSize = 2.5f;
    [SerializeField, Min(0.1f)] float mudSize = 4f;
    [SerializeField, Min(0.1f)] float waterSize = 2.5f;

    // Front wheel copies: [0] = right wheel, [1] = left wheel.
    readonly ParticleSystem[] mudFront = new ParticleSystem[2];
    readonly ParticleSystem[] waterFront = new ParticleSystem[2];

    void Awake()
    {
        if (driver == null) driver = GetComponent<Driver>();
        if (boost == null) boost = GetComponent<VehicleBoost>();
        if (fuelSystem == null) fuelSystem = GetComponent<FuelSystem>();
    }

    void OnEnable()
    {
        if (boost != null)
        {
            boost.BoostStarted += OnBoostStarted;
        }
    }

    void OnDisable()
    {
        if (boost != null)
        {
            boost.BoostStarted -= OnBoostStarted;
        }
    }

    void Start()
    {
        // Restyle the rear splashes first, so the front copies get the same look.
        Sprite bubble = null;
        if (useBubbleLook)
        {
            bubble = CreateBubbleSprite();
            MakeBubbles(mudSplash, bubble, mudColor);
            MakeBubbles(waterSplash, bubble, waterColor);
            ScaleSize(mudSplash, bubbleSizeBoost);
            ScaleSize(waterSplash, bubbleSizeBoost);
        }

        if (splashOnFrontWheels)
        {
            for (int side = 0; side < 2; side++)
            {
                float x = side == 0 ? frontWheelPosition.x : -frontWheelPosition.x;
                string suffix = side == 0 ? "_FrontRight" : "_FrontLeft";
                mudFront[side] = MakeFrontCopy(mudSplash, mudSplash != null ? mudSplash.name + suffix : "", x);
                waterFront[side] = MakeFrontCopy(waterSplash, waterSplash != null ? waterSplash.name + suffix : "", x);
            }
        }

        ScaleSize(exhaustSmoke, exhaustSize);
        ScaleSize(boostSmoke, boostSize);
        ScaleSize(mudSplash, mudSize);
        ScaleSize(waterSplash, waterSize);
        foreach (ParticleSystem front in mudFront) ScaleSize(front, mudSize);
        foreach (ParticleSystem front in waterFront) ScaleSize(front, waterSize);

        if (useBubbleLook)
        {
            RandomizeSize(mudSplash);
            RandomizeSize(waterSplash);
            foreach (ParticleSystem front in mudFront) RandomizeSize(front);
            foreach (ParticleSystem front in waterFront) RandomizeSize(front);
        }

        // Every effect starts playing; Update only changes how much it emits.
        StartLooping(exhaustSmoke);
        StartLooping(boostSmoke);
        StartLooping(mudSplash);
        StartLooping(waterSplash);
        foreach (ParticleSystem front in mudFront) StartLooping(front);
        foreach (ParticleSystem front in waterFront) StartLooping(front);
        SetRate(boostSmoke, 0f);
        SetRate(mudSplash, 0f);
        SetRate(waterSplash, 0f);
        foreach (ParticleSystem front in mudFront) SetRate(front, 0f);
        foreach (ParticleSystem front in waterFront) SetRate(front, 0f);
    }

    void Update()
    {
        bool engineOn = fuelSystem == null || !fuelSystem.IsOutOfFuel;
        bool moving = engineOn && driver != null && driver.IsMoving;
        bool boosting = engineOn && boost != null && boost.IsBoosting;

        SetRate(exhaustSmoke, !engineOn ? 0f : moving ? driveExhaustRate : idleExhaustRate);
        SetRate(boostSmoke, boosting ? boostSmokeRate : 0f);
        float mudRate = moving && driver.InMud ? mudSplashRate : 0f;
        float waterRate = moving && driver.InWater ? waterSplashRate : 0f;
        SetRate(mudSplash, mudRate);
        SetRate(waterSplash, waterRate);
        foreach (ParticleSystem front in mudFront) SetRate(front, mudRate);
        foreach (ParticleSystem front in waterFront) SetRate(front, waterRate);
    }

    void OnBoostStarted()
    {
        if (boostSmoke != null && boostBurstCount > 0)
        {
            boostSmoke.Emit(boostBurstCount);
        }
    }

    // Copies a rear splash to one front wheel: same settings, same parent, drawn above the truck.
    ParticleSystem MakeFrontCopy(ParticleSystem rear, string copyName, float x)
    {
        if (rear == null)
        {
            return null;
        }
        ParticleSystem copy = Instantiate(rear, rear.transform.parent);
        copy.name = copyName;
        copy.Clear();
        copy.transform.localPosition = new Vector3(x, frontWheelPosition.y, rear.transform.localPosition.z);
        copy.GetComponent<ParticleSystemRenderer>().sortingOrder = frontSortingOrder;
        return copy;
    }

    // Round bubbles in one colour instead of the smoke sprite.
    void MakeBubbles(ParticleSystem system, Sprite bubble, Color color)
    {
        if (system == null)
        {
            return;
        }

        ParticleSystem.TextureSheetAnimationModule sheet = system.textureSheetAnimation;
        sheet.enabled = true;
        sheet.mode = ParticleSystemAnimationMode.Sprites;
        while (sheet.spriteCount > 0)
        {
            sheet.RemoveSprite(0);
        }
        sheet.AddSprite(bubble);

        ParticleSystem.MainModule main = system.main;
        main.startColor = new Color(color.r, color.g, color.b, bubbleOpacity);

        // Stay solid for most of the life, then fade out quickly at the end.
        ParticleSystem.ColorOverLifetimeModule colorOverLife = system.colorOverLifetime;
        colorOverLife.enabled = true;
        Gradient fade = new Gradient();
        fade.SetKeys(
            new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, bubbleFadeStart), new GradientAlphaKey(0f, 1f) });
        colorOverLife.color = fade;
    }

    // Each bubble gets a random size between bubbleMinSize and 100% of the current Start Size.
    void RandomizeSize(ParticleSystem system)
    {
        if (system == null)
        {
            return;
        }
        ParticleSystem.MainModule main = system.main;
        float biggest = main.startSize.constant; // already includes the Size multiplier above
        main.startSize = new ParticleSystem.MinMaxCurve(biggest * bubbleMinSize, biggest);
    }

    // Draws a 64x64 bubble: mostly solid middle, solid rim, small shine at the top left.
    static Sprite CreateBubbleSprite()
    {
        const int size = 64;
        Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        texture.wrapMode = TextureWrapMode.Clamp;
        texture.filterMode = FilterMode.Bilinear;

        Vector2 center = new Vector2(size / 2f, size / 2f);
        Vector2 shine = new Vector2(size * 0.36f, size * 0.64f);
        float radius = size / 2f - 1f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                Vector2 point = new Vector2(x + 0.5f, y + 0.5f);
                float distance = Vector2.Distance(point, center) / radius; // 0 = middle, 1 = edge

                float alpha = 0f;
                if (distance <= 1f)
                {
                    float fill = 0.85f;                                      // mostly solid middle
                    float rim = Mathf.SmoothStep(0.7f, 0.95f, distance);     // solid edge
                    float edgeFade = 1f - Mathf.SmoothStep(0.95f, 1f, distance);
                    alpha = Mathf.Max(fill, rim) * edgeFade;
                }

                float shineAmount = 1f - Mathf.Clamp01(Vector2.Distance(point, shine) / (size * 0.12f));
                float brightness = Mathf.Lerp(0.85f, 1f, shineAmount);
                alpha = Mathf.Max(alpha, shineAmount * (distance <= 1f ? 1f : 0f));

                texture.SetPixel(x, y, new Color(brightness, brightness, brightness, alpha));
            }
        }
        texture.Apply();

        return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }

    static void ScaleSize(ParticleSystem system, float multiplier)
    {
        if (system == null)
        {
            return;
        }
        ParticleSystem.MainModule main = system.main;
        main.startSizeMultiplier *= multiplier;
    }

    static void StartLooping(ParticleSystem system)
    {
        if (system == null)
        {
            return;
        }
        ParticleSystem.MainModule main = system.main;
        main.loop = true;
        if (!system.isPlaying)
        {
            system.Play();
        }
    }

    // Changing the emission rate (instead of Play/Stop) lets old particles fade out naturally.
    static void SetRate(ParticleSystem system, float rate)
    {
        if (system == null)
        {
            return;
        }
        ParticleSystem.EmissionModule emission = system.emission;
        emission.rateOverTime = rate;
    }
}
