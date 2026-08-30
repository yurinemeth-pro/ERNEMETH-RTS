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

    [Header("Foco em planeta (clique)")]
    public Transform referencePlanet;
    public float zoomPadding = 1.6f;
    public float focusTransitionDuration = 1f;

    [Header("Tolerância de clique/hover (ajustável)")]
    public float bodyToleranceMultiplier = 1.2f;
    public float bodyMinTolerranceFactor = 0.04f;
    public float ringToleranceFactor = 0.03f;
    public float ringMinTolerance = 0.6f;

    [Header("Quadrantes (espaço próximo do planeta travado)")]
    private const float quadrantRadiusMultiplier = 1f; // reduzido — ajuste aqui direto no código se precisar
    public float quadrantZoomMultiplier = 0.35f;
    public float quadrantCenterOffsetFactor = 0.55f;
    public Color quadrantFogColor = new Color(1f, 0.85f, 0.3f, 1f);
    [Range(0f, 1f)] public float quadrantFogMaxAlpha = 0.22f;
    public float quadrantFogFadeSpeed = 6f;

    private Camera cam;
    private float targetZoom;
    private bool isTransitioning;

    private Vector3 dragOrigin;
    private bool isDragging;
    private OrbitalBody lockedBody;
    private OrbitalBody hoveredBody;

    private bool quadrantModeActive;
    private int hoveredQuadrant = -1;
    private int selectedQuadrant = -1;
    private Vector2 selectedQuadrantDirection;
    private float selectedQuadrantOffset;

    private GameObject fogObj;
    private Mesh fogMesh;
    private MeshRenderer fogRenderer;
    private float fogAlpha;
    private int fogDisplayedQuadrant = -1;

    void Start()
    {
        cam = GetComponent<Camera>();
        targetZoom = cam.orthographicSize;
    }

    void Update()
    {
        HandleZoom();
        ApplyZoomSmoothing();
        HandleHover();
        HandleClick();
        HandlePan();
        HandleFollow();
        HandleQuadrants();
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
        // Hover de planetas fica pausado só quando o mouse está DENTRO da faixa de quadrante ativa —
        // fora dela, continua podendo destacar outros corpos normalmente.
        if (quadrantModeActive && GetQuadrantUnderMouse() >= 0)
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

        if (quadrantModeActive)
        {
            int q = GetQuadrantUnderMouse();
            if (q >= 0)
            {
                TryClickQuadrant(q);
                return;
            }
            // clique fora da faixa: não intercepta — cai pra lógica normal abaixo,
            // permitindo trocar de planeta mesmo com quadrantes ativos.
        }

        OrbitalBody closest = FindClosestBodyToMouse(lockedBody);
        if (closest != null)
        {
            FocusOnPlanet(closest);
        }
    }

    void FocusOnPlanet(OrbitalBody body)
    {
        if (hoveredBody != null)
        {
            hoveredBody.SetHighlighted(false);
            hoveredBody = null;
        }

        ResetQuadrantState();

        lockedBody = body;

        float focusZoom = referencePlanet != null
            ? referencePlanet.localScale.x * zoomPadding
            : cam.orthographicSize;

        focusZoom = Mathf.Clamp(focusZoom, minZoom, maxZoom);
        targetZoom = focusZoom;

        StopAllCoroutines();
        StartCoroutine(TransitionTo(() => lockedBody.transform.position, focusZoom, () =>
        {
            quadrantModeActive = CanHaveQuadrants(lockedBody);
        }));
    }

    IEnumerator TransitionTo(System.Func<Vector3> getTargetPos, float targetZoomValue, System.Action onComplete)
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
        onComplete?.Invoke();
    }

    float GetQuadrantRadius()
    {
        if (lockedBody == null) return 0f;
        return lockedBody.transform.localScale.x * quadrantRadiusMultiplier;
    }

    void EnsureFogObject()
    {
        if (fogObj != null) return;

        fogObj = new GameObject("QuadrantFog");
        MeshFilter mf = fogObj.AddComponent<MeshFilter>();
        fogRenderer = fogObj.AddComponent<MeshRenderer>();
        fogMesh = new Mesh();
        mf.mesh = fogMesh;
        fogRenderer.material = new Material(Shader.Find("Sprites/Default"));
    }

        void UpdateFogMesh(int quadrantIndex)
    {
        if (lockedBody == null || quadrantIndex < 0) return;

        int count = Mathf.Clamp(lockedBody.data.quadrantCount, 1, 6);
        float sliceSize = 360f / count;
        float startAngle = quadrantIndex * sliceSize * Mathf.Deg2Rad;
        float endAngle = (quadrantIndex + 1) * sliceSize * Mathf.Deg2Rad;
        float radius = GetQuadrantRadius();

        const int arcSegments = 16;
        Vector3[] vertices = new Vector3[arcSegments + 2];
        Color[] colors = new Color[arcSegments + 2];
        int[] triangles = new int[arcSegments * 3];

        vertices[0] = Vector3.zero;
        colors[0] = new Color(quadrantFogColor.r, quadrantFogColor.g, quadrantFogColor.b, fogAlpha * 0.3f);

        for (int i = 0; i <= arcSegments; i++)
        {
            float t = (float)i / arcSegments;
            float angle = Mathf.Lerp(startAngle, endAngle, t);
            vertices[i + 1] = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f) * radius;
            colors[i + 1] = new Color(quadrantFogColor.r, quadrantFogColor.g, quadrantFogColor.b, fogAlpha);
        }

        for (int i = 0; i < arcSegments; i++)
        {
            triangles[i * 3] = 0;
            triangles[i * 3 + 1] = i + 1;
            triangles[i * 3 + 2] = i + 2;
        }

        fogMesh.Clear();
        fogMesh.vertices = vertices;
        fogMesh.colors = colors;
        fogMesh.triangles = triangles;
        fogMesh.RecalculateBounds();

        fogObj.transform.position = lockedBody.transform.position;
    }

    void HandleQuadrants()
    {
        if (lockedBody == null) return;

        hoveredQuadrant = quadrantModeActive ? GetQuadrantUnderMouse() : -1;

        float target = hoveredQuadrant >= 0 ? quadrantFogMaxAlpha : 0f;
        fogAlpha = Mathf.MoveTowards(fogAlpha, target, Time.deltaTime * quadrantFogFadeSpeed);

        if (hoveredQuadrant >= 0) fogDisplayedQuadrant = hoveredQuadrant;

        bool shouldShow = fogAlpha > 0.001f && fogDisplayedQuadrant >= 0;

        if (shouldShow)
        {
            EnsureFogObject();
            fogRenderer.enabled = true;
            UpdateFogMesh(fogDisplayedQuadrant);
        }
        else if (fogRenderer != null)
        {
            fogRenderer.enabled = false;
        }
    }

    void TryClickQuadrant(int quadrant)
    {
        int count = Mathf.Clamp(lockedBody.data.quadrantCount, 1, 6);
        float sliceSize = 360f / count;
        float bisector = (quadrant + 0.5f) * sliceSize * Mathf.Deg2Rad;

        selectedQuadrant = quadrant;
        selectedQuadrantDirection = new Vector2(Mathf.Cos(bisector), Mathf.Sin(bisector));
        selectedQuadrantOffset = GetQuadrantRadius() * quadrantCenterOffsetFactor;

        quadrantModeActive = false;

        if (fogRenderer != null) fogRenderer.enabled = false;
        fogAlpha = 0f;

        float nextZoom = Mathf.Clamp(cam.orthographicSize * quadrantZoomMultiplier, minZoom, maxZoom);
        targetZoom = nextZoom;

        Vector3 QuadrantTarget() => lockedBody.transform.position + (Vector3)(selectedQuadrantDirection * selectedQuadrantOffset);

        StopAllCoroutines();
        StartCoroutine(TransitionTo(QuadrantTarget, nextZoom, () =>
        {
            Debug.Log(lockedBody.data.bodyName + " — Quadrante " + selectedQuadrant + " selecionado");
        }));
    }

    void ResetQuadrantState()
    {
        quadrantModeActive = false;
        hoveredQuadrant = -1;
        selectedQuadrant = -1;
        fogDisplayedQuadrant = -1;
        fogAlpha = 0f;
        if (fogRenderer != null) fogRenderer.enabled = false;
    }

    void HandlePan()
    {
        if (Input.GetMouseButtonDown(panMouseButton))
        {
            dragOrigin = GetMouseWorldPosition();
            isDragging = true;
            lockedBody = null;
            ResetQuadrantState();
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

    bool CanHaveQuadrants(OrbitalBody body)
    {
        return body != null && !(body.data is StarData);
    }
}