using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// NeoCube — new-design prototype v0.3.
/// Voxel factory inside a warping cube. Albion-style controls (joystick
/// movement only + tap-to-interact in range), questbook with the goal of building a
/// spaceship, dimensions unlocked by crafting Vector Keys.
/// No tower defence, no instability/greed, no idle/offline. Active play only.
/// Everything is code-generated voxel-cube primitives (teal/cyan + orange).
/// </summary>
public class NeoCubeGame : MonoBehaviour
{
    // ---------- palette ----------
    static readonly Color Teal = new Color(0.05f, 0.65f, 0.70f);
    static readonly Color CyanGlow = new Color(0.25f, 0.95f, 1.00f);
    static readonly Color Orange = new Color(0.98f, 0.55f, 0.12f);
    static readonly Color DarkMetal = new Color(0.16f, 0.20f, 0.24f);
    static readonly Color LightMetal = new Color(0.75f, 0.82f, 0.86f);
    static readonly Color Ghost = new Color(0.4f, 0.9f, 1f, 0.25f);

    // ---------- resources ----------
    enum Res { IronOre, CopperOre, EmberCrystal, IronPlate, WarpCharge, EmberKey }
    static readonly string[] ResName = { "Iron Ore", "Copper Ore", "Ember Crystal", "Iron Plate", "Warp Charge", "Ember Key" };
    readonly int[] inv = new int[6];

    // ---------- world ----------
    const int Grid = 16;                 // cube top is Grid x Grid tiles
    Transform worldRoot, nodeRoot, machineRoot, shipRoot;
    Camera cam;
    float camDist = 19f;
    readonly Dictionary<Color, Material> mats = new Dictionary<Color, Material>();
    Material ghostMat, glowMat;

    class Node { public GameObject go; public Res res; public int hp; public Vector3 pos; }
    readonly List<Node> nodes = new List<Node>();

    class Machine { public GameObject go; public bool smelter; public float timer; public Vector2Int tile; public Transform spinner; }
    readonly List<Machine> machines = new List<Machine>();
    readonly HashSet<Vector2Int> occupied = new HashSet<Vector2Int>();

    // ---------- player ----------
    Transform neo, neoBody, armL, armR, legL, legR;
    Node targetNode; // in-range mining target only; no tap-to-move
    float walkPhase, mineTimer, mineAnim;
    Vector2 joyVec; int joyTouchId = -1; Vector2 joyOrigin;
    float pinchDist;

    // ---------- game state ----------
    int dimension;                       // 0 Rust Flats, 1 Ember Hollow
    bool emberUnlocked;
    int quest;                           // index into quest list
    int minedIron, platesMade, emberHarvested;
    bool placedExtractor, placedSmelter, craftedKey, visitedEmber;
    readonly bool[] shipPart = new bool[3];   // Keel, Cargo, Life Support
    readonly GameObject[] shipGhost = new GameObject[3];
    readonly GameObject[] shipSolid = new GameObject[3];
    string toast = ""; float toastT;
    string banner = ""; float bannerT;
    float fpsSmooth = 60f;
    enum Panel { None, Craft, Build, Quest, Warp }
    Panel panel = Panel.None;
    int buildChoice = -1;                // 0 extractor, 1 smelter
    readonly List<(Vector3 pos, string text, float t, Color col)> floaters = new List<(Vector3, string, float, Color)>();
    readonly List<(GameObject go, Vector3 vel, float t)> sparks = new List<(GameObject, Vector3, float)>();

    static readonly string[] QuestTitle = {
        "Wake in the Cube", "First Automation", "Smelt Iron Plates", "Craft the Ember Key",
        "Warp to Ember Hollow", "Harvest Ember Crystals", "Install the Keel & Hull",
        "Install the Cargo Hold", "Install Life Support", "Prototype Complete!" };
    string QuestText()
    {
        switch (quest)
        {
            case 0: return $"Mine Iron Ore by hand  {Mathf.Min(minedIron, 10)}/10  (joystick to an orange-flecked rock, then Mine)";
            case 1: return "Build an Extractor  (Build button, 10 Iron Ore)";
            case 2: return $"Build a Smelter and make Iron Plates  {Mathf.Min(platesMade, 5)}/5";
            case 3: return "Craft the Ember Key  (Craft: 5 Plates + 3 Copper Ore)";
            case 4: return "Warp to Ember Hollow  (Warp button, costs 1 Warp Charge)";
            case 5: return $"Harvest Ember Crystals  {Mathf.Min(emberHarvested, 6)}/6";
            case 6: return "Return home free, install Keel & Hull  (Quest book: 10 Plates + 6 Ember)";
            case 7: return "Install Cargo Hold  (Quest book: 15 Plates + 8 Copper Ore)";
            case 8: return "Install Life Support  (Quest book: 10 Plates + 6 Ember Crystals)";
            default: return "Ship 3/10 parts installed. Free play — more dimensions in the full game!";
        }
    }

    // ================= setup =================
    void Start()
    {
        inv[(int)Res.WarpCharge] = 1;
        cam = Camera.main;
        if (cam == null) { var g = new GameObject("Main Camera") { tag = "MainCamera" }; cam = g.AddComponent<Camera>(); g.AddComponent<AudioListener>(); }
        cam.fieldOfView = 55f;
        Application.targetFrameRate = 120;
        QualitySettings.SetQualityLevel(Mathf.Min(2, QualitySettings.names.Length - 1), true);
        var sun = new GameObject("Sun").AddComponent<Light>();
        sun.type = LightType.Directional; sun.intensity = 1.15f;
        sun.transform.rotation = Quaternion.Euler(52f, -35f, 0f);
        RenderSettings.ambientLight = new Color(0.45f, 0.5f, 0.55f);

        worldRoot = new GameObject("World").transform;
        nodeRoot = new GameObject("Nodes").transform;
        machineRoot = new GameObject("Machines").transform;
        shipRoot = new GameObject("Ship").transform;
        BuildCube();
        BuildShip();
        BuildNeo();
        ApplyDimension(0, true);
        neo.position = new Vector3(0, 0, 3.5f);
        cam.transform.position = new Vector3(0, 18f, 17f);
        ShowToast("Welcome, Neo. Your cube is your factory — and your way home is that ship.");
    }

    Material Mat(Color c)
    {
        if (mats.TryGetValue(c, out var m)) return m;
        var sh = Shader.Find("Standard") ?? Shader.Find("Unlit/Color");
        m = new Material(sh) { color = c };
        mats[c] = m; return m;
    }
    Material GlowMat()
    {
        if (glowMat != null) return glowMat;
        glowMat = new Material(Shader.Find("Standard") ?? Shader.Find("Unlit/Color")) { color = CyanGlow };
        glowMat.EnableKeyword("_EMISSION");
        glowMat.SetColor("_EmissionColor", CyanGlow * 1.6f);
        return glowMat;
    }
    Material GhostMat()
    {
        if (ghostMat != null) return ghostMat;
        ghostMat = new Material(Shader.Find("Standard") ?? Shader.Find("Unlit/Color")) { color = Ghost };
        ghostMat.SetFloat("_Mode", 3f);
        ghostMat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
        ghostMat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        ghostMat.SetInt("_ZWrite", 0);
        ghostMat.EnableKeyword("_ALPHABLEND_ON");
        ghostMat.renderQueue = 3000;
        return ghostMat;
    }

    GameObject Box(Transform parent, Vector3 pos, Vector3 scale, Color col, float rotY = 0f)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Destroy(go.GetComponent<Collider>());
        go.transform.SetParent(parent, false);
        go.transform.localPosition = pos;
        go.transform.localScale = scale;
        go.transform.localRotation = Quaternion.Euler(0, rotY, 0);
        var rend = go.GetComponent<Renderer>();
        rend.sharedMaterial = Mat(col);
        rend.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        go.isStatic = true;
        return go;
    }

    void BuildCube()
    {
        // voxel cube platform: single checker-textured top (1 draw) + tapered sides
        var checker = new Texture2D(2, 2);
        checker.SetPixels(new[] { new Color(0.23f,0.30f,0.34f), new Color(0.19f,0.26f,0.30f),
                                  new Color(0.19f,0.26f,0.30f), new Color(0.23f,0.30f,0.34f) });
        checker.filterMode = FilterMode.Point; checker.wrapMode = TextureWrapMode.Repeat; checker.Apply();
        var topMat = new Material(Shader.Find("Standard") ?? Shader.Find("Unlit/Color")) { mainTexture = checker };
        topMat.mainTextureScale = new Vector2(Grid / 2f, Grid / 2f);
        var top = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Destroy(top.GetComponent<Collider>());
        top.transform.SetParent(worldRoot, false);
        top.transform.localPosition = new Vector3(0, -0.5f, 0);
        top.transform.localScale = new Vector3(Grid, 1f, Grid);
        var topRend = top.GetComponent<Renderer>();
        topRend.sharedMaterial = topMat;
        topRend.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        top.isStatic = true;
        for (int layer = 1; layer <= 4; layer++)
        {
            float sz = Grid - layer * 1.6f;
            var c = Color.Lerp(DarkMetal, Teal * 0.5f, layer / 5f);
            Box(worldRoot, new Vector3(0, -0.5f - layer, 0), new Vector3(sz, 1f, sz), c);
        }
        // glowing warp core, centre 2x2
        var core = Box(worldRoot, new Vector3(0, 0.55f, 0), new Vector3(1.5f, 1.1f, 1.5f), CyanGlow);
        core.GetComponent<Renderer>().sharedMaterial = GlowMat();
        Box(worldRoot, new Vector3(0, 1.35f, 0), new Vector3(0.7f, 0.5f, 0.7f), CyanGlow)
            .GetComponent<Renderer>().sharedMaterial = GlowMat();
        Box(worldRoot, new Vector3(0, 0.08f, 0), new Vector3(2.3f, 0.16f, 2.3f), Orange);
        for (int x = -1; x <= 0; x++) for (int z = -1; z <= 0; z++) occupied.Add(new Vector2Int(x + Grid / 2, z + Grid / 2));
        // corner pylons
        foreach (var p in new[] { new Vector3(-7.5f, 0, -7.5f), new Vector3(7.5f, 0, -7.5f), new Vector3(-7.5f, 0, 7.5f), new Vector3(7.5f, 0, 7.5f) })
        {
            Box(worldRoot, p + Vector3.up * 0.8f, new Vector3(0.4f, 1.6f, 0.4f), DarkMetal);
            Box(worldRoot, p + Vector3.up * 1.75f, new Vector3(0.55f, 0.3f, 0.55f), Orange);
        }
    }

    void BuildShip()
    {
        // scaffold docked beside the cube (north), ghost parts fill in solid
        var dock = new GameObject("Dock").transform; dock.SetParent(shipRoot, false);
        dock.position = new Vector3(0, 0, -13.5f);
        Box(dock, new Vector3(0, -0.6f, 0), new Vector3(11f, 0.8f, 4.5f), DarkMetal);
        for (float x = -5; x <= 5; x += 2.5f)
        {
            Box(dock, new Vector3(x, 1.6f, -1.9f), new Vector3(0.25f, 3.6f, 0.25f), Orange);
            Box(dock, new Vector3(x, 1.6f, 1.9f), new Vector3(0.25f, 3.6f, 0.25f), Orange);
        }
        Box(dock, new Vector3(0, 3.5f, -1.9f), new Vector3(10.6f, 0.25f, 0.25f), Orange);
        Box(dock, new Vector3(0, 3.5f, 1.9f), new Vector3(10.6f, 0.25f, 0.25f), Orange);

        // part shapes: 0 Keel& Hull (long hull), 1 Cargo (big box), 2 Life Support (dome-ish stack)
        var shapes = new[]
        {
            new[] { (new Vector3(-1.5f, 1.0f, 0), new Vector3(6.5f, 0.8f, 1.8f), Teal),
                    (new Vector3(2.6f, 1.35f, 0), new Vector3(1.8f, 0.7f, 1.2f), Orange) },
            new[] { (new Vector3(-2.6f, 2.0f, 0), new Vector3(2.6f, 1.5f, 2.2f), Orange),
                    (new Vector3(-2.6f, 2.0f, 0), new Vector3(2.8f, 0.3f, 2.4f), DarkMetal) },
            new[] { (new Vector3(0.6f, 2.1f, 0), new Vector3(1.7f, 1.3f, 1.7f), LightMetal),
                    (new Vector3(0.6f, 3.0f, 0), new Vector3(1.0f, 0.6f, 1.0f), CyanGlow) },
        };
        for (int i = 0; i < 3; i++)
        {
            shipGhost[i] = new GameObject("Ghost" + i); shipGhost[i].transform.SetParent(dock, false);
            shipSolid[i] = new GameObject("Part" + i); shipSolid[i].transform.SetParent(dock, false);
            foreach (var (pos, scale, col) in shapes[i])
            {
                var g = Box(shipGhost[i].transform, pos, scale, Ghost);
                g.GetComponent<Renderer>().sharedMaterial = GhostMat();
                var s = Box(shipSolid[i].transform, pos, scale, col);
                if (col == CyanGlow) s.GetComponent<Renderer>().sharedMaterial = GlowMat();
            }
            shipSolid[i].SetActive(false);
        }
        // locked future silhouettes: engine + warp ring hints
        var future = new GameObject("FutureParts"); future.transform.SetParent(dock, false);
        foreach (var (pos, scale) in new[] {
            (new Vector3(-5.6f, 1.2f, 0), new Vector3(1.2f, 1.4f, 1.6f)),
            (new Vector3(4.6f, 1.8f, 0), new Vector3(0.5f, 2.6f, 2.6f)) })
        {
            var g = Box(future.transform, pos, scale, Ghost);
            g.GetComponent<Renderer>().sharedMaterial = GhostMat();
        }
    }

    void BuildNeo()
    {
        neo = new GameObject("Neo").transform;
        neoBody = new GameObject("Body").transform; neoBody.SetParent(neo, false);
        var suit = Teal; var skin = new Color(0.96f, 0.76f, 0.58f);
        Box(neoBody, new Vector3(0, 0.95f, 0), new Vector3(0.62f, 0.75f, 0.42f), suit);            // torso
        Box(neoBody, new Vector3(0, 1.62f, 0), new Vector3(0.55f, 0.55f, 0.55f), skin);            // head
        Box(neoBody, new Vector3(0, 1.95f, 0), new Vector3(0.6f, 0.18f, 0.6f), Orange);             // cap
        Box(neoBody, new Vector3(0, 1.62f, 0.29f), new Vector3(0.45f, 0.16f, 0.05f), DarkMetal);    // visor
        var pack = Box(neoBody, new Vector3(0, 1.05f, -0.36f), new Vector3(0.45f, 0.55f, 0.25f), CyanGlow); // warp backpack
        pack.GetComponent<Renderer>().sharedMaterial = GlowMat();
        armL = Limb(new Vector3(-0.42f, 1.28f, 0), suit); armR = Limb(new Vector3(0.42f, 1.28f, 0), suit);
        legL = Limb(new Vector3(-0.17f, 0.58f, 0), DarkMetal); legR = Limb(new Vector3(0.17f, 0.58f, 0), DarkMetal);
        // pickaxe in right hand
        Box(armR, new Vector3(0, -0.75f, 0.15f), new Vector3(0.09f, 0.7f, 0.09f), new Color(0.45f, 0.3f, 0.16f));
        Box(armR, new Vector3(0, -1.05f, 0.15f), new Vector3(0.65f, 0.12f, 0.12f), LightMetal);
    }
    Transform Limb(Vector3 pivot, Color col)
    {
        var t = new GameObject("Limb").transform; t.SetParent(neoBody, false); t.localPosition = pivot;
        Box(t, new Vector3(0, -0.3f, 0), new Vector3(0.24f, 0.62f, 0.28f), col);
        return t;
    }

    // ================= dimensions & nodes =================
    void ApplyDimension(int dim, bool first = false)
    {
        dimension = dim;
        targetNode = null; mineTimer = 0;
        for (int i = nodeRoot.childCount - 1; i >= 0; i--) Destroy(nodeRoot.GetChild(i).gameObject);
        nodes.Clear();
        if (dim == 0)
        {
            cam.backgroundColor = new Color(0.98f, 0.62f, 0.35f);
            RenderSettings.fog = true; RenderSettings.fogColor = cam.backgroundColor;
            RenderSettings.fogStartDistance = 30f; RenderSettings.fogEndDistance = 75f;
            SpawnNodes(Res.IronOre, 8, new Color(0.45f, 0.42f, 0.45f), Orange);
            SpawnNodes(Res.CopperOre, 5, new Color(0.45f, 0.42f, 0.45f), Teal);
            SpawnDecor(new Color(0.85f, 0.45f, 0.2f), 6);
        }
        else
        {
            cam.backgroundColor = new Color(0.16f, 0.05f, 0.08f);
            RenderSettings.fog = true; RenderSettings.fogColor = cam.backgroundColor;
            RenderSettings.fogStartDistance = 22f; RenderSettings.fogEndDistance = 60f;
            SpawnNodes(Res.EmberCrystal, 7, new Color(0.25f, 0.18f, 0.2f), new Color(1f, 0.35f, 0.1f));
            SpawnNodes(Res.IronOre, 4, new Color(0.3f, 0.25f, 0.28f), Orange);
            SpawnDecor(new Color(0.9f, 0.25f, 0.08f), 8);
        }
        if (!first) Burst(neo.position + Vector3.up, CyanGlow, 26);
    }

    readonly System.Random rng = new System.Random(12345);
    Vector3 FreeTilePos()
    {
        for (int tries = 0; tries < 60; tries++)
        {
            int x = rng.Next(1, Grid - 1), z = rng.Next(1, Grid - 1);
            var t = new Vector2Int(x, z);
            if (occupied.Contains(t)) continue;
            bool nearNode = false;
            foreach (var n in nodes) if (Vector3.Distance(n.pos, TileToWorld(t)) < 2.2f) nearNode = true;
            if (!nearNode) return TileToWorld(t);
        }
        return TileToWorld(new Vector2Int(2, 2));
    }
    static Vector3 TileToWorld(Vector2Int t) => new Vector3(t.x - Grid / 2 + 0.5f, 0, t.y - Grid / 2 + 0.5f);

    void SpawnNodes(Res res, int count, Color rock, Color fleck)
    {
        for (int i = 0; i < count; i++)
        {
            var pos = FreeTilePos();
            var go = new GameObject("Node_" + res); go.transform.SetParent(nodeRoot, false);
            go.transform.position = pos;
            float s = 0.75f + (float)rng.NextDouble() * 0.35f;
            Box(go.transform, new Vector3(0, s * 0.4f, 0), new Vector3(s, s * 0.8f, s), rock, rng.Next(0, 45));
            Box(go.transform, new Vector3(0.15f, s * 0.85f, 0.1f), new Vector3(s * 0.45f, s * 0.4f, s * 0.45f), fleck, 20f);
            Box(go.transform, new Vector3(-0.25f, s * 0.7f, -0.15f), new Vector3(0.28f, 0.28f, 0.28f), fleck, 35f);
            if (res == Res.EmberCrystal)
                go.transform.GetChild(1).GetComponent<Renderer>().sharedMaterial = GlowMat();
            nodes.Add(new Node { go = go, res = res, hp = 3, pos = pos });
        }
    }
    void SpawnDecor(Color col, int count)
    {
        for (int i = 0; i < count; i++)
        {
            float ang = (float)rng.NextDouble() * Mathf.PI * 2f;
            float dist = 13f + (float)rng.NextDouble() * 14f;
            var p = new Vector3(Mathf.Cos(ang) * dist, -2f - (float)rng.NextDouble() * 5f, Mathf.Sin(ang) * dist);
            var go = new GameObject("Decor"); go.transform.SetParent(nodeRoot, false); go.transform.position = p;
            float s = 1f + (float)rng.NextDouble() * 2.2f;
            Box(go.transform, Vector3.zero, new Vector3(s, s, s), col, rng.Next(0, 60));
            Box(go.transform, Vector3.up * s * 0.7f, new Vector3(s * 0.6f, s * 0.6f, s * 0.6f), Teal * 0.7f, 25f);
        }
    }

    // ================= gameplay =================
    void Give(Res r, int n, Vector3 at)
    {
        inv[(int)r] += n;
        floaters.Add((at + Vector3.up * 1.6f, $"+{n} {ResName[(int)r]}", 0f, Color.white));
        if (r == Res.IronOre && at == neo.position) minedIron += n;
        if (r == Res.EmberCrystal) emberHarvested += n;
        CheckQuest();
    }
    bool CanAfford(params (Res r, int n)[] cost)
    { foreach (var (r, n) in cost) if (inv[(int)r] < n) return false; return true; }
    void Pay(params (Res r, int n)[] cost)
    { foreach (var (r, n) in cost) inv[(int)r] -= n; }
    string CostText(params (Res r, int n)[] cost)
    {
        var parts = new List<string>();
        foreach (var (r, n) in cost) parts.Add($"{n} {ResName[(int)r]} ({inv[(int)r]})");
        return string.Join(" + ", parts);
    }

    void CheckQuest()
    {
        bool done;
        switch (quest)
        {
            case 0: done = minedIron >= 10; break;
            case 1: done = placedExtractor; break;
            case 2: done = placedSmelter && platesMade >= 5; break;
            case 3: done = craftedKey; break;
            case 4: done = visitedEmber; break;
            case 5: done = emberHarvested >= 6; break;
            case 6: done = shipPart[0]; break;
            case 7: done = shipPart[1]; break;
            case 8: done = shipPart[2]; break;
            default: done = false; break;
        }
        if (done && quest < 9)
        {
            quest++;
            ShowToast("Quest complete!  Next: " + QuestTitle[quest]);
            Burst(neo.position + Vector3.up * 1.5f, Orange, 18);
            CheckQuest();
        }
    }

    void InstallPart(int i)
    {
        var cost = i == 0 ? new[] { (Res.IronPlate, 10), (Res.EmberCrystal, 6) }
                 : i == 1 ? new[] { (Res.IronPlate, 15), (Res.CopperOre, 8) }
                          : new[] { (Res.IronPlate, 10), (Res.EmberCrystal, 6) };
        if (shipPart[i] || !CanAfford(cost)) { ShowToast("Need: " + CostText(cost)); return; }
        Pay(cost);
        shipPart[i] = true;
        shipGhost[i].SetActive(false);
        shipSolid[i].SetActive(true);
        string[] names = { "KEEL & HULL", "CARGO HOLD", "LIFE SUPPORT" };
        banner = $"{names[i]} INSTALLED!  Ship {i + 1}/3 prototype parts";
        bannerT = 4f;
        Burst(new Vector3(0, 2f, -13.5f), CyanGlow, 40);
        Burst(new Vector3(0, 2f, -13.5f), Orange, 30);
        panel = Panel.None;
        CheckQuest();
    }

    void WarpTo(int dim)
    {
        if (dim == dimension) return;
        if (dim == 1)
        {
            if (!emberUnlocked)
            {
                if (inv[(int)Res.EmberKey] < 1) { ShowToast("Locked. Craft the Ember Key first (Craft menu)."); return; }
                inv[(int)Res.EmberKey]--; emberUnlocked = true;
                ShowToast("Ember Key turned in the Warp Core — Ember Hollow unlocked forever!");
            }
            if (inv[(int)Res.WarpCharge] < 1) { ShowToast("Need 1 Warp Charge (Craft: 2 Copper Ore + 1 Iron Plate)."); return; }
            inv[(int)Res.WarpCharge]--;
            visitedEmber = true;
        }
        panel = Panel.None;
        ApplyDimension(dim);
        banner = dim == 1 ? "EMBER HOLLOW" : "RUST FLATS (home)";
        bannerT = 2.5f;
        CheckQuest();
    }

    void PlaceMachine(Vector2Int tile)
    {
        if (occupied.Contains(tile)) { ShowToast("Tile occupied."); return; }
        foreach (var n in nodes) if (Vector3.Distance(n.pos, TileToWorld(tile)) < 0.6f) { ShowToast("A resource node is there — mine it first."); return; }
        bool smelter = buildChoice == 1;
        var cost = smelter ? new[] { (Res.IronOre, 15), (Res.CopperOre, 5) } : new[] { (Res.IronOre, 10) };
        if (!CanAfford(cost)) { ShowToast("Need: " + CostText(cost)); return; }
        Pay(cost);
        occupied.Add(tile);
        var pos = TileToWorld(tile);
        var go = new GameObject(smelter ? "Smelter" : "Extractor");
        go.transform.SetParent(machineRoot, false); go.transform.position = pos;
        Box(go.transform, new Vector3(0, 0.35f, 0), new Vector3(0.9f, 0.7f, 0.9f), DarkMetal);
        Box(go.transform, new Vector3(0, 0.85f, 0), new Vector3(0.7f, 0.35f, 0.7f), smelter ? Orange : Teal);
        var spin = new GameObject("Spinner").transform; spin.SetParent(go.transform, false);
        spin.localPosition = new Vector3(0, 1.25f, 0);
        Box(spin, Vector3.zero, new Vector3(0.55f, 0.18f, 0.18f), LightMetal);
        Box(spin, Vector3.zero, new Vector3(0.18f, 0.18f, 0.55f), LightMetal);
        var lamp = Box(go.transform, new Vector3(0.32f, 0.72f, 0.46f), new Vector3(0.16f, 0.16f, 0.05f), CyanGlow);
        lamp.GetComponent<Renderer>().sharedMaterial = GlowMat();
        machines.Add(new Machine { go = go, smelter = smelter, tile = tile, spinner = spin });
        if (smelter) placedSmelter = true; else placedExtractor = true;
        buildChoice = -1;
        Burst(pos + Vector3.up, Teal, 12);
        ShowToast(smelter ? "Smelter placed: 2 Iron Ore → 1 Iron Plate." : "Extractor placed: mining Iron Ore automatically.");
        CheckQuest();
    }

    void Burst(Vector3 at, Color col, int count)
    {
        for (int i = 0; i < count; i++)
        {
            var go = Box(transform, at, Vector3.one * 0.14f, col);
            var vel = new Vector3(Random.Range(-2.2f, 2.2f), Random.Range(2f, 4.5f), Random.Range(-2.2f, 2.2f));
            sparks.Add((go, vel, 0f));
        }
    }
    void ShowToast(string s) { toast = s; toastT = 4.5f; }

    void Update()
    {
        float dt = Time.deltaTime;
        fpsSmooth = Mathf.Lerp(fpsSmooth, 1f / Mathf.Max(dt, 0.0001f), 0.05f);
        if (toastT > 0) toastT -= dt;
        if (bannerT > 0) bannerT -= dt;
        HandleInput();
        MoveNeo(dt);
        TickMachines(dt);
        TickFx(dt);
        // isometric-leaning follow camera
        var focus = neo.position;
        var desired = focus + new Vector3(0, camDist * 0.95f, camDist * 0.72f);
        cam.transform.position = Vector3.Lerp(cam.transform.position, desired, 1f - Mathf.Exp(-6f * dt));
        cam.transform.LookAt(focus + Vector3.up * 0.6f);
    }

    void TickMachines(float dt)
    {
        foreach (var m in machines)
        {
            m.spinner.Rotate(0, 140f * dt, 0);
            m.timer += dt;
            if (!m.smelter && m.timer >= 2.5f)
            {
                m.timer = 0;
                inv[(int)Res.IronOre]++;
                floaters.Add((m.go.transform.position + Vector3.up * 1.5f, "+1 Iron Ore", 0f, CyanGlow));
                if (quest == 0) { /* extractor ore does not count as hand-mined */ }
            }
            else if (m.smelter && m.timer >= 3f)
            {
                m.timer = 0;
                if (inv[(int)Res.IronOre] >= 2)
                {
                    inv[(int)Res.IronOre] -= 2;
                    inv[(int)Res.IronPlate]++; platesMade++;
                    floaters.Add((m.go.transform.position + Vector3.up * 1.5f, "+1 Iron Plate", 0f, Orange));
                    CheckQuest();
                }
            }
        }
    }

    void TickFx(float dt)
    {
        for (int i = sparks.Count - 1; i >= 0; i--)
        {
            var (go, vel, t) = sparks[i];
            t += dt; vel.y -= 7f * dt;
            go.transform.position += vel * dt;
            go.transform.Rotate(200f * dt, 160f * dt, 0);
            if (t > 0.9f) { Destroy(go); sparks.RemoveAt(i); }
            else sparks[i] = (go, vel, t);
        }
        for (int i = floaters.Count - 1; i >= 0; i--)
        {
            var f = floaters[i]; f.t += dt; f.pos.y += dt * 0.8f;
            if (f.t > 1.4f) floaters.RemoveAt(i); else floaters[i] = f;
        }
    }

    // ================= controls (Albion-style) =================
    Vector3 velocity;
    GameObject tapMarker; float markerT;
    float worstMs; float worstResetT;
    int stressCount;
    Mesh stressMesh; Material stressMat;
    Matrix4x4[] stressMats; float[] stressPhase; Vector3[] stressBase;

    bool InJoystickZone(Vector2 p) => p.x < Screen.width * 0.34f && p.y < Screen.height * 0.62f;
    bool InButtonZone(Vector2 p)
    {
        var gui = new Vector2(p.x, Screen.height - p.y);
        foreach (var r in ButtonRects()) if (r.Contains(gui)) return true;
        foreach (var r in StressRects()) if (r.Contains(gui)) return true;
        return false;
    }

    void HandleInput()
    {
        // pinch zoom (smooth)
        if (Input.touchCount == 2)
        {
            var a = Input.GetTouch(0); var b = Input.GetTouch(1);
            float d = Vector2.Distance(a.position, b.position);
            if (pinchDist > 0) camDist = Mathf.Clamp(camDist * pinchDist / Mathf.Max(d, 1f), 10f, 30f); targetNode = null;
            pinchDist = d;
            joyTouchId = -1; joyVec = Vector2.zero;
            return;
        }
        pinchDist = 0;

        for (int i = 0; i < Input.touchCount; i++)
        {
            var t = Input.GetTouch(i);
            if (t.phase == TouchPhase.Began)
            {
                if (InJoystickZone(t.position) && panel == Panel.None)
                { joyTouchId = t.fingerId; joyOrigin = t.position; joyVec = Vector2.zero; }
                else if (!InButtonZone(t.position) && panel == Panel.None)
                    TapWorld(t.position);
            }
            else if (t.phase == TouchPhase.Moved && t.fingerId == joyTouchId)
            {
                var delta = (t.position - joyOrigin) / (Screen.height * 0.09f);
                if (delta.magnitude < 0.18f) joyVec = Vector2.zero;          // deadzone
                else joyVec = Vector2.ClampMagnitude(delta, 1f);
                targetNode = null;
            }
            else if ((t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled) && t.fingerId == joyTouchId)
            { joyTouchId = -1; joyVec = Vector2.zero; }
        }
        // mouse fallback (editor testing)
        if (Input.touchCount == 0)
        {
            if (Input.GetMouseButtonDown(0) && panel == Panel.None &&
                !InJoystickZone(Input.mousePosition) && !InButtonZone(Input.mousePosition))
                TapWorld(Input.mousePosition);
            float scroll = Input.GetAxis("Mouse ScrollWheel");
            if (Mathf.Abs(scroll) > 0.01f) camDist = Mathf.Clamp(camDist - scroll * 6f, 10f, 30f);
        }
    }

    void TapWorld(Vector2 screenPos)
    {
        var ray = cam.ScreenPointToRay(screenPos);
        // tap node first (generous radius for thumbs)
        Node best = null; float bestD = 1.6f;
        foreach (var n in nodes)
        {
            var toNode = n.pos + Vector3.up * 0.5f - ray.origin;
            if (Vector3.Dot(ray.direction, toNode) <= 0) continue;
            float d = Vector3.Cross(ray.direction, toNode).magnitude;
            if (d < bestD) { bestD = d; best = n; }
        }
        if (buildChoice >= 0)
        {
            if (GroundPoint(ray, out var gp))
            {
                var tile = new Vector2Int(Mathf.FloorToInt(gp.x + Grid / 2f), Mathf.FloorToInt(gp.z + Grid / 2f));
                if (tile.x >= 0 && tile.x < Grid && tile.y >= 0 && tile.y < Grid) PlaceMachine(tile);
            }
            return;
        }
        // No tap-to-move (v0.3): tapping only interacts. A node can be
        // selected for mining only when Neo is already in range; ground
        // taps do nothing. Movement is joystick-only.
        if (best != null)
        {
            var toBest = best.pos - neo.position; toBest.y = 0;
            if (toBest.magnitude <= 1.45f)
            {
                targetNode = best;
                ShowMarker(best.pos);
            }
            else ShowToast("Walk closer with the joystick, then tap Mine.");
        }
    }
    bool GroundPoint(Ray ray, out Vector3 p)
    {
        p = Vector3.zero;
        if (Mathf.Abs(ray.direction.y) < 0.0001f) return false;
        float t = -ray.origin.y / ray.direction.y;
        if (t < 0) return false;
        p = ray.origin + ray.direction * t;
        return true;
    }
    void ShowMarker(Vector3 p)
    {
        if (tapMarker == null)
        {
            tapMarker = Box(transform, p + Vector3.up * 0.06f, new Vector3(0.7f, 0.08f, 0.7f), CyanGlow, 45f);
            tapMarker.GetComponent<Renderer>().sharedMaterial = GlowMat();
        }
        tapMarker.transform.position = p + Vector3.up * 0.06f;
        tapMarker.SetActive(true);
        markerT = 0.8f;
    }

    void MoveNeo(float dt)
    {
        Vector3 desired = Vector3.zero;
        const float speed = 5.2f;
        if (joyVec.sqrMagnitude > 0.001f)
        {
            // Camera-relative movement (v0.3 mirror fix). Camera sits at
            // focus + (0, +y, +z) looking toward -z, so screen-up on the
            // ground is camera-forward projected to XZ (0,0,-1) and
            // screen-right is camera-right projected to XZ (1,0,0).
            // v0.2 used world (joy.x, 0, joy.y): joystick-up (+y) moved
            // +z, i.e. toward the camera / down-screen — mirrored.
            // Projecting the real camera basis keeps signs correct for
            // any camera yaw: up = away/up-screen, right = right-screen.
            var camFwd = cam.transform.forward; camFwd.y = 0;
            var camRight = cam.transform.right; camRight.y = 0;
            if (camFwd.sqrMagnitude < 0.0001f) camFwd = Vector3.back;
            if (camRight.sqrMagnitude < 0.0001f) camRight = Vector3.right;
            desired = (camRight.normalized * joyVec.x + camFwd.normalized * joyVec.y) * speed;
        }
        // smooth acceleration, no jitter, no lag: critically-damped approach
        velocity = Vector3.Lerp(velocity, desired, 1f - Mathf.Exp(-14f * dt));
        if (velocity.sqrMagnitude > 0.0004f)
        {
            neo.position += velocity * dt;
            neo.position = new Vector3(Mathf.Clamp(neo.position.x, -7.5f, 7.5f), 0, Mathf.Clamp(neo.position.z, -7.5f, 7.5f));
            var face = new Vector3(velocity.x, 0, velocity.z);
            if (face.sqrMagnitude > 0.01f)
                neo.rotation = Quaternion.Slerp(neo.rotation, Quaternion.LookRotation(face), 1f - Mathf.Exp(-16f * dt));
            walkPhase += dt * velocity.magnitude * 2.4f;
        }
        float swing = Mathf.Sin(walkPhase) * Mathf.Clamp01(velocity.magnitude / speed) * 0.75f;
        legL.localRotation = Quaternion.Euler(swing * 57f, 0, 0);
        legR.localRotation = Quaternion.Euler(-swing * 57f, 0, 0);
        armL.localRotation = Quaternion.Euler(-swing * 57f, 0, 0);
        neoBody.localPosition = Vector3.up * Mathf.Abs(Mathf.Sin(walkPhase)) * 0.07f * Mathf.Clamp01(velocity.magnitude / speed);

        // mining
        mineAnim = Mathf.Max(0, mineAnim - dt * 3f);
        if (targetNode != null && nodes.Contains(targetNode))
        {
            var to = targetNode.pos - neo.position; to.y = 0;
            if (to.magnitude <= 1.45f)
            {
                neo.rotation = Quaternion.Slerp(neo.rotation, Quaternion.LookRotation(to), 1f - Mathf.Exp(-16f * dt));
                mineTimer += dt;
                if (mineTimer >= 0.55f)
                {
                    mineTimer = 0; mineAnim = 1f;
                    targetNode.hp--;
                    Burst(targetNode.pos + Vector3.up * 0.7f, Orange, 5);
                    if (targetNode.hp <= 0)
                    {
                        Give(targetNode.res, 2, neo.position);
                        Destroy(targetNode.go); nodes.Remove(targetNode);
                        // respawn a fresh node elsewhere so the loop never dead-ends
                        SpawnNodes(targetNode.res, 1,
                            dimension == 0 ? new Color(0.45f, 0.42f, 0.45f) : new Color(0.28f, 0.2f, 0.22f),
                            targetNode.res == Res.CopperOre ? Teal : Orange);
                        targetNode = null;
                    }
                    else Give(targetNode.res, 1, neo.position);
                }
            }
        }
        armR.localRotation = Quaternion.Euler((swing * 0.6f - mineAnim * 1.5f) * 57f, 0, 0);
        if (markerT > 0) { markerT -= dt; if (markerT <= 0 && tapMarker != null) tapMarker.SetActive(false); }
    }

    // ================= stress items (instanced) =================
    void SetStress(int count)
    {
        stressCount = count;
        if (count == 0) { stressMats = null; return; }
        if (stressMesh == null)
        {
            var tmp = GameObject.CreatePrimitive(PrimitiveType.Cube);
            stressMesh = tmp.GetComponent<MeshFilter>().sharedMesh;
            Destroy(tmp);
            stressMat = new Material(Shader.Find("Standard") ?? Shader.Find("Unlit/Color")) { color = Orange };
            stressMat.enableInstancing = true;
        }
        stressMats = new Matrix4x4[count];
        stressPhase = new float[count];
        stressBase = new Vector3[count];
        var r = new System.Random(777);
        for (int i = 0; i < count; i++)
        {
            float ang = (float)r.NextDouble() * Mathf.PI * 2f;
            float dist = 10.5f + (float)r.NextDouble() * 9f;
            var p = new Vector3(Mathf.Cos(ang) * dist, -1f + (float)r.NextDouble() * 5f, Mathf.Sin(ang) * dist);
            stressPhase[i] = (float)r.NextDouble() * 6.28f;
            stressBase[i] = p;
            stressMats[i] = Matrix4x4.TRS(p, Quaternion.Euler(0, r.Next(0, 90), 0), Vector3.one * 0.32f);
        }
        ShowToast(count + " instanced items. Walk, mine and pinch — watch FPS / worst ms.");
    }
    void LateUpdate()
    {
        float ms = Time.deltaTime * 1000f;
        worstMs = Mathf.Max(worstMs, ms);
        worstResetT += Time.deltaTime;
        if (worstResetT > 2f) { worstResetT = 0; worstMs = ms; }
        if (stressCount > 0 && stressMats != null)
        {
            float t = Time.time;
            for (int i = 0; i < stressCount; i++)
            {
                var p = stressBase[i];
                p.y += Mathf.Sin(t * 2f + stressPhase[i]) * 0.35f;
                var m = stressMats[i];
                m.SetColumn(3, new Vector4(p.x, p.y, p.z, 1f));
                stressMats[i] = m;
            }
            for (int start = 0; start < stressCount; start += 1023)
            {
                int n = Mathf.Min(1023, stressCount - start);
                var chunk = new Matrix4x4[n];
                System.Array.Copy(stressMats, start, chunk, 0, n);
                Graphics.DrawMeshInstanced(stressMesh, 0, stressMat, chunk, n);
            }
        }
    }

    // ================= UI (IMGUI, landscape 20:9, POCO X6 Pro) =================
    GUIStyle big, mid, small, btnStyle, panelStyle;
    Texture2D texDark, texTeal, texOrange;
    int styleW, styleH;
    static readonly string[] StressLabels = { "Stress 0", "500", "1k", "2.5k", "5k" };
    static readonly int[] StressVals = { 0, 500, 1000, 2500, 5000 };
    static readonly string[] ActionLabels = { "Mine", "Craft", "Build", "Quests", "Warp" };
    string hudLine1 = "", hudLine2 = ""; float hudCacheT;

    static float U => Mathf.Min(Screen.width, Screen.height) / 100f;
    // single source of truth for layout rects (GUI coords, y down)
    static Rect[] ButtonRects()
    {
        float W = Screen.width, H = Screen.height, u = U;
        var rects = new Rect[5];
        for (int i = 0; i < 5; i++)
            rects[i] = new Rect(W - 30f * u, H - (15f + i * 14.5f) * u, 27f * u, 13f * u);
        return rects;
    }
    static Rect[] StressRects()
    {
        float W = Screen.width, u = U;
        var rects = new Rect[5];
        for (int i = 0; i < 5; i++)
            rects[i] = new Rect(W - (66f - i * 13.5f) * u, 15.5f * u, 12.5f * u, 8f * u);
        return rects;
    }
    Texture2D Tex(Color c)
    {
        var t = new Texture2D(1, 1); t.SetPixel(0, 0, c); t.Apply(); return t;
    }
    void InitStyles()
    {
        if (big != null && styleW == Screen.width && styleH == Screen.height) return;
        styleW = Screen.width; styleH = Screen.height;
        texDark = Tex(new Color(0.04f, 0.10f, 0.13f, 0.88f));
        texTeal = Tex(new Color(0.05f, 0.55f, 0.60f, 0.95f));
        texOrange = Tex(new Color(0.95f, 0.50f, 0.10f, 0.95f));
        float u = U;
        big = new GUIStyle(GUI.skin.label) { fontSize = (int)(5.2f * u), fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter, wordWrap = true };
        big.normal.textColor = Color.white;
        mid = new GUIStyle(GUI.skin.label) { fontSize = (int)(3.6f * u), fontStyle = FontStyle.Bold, wordWrap = true };
        mid.normal.textColor = Color.white;
        small = new GUIStyle(GUI.skin.label) { fontSize = (int)(3.0f * u), wordWrap = true };
        small.normal.textColor = new Color(0.85f, 0.95f, 1f);
        btnStyle = new GUIStyle(GUI.skin.button) { fontSize = (int)(3.8f * u), fontStyle = FontStyle.Bold, wordWrap = true };
        btnStyle.normal.background = texTeal; btnStyle.active.background = texOrange;
        btnStyle.normal.textColor = Color.white; btnStyle.active.textColor = Color.white;
        panelStyle = new GUIStyle(GUI.skin.box);
        panelStyle.normal.background = texDark;
    }
    void PanelBox(Rect r) => GUI.Box(r, "", panelStyle);

    void OnGUI()
    {
        InitStyles();
        float W = Screen.width, H = Screen.height, u = U;
        float safeL = 6f * u; // punch-hole camera safe margin (landscape)

        hudCacheT -= Time.deltaTime;
        if (hudCacheT <= 0)
        {
            hudCacheT = 0.25f;
            float ms = 1000f / Mathf.Max(fpsSmooth, 1f);
            hudLine1 = $"{fpsSmooth:0} FPS  {ms:0.0} ms  worst {worstMs:0.0} ms   {Screen.width}x{Screen.height}@{Screen.currentResolution.refreshRateRatio.value:0}Hz";
            hudLine2 = $"Iron {inv[0]} · Copper {inv[1]} · Ember {inv[2]} · Plates {inv[3]} · Charge {inv[4]} · Key {inv[5]}   items {stressCount} · machines {machines.Count} · {(dimension == 0 ? "Rust Flats" : "Ember Hollow")}";
        }
        PanelBox(new Rect(0, 0, W, 15f * u));
        GUI.Label(new Rect(safeL, 0.5f * u, W * 0.62f, 7f * u), hudLine1, mid);
        GUI.Label(new Rect(safeL, 7.5f * u, W * 0.72f, 7f * u), hudLine2, small);
        GUI.Label(new Rect(safeL, 15.5f * u, W * 0.55f, 12f * u),
            $"{QuestTitle[quest]}: {QuestText()}", small);

        var stress = StressRects();
        for (int i = 0; i < stress.Length; i++)
        {
            GUI.backgroundColor = stressCount == StressVals[i] ? Orange : Color.white;
            if (GUI.Button(stress[i], StressLabels[i], btnStyle)) SetStress(StressVals[i]);
        }
        GUI.backgroundColor = Color.white;

        // joystick visual (bottom-left)
        var joyBase = new Vector2(W * 0.13f, H * 0.24f);
        var joyKnob = joyBase;
        if (joyTouchId >= 0) { joyBase = joyOrigin; joyKnob = joyOrigin + joyVec * (H * 0.16f); }
        GUI.color = new Color(1, 1, 1, 0.25f);
        GUI.DrawTexture(new Rect(joyBase.x - 11f * u, H - joyBase.y - 11f * u, 22f * u, 22f * u), texTeal);
        GUI.color = new Color(1, 1, 1, 0.85f);
        GUI.DrawTexture(new Rect(joyKnob.x - 5f * u, H - joyKnob.y - 5f * u, 10f * u, 10f * u), texOrange);
        GUI.color = Color.white;

        // right action cluster
        var buttons = ButtonRects();
        for (int i = 0; i < buttons.Length; i++)
        {
            if (GUI.Button(buttons[i], ActionLabels[i], btnStyle))
            {
                if (i == 0) MineNearest();
                else panel = panel == (Panel)i ? Panel.None : (Panel)i;
                if (i != 2) buildChoice = -1;
            }
        }
        if (buildChoice >= 0)
            GUI.Label(new Rect(W * 0.3f, H * 0.72f, W * 0.4f, 9f * u),
                "Tap a tile to place the " + (buildChoice == 0 ? "Extractor" : "Smelter"), big);

        if (bannerT > 0)
        {
            PanelBox(new Rect(W * 0.22f, H * 0.34f, W * 0.56f, 16f * u));
            GUI.Label(new Rect(W * 0.24f, H * 0.36f, W * 0.52f, 12f * u), banner, big);
        }
        else if (toastT > 0)
        {
            PanelBox(new Rect(W * 0.24f, H - 17f * u, W * 0.44f, 14f * u));
            GUI.Label(new Rect(W * 0.26f, H - 16f * u, W * 0.41f, 12f * u), toast, small);
        }

        foreach (var f in floaters)
        {
            var sp = cam.WorldToScreenPoint(f.pos);
            if (sp.z < 0) continue;
            GUI.color = new Color(f.col.r, f.col.g, f.col.b, 1f - f.t / 1.4f);
            GUI.Label(new Rect(sp.x - 14f * u, H - sp.y - 3f * u, 28f * u, 6f * u), f.text, mid);
        }
        GUI.color = Color.white;

        if (panel != Panel.None) DrawPanel(W, H, u);
    }

    void MineNearest()
    {
        Node best = null; float bd = 999f;
        foreach (var n in nodes)
        {
            float d = Vector3.Distance(n.pos, neo.position);
            if (d < bd) { bd = d; best = n; }
        }
        if (best != null && bd <= 1.45f) { targetNode = best; ShowMarker(best.pos); }
        else ShowToast("No node in range — walk closer with the joystick.");
    }

    void DrawPanel(float W, float H, float u)
    {
        // side sheet, right-centre, fits landscape height
        var r = new Rect(W * 0.34f, 16f * u, W * 0.40f, H - 20f * u);
        PanelBox(r);
        float x = r.x + 3f * u, w = r.width - 6f * u, y = r.y + 2f * u;
        string title = panel == Panel.Craft ? "Craft" : panel == Panel.Build ? "Build"
                     : panel == Panel.Quest ? "Questbook — Spaceship" : "Warp — Dimensions";
        GUI.Label(new Rect(x, y, w - 14f * u, 7f * u), title, mid); y += 8.5f * u;

        bool Row(string label, string sub, bool enabled)
        {
            GUI.enabled = enabled;
            bool hit = GUI.Button(new Rect(x, y, w, 10f * u), label, btnStyle);
            GUI.enabled = true;
            GUI.Label(new Rect(x + 1f * u, y + 10.2f * u, w - 2f * u, 6f * u), sub, small);
            y += 17f * u;
            return hit && enabled;
        }

        if (panel == Panel.Craft)
        {
            if (Row("Iron Plate x1", CostText((Res.IronOre, 2)) + " (Smelter automates this)", CanAfford((Res.IronOre, 2))))
            { Pay((Res.IronOre, 2)); inv[(int)Res.IronPlate]++; platesMade++; ShowToast("+1 Iron Plate"); CheckQuest(); }
            if (Row("Warp Charge x1", CostText((Res.CopperOre, 2), (Res.IronPlate, 1)), CanAfford((Res.CopperOre, 2), (Res.IronPlate, 1))))
            { Pay((Res.CopperOre, 2), (Res.IronPlate, 1)); inv[(int)Res.WarpCharge]++; ShowToast("+1 Warp Charge"); }
            if (Row("Ember Key x1", CostText((Res.IronPlate, 5), (Res.CopperOre, 3)) + " — unlocks Ember Hollow forever",
                    !craftedKey && CanAfford((Res.IronPlate, 5), (Res.CopperOre, 3))))
            {
                Pay((Res.IronPlate, 5), (Res.CopperOre, 3));
                inv[(int)Res.EmberKey]++; craftedKey = true;
                banner = "EMBER KEY CRAFTED!"; bannerT = 2.5f;
                panel = Panel.Warp; CheckQuest();
            }
        }
        else if (panel == Panel.Build)
        {
            if (Row("Extractor", CostText((Res.IronOre, 10)) + " — auto-mines Iron Ore", CanAfford((Res.IronOre, 10))))
            { buildChoice = 0; panel = Panel.None; }
            if (Row("Smelter", CostText((Res.IronOre, 15), (Res.CopperOre, 5)) + " — 2 Ore to 1 Plate", CanAfford((Res.IronOre, 15), (Res.CopperOre, 5))))
            { buildChoice = 1; panel = Panel.None; }
            GUI.Label(new Rect(x, y, w, 10f * u), "Pick a machine, then tap a tile on the cube.", small);
        }
        else if (panel == Panel.Quest)
        {
            for (int i = 0; i < QuestTitle.Length; i++)
            {
                string mark = i < quest ? "[x]" : i == quest ? ">>" : "[ ]";
                GUI.Label(new Rect(x, y, w, 5.5f * u), $"{mark} {QuestTitle[i]}", i == quest ? mid : small);
                y += 5.8f * u;
            }
            y += 1.5f * u;
            string[] names = { "Keel & Hull", "Cargo Hold", "Life Support" };
            for (int i = 0; i < 3; i++)
            {
                var cost = i == 0 ? new[] { (Res.IronPlate, 10), (Res.EmberCrystal, 6) }
                         : i == 1 ? new[] { (Res.IronPlate, 15), (Res.CopperOre, 8) }
                                  : new[] { (Res.IronPlate, 10), (Res.EmberCrystal, 6) };
                GUI.enabled = !shipPart[i] && CanAfford(cost);
                bool hit = GUI.Button(new Rect(x, y, w, 8.5f * u),
                    shipPart[i] ? names[i] + " installed" : "Install " + names[i] + " — " + CostText(cost), btnStyle);
                GUI.enabled = true;
                y += 10f * u;
                if (hit) InstallPart(i);
            }
        }
        else if (panel == Panel.Warp)
        {
            if (Row("Rust Flats" + (dimension == 0 ? " (you are here)" : " — return FREE"),
                    "Iron Ore + Copper Ore. Home cube.", dimension != 0))
                WarpTo(0);
            string emberSub = emberUnlocked
                ? "Ember Crystals. Warp costs 1 Warp Charge (have " + inv[(int)Res.WarpCharge] + "). Return is free."
                : "Locked — needs Ember Key (Craft: 5 Iron Plates + 3 Copper Ore). Have key: " + inv[(int)Res.EmberKey];
            if (Row("Ember Hollow" + (dimension == 1 ? " (you are here)" : ""), emberSub, dimension != 1))
                WarpTo(1);
            Row("Glass Dunes", "Locked — Glass Key, coming in the full game.", false);
        }

        if (GUI.Button(new Rect(r.x + r.width - 13f * u, r.y + 1.5f * u, 11f * u, 9f * u), "X", btnStyle))
            panel = Panel.None;
    }
}
