using UnityEngine;
using System.Collections;

public class CameraZoom : MonoBehaviour
{
    [Header("Zoom (multiplicativo, suave)")]
    public float zoomSpeed = 0.15f;
    public float zoomSmoothSpeed = 8f;
    public float minZoom = 2f;
    public float maxZoom = 4000f;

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

    [Header("Quadrantes — linhas radiais discretas (sem preenchimento)")]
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

    private int hoveredQuadrant = -1;
    private int selectedQuadrant = -1;
    private Vector2 selectedQuadrantDirection;
    private float selectedQuadrantOffset;

    private LineRenderer lineA;
    private LineRenderer lineB;
    private float lineAlpha;
    private int displayedQuadrant = -1;

    void Start()
    {
        cam = GetComponent<Camera>();
        targetZoom = cam.orthographicSize;

        if (startFocusBody != null)
        {
            FocusOnPlanet(startFocusBody, instant: true);
        }
    }

    void Update()
    {
        HandleZoom();
        ApplyZoomSmoothing();
        HandleHover();
        HandleClick();
        HandlePan();
        HandleFollow();
        HandleQuadrantVisuals();
    }

    void HandleZoom()
    {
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

        lockedBody = body;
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

    IEnumerator TransitionTo(System.Func<Vector3> getTargetPos, float targetZoomValue)
    {
        isTransitioning = true;

        float elapsed = 0f;
        Vector3 startPos = transform.position;
        float startZoom = cam.orthographicSize;

        while (elapsed < focusTransitionDuration)
        {
            elapsed += Time.deltaTime;
            float tNorm = elapsed / focusTransitionDuration;

            Vector3 targetPos = getTargetPos();
            targetPos.z = transform.position.z;
            transform.position = Vector3.Lerp(startPos, targetPos, tNorm);
            cam.orthographicSize = Mathf.Lerp(startZoom, targetZoomValue, tNorm);

            yield return null;
        }

        isTransitioning = false;
    }

    void TryClickQuadrant(int quadrant)
    {
        int count = Mathf.Clamp(lockedBody.data.quadrantCount, 1, 6);
        float sliceSize = 360f / count;
        float bisector = (quadrant + 0.5f) * sliceSize * Mathf.Deg2Rad;

        selectedQuadrant = quadrant;
        selectedQuadrantDirection = new Vector2(Mathf.Cos(bisector), Mathf.Sin(bisector));
        selectedQuadrantOffset = GetQuadrantRadius() * quadrantCenterOffsetFactor;

        // NÃO desligamos mais a detecção de quadrante aqui — é isso que permite escolher outro depois

        float nextZoom = Mathf.Clamp(cam.orthographicSize * quadrantZoomMultiplier, minZoom, maxZoom);
        targetZoom = nextZoom;

        Vector3 QuadrantTarget() => lockedBody.transform.position + (Vector3)(selectedQuadrantDirection * selectedQuadrantOffset);

        StopAllCoroutines();
        StartCoroutine(TransitionTo(QuadrantTarget, nextZoom));
    }

    void EnsureLines()
    {
        if (lineA != null) return;

        lineA = CreateLine("QuadrantBoundaryA");
        lineB = CreateLine("QuadrantBoundaryB");
    }

    LineRenderer CreateLine(string name)
    {
        GameObject obj = new GameObject(name);
        LineRenderer line = obj.AddComponent<LineRenderer>();
        line.positionCount = 2;
        line.useWorldSpace = true;
        line.material = new Material(Shader.Find("Sprites/Default"));
        return line;
    }

    void HandleQuadrantVisuals()
    {
        if (lockedBody == null || !CanHaveQuadrants(lockedBody))
        {
            if (lineA != null) { lineA.enabled = false; lineB.enabled = false; }
            return;
        }

        hoveredQuadrant = GetQuadrantUnderMouse();

        float target = hoveredQuadrant >= 0 ? 1f : 0f;
        lineAlpha = Mathf.MoveTowards(lineAlpha, target, Time.deltaTime * quadrantLineFadeSpeed);

        if (hoveredQuadrant >= 0) displayedQuadrant = hoveredQuadrant;

        bool show = lineAlpha > 0.001f && displayedQuadrant >= 0;

        if (!show)
        {
            if (lineA != null) { lineA.enabled = false; lineB.enabled = false; }
            return;
        }

        EnsureLines();
        lineA.enabled = true;
        lineB.enabled = true;

        int count = Mathf.Clamp(lockedBody.data.quadrantCount, 1, 6);
        float sliceSize = 360f / count;
        float angleA = displayedQuadrant * sliceSize * Mathf.Deg2Rad;
        float angleB = (displayedQuadrant + 1) * sliceSize * Mathf.Deg2Rad;

        Vector3 center = lockedBody.transform.position;
        float radius = GetQuadrantRadius();

        Vector3 edgeA = center + new Vector3(Mathf.Cos(angleA), Mathf.Sin(angleA), 0f) * radius;
        Vector3 edgeB = center + new Vector3(Mathf.Cos(angleB), Mathf.Sin(angleB), 0f) * radius;

        lineA.SetPosition(0, center);
        lineA.SetPosition(1, edgeA);
        lineB.SetPosition(0, center);
        lineB.SetPosition(1, edgeB);

        float width = quadrantLinePixelWidth * cam.orthographicSize * 0.0015f;
        Color c = quadrantLineColor;
        c.a = quadrantLineColor.a * lineAlpha;

        lineA.startWidth = width; lineA.endWidth = width;
        lineB.startWidth = width; lineB.endWidth = width;
        lineA.startColor = c; lineA.endColor = c;
        lineB.startColor = c; lineB.endColor = c;
    }

    void HandlePan()
    {
        if (Input.GetMouseButtonDown(panMouseButton))
        {
            dragOrigin = GetMouseWorldPosition();
            isDragging = true;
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
}