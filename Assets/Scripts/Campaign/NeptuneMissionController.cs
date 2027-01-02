using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NeptuneMissionController : MonoBehaviour
{
    // Reserved as Tactical Space in TagManager.
    public const int TacticalLayer = 8;

    private PlayerShipController player;
    private QueenSpawner queenSpawner;
    private VoyagerRecoveryObjective recoveryObjective;
    private CameraZoom cameraZoom;
    private Camera sceneCamera;
    private GameClock gameClock;

    private GameObject unitsRoot;
    private Transform queenTransform;
    private Transform debrisFieldTransform;
    private Transform[] debrisClusters;
    private SpriteRenderer queenRenderer;
    private Sprite playerSprite;
    private Texture2D playerTexture;
    private Sprite enemySprite;
    private Texture2D enemyTexture;
    private Sprite enemyDetailSprite;
    private Texture2D enemyDetailTexture;
    private Sprite queenSprite;
    private Texture2D queenTexture;
    private bool queenTextureOwned;
    private Sprite wreckSprite;
    private Texture2D wreckTexture;
    private Sprite capsuleSprite;
    private Texture2D capsuleTexture;

    private bool missionStarted;
    private bool encounterLive;
    private bool queenRevealStarted;
    private bool hostileContactReported;
    private float hostileContactUntil;
    private bool clockWasPaused;
    private int mapCameraMask;
    private Vector3 mapAnchor;
    private StarfieldLayer[] starfields;
    private int[] starfieldLayers;
    private bool tacticalViewActive;
    private readonly List<Behaviour> mapUpdates = new List<Behaviour>();
    private int selectedQuadrant;
    private float arenaHeight;
    private float tacticalCameraSize;
    private float queenBaseScale;
    private string cinematicMessage;
    private StoryIntroController.MissionTuning missionTuning;

    private OrbitalBody neptune;
    private Transform planetView;
    private Light sun, localSun;
    private SpriteRenderer[] sectorSprites;
    private float previousOpacity = -1;
    private int sunMask;

    public void Prepare(OrbitalBody body, int quadrant, Vector3 quadrantCenter, CameraZoom zoom,
        StoryIntroController.MissionTuning tuning)
    {
        if (unitsRoot != null || body == null ||
            !string.Equals(body.gameObject.name, "Neptune", System.StringComparison.OrdinalIgnoreCase))
            return;

        neptune = body;
        missionTuning = tuning ?? new StoryIntroController.MissionTuning();
        cameraZoom = zoom;
        sceneCamera = Camera.main;
        mapAnchor = quadrantCenter;
        mapAnchor.z = -0.35f;
        if (sceneCamera != null)
        {
            mapCameraMask = sceneCamera.cullingMask;
            sceneCamera.cullingMask = mapCameraMask & ~(1 << TacticalLayer);
        }
        gameClock = FindObjectOfType<GameClock>();
        selectedQuadrant = quadrant;
        unitsRoot = new GameObject("NeptuneSectorEncounter");
        unitsRoot.layer = TacticalLayer;

        float planetDiameter = Mathf.Max(1f, body.transform.localScale.x);
        float cameraViewSize = Mathf.Max(80f, planetDiameter * 0.04f);
        tacticalCameraSize = cameraViewSize;
        arenaHeight = cameraViewSize * 2f;

        // The tactical encounter has its own local origin. The map position is
        // retained only for the transition and the direction toward Earth.
        Vector3 playerPosition = new Vector3(0f, 0f, -0.35f);
        Vector2 earthDirection = (-(Vector2)mapAnchor).normalized;
        OrbitalBody[] bodies = FindObjectsOfType<OrbitalBody>();
        foreach (OrbitalBody candidate in bodies)
        {
            if (!string.Equals(candidate.gameObject.name, "Earth", System.StringComparison.OrdinalIgnoreCase))
                continue;
            earthDirection = ((Vector2)candidate.transform.position - (Vector2)mapAnchor).normalized;
            break;
        }
        if (earthDirection.sqrMagnitude < 0.001f) earthDirection = Vector2.left;

        Vector2 outwardDirection = -earthDirection;
        Vector2 sideDirection = new Vector2(-outwardDirection.y, outwardDirection.x);
        Vector3 queenPosition = playerPosition + (Vector3)(outwardDirection * arenaHeight * 4.2f + sideDirection * arenaHeight * 0.16f);
        queenPosition.z = playerPosition.z;
        Vector3 debrisFieldPosition = playerPosition + (Vector3)(outwardDirection * arenaHeight * 1.9f + sideDirection * arenaHeight * 0.06f);
        debrisFieldPosition.z = playerPosition.z - 0.05f;
        float[] debrisOffsets = { -1f, 0f, 1.15f };
        float[] debrisSideOffsets = { -0.12f, 0.18f, -0.05f };
        Vector3[] debrisPositions = new Vector3[debrisOffsets.Length];
        for (int i = 0; i < debrisPositions.Length; i++)
        {
            debrisPositions[i] = debrisFieldPosition + (Vector3)(outwardDirection * arenaHeight * debrisOffsets[i] +
                sideDirection * arenaHeight * debrisSideOffsets[i]);
            debrisPositions[i].z = debrisFieldPosition.z - i * 0.006f;
        }

        CreatePlayer(playerPosition, queenPosition);
        debrisClusters = CreateVoyagerWreck(debrisFieldPosition, debrisPositions, arenaHeight);
        CreateQueen(queenPosition, playerPosition, arenaHeight);
        CreateRecoveryObjective(earthDirection);
        SetLayerRecursively(unitsRoot.transform, TacticalLayer);

        sectorSprites = unitsRoot.GetComponentsInChildren<SpriteRenderer>();
        cameraZoom.ReturnToPlanet += ReturnToMap;
        // The simulation stays near zero. Only copy the render components, never
        // OrbitalBody or its clock. Keep the solar light vector in local space.
        planetView = new GameObject("Neptune | local view", typeof(MeshFilter), typeof(MeshRenderer)).transform;
        planetView.SetParent(unitsRoot.transform, false);
        planetView.gameObject.layer = TacticalLayer;
        planetView.localScale = body.transform.localScale;
        planetView.GetComponent<MeshFilter>().sharedMesh = body.GetComponent<MeshFilter>().sharedMesh;
        planetView.GetComponent<MeshRenderer>().sharedMaterial = body.GetComponent<MeshRenderer>().sharedMaterial;
        if (body.orbitCenter != null && body.orbitCenter.TryGetComponent(out sun))
        {
            sunMask = sun.cullingMask;
            localSun = new GameObject("Sector sunlight").AddComponent<Light>();
            localSun.transform.SetParent(unitsRoot.transform, false);
            localSun.type = sun.type;
            localSun.color = sun.color;
            localSun.range = sun.range;
            localSun.intensity = sun.intensity;
            localSun.cullingMask = 1 << TacticalLayer;
            localSun.enabled = false;
        }
        CacheMapUpdates<OrbitalBody>();
        CacheMapUpdates<SunRays>();
        CacheMapUpdates<StarGlow>();
        recoveryObjective.RingOpacity = 0;
        starfields = FindObjectsByType<StarfieldLayer>();
        starfieldLayers = new int[starfields.Length];
        for (int i = 0; i < starfields.Length; i++) starfieldLayers[i] = starfields[i].gameObject.layer;
    }

    public void Enter()
    {
        if (tacticalViewActive || !cameraZoom || cameraZoom.IsTransitioning || player == null) return;
        if (!missionStarted && gameClock != null)
        {
            clockWasPaused = gameClock.isPaused;
            gameClock.SetPaused(true);
        }
        missionStarted = true;
        mapAnchor = cameraZoom.GetQuadrantTargetPoint(neptune, selectedQuadrant);
        Vector2 radial = ((Vector2)(mapAnchor - neptune.transform.position)).normalized;
        float radius = neptune.transform.localScale.x * .5f;
        planetView.position = (Vector3)(-radial * (radius + tacticalCameraSize * cameraZoom.limbOffset)) + Vector3.forward * 2;
        planetView.rotation = neptune.transform.rotation;
        if (localSun != null)
        {
            sun.cullingMask = sunMask & ~(1 << TacticalLayer);
            localSun.transform.position = sun.transform.position - neptune.transform.position + planetView.position;
            localSun.enabled = true;
        }
        for (int i = 0; i < starfields.Length; i++)
            starfields[i].gameObject.layer = TacticalLayer;
        if (sceneCamera != null) sceneCamera.cullingMask = 1 << TacticalLayer;
        foreach (Behaviour component in mapUpdates)
            if (component != null) component.enabled = false;
        tacticalViewActive = true;
        cameraZoom.EnterSector(planetView.position, player.transform, tacticalCameraSize, BeginEncounter);
    }

    void BeginEncounter()
    {
        if (player == null) return;
        cameraZoom.SetFollowTarget(player.transform);
        if (encounterLive) return;
        player.SetControlsEnabled(true);
        if (recoveryObjective != null) recoveryObjective.SetInteractionsEnabled(false);
        encounterLive = true;
    }

    void ReturnToMap()
    {
        RestoreMap();
        cameraZoom.LeaveSector();
    }

    void RestoreMap()
    {
        tacticalViewActive = false;
        foreach (Behaviour component in mapUpdates)
            if (component != null) component.enabled = true;
        if (localSun != null) localSun.enabled = false;
        if (sun != null) sun.cullingMask = sunMask;
        for (int i = 0; i < starfields.Length; i++)
            if (starfields[i] != null) starfields[i].gameObject.layer = starfieldLayers[i];
        if (sceneCamera != null) sceneCamera.cullingMask = mapCameraMask & ~(1 << TacticalLayer);
    }

    void LateUpdate()
    {
        if (!tacticalViewActive) return;
        float alpha = cameraZoom.TacticalAlpha;
        if (alpha != previousOpacity)
        {
            previousOpacity = alpha;
            recoveryObjective.RingOpacity = alpha;
            foreach (SpriteRenderer sprite in sectorSprites)
            {
                if (!sprite || sprite == queenRenderer) continue;
                Color tint = sprite.color;
                tint.a = alpha;
                sprite.color = tint;
            }
        }
        UpdateQueenVisibility();
    }

    static void SetLayerRecursively(Transform root, int layer)
    {
        root.gameObject.layer = layer;
        for (int i = 0; i < root.childCount; i++)
            SetLayerRecursively(root.GetChild(i), layer);
    }

    void CacheMapUpdates<T>() where T : Behaviour
    {
        // The paused map is outside the tactical camera. Avoid rebuilding
        // orbital lines and solar meshes while playing the encounter.
        foreach (T component in FindObjectsByType<T>())
        {
            if (!component.enabled) continue;
            mapUpdates.Add(component);
        }
    }

    void Update()
    {
        if (!missionStarted || !tacticalViewActive) return;

        if (player == null) return;
        if (player.HasTakenDamage && !hostileContactReported)
        {
            hostileContactReported = true;
            hostileContactUntil = Time.unscaledTime + 4.5f;
        }
        if (player.HasTakenDamage || !encounterLive) return;
        if (!cameraZoom.IsTransitioning && !queenRevealStarted && recoveryObjective != null &&
            recoveryObjective.IsNearCaptureZone(arenaHeight * 0.18f))
            StartCoroutine(RevealQueenSequence());
    }

    void UpdateQueenVisibility()
    {
        if (sceneCamera == null || queenRenderer == null) return;

        float projectedPixels = queenBaseScale * sceneCamera.pixelHeight /
            (2f * Mathf.Max(0.01f, sceneCamera.orthographicSize));
        float alpha = Mathf.InverseLerp(0.45f, 1.4f, projectedPixels) * cameraZoom.TacticalAlpha;
        queenRenderer.enabled = alpha > 0.001f;
        Color queenColor = queenRenderer.color;
        queenColor.a = alpha;
        queenRenderer.color = queenColor;

    }

    IEnumerator RevealQueenSequence()
    {
        queenRevealStarted = true;
        player.SetControlsEnabled(false);
        player.SetDamageEnabled(false);
        if (recoveryObjective != null) recoveryObjective.SetInteractionsEnabled(false);
        cinematicMessage = "DESTROÇOS DA VOYAGER IDENTIFICADOS // MANTENHA-SE EM UMA DAS ZONAS DE CAPTURA";
        yield return new WaitForSecondsRealtime(2.8f);
        cinematicMessage = string.Empty;

        if (queenSpawner != null) queenSpawner.BeginProduction();
        if (cameraZoom != null && queenTransform != null)
        {
            cameraZoom.SetFollowTarget(null);
            float queenViewSize = Mathf.Max(tacticalCameraSize * 1.08f, queenBaseScale * 0.42f);
            cameraZoom.TransitionToWorldPoint(queenTransform.position, queenViewSize, 3.4f);
            yield return new WaitForSecondsRealtime(3.6f);
            yield return new WaitForSecondsRealtime(3.2f);
            cameraZoom.TransitionToWorldPoint(player.transform.position, tacticalCameraSize, 2.6f);
            yield return new WaitForSecondsRealtime(2.8f);
            cameraZoom.SetFollowTarget(player.transform);
        }

        player.SetDamageEnabled(true);
        player.SetControlsEnabled(true);
        if (recoveryObjective != null) recoveryObjective.SetInteractionsEnabled(true);
    }

    void CreatePlayer(Vector3 position, Vector3 queenPosition)
    {
        GameObject shipObject = new GameObject("PlayerScout");
        shipObject.transform.SetParent(unitsRoot.transform, true);
        shipObject.transform.position = position;

        GameObject visual = new GameObject("PlayerShipVisual");
        visual.transform.SetParent(shipObject.transform, false);
        SpriteRenderer renderer = visual.AddComponent<SpriteRenderer>();
        renderer.sprite = Resources.Load<Sprite>("FormicReference/PlayerShip/PlayerShip_0");
        if (renderer.sprite == null) renderer.sprite = CreatePlayerSprite();
        renderer.color = Color.white;
        renderer.sortingOrder = 40;

        player = shipObject.AddComponent<PlayerShipController>();
        player.Initialize(arenaHeight, missionTuning.playerDiameterArenaFraction);
        player.SetControlsEnabled(false);
        Vector2 initialDirection = (Vector2)(queenPosition - position);
        if (initialDirection.sqrMagnitude > 0.001f)
            shipObject.transform.up = initialDirection.normalized;
    }

    void CreateQueen(Vector3 position, Vector3 playerPosition, float localArenaHeight)
    {
        GameObject queenObject = new GameObject("QueenShip");
        queenObject.transform.SetParent(unitsRoot.transform, true);
        queenObject.transform.position = position;
        queenTransform = queenObject.transform;
        queenBaseScale = localArenaHeight * missionTuning.queenDiameterArenaFraction *
            missionTuning.queenVisualScaleMultiplier;
        queenObject.transform.localScale = Vector3.one * queenBaseScale;
        queenObject.transform.up = ((Vector2)playerPosition - (Vector2)position).normalized;

        queenRenderer = queenObject.AddComponent<SpriteRenderer>();
        queenRenderer.sprite = CreateQueenSprite();
        queenRenderer.color = Color.white;
        queenRenderer.sortingOrder = 42;

        queenSpawner = queenObject.AddComponent<QueenSpawner>();
        queenSpawner.Configure(unitsRoot.transform, player, queenObject.transform,
            CreateDetailedEnemySprite(), CreateEnemySprite(), sceneCamera, localArenaHeight,
            missionTuning.workerCollisionDiameterArenaFraction,
            missionTuning.workerVisualScaleMultiplier,
            missionTuning.workerMaxSpeedArenaHeightsPerSecond,
            missionTuning.workerDetailedSpriteMinPixels,
            missionTuning.workerDotDiameterPixels);
    }

    Transform[] CreateVoyagerWreck(Vector3 fieldPosition, Vector3[] positions, float localArenaHeight)
    {
        GameObject field = new GameObject("VoyagerDebrisField");
        field.transform.SetParent(unitsRoot.transform, true);
        field.transform.position = fieldPosition;
        debrisFieldTransform = field.transform;

        Transform[] clusters = new Transform[positions.Length];
        float[] sizeFactors = { 0.74f, 1f, 1.18f };
        for (int i = 0; i < positions.Length; i++)
        {
            GameObject cluster = new GameObject("VoyagerDebrisCluster_" + (i + 1).ToString("00"));
            cluster.transform.SetParent(field.transform, true);
            cluster.transform.position = positions[i];
            cluster.transform.localScale = Vector3.one * localArenaHeight * 0.024f * sizeFactors[i % sizeFactors.Length];
            clusters[i] = cluster.transform;

            SpriteRenderer fragments = cluster.AddComponent<SpriteRenderer>();
            fragments.sprite = CreateWreckSprite();
            fragments.color = new Color32(166, 206, 210, 255);
            fragments.sortingOrder = 37;

            CreateDebrisFragment(cluster.transform, new Vector3(-0.62f, -0.34f, -0.01f), 0.34f, i);
            CreateDebrisFragment(cluster.transform, new Vector3(0.58f, 0.42f, -0.02f), 0.28f, i + 1);

            if (i == 1)
            {
                GameObject beacon = new GameObject("BlackBoxBeacon");
                beacon.transform.SetParent(cluster.transform, false);
                beacon.transform.localPosition = new Vector3(0.16f, -0.10f, -0.04f);
                beacon.transform.localScale = Vector3.one * 0.13f;
                SpriteRenderer beaconRenderer = beacon.AddComponent<SpriteRenderer>();
                beaconRenderer.sprite = CreateEnemySprite();
                beaconRenderer.color = GameUITheme.Accent;
                beaconRenderer.sortingOrder = 38;
            }
        }

        return clusters;
    }

    void CreateDebrisFragment(Transform parent, Vector3 localPosition, float localScale, int variant)
    {
        GameObject fragment = new GameObject("VoyagerFragment_" + variant.ToString("00"));
        fragment.transform.SetParent(parent, false);
        fragment.transform.localPosition = localPosition;
        fragment.transform.localScale = Vector3.one * localScale;
        fragment.transform.localRotation = Quaternion.Euler(0f, 0f, variant * 47f);
        SpriteRenderer renderer = fragment.AddComponent<SpriteRenderer>();
        renderer.sprite = CreateWreckSprite();
        renderer.color = new Color32(126, 173, 181, 220);
        renderer.sortingOrder = 36;
    }

    Sprite CreateDetailedEnemySprite()
    {
        if (enemyDetailSprite != null) return enemyDetailSprite;

        enemyDetailTexture = Resources.Load<Texture2D>("FormicReference/EnemyWorker");
        if (enemyDetailTexture == null) return CreateEnemySprite();

        enemyDetailTexture.filterMode = FilterMode.Point;
        enemyDetailSprite = Sprite.Create(enemyDetailTexture,
            new Rect(0f, 0f, enemyDetailTexture.width, enemyDetailTexture.height),
            new Vector2(0.5f, 0.5f), enemyDetailTexture.width);
        enemyDetailSprite.name = "FormicEnemyWorkerShared";
        return enemyDetailSprite;
    }

    void CreateRecoveryObjective(Vector2 earthDirection)
    {
        GameObject objectiveObject = new GameObject("VoyagerRecoveryObjective");
        objectiveObject.transform.SetParent(unitsRoot.transform, false);
        recoveryObjective = objectiveObject.AddComponent<VoyagerRecoveryObjective>();
        float[] radiusMultipliers = { 0.3f, 0.48f, 0.72f };
        recoveryObjective.Configure(player, debrisFieldTransform, debrisClusters, radiusMultipliers,
            unitsRoot.transform, CreateCapsuleSprite(), arenaHeight, earthDirection);
    }

    Sprite CreatePlayerSprite()
    {
        if (playerSprite != null) return playerSprite;

        const int size = 32;
        playerTexture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        playerTexture.name = "StoryPlayerScoutTriangle";
        playerTexture.filterMode = FilterMode.Bilinear;
        playerTexture.wrapMode = TextureWrapMode.Clamp;
        float center = (size - 1) * 0.5f;
        for (int y = 0; y < size; y++)
        {
            float normalizedHeight = Mathf.InverseLerp(3f, size - 3f, y);
            float halfWidth = Mathf.Lerp(size * 0.40f, 1f, normalizedHeight);
            for (int x = 0; x < size; x++)
            {
                bool insideTriangle = y >= 3 && y <= size - 3 && Mathf.Abs(x - center) <= halfWidth;
                playerTexture.SetPixel(x, y, insideTriangle ? Color.white : Color.clear);
            }
        }
        playerTexture.Apply();
        playerSprite = Sprite.Create(playerTexture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
        return playerSprite;
    }

    Sprite CreateEnemySprite()
    {
        if (enemySprite != null) return enemySprite;

        const int size = 32;
        enemyTexture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        enemyTexture.name = "StoryHostileDot";
        enemyTexture.filterMode = FilterMode.Bilinear;
        enemyTexture.wrapMode = TextureWrapMode.Clamp;
        Vector2 center = new Vector2((size - 1) * 0.5f, (size - 1) * 0.5f);
        float radius = size * 0.42f;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float distance = Vector2.Distance(new Vector2(x, y), center);
                float edgeAlpha = Mathf.Clamp01(radius + 0.75f - distance);
                enemyTexture.SetPixel(x, y, new Color(1f, 1f, 1f, edgeAlpha));
            }
        }
        enemyTexture.Apply();
        enemySprite = Sprite.Create(enemyTexture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
        return enemySprite;
    }

    Sprite CreateQueenSprite()
    {
        if (queenSprite != null) return queenSprite;

        queenTexture = Resources.Load<Texture2D>("FormicReference/QueenFormic");
        if (queenTexture != null)
        {
            queenTexture.filterMode = FilterMode.Bilinear;
            queenSprite = Sprite.Create(queenTexture,
                new Rect(0f, 0f, queenTexture.width, queenTexture.height),
                new Vector2(0.5f, 0.5f), queenTexture.height);
            queenSprite.name = "FormicQueenShared";
            return queenSprite;
        }

        const int size = 64;
        queenTexture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        queenTextureOwned = true;
        queenTexture.name = "QueenShipSilhouette";
        queenTexture.filterMode = FilterMode.Bilinear;
        queenTexture.wrapMode = TextureWrapMode.Clamp;
        Vector2[] hull = { new Vector2(32, 61), new Vector2(23, 30), new Vector2(29, 35), new Vector2(32, 19), new Vector2(35, 35), new Vector2(41, 30) };
        Vector2[] leftWing = { new Vector2(26, 39), new Vector2(5, 53), new Vector2(17, 27) };
        Vector2[] rightWing = { new Vector2(38, 39), new Vector2(59, 53), new Vector2(47, 27) };
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                Vector2 point = new Vector2(x, y);
                bool filled = InsidePolygon(point, hull) || InsidePolygon(point, leftWing) || InsidePolygon(point, rightWing);
                if (filled && (x + y) % 3 != 0)
                    queenTexture.SetPixel(x, y, Color.white);
                else
                    queenTexture.SetPixel(x, y, Color.clear);
            }
        }
        queenTexture.Apply();
        queenSprite = Sprite.Create(queenTexture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
        return queenSprite;
    }

    Sprite CreateWreckSprite()
    {
        if (wreckSprite != null) return wreckSprite;

        const int size = 48;
        wreckTexture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        wreckTexture.name = "VoyagerWreckFragments";
        wreckTexture.filterMode = FilterMode.Bilinear;
        wreckTexture.wrapMode = TextureWrapMode.Clamp;
        Vector2[] core = { new Vector2(24, 44), new Vector2(18, 27), new Vector2(26, 30), new Vector2(31, 20), new Vector2(31, 34) };
        Vector2[] shardA = { new Vector2(16, 29), new Vector2(4, 39), new Vector2(12, 20) };
        Vector2[] shardB = { new Vector2(30, 19), new Vector2(42, 9), new Vector2(37, 25) };
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                Vector2 point = new Vector2(x, y);
                bool filled = InsidePolygon(point, core) || InsidePolygon(point, shardA) || InsidePolygon(point, shardB);
                wreckTexture.SetPixel(x, y, filled ? Color.white : Color.clear);
            }
        }
        wreckTexture.Apply();
        wreckSprite = Sprite.Create(wreckTexture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
        return wreckSprite;
    }

    Sprite CreateCapsuleSprite()
    {
        if (capsuleSprite != null) return capsuleSprite;

        const int size = 32;
        capsuleTexture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        capsuleTexture.name = "VoyagerDataCapsule";
        capsuleTexture.filterMode = FilterMode.Bilinear;
        capsuleTexture.wrapMode = TextureWrapMode.Clamp;
        Vector2[] capsuleShape = { new Vector2(16, 29), new Vector2(24, 16), new Vector2(16, 3), new Vector2(8, 16) };
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
                capsuleTexture.SetPixel(x, y, InsidePolygon(new Vector2(x, y), capsuleShape) ? Color.white : Color.clear);
        capsuleTexture.Apply();
        capsuleSprite = Sprite.Create(capsuleTexture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
        return capsuleSprite;
    }

    bool InsidePolygon(Vector2 point, Vector2[] vertices)
    {
        bool inside = false;
        for (int i = 0, j = vertices.Length - 1; i < vertices.Length; j = i++)
        {
            bool crosses = (vertices[i].y > point.y) != (vertices[j].y > point.y) &&
                point.x < (vertices[j].x - vertices[i].x) * (point.y - vertices[i].y) /
                (vertices[j].y - vertices[i].y + 0.0001f) + vertices[i].x;
            if (crosses) inside = !inside;
        }
        return inside;
    }

    void OnGUI()
    {
        if (!tacticalViewActive || player == null || cameraZoom.HudAlpha <= 0) return;
        Color previous = GUI.color;
        GUI.color = new Color(1,1,1,cameraZoom.HudAlpha);

        const float panelWidth = 500f;
        const float panelHeight = 236f;
        Rect panel = new Rect(22f, 22f, panelWidth, panelHeight);
        GameUITheme.DrawPanel(panel);

        GUI.Label(new Rect(panel.x + 14f, panel.y + 8f, panelWidth - 28f, 20f),
            "V2 // NETUNO      SETOR " + (selectedQuadrant + 1).ToString("00"), GameUITheme.HeadingStyle);
        GUI.Label(new Rect(panel.x + 14f, panel.y + 31f, panelWidth - 28f, 20f),
            "RECUPERAÇÃO VOYAGER  /  NAVE-RAINHA ATIVA", GameUITheme.MutedStyle);

        int activeEnemies = queenSpawner != null ? queenSpawner.ActiveEnemyCount : 0;
        string status = BuildStatusText();
        GUI.Label(new Rect(panel.x + 14f, panel.y + 54f, panelWidth - 28f, 24f), status, GameUITheme.BodyStyle);

        float primaryPercent = recoveryObjective != null ? recoveryObjective.MainDataProgress : 0f;
        GUI.Label(new Rect(panel.x + 14f, panel.y + 81f, panelWidth - 28f, 18f),
            "DADOS DA CAIXA-PRETA   " + Mathf.RoundToInt(primaryPercent * 100f).ToString("00") + "%",
            GameUITheme.MutedStyle);
        GameUITheme.DrawProgressBar(new Rect(panel.x + 14f, panel.y + 101f, panelWidth - 28f, 7f), primaryPercent, GameUITheme.Accent);

        float capsulePercent = recoveryObjective != null ? recoveryObjective.CapsuleAssemblyProgress : 0f;
        GUI.Label(new Rect(panel.x + 14f, panel.y + 115f, panelWidth - 28f, 18f),
            "MONTAGEM DA CÁPSULA   " + Mathf.RoundToInt(capsulePercent * 100f).ToString("00") + "%",
            GameUITheme.MutedStyle);
        GameUITheme.DrawProgressBar(new Rect(panel.x + 14f, panel.y + 135f, panelWidth - 28f, 7f), capsulePercent, GameUITheme.Blue);

        GUI.Label(new Rect(panel.x + 14f, panel.y + 151f, panelWidth - 28f, 19f),
            "NAVE  " + player.currentHealth.ToString("00") + "%       ENXAME  " + activeEnemies.ToString("00") + " / " +
            (queenSpawner != null ? queenSpawner.ActiveLimitCount : 21).ToString("00"),
            GameUITheme.BodyStyle);
        GUI.Label(new Rect(panel.x + 14f, panel.y + 176f, panelWidth - 28f, 48f),
            BuildControlText(), GameUITheme.MutedStyle);

        DrawMovementKeyIndicators();

        if (!string.IsNullOrEmpty(cinematicMessage))
        {
            Rect messagePanel = new Rect(22f, Screen.height - 104f, Mathf.Min(720f, Screen.width - 44f), 66f);
            GameUITheme.DrawPanel(messagePanel);
            GUI.Label(new Rect(messagePanel.x + 14f, messagePanel.y + 12f,
                messagePanel.width - 28f, messagePanel.height - 20f), cinematicMessage, GameUITheme.BodyStyle);
        }
        GUI.color = previous;
    }

    void DrawMovementKeyIndicators()
    {
        const float keySize = 30f;
        const float gap = 5f;
        float panelWidth = keySize * 3f + gap * 4f + 16f;
        float panelHeight = keySize * 2f + gap * 3f + 43f;
        Rect panel = new Rect(Screen.width - panelWidth - 22f,
            Screen.height - panelHeight - 22f, panelWidth, panelHeight);
        GameUITheme.DrawPanel(panel);
        GUI.Label(new Rect(panel.x + 10f, panel.y + 6f, panel.width - 20f, 18f),
            "MOVIMENTO  //  SETAS", GameUITheme.MutedStyle);

        float topY = panel.y + 28f;
        float leftX = panel.x + (panel.width - keySize) * 0.5f;
        DrawMovementKey(new Rect(leftX, topY, keySize, keySize), "↑",
            Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.W));
        float lowerY = topY + keySize + gap;
        DrawMovementKey(new Rect(leftX - keySize - gap, lowerY, keySize, keySize), "←",
            Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A));
        DrawMovementKey(new Rect(leftX, lowerY, keySize, keySize), "↓",
            Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.S));
        DrawMovementKey(new Rect(leftX + keySize + gap, lowerY, keySize, keySize), "→",
            Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D));
    }

    void DrawMovementKey(Rect rect, string symbol, bool pressed)
    {
        Color tint = GUI.color;
        GUI.color = tint * (pressed ? GameUITheme.Accent : GameUITheme.Panel);
        GUI.DrawTexture(rect, Texture2D.whiteTexture);
        GUI.color = tint;
        GUI.Label(rect, symbol, pressed ? GameUITheme.HeadingStyle : GameUITheme.MutedStyle);
    }

    string BuildStatusText()
    {
        if (!player.IsOperational) return "NAVE INOPERANTE // SINAL PERDIDO";
        if (recoveryObjective == null) return "ABRINDO CANAL DE TELEMETRIA";
        if (recoveryObjective.EscapeComplete) return "RETIRADA CONCLUÍDA // CÁPSULA RUMO À TERRA";
        if (!encounterLive) return "APROXIMAÇÃO TÁTICA // AGUARDE";
        if (hostileContactReported && Time.unscaledTime < hostileContactUntil)
            return "CONTATO HOSTIL CONFIRMADO // NAVE SOB ATAQUE";
        if (!recoveryObjective.MainDataRecovered)
            return recoveryObjective.IsInCaptureRange
                ? "CAIXA-PRETA DA VOYAGER // LEITURA EM ANDAMENTO"
                : "APROXIME-SE DA ZONA DE LEITURA DA VOYAGER";
        if (!recoveryObjective.CapsuleReady) return "DADOS RECUPERADOS // MANTENHA-SE NA ZONA PARA MONTAR A CÁPSULA";
        if (!recoveryObjective.CapsuleLaunched) return "CÁPSULA PRONTA // E ENVIA OS DADOS PARA A TERRA";
        if (recoveryObjective.RetreatRequested) return "RETIRADA INICIADA // AFASTE-SE DO SINAL";
        return recoveryObjective.CapsuleArrived
            ? "CÁPSULA LANÇADA // R INICIA A RETIRADA"
            : "CÁPSULA EM TRÂNSITO PARA A TERRA // R INICIA A RETIRADA";
    }

    string BuildControlText()
    {
        if (recoveryObjective == null || !recoveryObjective.MainDataRecovered)
            return "↑ acelerar   ←/→ girar   ↓ frear\nPermaneça em uma das zonas marcadas para baixar os dados.";
        if (!recoveryObjective.CapsuleReady)
            return "↑ acelerar   ←/→ girar   ↓ frear\nMantenha-se em uma zona até a cápsula ficar pronta.";
        if (recoveryObjective.EscapeComplete)
            return "A cápsula segue na direção da Terra. O enxame permanece ativo em Netuno.";
        if (!recoveryObjective.CapsuleLaunched)
            return "E lança a cápsula com os dados na direção da Terra.";
        if (recoveryObjective.RetreatRequested)
            return "Continue acelerando para fora do raio de combate para concluir a retirada.";
        return "R inicia a retirada após o lançamento. A cápsula já segue rumo à Terra.";
    }

    void OnDestroy()
    {
        if (cameraZoom != null) cameraZoom.ReturnToPlanet -= ReturnToMap;
        if (tacticalViewActive)
        {
            RestoreMap();
            if (cameraZoom != null && neptune != null) cameraZoom.LeaveSector();
        }
        if (unitsRoot != null && sceneCamera != null) sceneCamera.cullingMask = mapCameraMask;
        if (missionStarted && gameClock != null) gameClock.SetPaused(clockWasPaused);
        if (unitsRoot != null) Destroy(unitsRoot);
        DestroySpriteAndTexture(playerSprite, playerTexture);
        DestroySpriteAndTexture(enemyDetailSprite, null);
        DestroySpriteAndTexture(enemySprite, enemyTexture);
        DestroySpriteAndTexture(queenSprite, queenTextureOwned ? queenTexture : null);
        DestroySpriteAndTexture(wreckSprite, wreckTexture);
        DestroySpriteAndTexture(capsuleSprite, capsuleTexture);
    }

    void DestroySpriteAndTexture(Sprite sprite, Texture2D texture)
    {
        if (sprite != null) Destroy(sprite);
        if (texture != null) Destroy(texture);
    }
}
