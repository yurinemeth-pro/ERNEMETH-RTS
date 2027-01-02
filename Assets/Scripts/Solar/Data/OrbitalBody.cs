using UnityEngine;

public class OrbitalBody : MonoBehaviour
{
    public CelestialBodyData data;
    public GameClock clock;
    public SolarSystemSettings settings;

    [Header("Hierarquia orbital")]
    public Transform orbitCenter;

    [Header("Linha de órbita")]
    public float orbitLinePixelWidth = 2f;
    public int orbitSegments = 200;

    [Header("Seleção (destaque)")]
    public float orbitHighlightPixelWidth = 5f;
    public float highlightFadeSpeed = 4f;
    public float markerPixelSize = 15f;
    [Range(0f, 1f)] public float markerMaxOpacity = 0.5f;

    public float MapOpacity { get; set; } = 1f;
    private OrbitalBody parentBody;
    public float OrbitRadiusWorld { get; private set; }
    public Vector3 OrbitCenterPosition => orbitCenter != null ? orbitCenter.position : Vector3.zero;

    public Vector3 GetOrbitPositionAtDate(System.DateTime date)
    {
        if (orbitData == null || settings == null) return transform.position;

        System.DateTime epoch = clock != null
            ? new System.DateTime(clock.startYear, clock.startMonth, clock.startDay)
            : date;
        double daysElapsed = (date - epoch).TotalDays;
        float degreesPerDay = orbitData.orbitalPeriodDays > 0f
            ? 360f / orbitData.orbitalPeriodDays
            : 0f;
        float angle = (orbitData.startingAngleDegrees + (float)(degreesPerDay * daysElapsed)) * Mathf.Deg2Rad;
        float radius = orbitData.orbitalRadiusAU * settings.unitsPerAU;
        Vector3 center = Vector3.zero;
        if (orbitCenter != null)
            center = parentBody != null ? parentBody.GetOrbitPositionAtDate(date) : orbitCenter.position;
        return center + new Vector3(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius, 0f);
    }

    private LineRenderer orbitLine;
    private LineRenderer highlightLine;
    private LineRenderer focusVignetteLine;
    private MeshRenderer markerRenderer;
    private Material markerMaterial;
    private Camera mainCam;
    private Renderer rend;
    private bool isHighlighted;
    private bool orbitIsFocused;
    private float highlightAmount;
    private float focusVignetteAmount;
    private float orbitVisibility = 1f;
    private OrbitingBodyData orbitData;

    void GenerateSphere(int resolution)
    {
        Mesh mesh = new Mesh();
        int lat = resolution;
        int lon = resolution * 2;

        Vector3[] vertices = new Vector3[(lat + 1) * (lon + 1)];
        Vector2[] uv = new Vector2[vertices.Length];
        int index = 0;

        for (int y = 0; y <= lat; y++)
        {
            float theta = y * Mathf.PI / lat;
            for (int x = 0; x <= lon; x++)
            {
                float phi = x * 2 * Mathf.PI / lon;
                vertices[index] = new Vector3(
                    Mathf.Sin(theta) * Mathf.Cos(phi),
                    Mathf.Sin(theta) * Mathf.Sin(phi),
                    Mathf.Cos(theta)
                ) * 0.5f;
                uv[index] = new Vector2((float)x / lon, (float)y / lat);
                index++;
            }
        }

        int[] triangles = new int[lat * lon * 6];
        int t = 0;
        for (int y = 0; y < lat; y++)
        {
            for (int x = 0; x < lon; x++)
            {
                int curr = y * (lon + 1) + x;
                int next = curr + lon + 1;
                triangles[t++] = curr; triangles[t++] = next; triangles[t++] = curr + 1;
                triangles[t++] = curr + 1; triangles[t++] = next; triangles[t++] = next + 1;
            }
        }

        if (vertices.Length > 65000)
        mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32; 

        mesh.vertices = vertices;
        mesh.uv = uv;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();

        GetComponent<MeshFilter>().mesh = mesh;
    }
  

    LineRenderer CreateLineObject(string objName)
    {
        GameObject obj = new GameObject(objName);
        LineRenderer line = obj.AddComponent<LineRenderer>();
        line.loop = true;
        line.useWorldSpace = true;
        line.material = new Material(Shader.Find("Sprites/Default"));
        return line;
    }

    Mesh BuildFilledCircleMesh(int segments)
    {
        Mesh mesh = new Mesh();

        Vector3[] vertices = new Vector3[segments + 1];
        int[] triangles = new int[segments * 3];

        vertices[0] = Vector3.zero; // centro

        for (int i = 0; i < segments; i++)
        {
            float angle = ((float)i / segments) * 360f * Mathf.Deg2Rad;
            vertices[i + 1] = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f) * 0.5f; // raio 0.5 (diâmetro 1)
        }

        for (int i = 0; i < segments; i++)
        {
            int current = i + 1;
            int next = (i + 1) % segments + 1;

            triangles[i * 3] = 0;
            triangles[i * 3 + 1] = current;
            triangles[i * 3 + 2] = next;
        }

        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();

        return mesh;
    }

    void CreateMarker()
    {
        GameObject obj = new GameObject(data.bodyName + "_Marker");
        MeshFilter mf = obj.AddComponent<MeshFilter>();
        markerRenderer = obj.AddComponent<MeshRenderer>();

        mf.mesh = BuildFilledCircleMesh(40);

        markerMaterial = new Material(Shader.Find("Sprites/Default"));
        markerRenderer.material = markerMaterial;
        markerRenderer.sortingOrder = 5;

        markerRenderer.enabled = false;
    }

    void Start()
    {
        if (orbitCenter != null) parentBody = orbitCenter.GetComponent<OrbitalBody>();
        GenerateSphere(data.sphereResolution);
        rend = GetComponent<Renderer>();

        if (rend != null)
        {
            rend.material.EnableKeyword("_EMISSION");
        }

        if (data is StarData starData && rend != null)
        {
            gameObject.AddComponent<StarGlow>().Initialize(starData, rend);
            GameObject raysObj = new GameObject(data.bodyName + "_Rays");
            raysObj.transform.SetParent(transform, false);
            raysObj.AddComponent<SunRays>().Initialize(starData);
        }

        orbitData = data as OrbitingBodyData;
        OrbitRadiusWorld = orbitData != null ? orbitData.orbitalRadiusAU * settings.unitsPerAU : 0f;

        if (orbitData != null)
        {
            orbitLine = CreateLineObject(data.bodyName + "_OrbitLine");
            orbitLine.positionCount = orbitSegments;

            highlightLine = CreateLineObject(data.bodyName + "_OrbitHighlight");
            highlightLine.positionCount = orbitSegments;

            focusVignetteLine = CreateLineObject(data.bodyName + "_FocusVignette");
            focusVignetteLine.positionCount = orbitSegments;
            focusVignetteLine.sortingOrder = 18;
        }
        else
        {
            transform.position = Vector3.zero;
        }

        CreateMarker();

        float diameter = settings.useRealisticScale
            ? data.realDiameterAU * settings.unitsPerAU
            : data.visualDiameter * settings.sizeMultiplier;
        transform.localScale = new Vector3(diameter, diameter, 1f);

        mainCam = Camera.main;
    }

    void Update()
    {
        if (data == null || clock == null) return;

        double daysElapsed = (clock.CurrentDate - new System.DateTime(clock.startYear, clock.startMonth, clock.startDay)).TotalDays;

        if (clock == null || !clock.IsCinematicTimeline)
        {
            float rotationDegreesPerDay = data.rotationPeriodHours > 0f
                ? 360f / (data.rotationPeriodHours / 24f)
                : 0f;
            float currentRotation = (float)(rotationDegreesPerDay * daysElapsed) % 360f;
            transform.rotation = Quaternion.Euler(0f, 0f, currentRotation);
        }

        if (orbitData != null)
        {
            Vector3 orbitPosition = GetOrbitPositionAtDate(clock.CurrentDate);
            transform.position = new Vector3(orbitPosition.x, orbitPosition.y, transform.position.z);
        }

        float target = isHighlighted ? 1f : 0f;
        highlightAmount = Mathf.MoveTowards(highlightAmount, target, Time.deltaTime * highlightFadeSpeed);
        float focusTarget = orbitIsFocused ? 1f : 0f;
        focusVignetteAmount = Mathf.MoveTowards(focusVignetteAmount, focusTarget, Time.deltaTime * highlightFadeSpeed);
        float orbitTarget = orbitIsFocused ? 0f : 1f;
        orbitVisibility = Mathf.MoveTowards(orbitVisibility, orbitTarget, Time.deltaTime * highlightFadeSpeed);

        if (rend != null && !(data is StarData))
        {
            Color emissive = Color.Lerp(Color.black, data.highlightColor * 0.6f, highlightAmount);
            rend.material.SetColor("_EmissionColor", emissive);
        }

        if (mainCam == null) return;

        Vector3 centerPos = orbitCenter != null ? orbitCenter.position : Vector3.zero;
        if (parentBody != null) centerPos = parentBody.GetOrbitPositionAtDate(clock.CurrentDate);

        if (orbitData != null && orbitLine != null)
        {
            UpdateCirclePoints(orbitLine, centerPos, OrbitRadiusWorld, orbitSegments);

            float width = orbitLinePixelWidth * mainCam.orthographicSize * 0.0015f;
            orbitLine.startWidth = width;
            orbitLine.endWidth = width;
            Color lineColor = new Color(1f, 1f, 1f, settings.orbitLineOpacity * orbitVisibility * MapOpacity);
            orbitLine.startColor = lineColor;
            orbitLine.endColor = lineColor;
            orbitLine.enabled = orbitVisibility > 0.001f;
        }

        if (highlightLine != null)
        {
            bool visible = highlightAmount > 0.001f && !orbitIsFocused;
            highlightLine.enabled = visible;

            if (visible)
            {
                UpdateCirclePoints(highlightLine, centerPos, OrbitRadiusWorld, orbitSegments);

                float hWidth = orbitHighlightPixelWidth * mainCam.orthographicSize * 0.0015f;
                highlightLine.startWidth = hWidth;
                highlightLine.endWidth = hWidth;

                Color hColor = data.highlightColor;
                hColor.a = highlightAmount;
                highlightLine.startColor = hColor;
                highlightLine.endColor = hColor;
            }
        }

        if (focusVignetteLine != null)
        {
            focusVignetteLine.enabled = focusVignetteAmount > 0.001f;
            if (focusVignetteLine.enabled)
            {
                float diameter = transform.localScale.x;
                float width = mainCam.orthographicSize * 0.0024f;
                Vector3 focusCenter = transform.position;
                focusCenter.z = mainCam.transform.position.z + mainCam.nearClipPlane + .1f;
                UpdateCirclePoints(focusVignetteLine, focusCenter, Mathf.Max(diameter * .5f, width * 8f) + width * .5f, orbitSegments);
                focusVignetteLine.startWidth = width;
                focusVignetteLine.endWidth = width;

                Color focusColor = Color.Lerp(data.highlightColor, Color.cyan, .55f);
                focusColor.a = focusVignetteAmount * .75f * Mathf.SmoothStep(0, 1,
                    Mathf.InverseLerp(.33f, .06f, diameter / (2 * mainCam.orthographicSize)));
                focusVignetteLine.startColor = focusColor;
                focusVignetteLine.endColor = focusColor;
            }
        }

        // Marcador circular preenchido, tamanho constante na tela
        if (markerRenderer != null)
        {
            float projectedPlanetPixels = mainCam != null
                ? transform.localScale.x * mainCam.pixelHeight /
                    (2f * Mathf.Max(0.01f, mainCam.orthographicSize))
                : float.MaxValue;
            bool showHighlight = highlightAmount > 0.001f;
            bool showDistantColor = orbitData != null && projectedPlanetPixels < 8f;
            bool visible = showHighlight || showDistantColor;
            markerRenderer.enabled = visible;

            if (visible)
            {
                float markerPixels = showHighlight ? markerPixelSize : 4f;
                float markerDiameter = mainCam != null
                    ? markerPixels * (2f * mainCam.orthographicSize / Mathf.Max(1, mainCam.pixelHeight))
                    : markerPixels * 0.01f;
                float markerZ = mainCam != null && showDistantColor
                    ? mainCam.transform.position.z + mainCam.nearClipPlane + 0.08f
                    : transform.position.z - transform.localScale.x * 0.56f;
                markerRenderer.transform.position = new Vector3(transform.position.x, transform.position.y, markerZ);
                markerRenderer.transform.localScale = Vector3.one * markerDiameter;

                Color mColor = data.highlightColor;
                mColor.a = showHighlight ? highlightAmount * markerMaxOpacity :
                    .9f * (1f - Mathf.InverseLerp(4f, 8f, projectedPlanetPixels)) * (orbitIsFocused ? 1f : MapOpacity);
                markerMaterial.color = mColor;
            }
        }
    }

    void UpdateCirclePoints(LineRenderer line, Vector3 center, float radius, int segments)
    {
        for (int i = 0; i < segments; i++)
        {
            float angle = ((float)i / segments) * 360f * Mathf.Deg2Rad;
            Vector3 point = center + new Vector3(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius, 0f);
            line.SetPosition(i, point);
        }
    }

    public void SetHighlighted(bool state)
    {
        isHighlighted = state;
    }

    public void SetOrbitFocused(bool state)
    {
        orbitIsFocused = state;
        if (state) focusVignetteAmount = 1;
    }

    void OnDestroy()
    {
        DestroyLineObject(orbitLine);
        DestroyLineObject(highlightLine);
        DestroyLineObject(focusVignetteLine);
        if (markerRenderer != null)
        {
            MeshFilter markerFilter = markerRenderer.GetComponent<MeshFilter>();
            if (markerFilter != null && markerFilter.mesh != null) Destroy(markerFilter.mesh);
            Destroy(markerRenderer.gameObject);
        }
        if (markerMaterial != null) Destroy(markerMaterial);
    }

    void DestroyLineObject(LineRenderer line)
    {
        if (line == null) return;
        if (line.material != null) Destroy(line.material);
        Destroy(line.gameObject);
    }
}
