using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

// game feel: particles, hit stop, FPS counter. One object, made the first time it is needed.
public class Juice : MonoBehaviour
{
    public static Juice instance;
    public static bool effectsOn = true; // E key turns effects off/on for the before/after video
    public static bool showFps = true;   // F key hides the FPS text (for clean store screenshots)

    ParticleSystem hitFx, pickupFx, featherFx, dustFx, winFx;
    float fps;
    bool hitStopRunning;

    // made at game start, so the FPS counter and the E/F/P keys work in every scene
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void AutoCreate()
    {
        Get();
    }

    public static Juice Get()
    {
        if (instance == null)
        {
            instance = new GameObject("Juice").AddComponent<Juice>();
            DontDestroyOnLoad(instance.gameObject);
        }
        return instance;
    }

    void Awake()
    {
        // one particle system per effect, we only call Emit() on it, so nothing is created during play
        hitFx = MakeSystem("HitFx", new Color(1f, 0.35f, 0.3f), new Color(1f, 1f, 1f), 0.35f, 5f, 0.12f);
        pickupFx = MakeSystem("PickupFx", new Color(0.4f, 0.8f, 1f), new Color(1f, 1f, 1f), 0.4f, 3f, 0.1f);
        featherFx = MakeSystem("FeatherFx", new Color(0.75f, 0.75f, 0.8f), new Color(0.5f, 0.5f, 0.55f), 0.6f, 4f, 0.12f);
        dustFx = MakeSystem("DustFx", new Color(0.8f, 0.75f, 0.9f), new Color(0.55f, 0.5f, 0.65f), 0.35f, 1.5f, 0.12f);
        winFx = MakeSystem("WinFx", new Color(1f, 0.6f, 0.2f), new Color(1f, 0.9f, 0.3f), 1.2f, 7f, 0.14f);
        winFx.gravityModifier = 1f; // confetti falls down
        featherFx.gravityModifier = 0.4f;
    }

    ParticleSystem MakeSystem(string name, Color a, Color b, float life, float speed, float size)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(transform);
        ParticleSystem ps = go.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        var main = ps.main;
        main.loop = false;
        main.playOnAwake = false;
        main.startLifetime = new ParticleSystem.MinMaxCurve(life * 0.6f, life);
        main.startSpeed = new ParticleSystem.MinMaxCurve(speed * 0.4f, speed);
        main.startSize = new ParticleSystem.MinMaxCurve(size * 0.6f, size);
        main.startColor = new ParticleSystem.MinMaxGradient(a, b);
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = 200;
        var emission = ps.emission;
        emission.enabled = false; // we use Emit()
        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = 0.1f;

        // fade out at the end (short burst that fades)
        var col = ps.colorOverLifetime;
        col.enabled = true;
        Gradient g = new Gradient();
        g.SetKeys(new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.white, 1) },
                  new[] { new GradientAlphaKey(1, 0), new GradientAlphaKey(1, 0.6f), new GradientAlphaKey(0, 1) });
        col.color = g;
        var sizeOver = ps.sizeOverLifetime;
        sizeOver.enabled = true;
        sizeOver.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0, 1, 1, 0.3f));

        // square pixels, behind the UI, in front of the roofs
        ParticleSystemRenderer r = go.GetComponent<ParticleSystemRenderer>();
        r.material = new Material(Shader.Find("Sprites/Default"));
        r.sortingOrder = 20;
        return ps;
    }

    void Emit(ParticleSystem ps, Vector3 pos, int count)
    {
        if (!effectsOn) return;
        ParticleSystem.EmitParams p = new ParticleSystem.EmitParams();
        p.position = pos;
        p.applyShapeToPosition = true;
        ps.Emit(p, count);
    }

    // ---- the 5+ events ----
    public static void Hit(Vector3 pos) { Get().Emit(instance.hitFx, pos, 14); }
    public static void Pickup(Vector3 pos) { Get().Emit(instance.pickupFx, pos, 10); }
    public static void EnemyDefeat(Vector3 pos) { Get().Emit(instance.featherFx, pos, 16); }
    public static void Dust(Vector3 pos, int count) { Get().Emit(instance.dustFx, pos, count); }
    public static void Win(Vector3 pos) { Get().Emit(instance.winFx, pos + Vector3.up, 60); }

    // ---- hit stop: the game freezes for a very short time ----
    public static void HitStop(float seconds)
    {
        if (!effectsOn) return;
        Get().StartCoroutine(instance.HitStopRoutine(seconds));
    }

    IEnumerator HitStopRoutine(float seconds)
    {
        if (hitStopRunning || PauseMenu.paused) yield break;
        hitStopRunning = true;
        Time.timeScale = 0f;
        yield return new WaitForSecondsRealtime(seconds);
        // always give the time back, but not if the player opened pause meanwhile
        if (!PauseMenu.paused) Time.timeScale = 1f;
        hitStopRunning = false;
    }

    void OnDisable()
    {
        // safety: never leave the game frozen
        if (hitStopRunning && !PauseMenu.paused) Time.timeScale = 1f;
        hitStopRunning = false;
    }

    void Update()
    {
        // E = effects on/off (for the before/after video on the laptop)
        if (Input.GetKeyDown(KeyCode.E))
        {
            effectsOn = !effectsOn;
            foreach (Volume v in FindObjectsByType<Volume>(FindObjectsSortMode.None)) v.enabled = effectsOn;
            Debug.Log("Effects " + (effectsOn ? "ON" : "OFF"));
        }
        if (Input.GetKeyDown(KeyCode.F)) showFps = !showFps;
        // P = screenshot for the store page
        if (Input.GetKeyDown(KeyCode.P))
        {
            string folder = Application.persistentDataPath;
#if UNITY_EDITOR
            folder = Application.dataPath + "/../Store"; // in the editor: project Store folder
#endif
            string file = System.IO.Path.Combine(folder, "shot_" + System.DateTime.Now.ToString("HHmmss") + ".png");
            ScreenCapture.CaptureScreenshot(file);
            Debug.Log("Screenshot: " + file);
        }
        // smooth FPS number
        fps = Mathf.Lerp(fps, 1f / Mathf.Max(Time.unscaledDeltaTime, 0.0001f), 0.1f);
    }

    // FPS counter on the screen (for the phone screenshot)
    void OnGUI()
    {
        if (!showFps) return;
        GUIStyle style = new GUIStyle(GUI.skin.label);
        style.fontSize = Screen.height / 30;
        style.normal.textColor = fps >= 30 ? Color.green : Color.red;
        GUI.Label(new Rect(Screen.width * 0.45f, Screen.height * 0.9f, 400, 100), Mathf.RoundToInt(fps) + " FPS");
    }
}
