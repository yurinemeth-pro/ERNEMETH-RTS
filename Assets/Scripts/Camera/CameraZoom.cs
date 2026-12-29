using UnityEngine;
using System.Collections;
using System;
using System.Collections.Generic;

[DefaultExecutionOrder(50)]
public class CameraZoom : MonoBehaviour
{
    public event Action<OrbitalBody, int, Vector3> QuadrantSelected;
    [Header("Zoom (multiplicativo, suave)")]
    public float zoomSpeed = 0.15f;
    public float zoomSmoothSpeed = 8f;
    public float minZoom = 2f;
    public float maxZoom = 40000000f;

    [Header("Pan (arrastar com o botão do meio)")]
    public int panMouseButton = 2;

    [Header("Foco em planeta (clique) — zoom relativo ao tamanho do objeto")]
    [Range(0.05f, 0.9f)] public float screenFillFraction = 0.35f; // fração da altura da tela que o objeto deve ocupar
    public float focusTransitionDuration = 1f;

    [Header("Início do jogo")]
    public OrbitalBody startFocusBody; // arraste a Terra aqui — jogo já começa focado nela

    [Header("Tolerância de clique/hover (ajustável)")]
    public float bodyToleranceMultiplier = 1.2f;
    public float bodyMinTolerranceFactor = 0.04f;
    public float ringToleranceFactor = 0.03f;
    public float ringMinTolerance = 0.6f;

    [Header("Quadrantes — marcas externas (sem cobrir o planeta)")]
    private const float quadrantRadiusMultiplier = 1.15f; // ajuste aqui no código
    public float quadrantZoomMultiplier = 0.35f;
    public float quadrantCenterOffsetFactor = 0.55f;
    public Color quadrantLineColor = new Color(0.5f, 0.9f, 0.85f, 0.8f);
    public float quadrantLineFadeSpeed = 6f;
    public float quadrantLinePixelWidth = 1.5f;

    private Camera cam;
    private float targetZoom;
    private bool isTransitioning;

    private Vector3 dragOrigin;
    private bool isDragging;
    private OrbitalBody lockedBody;
    private OrbitalBody hoveredBody;
    private Transform followTarget;
    private bool tacticalView;

    private int hoveredQuadrant = -1;
    private int selectedQuadrant = -1;
    private OrbitalBody campaignTargetBody;
    private int campaignTargetQuadrant = -1;
    private Vector2 selectedQuadrantDirection;
    private float selectedQuadrantOffset;

    private readonly List<LineRenderer> quadrantLines = new List<LineRenderer>(6);
    private OrbitalBody orbitSuppressedBody;
    private float lineAlpha;
    private int displayedQuadrant = -1;

    public OrbitalBody FocusedBody => lockedBody;
    public bool IsTransitioning => isTransitioning;

    void Start()
    {
        cam = GetComponent<Camera>();
        targetZoom = cam.orthographicSize;

        if (GameLaunchContext.Mode == GameLaunchMode.Story)
        {
            float systemRadius = 0f;
            OrbitalBody[] bodies = FindObjectsOfType<OrbitalBody>();
            foreach (OrbitalBody body in bodies)
            {
                if (body.data is OrbitingBodyData orbitData && body.settings != null)
                    systemRadius = Mathf.Max(systemRadius, orbitData.orbitalRadiusAU * body.settings.unitsPerAU);
            }

            float aspect = Mathf.Max(0.1f, cam.aspect);
            ShowSystemOverview(Vector3.zero, Mathf.Max(cam.orthographicSize, systemRadius * 1.12f / Mathf.Min(1f, aspect)));
        }
        else if (startFocusBody != null)
        {
            FocusOnPlanet(startFocusBody, instant: true);
        }
    }

    void Update()
    {
        HandleZoom();
        ApplyZoomSmoothing();
        // Tactical following has no map hover or sector interaction.
        if (tacticalView || followTarget != null) return;
        HandleHover();
        HandleClick();
        HandlePan();
        HandleQuadrantVisuals();
    }

    void LateUpdate()
    {
        HandleFollow();
    }

    void HandleZoom()
    {
        if (isTransitioning) return;

        float scrollInput = Input.GetAxis("Mouse ScrollWheel");
        if (scrollInput != 0f)
        {
            float zoomFactor = 1f - (scrollInput * zoomSpeed * 10f);
            targetZoom *= zoomFactor;
            targetZoom = Mathf.Clamp(targetZoom, minZoom, maxZoom);
        }
    }

    void ApplyZoomSmoothing()
    {
        if (isTransitioning) return;
        cam.orthographicSize = Mathf.Lerp(cam.orthographicSize, targetZoom, Time.deltaTime * zoomSmoothSpeed);
    }

    Vector3 GetMouseWorldPosition()
    {
        Vector3 mouseScreenPos = Input.mousePosition;
        mouseScreenPos.z = Mathf.Abs(transform.position.z);
        return cam.ScreenToWorldPoint(mouseScreenPos);
    }

    OrbitalBody FindClosestBodyToMouse(OrbitalBody exclude)
    {
        Vector3 mouseWorldPos = GetMouseWorldPosition();
        OrbitalBody[] allBodies = FindObjectsOfType<OrbitalBody>();

        OrbitalBody closest = null;
        float closestScore = Mathf.Infinity;

        foreach (OrbitalBody body in allBodies)
        {
            if (body == exclude) continue;

            float bodyDistance = Vector3.Distance(mouseWorldPos, body.transform.position);
            float bodyTolerance = Mathf.Max(body.transform.localScale.x * bodyToleranceMultiplier, cam.orthographicSize * bodyMinTolerranceFactor);

            if (bodyDistance < bodyTolerance && bodyDistance < closestScore)
            {
                closest = body;
                closestScore = bodyDistance;
            }

            if (body.OrbitRadiusWorld > 0f)
            {
                float distToCenter = Vector3.Distance(mouseWorldPos, body.OrbitCenterPosition);
                float ringDistance = Mathf.Abs(distToCenter - body.OrbitRadiusWorld);
                float ringTolerance = Mathf.Max(cam.orthographicSize * ringToleranceFactor, ringMinTolerance);

                if (ringDistance < ringTolerance && ringDistance < closestScore)
                {
                    closest = body;
                    closestScore = ringDistance;
                }
            }
        }

        return closest;
    }

    bool CanHaveQuadrants(OrbitalBody body)
    {
        return body != null && !(body.data is StarData);
    }

    float GetQuadrantRadius()
    {
        if (lockedBody == null) return 0f;
        return lockedBody.transform.localScale.x * quadrantRadiusMultiplier;
    }

    Vector2 GetQuadrantDirection(OrbitalBody body, int quadrant)
    {
        int count = Mathf.Clamp(body.data.quadrantCount, 1, 6);
        float sliceSize = 360f / count;
        float bisector = (quadrant + 0.5f) * sliceSize * Mathf.Deg2Rad;
        return new Vector2(Mathf.Cos(bisector), Mathf.Sin(bisector));
    }

    public int GetRandomQuadrantFacingDirection(OrbitalBody body, Vector2 direction)
    {
        if (body == null) return 0;

        Vector2 targetDirection = direction.sqrMagnitude > 0.001f ? direction.normalized : Vector2.left;
        int count = Mathf.Clamp(body.data.quadrantCount, 1, 6);
        List<int> candidates = new List<int>(count);
        int bestQuadrant = 0;
        float bestAlignment = -Mathf.Infinity;

        for (int quadrant = 0; quadrant < count; quadrant++)
        {
            float alignment = Vector2.Dot(GetQuadrantDirection(body, quadrant), targetDirection);
            if (alignment > bestAlignment)
            {
                bestAlignment = alignment;
                bestQuadrant = quadrant;
            }
            if (alignment >= 0f) candidates.Add(quadrant);
        }

        return candidates.Count > 0
            ? candidates[UnityEngine.Random.Range(0, candidates.Count)]
            : bestQuadrant;
    }

    public Vector3 GetQuadrantTargetPoint(OrbitalBody body, int quadrant)
    {
        if (body == null) return Vector3.zero;
        Vector2 direction = GetQuadrantDirection(body, quadrant);
        float radius = body.transform.localScale.x * quadrantRadiusMultiplier;
        return body.transform.position + (Vector3)(direction * radius * quadrantCenterOffsetFactor);
    }

    public void SetCampaignQuadrant(OrbitalBody body, int quadrant)
    {
        if (body == null || !CanHaveQuadrants(body)) return;
        campaignTargetBody = body;
        campaignTargetQuadrant = Mathf.Clamp(quadrant, 0, Mathf.Clamp(body.data.quadrantCount, 1, 6) - 1);
    }

    public void ClearCampaignQuadrant()
    {
        campaignTargetBody = null;
        campaignTargetQuadrant = -1;
    }

    int GetQuadrantUnderMouse()
    {
        if (lockedBody == null || !CanHaveQuadrants(lockedBody)) return -1;

        Vector3 mouseWorldPos = GetMouseWorldPosition();
        Vector3 toMouse = mouseWorldPos - lockedBody.transform.position;
        float dist = toMouse.magnitude;

        float radius = GetQuadrantRadius();
        if (dist > radius) return -1;

        int count = Mathf.Clamp(lockedBody.data.quadrantCount, 1, 6);
        float angle = Mathf.Atan2(toMouse.y, toMouse.x) * Mathf.Rad2Deg;
        if (angle < 0f) angle += 360f;

        float sliceSize = 360f / count;
        return Mathf.FloorToInt(angle / sliceSize);
    }

    void HandleHover()
    {
        bool overQuadrant = lockedBody != null && GetQuadrantUnderMouse() >= 0;

        if (overQuadrant)
        {
            if (hoveredBody != null)
            {
                hoveredBody.SetHighlighted(false);
                hoveredBody = null;
            }
            return;
        }

        OrbitalBody closest = FindClosestBodyToMouse(lockedBody);

        if (closest != hoveredBody)
        {
            if (hoveredBody != null) hoveredBody.SetHighlighted(false);
            hoveredBody = closest;
            if (hoveredBody != null) hoveredBody.SetHighlighted(true);
        }
    }

    void HandleClick()
    {
        if (!Input.GetMouseButtonDown(0)) return;
        if (isTransitioning || followTarget != null) return;

        if (lockedBody != null)
        {
            int q = GetQuadrantUnderMouse();
            if (q >= 0)
            {
                TryClickQuadrant(q);
                return;
            }
        }

        OrbitalBody closest = FindClosestBodyToMouse(lockedBody);
        if (closest != null)
        {
            FocusOnPlanet(closest, instant: false);
        }
    }

    void FocusOnPlanet(OrbitalBody body, bool instant)
    {
        if (hoveredBody != null)
        {
            hoveredBody.SetHighlighted(false);
            hoveredBody = null;
        }

        if (orbitSuppressedBody != null && orbitSuppressedBody != body)
            RestoreSuppressedOrbit();

        if (lockedBody != null && lockedBody != body) lockedBody.SetOrbitFocused(false);
        lockedBody = body;
        lockedBody.SetOrbitFocused(true);
        orbitSuppressedBody = lockedBody;
        selectedQuadrant = -1;
        displayedQuadrant = -1;
        lineAlpha = 0f;

        // Zoom relativo: o objeto ocupa sempre a mesma fração da altura da tela, não importa o tamanho real dele
        float diameter = body.transform.localScale.x;
        float focusZoom = Mathf.Clamp(diameter / (2f * screenFillFraction), minZoom, maxZoom);
        targetZoom = focusZoom;

        StopAllCoroutines();

        if (instant)
        {
            cam.orthographicSize = focusZoom;
            Vector3 pos = body.transform.position;
            transform.position = new Vector3(pos.x, pos.y, transform.position.z);
            isTransitioning = false;
        }
        else
        {
            StartCoroutine(TransitionTo(() => lockedBody.transform.position, focusZoom));
        }
    }

    public void ShowSystemOverview(Vector3 center, float viewSize)
    {
        if (cam == null) cam = GetComponent<Camera>();
        if (hoveredBody != null)
        {
            hoveredBody.SetHighlighted(false);
            hoveredBody = null;
        }

        if (orbitSuppressedBody != null) RestoreSuppressedOrbit();
        else if (lockedBody != null) lockedBody.SetOrbitFocused(false);
        lockedBody = null;
        selectedQuadrant = -1;
        displayedQuadrant = -1;
        lineAlpha = 0f;
        StopAllCoroutines();
        isTransitioning = false;

        targetZoom = Mathf.Clamp(viewSize, minZoom, maxZoom);
        SetCinematicView(center, targetZoom);
    }

    public void SetCinematicView(Vector3 center, float viewSize)
    {
        if (cam == null) cam = GetComponent<Camera>();
        targetZoom = Mathf.Clamp(viewSize, minZoom, maxZoom);
        cam.orthographicSize = targetZoom;
        transform.position = new Vector3(center.x, center.y, transform.position.z);
    }

    public void FocusOnBody(OrbitalBody body)
    {
        if (body != null) FocusOnPlanet(body, instant: false);
    }

    IEnumerator TransitionTo(System.Func<Vector3> getTargetPos, float targetZoomValue, float duration = -1f,
        Action onComplete = null, bool logarithmicZoom = false)
    {
        isTransitioning = true;

        float elapsed = 0f;
        Vector3 startPos = transform.position;
        float startZoom = cam.orthographicSize;
        float transitionDuration = duration > 0f ? duration : focusTransitionDuration;

        while (elapsed < transitionDuration)
        {
            elapsed += Time.deltaTime;
            float tNorm = Mathf.Clamp01(elapsed / transitionDuration);

            Vector3 targetPos = getTargetPos();
            targetPos.z = transform.position.z;
            transform.position = Vector3.Lerp(startPos, targetPos, tNorm);
            cam.orthographicSize = logarithmicZoom
                ? Mathf.Exp(Mathf.Lerp(Mathf.Log(Mathf.Max(0.01f, startZoom)),
                    Mathf.Log(Mathf.Max(0.01f, targetZoomValue)), tNorm))
                : Mathf.Lerp(startZoom, targetZoomValue, tNorm);

            yield return null;
        }

        Vector3 finalPosition = getTargetPos();
        finalPosition.z = transform.position.z;
        transform.position = finalPosition;
        cam.orthographicSize = targetZoomValue;
        targetZoom = targetZoomValue;
        isTransitioning = false;
        onComplete?.Invoke();
    }

    public void TransitionToWorldPoint(Vector3 center, float viewSize, float duration, Action onComplete = null)
    {
        if (cam == null) cam = GetComponent<Camera>();
        if (hoveredBody != null)
        {
            hoveredBody.SetHighlighted(false);
            hoveredBody = null;
        }

        if (lockedBody != null)
        {
            if (selectedQuadrant >= 0)
                orbitSuppressedBody = lockedBody;
            else
                lockedBody.SetOrbitFocused(false);
        }
        lockedBody = null;
        selectedQuadrant = -1;
        displayedQuadrant = -1;
        lineAlpha = 0f;
        followTarget = null;

        StopAllCoroutines();
        targetZoom = Mathf.Clamp(viewSize, minZoom, maxZoom);
        Vector3 destination = center;
        StartCoroutine(TransitionTo(() => destination, targetZoom, duration, onComplete, logarithmicZoom: true));
    }

    public void SetFollowTarget(Transform target)
    {
        followTarget = target;
        if (target != null)
        {
            if (lockedBody != null)
                orbitSuppressedBody = lockedBody;
            lockedBody = null;
            selectedQuadrant = -1;
            displayedQuadrant = -1;
            lineAlpha = 0f;
        }
    }

    public void SetTacticalView(bool enabled)
    {
        tacticalView = enabled;
        if (!enabled) followTarget = null;
    }

    void TryClickQuadrant(int quadrant)
    {
        bool shouldZoomIntoQuadrant = selectedQuadrant < 0;
        selectedQuadrant = quadrant;
        selectedQuadrantDirection = GetQuadrantDirection(lockedBody, quadrant);
        selectedQuadrantOffset = GetQuadrantRadius() * quadrantCenterOffsetFactor;

        // NÃO desligamos mais a detecção de quadrante aqui — é isso que permite escolher outro depois

        float nextZoom = shouldZoomIntoQuadrant
            ? Mathf.Clamp(targetZoom * quadrantZoomMultiplier, minZoom, maxZoom)
            : targetZoom;
        targetZoom = nextZoom;

        OrbitalBody selectedBody = lockedBody;
        Vector3 quadrantTarget = GetQuadrantTargetPoint(selectedBody, quadrant);

        StopAllCoroutines();
        StartCoroutine(TransitionTo(() => quadrantTarget, nextZoom, focusTransitionDuration,
            () => QuadrantSelected?.Invoke(selectedBody, quadrant, quadrantTarget)));
    }

    void RestoreSuppressedOrbit()
    {
        if (orbitSuppressedBody != null)
            orbitSuppressedBody.SetOrbitFocused(false);
        orbitSuppressedBody = null;
    }

    void EnsureQuadrantLines(int count)
    {
        while (quadrantLines.Count < count)
            quadrantLines.Add(CreateLine("QuadrantBoundary_" + quadrantLines.Count.ToString("00")));

        for (int i = 0; i < quadrantLines.Count; i++)
            quadrantLines[i].enabled = i < count;
    }

    LineRenderer CreateLine(string name)
    {
        GameObject obj = new GameObject(name);
        LineRenderer line = obj.AddComponent<LineRenderer>();
        line.positionCount = 2;
        line.useWorldSpace = true;
        line.material = new Material(Shader.Find("Sprites/Default"));
        line.widthCurve = AnimationCurve.Linear(0f, 1f, 1f, 1f);
        line.numCapVertices = 2;
        line.sortingOrder = 60;
        line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        line.receiveShadows = false;
        return line;
    }

    void HandleQuadrantVisuals()
    {
        if (lockedBody == null || !CanHaveQuadrants(lockedBody))
        {
            for (int i = 0; i < quadrantLines.Count; i++)
                quadrantLines[i].enabled = false;
            return;
        }

        hoveredQuadrant = GetQuadrantUnderMouse();

        bool showCampaignSector = lockedBody == campaignTargetBody && campaignTargetQuadrant >= 0;
        float target = hoveredQuadrant >= 0 ? 1f : showCampaignSector ? 0.48f : 0.42f;
        lineAlpha = Mathf.MoveTowards(lineAlpha, target, Time.deltaTime * quadrantLineFadeSpeed);

        if (hoveredQuadrant >= 0) displayedQuadrant = hoveredQuadrant;
        else if (showCampaignSector) displayedQuadrant = campaignTargetQuadrant;
        else if (selectedQuadrant >= 0) displayedQuadrant = selectedQuadrant;
        else displayedQuadrant = -1;
        int count = Mathf.Clamp(lockedBody.data.quadrantCount, 1, 6);
        EnsureQuadrantLines(count);

        float sliceSize = 360f / count;
        Vector3 center = lockedBody.transform.position;
        // Render the boundary marks on a camera-facing plane, but only outside
        // the planet silhouette so they do not look like cuts across the sphere.
        if (cam != null)
            center.z = cam.transform.position.z + cam.nearClipPlane + 0.08f;
        else
            center.z -= lockedBody.transform.localScale.x * 0.56f;
        float planetRadius = lockedBody.transform.localScale.x * 0.5f;
        float outerRadius = planetRadius * 1.3f;
        float width = cam != null
            ? Mathf.Max(1f, quadrantLinePixelWidth) * (2f * cam.orthographicSize / Mathf.Max(1, cam.pixelHeight))
            : lockedBody.transform.localScale.x * 0.002f;

        for (int i = 0; i < count; i++)
        {
            float angle = i * sliceSize * Mathf.Deg2Rad;
            Vector3 direction = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f);
            Vector3 innerEdge = center + direction * planetRadius;
            Vector3 outerEdge = center + direction * outerRadius;
            LineRenderer line = quadrantLines[i];
            line.SetPosition(0, innerEdge);
            line.SetPosition(1, outerEdge);
            line.startWidth = width;
            line.endWidth = width;

            bool selectedEdge = displayedQuadrant >= 0 &&
                (i == displayedQuadrant || i == (displayedQuadrant + 1) % count);
            Color color = lockedBody.data.highlightColor;
            color.a = quadrantLineColor.a * lineAlpha * (selectedEdge ? 1f : 0.5f);
            line.startColor = color;
            line.endColor = color;
        }
    }

    void HandlePan()
    {
        if (isTransitioning || followTarget != null) return;

        if (Input.GetMouseButtonDown(panMouseButton))
        {
            dragOrigin = GetMouseWorldPosition();
            isDragging = true;
            if (lockedBody != null)
            {
                lockedBody.SetOrbitFocused(false);
                if (orbitSuppressedBody == lockedBody) orbitSuppressedBody = null;
            }
            lockedBody = null;
            selectedQuadrant = -1;
            displayedQuadrant = -1;
            lineAlpha = 0f;
            StopAllCoroutines();
            isTransitioning = false;
        }

        if (Input.GetMouseButton(panMouseButton) && isDragging)
        {
            Vector3 difference = dragOrigin - GetMouseWorldPosition();
            transform.position += difference;
        }

        if (Input.GetMouseButtonUp(panMouseButton))
        {
            isDragging = false;
        }
    }

    void HandleFollow()
    {
        if (followTarget != null)
        {
            // Follow after movement in the same frame so the ship stays fixed
            // on screen. Tactical transforms are near the world origin.
            Vector3 target = followTarget.position;
            transform.position = new Vector3(target.x, target.y, transform.position.z);
            return;
        }

        if (lockedBody == null || isTransitioning) return;

        if (selectedQuadrant >= 0)
        {
            Vector3 pos = lockedBody.transform.position + (Vector3)(selectedQuadrantDirection * selectedQuadrantOffset);
            transform.position = new Vector3(pos.x, pos.y, transform.position.z);
        }
        else
        {
            Vector3 pos = lockedBody.transform.position;
            transform.position = new Vector3(pos.x, pos.y, transform.position.z);
        }
    }

    void OnDestroy()
    {
        foreach (LineRenderer line in quadrantLines)
        {
            if (line != null)
            {
                if (line.material != null) Destroy(line.material);
                Destroy(line.gameObject);
            }
        }
        if (orbitSuppressedBody != null) orbitSuppressedBody.SetOrbitFocused(false);
    }
}
