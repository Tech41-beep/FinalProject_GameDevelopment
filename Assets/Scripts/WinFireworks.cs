using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

// Fireworks when the player wins. No assets and no scene editing: everything is made in code.
//   GameScene: starts the moment the game is won (before WinScene opens).
//   WinScene:  fireworks all the time behind and above the Win screen.
// Each firework is a rocket that rises with a spark trail, then bursts into colored sparks and glitter.
public class WinFireworks : MonoBehaviour
{
    [Tooltip("How far in front of the camera the fireworks burst, in meters.")]
    [SerializeField] private float distance = 18f;
    [Tooltip("Seconds between fireworks.")]
    [SerializeField] private float interval = 0.25f;
    [Tooltip("How many rockets launch each time.")]
    [SerializeField] private int rocketsPerLaunch = 2;
    [Tooltip("Makes every spark bigger or smaller.")]
    [SerializeField] private float sparkScale = 1.8f;
    [Tooltip("Firework sound volume. 0 is silent.")]
    [SerializeField, Range(0f, 1f)] private float volume = 0.7f;

    private static readonly Color[] Palette =
    {
        new Color(1.0f, 0.35f, 0.35f), new Color(1.0f, 0.80f, 0.25f), new Color(0.40f, 0.95f, 0.55f),
        new Color(0.40f, 0.75f, 1.0f), new Color(0.80f, 0.50f, 1.0f), new Color(1.0f, 0.55f, 0.85f),
        new Color(1.0f, 0.60f, 0.20f), new Color(0.95f, 0.95f, 1.0f)
    };

    private bool watchGame;
    private bool celebrating;
    private Camera cam;
    private Material material;
    private AudioSource audioSource;
    private AudioClip boom;
    private float nextBoomTime;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void AutoRun()
    {
        // This method runs only once, when the app starts. So also listen for every later scene change.
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
        Spawn(SceneManager.GetActiveScene());
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Spawn(scene);
    }

    private static void Spawn(Scene scene)
    {
        bool isWinScene = scene.name == "WinScene";
        bool isGame = scene.name == "GameScene";

        if (!isWinScene && !isGame) return;
        if (Object.FindFirstObjectByType<WinFireworks>() != null) return;

        var go = new GameObject("WinFireworks");
        var fireworks = go.AddComponent<WinFireworks>();
        fireworks.watchGame = isGame;
        if (isWinScene) fireworks.distance = 14f;
    }

    private void Start()
    {
        cam = Camera.main;
        if (cam == null)
        {
            Debug.LogWarning("WinFireworks: no camera tagged MainCamera, so no fireworks.");
            enabled = false;
            return;
        }

        material = MakeMaterial();
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f; // same loudness everywhere
        audioSource.ignoreListenerPause = true;
        boom = MakeBoom();

        if (!watchGame)
        {
            ShowOverUi();
            StartCelebration();
        }
    }

    private void Update()
    {
        // In the game scene, wait for the win. A game that ends with hearts left is a win.
        if (!watchGame || celebrating || GameManager.Instance == null) return;

        if (GameManager.Instance.IsGameEnded && GameManager.Instance.Lives > 0)
            StartCelebration();
    }

    private void StartCelebration()
    {
        if (celebrating) return;
        celebrating = true;
        StartCoroutine(Loop());
    }

    // The Win screen is a full-screen overlay canvas, which hides everything behind it.
    // Draw it through the camera instead, 100 m away, so fireworks closer than that show on top.
    private void ShowOverUi()
    {
        foreach (Canvas canvas in FindObjectsByType<Canvas>(FindObjectsSortMode.None))
        {
            if (!canvas.isRootCanvas || canvas.renderMode != RenderMode.ScreenSpaceOverlay) continue;

            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = cam;
            canvas.planeDistance = 100f;
        }
    }

    private IEnumerator Loop()
    {
        // A big first volley, then a few at a time.
        for (int i = 0; i < 6; i++)
        {
            Launch();
            yield return new WaitForSecondsRealtime(0.12f);
        }

        while (true)
        {
            yield return new WaitForSecondsRealtime(Random.Range(interval * 0.6f, interval * 1.4f));
            for (int i = 0; i < rocketsPerLaunch; i++) Launch();
        }
    }

    private void Launch()
    {
        if (cam == null) return;

        float x = Random.Range(0.12f, 0.88f);
        float top = Random.Range(0.58f, 0.88f);

        Vector3 from = cam.ViewportToWorldPoint(new Vector3(x + Random.Range(-0.05f, 0.05f), -0.05f, distance));
        Vector3 to = cam.ViewportToWorldPoint(new Vector3(x, top, distance));
        Color color = Palette[Random.Range(0, Palette.Length)];

        StartCoroutine(Fire(from, to, color));
    }

    private IEnumerator Fire(Vector3 from, Vector3 to, Color color)
    {
        // Rocket with a spark trail.
        ParticleSystem rocket = NewSystem("Rocket", from);
        var main = rocket.main;
        main.duration = 2f;
        main.loop = true;
        main.startLifetime = 0.45f;
        main.startSpeed = 0f;
        main.startSize = 0.18f * sparkScale;
        main.startColor = new Color(1f, 0.85f, 0.5f);
        main.maxParticles = 120;

        var emission = rocket.emission;
        emission.rateOverTime = 90f;

        var shape = rocket.shape;
        shape.enabled = false;

        FadeOut(rocket);
        rocket.Play();

        float duration = Random.Range(0.8f, 1.1f);
        for (float t = 0f; t < duration; t += Time.unscaledDeltaTime)
        {
            float k = t / duration;
            rocket.transform.position = Vector3.Lerp(from, to, 1f - (1f - k) * (1f - k)); // slows near the top
            yield return null;
        }

        rocket.transform.position = to;
        rocket.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        PlayBoom();

        // Burst of colored sparks.
        Burst(to, color, 180, 4f, 11f, 1.3f, 2.1f, 0.14f, 0.32f, 0.35f);
        // Glitter: small bright sparks that hang in the air longer.
        Burst(to, Color.Lerp(color, Color.white, 0.6f), 90, 2f, 6f, 1.6f, 2.4f, 0.08f, 0.16f, 0.5f);

        Destroy(rocket.gameObject, 1.5f);
    }

    private void Burst(Vector3 position, Color color, int count, float speedMin, float speedMax,
        float lifeMin, float lifeMax, float sizeMin, float sizeMax, float gravity)
    {
        ParticleSystem ps = NewSystem("Burst", position);
        var main = ps.main;
        main.duration = 1f;
        main.loop = false;
        main.startLifetime = new ParticleSystem.MinMaxCurve(lifeMin, lifeMax);
        main.startSpeed = new ParticleSystem.MinMaxCurve(speedMin, speedMax);
        main.startSize = new ParticleSystem.MinMaxCurve(sizeMin * sparkScale, sizeMax * sparkScale);
        main.startColor = color;
        main.gravityModifier = gravity;
        main.maxParticles = 500;

        var emission = ps.emission;
        emission.enabled = false; // particles come from Emit() below

        var shape = ps.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.radius = 0.05f;

        FadeOut(ps);
        ps.Play();
        ps.Emit(count);

        Destroy(ps.gameObject, lifeMax + 1f);
    }

    // Particles stay solid for most of their life, then fade out and shrink.
    private static void FadeOut(ParticleSystem ps)
    {
        var gradient = new Gradient();
        gradient.SetKeys(
            new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 0.75f), new GradientAlphaKey(0f, 1f) });

        var colorOverLifetime = ps.colorOverLifetime;
        colorOverLifetime.enabled = true;
        colorOverLifetime.color = new ParticleSystem.MinMaxGradient(gradient);

        var sizeOverLifetime = ps.sizeOverLifetime;
        sizeOverLifetime.enabled = true;
        sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0.4f));
    }

    private ParticleSystem NewSystem(string objectName, Vector3 position)
    {
        var go = new GameObject(objectName);
        go.transform.SetParent(transform, false);
        go.transform.position = position;

        var ps = go.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear); // it starts by itself; set it up first

        var main = ps.main;
        main.playOnAwake = false;
        main.useUnscaledTime = true;
        main.simulationSpace = ParticleSystemSimulationSpace.World;

        var renderer = go.GetComponent<ParticleSystemRenderer>();
        renderer.sharedMaterial = material;
        renderer.renderMode = ParticleSystemRenderMode.Billboard;
        renderer.sortingOrder = 100;

        return ps;
    }

    // Skip a boom if one just played, so many rockets do not turn into noise.
    private void PlayBoom()
    {
        if (Time.unscaledTime < nextBoomTime) return;
        nextBoomTime = Time.unscaledTime + 0.18f;
        audioSource.PlayOneShot(boom, volume * Random.Range(0.7f, 1f));
    }

    // A deep thump followed by crackles, built from noise in memory.
    private static AudioClip MakeBoom()
    {
        const int rate = 44100;
        var samples = new float[(int)(rate * 1.2f)];
        var random = new System.Random(7);
        float low = 0f;
        float crackle = 0f;
        for (int i = 0; i < samples.Length; i++)
        {
            float t = (float)i / rate;
            float noise = (float)random.NextDouble() * 2f - 1f;
            low += (noise - low) * 0.06f; // keep only the low part of the noise
            float thump = low * 3f * Mathf.Exp(-t * 6f);
            if (t > 0.15f && random.NextDouble() < 0.0015 * Mathf.Exp(-(t - 0.15f) * 2f)) crackle = 0.6f;
            crackle *= 0.985f;
            float fadeOut = Mathf.Clamp01((1.2f - t) * 5f);
            samples[i] = Mathf.Clamp(thump + noise * crackle, -1f, 1f) * fadeOut;
        }

        var clip = AudioClip.Create("Boom", samples.Length, 1, rate, false);
        clip.SetData(samples, 0);
        return clip;
    }

    // A soft round dot, drawn in memory, on a shader that works in every render pipeline.
    private static Material MakeMaterial()
    {
        Shader shader = Shader.Find("Sprites/Default");
        if (shader == null) shader = Shader.Find("Legacy Shaders/Particles/Alpha Blended");
        if (shader == null) shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
        if (shader == null) shader = Shader.Find("Unlit/Transparent");

        const int size = 64;
        var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        texture.wrapMode = TextureWrapMode.Clamp;
        var pixels = new Color32[size * size];
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = (x + 0.5f) / size * 2f - 1f;
                float dy = (y + 0.5f) / size * 2f - 1f;
                float r = Mathf.Sqrt(dx * dx + dy * dy);
                float a = Mathf.Clamp01((1f - r) * 2.5f); // solid center, soft rim
                a = a * a * (3f - 2f * a);            // smooth edge
                pixels[y * size + x] = new Color32(255, 255, 255, (byte)(a * 255f));
            }
        }
        texture.SetPixels32(pixels);
        texture.Apply();

        var material = new Material(shader);
        material.mainTexture = texture;
        return material;
    }
}