using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StoryIntroController : MonoBehaviour
{
    private static readonly float[] DebrisPipTangentOffsets = { -0.012f, 0f, 0.012f };
    private static readonly DateTime[] VoyagerEventDates =
    {
        new DateTime(1977, 8, 20),
        new DateTime(1979, 7, 9),
        new DateTime(1981, 8, 26),
        new DateTime(1986, 1, 24),
        new DateTime(1989, 8, 25)
    };

    [Header("Duração provisória do prólogo")]
    [Tooltip("Duração, em segundos, da viagem animada da Voyager.")]
    [Min(5f)]
    public float voyageTravelDuration = 20f;
    [Tooltip("Duração, em segundos, da aproximação da câmera a Netuno depois do cartão de perda de sinal.")]
    [Min(1f)]
    public float cameraTravelDuration = 8f;

    [Header("Ajustes da missão // escalas editáveis no Inspector")]
    public MissionTuning missionTuning = new MissionTuning();

    [System.Serializable]
    public class MissionTuning
    {
        [Tooltip("Tamanho visual do jogador: altura da arena multiplicada por este valor.")]
        [Min(0.001f)] public float playerDiameterArenaFraction = 0.018f;
        [Tooltip("Hitbox de contato do inimigo: altura da arena multiplicada por este valor. Também serve como base visual.")]
        [Min(0.001f)] public float workerCollisionDiameterArenaFraction = 0.008f;
        [Tooltip("Tamanho do sprite inimigo multiplicado pela hitbox. Não altera o tamanho da hitbox.")]
        [Min(0.1f)] public float workerVisualScaleMultiplier = 2f;
        [Tooltip("Base de tamanho da rainha: altura da arena multiplicada por este valor.")]
        [Min(0.001f)] public float queenDiameterArenaFraction = 0.072f;
        [Tooltip("Multiplicador final do sprite da rainha. Tamanho final = altura da arena × base × multiplicador.")]
        [Min(0.1f)] public float queenVisualScaleMultiplier = 4f;
        [Tooltip("Velocidade máxima do inimigo, como fração da altura da arena por segundo.")]
        [Min(0.01f)] public float workerMaxSpeedArenaHeightsPerSecond = 0.36f;
        [Tooltip("Abaixo deste tamanho projetado na tela, o sprite detalhado vira um ponto. Medido em pixels.")]
        [Min(1f)] public float workerDetailedSpriteMinPixels = 18f;
        [Tooltip("Diâmetro fixo, em pixels da tela, dos inimigos no modo ponto.")]
        [Min(1f)] public float workerDotDiameterPixels = 4f;
    }

    private CameraZoom cameraZoom;
    private Camera sceneCamera;
    private GameClock gameClock;
    private bool clockWasPaused;
    private bool cameraWasEnabled;
    private Canvas overlayCanvas;
    private TextMeshProUGUI headingText;
    private TextMeshProUGUI bodyText;
    private TextMeshProUGUI signalLabel;
    private RawImage corruptedSignalImage;
    private GameObject signalFrame;
    private Coroutine briefingRoutine;
    private Material voyagerTrailMaterial;
    private TrailRenderer voyagerTrail;
    private GameObject voyagerTrailObject;
    private SpriteRenderer voyagerMarker;
    private Sprite markerSprite;
    private Texture2D markerTexture;
    private Sprite debrisSignalSprite;
    private Texture2D debrisSignalTexture;
    private readonly List<SpriteRenderer> debrisTargetPips = new List<SpriteRenderer>(3);
    private readonly float[] debrisTargetPipPhases = { 0f, 2.1f, 4.2f };
    private Vector3[][] voyagerRouteSegments;
    private Texture2D signalTexture;
    private float systemOverviewSize;
    private float voyagerWorldSize;
    private OrbitalBody[] orbitalBodies;
    private float voyageTimelineProgress;
    private bool voyageTelemetryActive;
    private NeptuneMissionController neptuneMission;
    private bool storyMissionAvailable;
    private bool introFinished;
    private OrbitalBody markedNeptune;
    private int markedQuadrant = -1;
    private string sectorFeedback;
    private float sectorFeedbackUntil;

    IEnumerator Start()
    {
        if (GameLaunchContext.Mode != GameLaunchMode.Story) yield break;

        yield return null;

        cameraZoom = FindObjectOfType<CameraZoom>();
        sceneCamera = Camera.main;
        gameClock = FindObjectOfType<GameClock>();
        if (cameraZoom != null)
            cameraZoom.QuadrantSelected += OnQuadrantSelected;
        if (gameClock != null)
        {
            clockWasPaused = gameClock.isPaused;
            gameClock.SetPaused(true);
            gameClock.BeginCinematicTimeline(VoyagerEventDates[0]);
        }

        if (cameraZoom != null)
        {
            cameraWasEnabled = cameraZoom.enabled;
            cameraZoom.enabled = false;
        }

        OrbitalBody[] routeBodies = FindVoyagerRoute();
        if (routeBodies.Length < 2)
        {
            Debug.LogWarning("Prólogo da campanha: não foi possível montar a rota da Voyager.");
            FinishIntro();
            yield break;
        }

        orbitalBodies = FindObjectsOfType<OrbitalBody>();
        SetBodiesForDate(VoyagerEventDates[0]);

        markedNeptune = FindNeptune(routeBodies);
        if (markedNeptune == null)
        {
            Debug.LogWarning("Prólogo da campanha: Netuno não foi encontrado para marcar o setor da Voyager.");
            FinishIntro();
            yield break;
        }

        Vector2 earthDirection = Vector2.left;
        foreach (OrbitalBody body in routeBodies)
        {
            if (string.Equals(body.gameObject.name, "Earth", StringComparison.OrdinalIgnoreCase))
            {
                earthDirection = (Vector2)(body.transform.position - markedNeptune.transform.position);
                break;
            }
        }
        markedQuadrant = cameraZoom != null
            ? cameraZoom.GetRandomQuadrantFacingDirection(markedNeptune, earthDirection)
            : UnityEngine.Random.Range(0, Mathf.Clamp(markedNeptune.data.quadrantCount, 1, 6));
        storyMissionAvailable = true;
        if (cameraZoom != null)
            cameraZoom.SetCampaignQuadrant(markedNeptune, markedQuadrant);

        FrameSystemOverview();
        CreateVoyagerRoute(routeBodies);
        CreateBriefingOverlay();

        SetBriefing(
            "VOYAGER 2  /  SAÍDA DA TERRA",
            "A Voyager 2 partiu da Terra para explorar os planetas exteriores.\n\nESPAÇO  /  CONTINUAR");
        yield return WaitForBriefingAdvance();

        SetBriefing(
            "TELEMETRIA  /  VOYAGER 2",
            "A sonda segue em direção a Netuno. Acompanhe os sinais durante a travessia.\n\nESPAÇO  /  INICIAR TRAVESSIA");
        yield return WaitForBriefingAdvance();
        voyageTelemetryActive = true;
        yield return AnimateVoyager(routeBodies);
        voyageTelemetryActive = false;

        signalFrame.SetActive(true);
        SetBriefing(
            "ALERTA  /  PERDA DE CONTATO",
            "O contato com a Voyager se perdeu perto de Netuno. A última imagem chegou incompleta; ainda não sabemos o que aconteceu.");
        yield return WaitForBriefingAdvance();

        signalFrame.SetActive(false);
        yield return AnimateCameraToNeptune();

        SetBriefing(
            "MISSÃO 01  /  RECUPERAÇÃO EM NETUNO",
            "Investigue o local do último sinal. Recupere os dados registrados pela Voyager e envie-os à Terra.\n\nESPAÇO  /  ABRIR MAPA");

        yield return WaitForBriefingAdvance();

        FinishIntro();
    }

    IEnumerator WaitForBriefingAdvance()
    {
        while (briefingRoutine != null)
        {
            if (WasBriefingAdvancePressed())
            {
                CompleteBriefingTyping();
                yield return WaitForBriefingAdvanceRelease();
                break;
            }
            yield return null;
        }

        while (!WasBriefingAdvancePressed()) yield return null;
    }

    bool WasBriefingAdvancePressed()
    {
        return Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return);
    }

    IEnumerator WaitForBriefingAdvanceRelease()
    {
        while (Input.GetKey(KeyCode.Space) || Input.GetKey(KeyCode.Return))
            yield return null;
    }

    void CompleteBriefingTyping()
    {
        if (briefingRoutine != null)
        {
            StopCoroutine(briefingRoutine);
            briefingRoutine = null;
        }

        if (bodyText != null)
            bodyText.maxVisibleCharacters = bodyText.textInfo.characterCount;
    }

    OrbitalBody[] FindVoyagerRoute()
    {
        string[] routeNames = { "Earth", "Jupiter", "Saturn", "Uranus", "Neptune" };
        OrbitalBody[] allBodies = FindObjectsOfType<OrbitalBody>();
        List<OrbitalBody> route = new List<OrbitalBody>(routeNames.Length);

        foreach (string routeName in routeNames)
        {
            foreach (OrbitalBody body in allBodies)
            {
                if (string.Equals(body.gameObject.name, routeName, StringComparison.OrdinalIgnoreCase))
                {
                    route.Add(body);
                    break;
                }
            }
        }

        return route.ToArray();
    }

    OrbitalBody FindNeptune(OrbitalBody[] routeBodies)
    {
        foreach (OrbitalBody body in routeBodies)
            if (string.Equals(body.gameObject.name, "Neptune", StringComparison.OrdinalIgnoreCase))
                return body;
        return null;
    }

    void LateUpdate()
    {
        if (markedNeptune == null || cameraZoom == null || sceneCamera == null) return;

        bool showPips = introFinished && storyMissionAvailable &&
            cameraZoom.FocusedBody == markedNeptune && !cameraZoom.IsTransitioning;
        Vector3 target = cameraZoom.GetQuadrantTargetPoint(markedNeptune, markedQuadrant);
        Vector2 outward = ((Vector2)target - (Vector2)markedNeptune.transform.position).normalized;
        Vector2 tangent = new Vector2(-outward.y, outward.x);
        float planetDiameter = markedNeptune.transform.localScale.x;

        for (int i = 0; i < debrisTargetPips.Count; i++)
        {
            SpriteRenderer pip = debrisTargetPips[i];
            if (pip == null) continue;

            pip.enabled = showPips;
            if (!showPips) continue;

            Vector2 tangentOffset = tangent * (DebrisPipTangentOffsets[i] * planetDiameter);
            Vector3 position = target + (Vector3)(outward * (planetDiameter * 0.012f) + tangentOffset);
            position.z = sceneCamera.transform.position.z + sceneCamera.nearClipPlane + 0.08f;
            pip.transform.position = position;
            float pipWorldSize = 4f * (2f * sceneCamera.orthographicSize) /
                Mathf.Max(1, sceneCamera.pixelHeight);
            pip.transform.localScale = Vector3.one * pipWorldSize;

            float pulse = Mathf.Sin(Time.unscaledTime * 0.72f + debrisTargetPipPhases[i]);
            float visibility = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(-0.82f, 0.9f, pulse));
            Color pipColor = new Color32(150, 226, 238, 255);
            pipColor.a = visibility;
            pip.color = pipColor;
        }
    }

    void FrameSystemOverview()
    {
        float radius = 0f;
        OrbitalBody[] bodies = FindObjectsOfType<OrbitalBody>();
        foreach (OrbitalBody body in bodies)
        {
            if (body.OrbitRadiusWorld > radius) radius = body.OrbitRadiusWorld;
        }

        float aspect = sceneCamera != null ? Mathf.Max(0.1f, sceneCamera.aspect) : 1f;
        systemOverviewSize = radius * 1.12f / Mathf.Min(1f, aspect);
        if (cameraZoom != null)
            cameraZoom.ShowSystemOverview(Vector3.zero, systemOverviewSize);
    }

    // The orthographic map keeps the same XY route at every display depth.
    private float VoyagerDisplayDepth => sceneCamera.transform.position.z + sceneCamera.nearClipPlane + 0.1f;

    void CreateVoyagerRoute(OrbitalBody[] routeBodies)
    {
        voyagerRouteSegments = BuildVoyagerTrajectorySegments(routeBodies);
        voyagerMarker = new GameObject("VoyagerMarker").AddComponent<SpriteRenderer>();
        Vector3 startPoint = voyagerRouteSegments != null && voyagerRouteSegments.Length > 0 &&
            voyagerRouteSegments[0] != null && voyagerRouteSegments[0].Length > 0
            ? voyagerRouteSegments[0][0]
            : routeBodies[0].transform.position;
        startPoint.z = VoyagerDisplayDepth;
        voyagerMarker.transform.position = startPoint;
        markerSprite = CreateMarkerSprite();
        voyagerMarker.sprite = markerSprite;
        voyagerMarker.color = new Color(0.6f, 0.95f, 1f, 1f);
        voyagerMarker.sortingOrder = 21;
        voyagerWorldSize = Mathf.Max(0.05f, markedNeptune.transform.localScale.x * 0.08f);
        voyagerMarker.transform.localScale = Vector3.one * voyagerWorldSize;

        debrisSignalSprite = CreateDebrisSignalSprite();
        CreateDebrisTargetPips();

        voyagerTrailObject = new GameObject("VoyagerCometTail");
        voyagerTrailObject.transform.position = startPoint;
        voyagerTrail = voyagerTrailObject.AddComponent<TrailRenderer>();
        voyagerTrail.time = 0.72f;
        voyagerTrail.minVertexDistance = Mathf.Max(0.001f, voyagerWorldSize * 0.01f);
        voyagerTrail.widthMultiplier = sceneCamera != null
            ? 3f * 2f * sceneCamera.orthographicSize / Mathf.Max(1, sceneCamera.pixelHeight)
            : 0.01f;
        voyagerTrail.widthCurve = new AnimationCurve(
            new Keyframe(0f, 1f),
            new Keyframe(0.18f, 0.62f),
            new Keyframe(1f, 0f));
        Gradient tailGradient = new Gradient();
        tailGradient.SetKeys(
            new[]
            {
                new GradientColorKey(new Color(0.55f, 0.95f, 1f), 0f),
                new GradientColorKey(new Color(0.35f, 0.78f, 1f), 1f)
            },
            new[]
            {
                new GradientAlphaKey(0.52f, 0f),
                new GradientAlphaKey(0.22f, 0.45f),
                new GradientAlphaKey(0f, 1f)
            });
        voyagerTrail.colorGradient = tailGradient;
        voyagerTrailMaterial = new Material(Shader.Find("Sprites/Default"));
        voyagerTrail.material = voyagerTrailMaterial;
        voyagerTrail.sortingOrder = 22;
        voyagerTrail.emitting = false;
    }

    void CreateDebrisTargetPips()
    {
        if (markedNeptune == null || debrisSignalSprite == null) return;

        for (int i = 0; i < debrisTargetPipPhases.Length; i++)
        {
            SpriteRenderer pip = new GameObject("VoyagerDebrisTargetPip_" + (i + 1).ToString("00"))
                .AddComponent<SpriteRenderer>();
            pip.sprite = debrisSignalSprite;
            pip.color = new Color32(150, 226, 238, 0);
            pip.sortingOrder = 70;
            pip.transform.localScale = Vector3.one;
            pip.enabled = false;
            debrisTargetPips.Add(pip);
        }
    }

    IEnumerator AnimateVoyager(OrbitalBody[] routeBodies)
    {
        if (voyagerRouteSegments == null || voyagerRouteSegments.Length == 0) yield break;

        float elapsed = 0f;
        float duration = Mathf.Max(1f, voyageTravelDuration);
        if (voyagerTrail != null) voyagerTrail.emitting = true;
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            voyageTimelineProgress = Mathf.Clamp01(elapsed / duration);
            DateTime currentDate = DateTimeFromVoyageProgress(voyageTimelineProgress);
            if (gameClock != null) gameClock.SetCinematicDate(currentDate);
            SetBodiesForDate(currentDate);

            int segmentIndex = GetVoyageSegment(voyageTimelineProgress);
            float segmentProgress = GetVoyageSegmentProgress(voyageTimelineProgress, segmentIndex);
            Vector3 markerPosition = EvaluateTrajectory(voyagerRouteSegments[segmentIndex], segmentProgress);
            markerPosition.z = VoyagerDisplayDepth;
            voyagerMarker.transform.position = markerPosition;
            if (voyagerTrailObject != null) voyagerTrailObject.transform.position = markerPosition;
            UpdateVoyagerTrailWidth();

            yield return null;
        }

        voyageTimelineProgress = 1f;
        DateTime arrivalDate = VoyagerEventDates[VoyagerEventDates.Length - 1];
        if (gameClock != null) gameClock.SetCinematicDate(arrivalDate);
        SetBodiesForDate(arrivalDate);
        Vector3 finalPosition = voyagerRouteSegments[voyagerRouteSegments.Length - 1][
            voyagerRouteSegments[voyagerRouteSegments.Length - 1].Length - 1];
        finalPosition.z = VoyagerDisplayDepth;
        voyagerMarker.transform.position = finalPosition;
        voyagerMarker.enabled = false;
        if (voyagerTrailObject != null) voyagerTrailObject.transform.position = finalPosition;
        if (voyagerTrail != null) voyagerTrail.emitting = false;
    }

    Vector3[][] BuildVoyagerTrajectorySegments(OrbitalBody[] routeBodies)
    {
        int count = Mathf.Min(routeBodies.Length, VoyagerEventDates.Length);
        if (count < 2) return new Vector3[0][];

        Vector3[] eventPositions = new Vector3[count];
        Vector2[] tangents = new Vector2[count];
        for (int i = 0; i < count; i++)
            eventPositions[i] = routeBodies[i].GetOrbitPositionAtDate(VoyagerEventDates[i]);

        Vector2 firstDirection = ((Vector2)eventPositions[1] - (Vector2)eventPositions[0]).normalized;
        if (firstDirection.sqrMagnitude < 0.001f) firstDirection = Vector2.right;
        eventPositions[0] += (Vector3)(firstDirection * routeBodies[0].transform.localScale.x * 0.72f);
        tangents[0] = firstDirection;

        for (int i = 1; i < count - 1; i++)
        {
            Vector2 previous = eventPositions[i - 1];
            Vector2 current = routeBodies[i].GetOrbitPositionAtDate(VoyagerEventDates[i]);
            Vector2 next = routeBodies[i + 1].GetOrbitPositionAtDate(VoyagerEventDates[i + 1]);
            Vector2 incoming = (current - previous).normalized;
            Vector2 outgoing = (next - current).normalized;
            if (incoming.sqrMagnitude < 0.001f) incoming = firstDirection;
            if (outgoing.sqrMagnitude < 0.001f) outgoing = incoming;

            Vector2 orbitalTangent = (Vector2)(routeBodies[i].GetOrbitPositionAtDate(
                VoyagerEventDates[i].AddDays(1)) - (Vector3)current).normalized;
            Vector2 side = new Vector2(-incoming.y, incoming.x);
            float turn = incoming.x * outgoing.y - incoming.y * outgoing.x;
            if (Mathf.Abs(turn) > 0.015f)
                side *= Mathf.Sign(turn);
            else if (Vector2.Dot(side, orbitalTangent) < 0f)
                side = -side;

            float bodyDiameter = routeBodies[i].transform.localScale.x;
            float neighboringDistance = Vector2.Distance(previous, next);
            float missDistance = Mathf.Max(bodyDiameter * 0.72f,
                Mathf.Min(neighboringDistance * 0.025f, bodyDiameter * 1.25f));
            eventPositions[i] = (Vector3)(current + side * missDistance);

            Vector2 assistTangent = incoming + outgoing + orbitalTangent * 0.14f;
            tangents[i] = assistTangent.sqrMagnitude > 0.001f ? assistTangent.normalized : outgoing;
        }

        Vector2 finalApproach = ((Vector2)eventPositions[count - 1] - (Vector2)eventPositions[count - 2]).normalized;
        if (finalApproach.sqrMagnitude < 0.001f) finalApproach = tangents[count - 2];
        eventPositions[count - 1] -= (Vector3)(finalApproach * routeBodies[count - 1].transform.localScale.x * 0.72f);
        tangents[count - 1] = finalApproach;

        Vector3[][] segments = new Vector3[count - 1][];
        for (int i = 0; i < segments.Length; i++)
        {
            Vector3 start = eventPositions[i];
            Vector3 end = eventPositions[i + 1];
            start.z = -0.5f;
            end.z = -0.5f;
            float distance = Vector2.Distance(start, end);
            float handle = distance * 0.18f;
            Vector3 controlA = start + (Vector3)(tangents[i] * handle);
            Vector3 controlB = end - (Vector3)(tangents[i + 1] * handle);
            segments[i] = SampleCubic(start, controlA, controlB, end, 96);
        }
        return segments;
    }

    Vector3[] SampleCubic(Vector3 start, Vector3 controlA, Vector3 controlB, Vector3 end, int sampleCount)
    {
        Vector3[] points = new Vector3[sampleCount + 1];
        for (int i = 0; i <= sampleCount; i++)
        {
            float t = i / (float)sampleCount;
            float inverse = 1f - t;
            points[i] = inverse * inverse * inverse * start +
                3f * inverse * inverse * t * controlA +
                3f * inverse * t * t * controlB + t * t * t * end;
            points[i].z = -0.5f;
        }
        return ResampleByDistance(new List<Vector3>(points), 120);
    }

    Vector3[] ResampleByDistance(List<Vector3> source, int outputCount)
    {
        if (source == null || source.Count < 2)
            return source != null ? source.ToArray() : new Vector3[0];

        float[] cumulative = new float[source.Count];
        for (int i = 1; i < source.Count; i++)
            cumulative[i] = cumulative[i - 1] + Vector3.Distance(source[i - 1], source[i]);

        float totalLength = cumulative[cumulative.Length - 1];
        Vector3[] result = new Vector3[Mathf.Max(2, outputCount)];
        int segment = 0;
        for (int i = 0; i < result.Length; i++)
        {
            float targetDistance = totalLength * i / (result.Length - 1f);
            while (segment < cumulative.Length - 2 && cumulative[segment + 1] < targetDistance)
                segment++;

            float segmentLength = cumulative[segment + 1] - cumulative[segment];
            float t = segmentLength > 0.001f
                ? (targetDistance - cumulative[segment]) / segmentLength
                : 0f;
            result[i] = Vector3.Lerp(source[segment], source[segment + 1], t);
        }
        return result;
    }

    Vector3 EvaluateTrajectory(Vector3[] points, float progress)
    {
        if (points == null || points.Length == 0) return Vector3.zero;
        if (points.Length == 1) return points[0];

        float samplePosition = Mathf.Clamp01(progress) * (points.Length - 1);
        int currentIndex = Mathf.Min(Mathf.FloorToInt(samplePosition), points.Length - 1);
        int nextIndex = Mathf.Min(currentIndex + 1, points.Length - 1);
        return Vector3.Lerp(points[currentIndex], points[nextIndex], samplePosition - currentIndex);
    }

    DateTime DateTimeFromVoyageProgress(float progress)
    {
        long totalTicks = (VoyagerEventDates[VoyagerEventDates.Length - 1] - VoyagerEventDates[0]).Ticks;
        return VoyagerEventDates[0].AddTicks((long)(totalTicks * Mathf.Clamp01(progress)));
    }

    int GetVoyageSegment(float progress)
    {
        DateTime date = DateTimeFromVoyageProgress(progress);
        for (int i = 0; i < VoyagerEventDates.Length - 1; i++)
            if (date <= VoyagerEventDates[i + 1]) return i;
        return VoyagerEventDates.Length - 2;
    }

    float GetVoyageSegmentProgress(float progress, int segment)
    {
        DateTime date = DateTimeFromVoyageProgress(progress);
        long total = (VoyagerEventDates[segment + 1] - VoyagerEventDates[segment]).Ticks;
        long elapsed = (date - VoyagerEventDates[segment]).Ticks;
        return total > 0 ? Mathf.Clamp01(elapsed / (float)total) : 1f;
    }

    void SetBodiesForDate(DateTime date)
    {
        if (orbitalBodies == null) orbitalBodies = FindObjectsOfType<OrbitalBody>();
        foreach (OrbitalBody body in orbitalBodies)
        {
            if (!(body.data is OrbitingBodyData)) continue;
            Vector3 position = body.GetOrbitPositionAtDate(date);
            body.transform.position = new Vector3(position.x, position.y, body.transform.position.z);
        }
    }

    void UpdateVoyagerTrailWidth()
    {
        if (voyagerTrail == null || sceneCamera == null) return;
        voyagerTrail.widthMultiplier = 3f * 2f * sceneCamera.orthographicSize /
            Mathf.Max(1, sceneCamera.pixelHeight);
    }

    IEnumerator AnimateCameraToNeptune()
    {
        if (sceneCamera == null || markedNeptune == null) yield break;

        Vector3 startPosition = sceneCamera.transform.position;
        Vector3 endPosition = new Vector3(markedNeptune.transform.position.x,
            markedNeptune.transform.position.y, startPosition.z);
        float startSize = sceneCamera.orthographicSize;
        float endSize = cameraZoom != null
            ? Mathf.Max(cameraZoom.minZoom, markedNeptune.transform.localScale.x /
                (2f * cameraZoom.screenFillFraction))
            : Mathf.Max(1f, markedNeptune.transform.localScale.x * 1.4f);
        float duration = Mathf.Max(1f, cameraTravelDuration);
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float progress = Mathf.Clamp01(elapsed / duration);
            Vector3 center = Vector3.Lerp(startPosition, endPosition, progress);
            float viewSize = Mathf.Lerp(startSize, endSize, progress);
            if (cameraZoom != null) cameraZoom.SetCinematicView(center, viewSize);
            else
            {
                sceneCamera.transform.position = center;
                sceneCamera.orthographicSize = viewSize;
            }
            yield return null;
        }

        if (cameraZoom != null) cameraZoom.SetCinematicView(endPosition, endSize);
        else
        {
            sceneCamera.transform.position = endPosition;
            sceneCamera.orthographicSize = endSize;
        }
    }

    void CreateBriefingOverlay()
    {
        GameObject canvasObject = new GameObject("StoryBriefing", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
        overlayCanvas = canvasObject.GetComponent<Canvas>();
        overlayCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        overlayCanvas.sortingOrder = 100;
        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);

        GameObject panelObject = new GameObject("BriefingPanel", typeof(RectTransform), typeof(Image));
        panelObject.transform.SetParent(canvasObject.transform, false);
        RectTransform panelRect = panelObject.GetComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0.055f, 0.045f);
        panelRect.anchorMax = new Vector2(0.945f, 0.285f);
        panelRect.offsetMin = Vector2.zero;
        panelRect.offsetMax = Vector2.zero;
        panelObject.GetComponent<Image>().color = GameUITheme.Background;

        TextMeshProUGUI transmissionLabel = CreateText("TransmissionLabel", panelObject.transform,
            new Vector2(0.025f, 0.78f), new Vector2(0.96f, 0.96f), 14f, GameUITheme.Muted);
        transmissionLabel.text = "ERNEMETH  //  CANAL DE CAMPANHA   •   SISTEMA SOLAR EXTERIOR";
        transmissionLabel.characterSpacing = 1.5f;

        headingText = CreateText("Heading", panelObject.transform,
            new Vector2(0.025f, 0.55f), new Vector2(0.97f, 0.76f), 20f, GameUITheme.Accent);
        headingText.characterSpacing = 1f;
        bodyText = CreateText("Briefing", panelObject.transform,
            new Vector2(0.025f, 0.10f), new Vector2(0.97f, 0.51f), 17f, GameUITheme.Foreground);
        bodyText.alignment = TextAlignmentOptions.TopLeft;

        GameObject signalObject = new GameObject("SignalFrame", typeof(RectTransform), typeof(Image));
        signalObject.transform.SetParent(canvasObject.transform, false);
        RectTransform signalRect = signalObject.GetComponent<RectTransform>();
        signalRect.anchorMin = new Vector2(0.70f, 0.43f);
        signalRect.anchorMax = new Vector2(0.945f, 0.87f);
        signalRect.offsetMin = Vector2.zero;
        signalRect.offsetMax = Vector2.zero;
        signalObject.GetComponent<Image>().color = GameUITheme.Background;

        signalLabel = CreateText("SignalLabel", signalObject.transform,
            new Vector2(0.06f, 0.86f), new Vector2(0.94f, 0.98f), 13f, GameUITheme.Accent);
        signalLabel.text = "V2 // IMAGEM CORROMPIDA";
        signalLabel.characterSpacing = 0.5f;

        GameObject signalImageObject = new GameObject("CorruptedSignal", typeof(RectTransform), typeof(RawImage));
        signalImageObject.transform.SetParent(signalObject.transform, false);
        RectTransform imageRect = signalImageObject.GetComponent<RectTransform>();
        imageRect.anchorMin = new Vector2(0.06f, 0.07f);
        imageRect.anchorMax = new Vector2(0.94f, 0.82f);
        imageRect.offsetMin = Vector2.zero;
        imageRect.offsetMax = Vector2.zero;
        corruptedSignalImage = signalImageObject.GetComponent<RawImage>();
        corruptedSignalImage.texture = CreateCorruptedSignalTexture();
        corruptedSignalImage.color = new Color32(145, 205, 210, 220);
        signalFrame = signalObject;
        signalFrame.SetActive(false);
    }

    TextMeshProUGUI CreateText(string objectName, Transform parent, Vector2 anchorMin, Vector2 anchorMax,
        float fontSize, Color color)
    {
        GameObject textObject = new GameObject(objectName, typeof(RectTransform), typeof(TextMeshProUGUI));
        textObject.transform.SetParent(parent, false);
        RectTransform rect = textObject.GetComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        TextMeshProUGUI text = textObject.GetComponent<TextMeshProUGUI>();
        text.font = TMP_Settings.defaultFontAsset;
        text.fontSize = fontSize;
        text.color = color;
        text.alignment = TextAlignmentOptions.MidlineLeft;
        text.enableWordWrapping = true;
        return text;
    }

    Texture2D CreateCorruptedSignalTexture()
    {
        const int width = 160;
        const int height = 96;
        Texture2D texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
        texture.name = "VoyagerCorruptedSignal";
        texture.filterMode = FilterMode.Bilinear;
        texture.wrapMode = TextureWrapMode.Clamp;

        System.Random random = new System.Random(19890825);
        for (int y = 0; y < height; y++)
        {
            bool interferenceBand = y % 19 < 3;
            for (int x = 0; x < width; x++)
            {
                float noise = (float)random.NextDouble();
                float value = interferenceBand ? noise * 0.85f : noise * 0.28f;
                Color color = new Color(value * 0.55f, value * 0.8f, value, 1f);
                if (random.NextDouble() > 0.97) color = new Color(0.8f, 0.95f, 1f, 1f);
                texture.SetPixel(x, y, color);
            }
        }
        texture.Apply();
        signalTexture = texture;
        return texture;
    }

    Sprite CreateMarkerSprite()
    {
        const int size = 32;
        markerTexture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        markerTexture.name = "VoyagerMarkerTexture";
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float distance = Vector2.Distance(new Vector2(x, y), new Vector2((size - 1) / 2f, (size - 1) / 2f));
                markerTexture.SetPixel(x, y, distance <= size * 0.42f ? Color.white : Color.clear);
            }
        }
        markerTexture.Apply();
        return Sprite.Create(markerTexture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }

    Sprite CreateDebrisSignalSprite()
    {
        const int size = 16;
        debrisSignalTexture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        debrisSignalTexture.name = "VoyagerDebrisSignal";
        debrisSignalTexture.filterMode = FilterMode.Bilinear;
        debrisSignalTexture.wrapMode = TextureWrapMode.Clamp;
        Vector2 center = new Vector2((size - 1) * 0.5f, (size - 1) * 0.5f);
        float radius = size * 0.36f;
        for (int y = 0; y < size; y++)
        for (int x = 0; x < size; x++)
        {
            float distance = Vector2.Distance(new Vector2(x, y), center);
            float alpha = Mathf.Clamp01(radius + 0.75f - distance);
            debrisSignalTexture.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
        }
        debrisSignalTexture.Apply();
        debrisSignalSprite = Sprite.Create(debrisSignalTexture, new Rect(0, 0, size, size),
            new Vector2(0.5f, 0.5f), size);
        return debrisSignalSprite;
    }

    void SetBriefing(string heading, string body)
    {
        if (headingText != null) headingText.text = heading;
        if (bodyText != null)
        {
            if (briefingRoutine != null) StopCoroutine(briefingRoutine);
            briefingRoutine = null;
            bodyText.text = body;
            bodyText.ForceMeshUpdate();
            bodyText.maxVisibleCharacters = 0;
            briefingRoutine = StartCoroutine(RevealBriefing());
        }
    }

    IEnumerator RevealBriefing()
    {
        int characterCount = bodyText.textInfo.characterCount;
        for (int visible = 1; visible <= characterCount; visible++)
        {
            bodyText.maxVisibleCharacters = visible;
            yield return new WaitForSecondsRealtime(0.04f);
        }
        briefingRoutine = null;
    }

    void FinishIntro()
    {
        introFinished = true;
        if (cameraZoom != null) cameraZoom.enabled = cameraWasEnabled;
        if (gameClock != null)
        {
            gameClock.EndCinematicTimeline();
            gameClock.SetPaused(clockWasPaused);
        }
        if (overlayCanvas != null) Destroy(overlayCanvas.gameObject);
        if (voyagerMarker != null) Destroy(voyagerMarker.gameObject);
        if (voyagerTrailObject != null) Destroy(voyagerTrailObject);
        CleanupVisualAssets();
        GameLaunchContext.Mode = GameLaunchMode.None;
    }

    void OnDestroy()
    {
        if (cameraZoom != null)
            cameraZoom.QuadrantSelected -= OnQuadrantSelected;
        if (cameraZoom != null && cameraZoom.enabled == false) cameraZoom.enabled = cameraWasEnabled;
        if (gameClock != null)
        {
            gameClock.EndCinematicTimeline();
            gameClock.SetPaused(clockWasPaused);
        }
        CleanupVisualAssets();
        foreach (SpriteRenderer pip in debrisTargetPips)
            if (pip != null) Destroy(pip.gameObject);
        debrisTargetPips.Clear();
        if (debrisSignalSprite != null) Destroy(debrisSignalSprite);
        if (debrisSignalTexture != null) Destroy(debrisSignalTexture);
    }

    void CleanupVisualAssets()
    {
        if (signalTexture != null) { Destroy(signalTexture); signalTexture = null; }
        if (markerSprite != null) { Destroy(markerSprite); markerSprite = null; }
        if (markerTexture != null) { Destroy(markerTexture); markerTexture = null; }
        if (voyagerTrailMaterial != null) { Destroy(voyagerTrailMaterial); voyagerTrailMaterial = null; }
    }

    void OnQuadrantSelected(OrbitalBody body, int quadrant, Vector3 center)
    {
        if (!storyMissionAvailable || body == null ||
            !string.Equals(body.gameObject.name, "Neptune", StringComparison.OrdinalIgnoreCase))
            return;

        if (quadrant != markedQuadrant)
        {
            sectorFeedback = "SINAL DA VOYAGER // O SETOR MARCADO É " + (markedQuadrant + 1).ToString("00");
            sectorFeedbackUntil = Time.unscaledTime + 3.5f;
            return;
        }

        storyMissionAvailable = false;
        if (cameraZoom != null) cameraZoom.ClearCampaignQuadrant();
        foreach (SpriteRenderer pip in debrisTargetPips)
            if (pip != null) pip.enabled = false;
        neptuneMission = GetComponent<NeptuneMissionController>();
        if (neptuneMission == null)
            neptuneMission = gameObject.AddComponent<NeptuneMissionController>();
        neptuneMission.Begin(body, quadrant, center, cameraZoom, missionTuning);
    }

    void OnGUI()
    {
        if (voyageTelemetryActive)
            DrawVoyagerTelemetry();

        if (!introFinished || !storyMissionAvailable || markedQuadrant < 0) return;

        Rect labelRect = new Rect(22f, 22f, 330f, 52f);
        GameUITheme.DrawPanel(labelRect);
        GUI.Label(new Rect(labelRect.x + 12f, labelRect.y + 5f, labelRect.width - 24f, 20f),
            "SINAL VOYAGER  /  SETOR " + (markedQuadrant + 1).ToString("00"),
            GameUITheme.HeadingStyle);
        bool neptuneFocused = cameraZoom != null && cameraZoom.FocusedBody == markedNeptune;
        GUI.Label(new Rect(labelRect.x + 12f, labelRect.y + 26f, labelRect.width - 24f, 20f),
            neptuneFocused ? "2. NETUNO  //  CLIQUE NO SETOR MARCADO" : "1. CLIQUE EM NETUNO PARA FOCAR",
            GameUITheme.BodyStyle);

        if (Time.unscaledTime < sectorFeedbackUntil && !string.IsNullOrEmpty(sectorFeedback))
        {
            Rect feedbackRect = new Rect(22f, 76f, 440f, 38f);
            GameUITheme.DrawPanel(feedbackRect);
            GUI.Label(new Rect(feedbackRect.x + 12f, feedbackRect.y + 6f, feedbackRect.width - 24f, 28f),
                sectorFeedback, GameUITheme.MutedStyle);
        }
    }

    void DrawVoyagerTelemetry()
    {
        Rect panel = new Rect(Mathf.Max(18f, Screen.width - 354f), 22f, 332f, 174f);
        GameUITheme.DrawPanel(panel);
        GUI.Label(new Rect(panel.x + 14f, panel.y + 8f, panel.width - 28f, 22f),
            "TELEMETRIA  //  VOYAGER 2", GameUITheme.HeadingStyle);

        int segment = GetVoyageSegment(voyageTimelineProgress);
        string[] destinations = { "JÚPITER", "SATURNO", "URANO", "NETUNO" };
        DateTime date = gameClock != null ? gameClock.CurrentDate : DateTimeFromVoyageProgress(voyageTimelineProgress);
        string signal = voyageTimelineProgress < 0.72f ? "ESTÁVEL" : "INSTÁVEL";
        GUI.Label(new Rect(panel.x + 14f, panel.y + 36f, panel.width - 28f, 20f),
            "DATA  //  " + date.ToString("yyyy-MM-dd"),
            GameUITheme.BodyStyle);
        GUI.Label(new Rect(panel.x + 14f, panel.y + 59f, panel.width - 28f, 20f),
            "PRÓXIMO SOBREVOO  //  " + destinations[Mathf.Clamp(segment, 0, destinations.Length - 1)],
            GameUITheme.BodyStyle);
        GUI.Label(new Rect(panel.x + 14f, panel.y + 82f, panel.width - 28f, 20f),
            "SINAL  //  " + signal, GameUITheme.MutedStyle);
        GUI.Label(new Rect(panel.x + 14f, panel.y + 105f, panel.width - 28f, 18f),
            "MODELO  //  SOBREVOOS VISUAIS", GameUITheme.MutedStyle);
        GUI.Label(new Rect(panel.x + 14f, panel.y + 126f, panel.width - 28f, 18f),
            "RELÓGIO ORBITAL  //  12 ANOS EM ESCALA", GameUITheme.MutedStyle);

        Rect progressTrack = new Rect(panel.x + 14f, panel.y + 153f, panel.width - 28f, 3f);
        GUI.color = GameUITheme.Dim;
        GUI.DrawTexture(progressTrack, Texture2D.whiteTexture);
        GUI.color = GameUITheme.Accent;
        GUI.DrawTexture(new Rect(progressTrack.x, progressTrack.y,
            progressTrack.width * voyageTimelineProgress, progressTrack.height), Texture2D.whiteTexture);
        GUI.color = Color.white;
    }
}
