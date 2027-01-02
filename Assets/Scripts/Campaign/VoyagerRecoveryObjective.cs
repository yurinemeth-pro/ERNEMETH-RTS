using System.Collections.Generic;
using UnityEngine;

public class VoyagerRecoveryObjective : MonoBehaviour
{
    private sealed class CaptureZone
    {
        public Transform center;
        public float radius;
        public LineRenderer ring;
        public Material material;
        public bool playerInside;
        public float pulsePhase;
    }

    private sealed class CapsuleFlight
    {
        public Transform transform;
        public TrailRenderer trail;
        public Vector3 destination;
        public float speed;
    }

    private readonly List<CaptureZone> captureZones = new List<CaptureZone>(3);
    private readonly List<CapsuleFlight> capsules = new List<CapsuleFlight>(2);

    private PlayerShipController player;
    private Transform debrisField;
    private Transform unitRoot;
    private Sprite capsuleSprite;
    private float arenaHeight;
    private Vector2 returnDirection;
    private float mainDataProgress;
    private float capsuleAssemblyProgress;
    public float RingOpacity { get; set; } = 1f;
    private bool interactionsEnabled;
    private bool capsuleLaunched;
    private bool capsuleArrived;
    private bool retreatRequested;
    private bool escapeComplete;
    private Material capsuleTrailMaterial;

    public float MainDataProgress => Mathf.Clamp01(mainDataProgress);
    public float CapsuleAssemblyProgress => Mathf.Clamp01(capsuleAssemblyProgress);
    public float CaptureRadius
    {
        get
        {
            float radius = 0f;
            foreach (CaptureZone zone in captureZones) radius = Mathf.Max(radius, zone.radius);
            return radius;
        }
    }
    public bool IsInCaptureRange { get; private set; }
    public bool MainDataRecovered => mainDataProgress >= 1f;
    public bool CapsuleReady => capsuleAssemblyProgress >= 1f;
    public bool CapsuleLaunched => capsuleLaunched;
    public bool CapsuleArrived => capsuleArrived;
    public bool RetreatRequested => retreatRequested;
    public bool EscapeComplete => escapeComplete;

    public void Configure(PlayerShipController scout, Transform field, Transform[] debrisClusters,
        float[] captureRadiusMultipliers, Transform worldRoot, Sprite dataCapsuleSprite,
        float localArenaHeight, Vector2 directionToEarth)
    {
        player = scout;
        debrisField = field;
        unitRoot = worldRoot;
        capsuleSprite = dataCapsuleSprite;
        arenaHeight = Mathf.Max(1f, localArenaHeight);
        returnDirection = directionToEarth.sqrMagnitude > 0.001f
            ? directionToEarth.normalized
            : Vector2.left;

        if (debrisClusters == null || captureRadiusMultipliers == null) return;
        int zoneCount = Mathf.Min(debrisClusters.Length, captureRadiusMultipliers.Length);
        for (int i = 0; i < zoneCount; i++)
        {
            if (debrisClusters[i] == null) continue;

            CaptureZone zone = new CaptureZone
            {
                center = debrisClusters[i],
                radius = arenaHeight * Mathf.Max(0.1f, captureRadiusMultipliers[i]),
                pulsePhase = i * 2.1f
            };
            CreateCaptureRing(zone, i);
            captureZones.Add(zone);
        }
    }

    public void SetInteractionsEnabled(bool enabled)
    {
        interactionsEnabled = enabled;
    }

    public bool IsNearCaptureZone(float margin)
    {
        if (player == null) return false;

        foreach (CaptureZone zone in captureZones)
        {
            if (zone.center == null) continue;
            if (Vector2.Distance(player.transform.position, zone.center.position) <= zone.radius + margin)
                return true;
        }
        return false;
    }

    void Update()
    {
        if (player == null || debrisField == null) return;

        IsInCaptureRange = false;
        foreach (CaptureZone zone in captureZones)
        {
            if (zone.center == null) continue;
            zone.playerInside = Vector2.Distance(player.transform.position, zone.center.position) <= zone.radius;
            IsInCaptureRange |= zone.playerInside;
            UpdateCaptureRing(zone);
        }
        UpdateCapsuleFlights();

        if (!interactionsEnabled || !player.IsOperational) return;

        if (!MainDataRecovered)
        {
            if (IsInCaptureRange)
                mainDataProgress = Mathf.Min(1f, mainDataProgress + Time.deltaTime / 24f);
            return;
        }

        if (!CapsuleReady)
        {
            if (IsInCaptureRange)
                capsuleAssemblyProgress = Mathf.Min(1f, capsuleAssemblyProgress + Time.deltaTime / 4.5f);
            return;
        }

        if (!capsuleLaunched && Input.GetKeyDown(KeyCode.E))
            LaunchCapsule();

        if (capsuleLaunched && !retreatRequested && Input.GetKeyDown(KeyCode.R))
            retreatRequested = true;

        float distanceFromField = Vector2.Distance(player.transform.position, debrisField.position);
        if (retreatRequested && distanceFromField >= arenaHeight * 1.8f)
            escapeComplete = true;
    }

    void LaunchCapsule()
    {
        Vector3 launchPosition = player.transform.position + player.transform.up * player.CollisionRadius * 1.5f;
        launchPosition.z = player.transform.position.z - 0.1f;
        GameObject capsule = new GameObject("VoyagerRecoveryCapsule");
        capsule.layer = unitRoot.gameObject.layer;
        capsule.transform.SetParent(unitRoot, true);
        capsule.transform.position = launchPosition;
        capsule.transform.localScale = Vector3.one * arenaHeight * 0.009f;

        SpriteRenderer renderer = capsule.AddComponent<SpriteRenderer>();
        renderer.sprite = capsuleSprite;
        renderer.color = GameUITheme.Accent;
        renderer.sortingOrder = 45;

        GameObject trailObject = new GameObject("CapsuleCometTail");
        trailObject.layer = unitRoot.gameObject.layer;
        trailObject.transform.SetParent(unitRoot, true);
        trailObject.transform.position = launchPosition;
        TrailRenderer trail = trailObject.AddComponent<TrailRenderer>();
        trail.time = 2.2f;
        trail.minVertexDistance = arenaHeight * 0.003f;
        trail.widthMultiplier = arenaHeight * 0.00045f;
        trail.widthCurve = new AnimationCurve(new Keyframe(0f, 0.55f), new Keyframe(0.22f, 0.32f), new Keyframe(1f, 0f));
        Gradient gradient = new Gradient();
        gradient.SetKeys(
            new[] { new GradientColorKey(renderer.color, 0f), new GradientColorKey(GameUITheme.Blue, 1f) },
            new[] { new GradientAlphaKey(0.55f, 0f), new GradientAlphaKey(0.25f, 0.45f), new GradientAlphaKey(0f, 1f) });
        trail.colorGradient = gradient;
        if (capsuleTrailMaterial == null)
            capsuleTrailMaterial = new Material(Shader.Find("Sprites/Default"));
        trail.material = capsuleTrailMaterial;
        trail.sortingOrder = 44;

        Vector3 direction = new Vector3(returnDirection.x, returnDirection.y, 0f);
        capsules.Add(new CapsuleFlight
        {
            transform = capsule.transform,
            trail = trail,
            destination = launchPosition + direction * arenaHeight * 2.4f,
            speed = arenaHeight * 0.35f
        });
        capsuleLaunched = true;
    }

    void UpdateCapsuleFlights()
    {
        for (int i = capsules.Count - 1; i >= 0; i--)
        {
            CapsuleFlight flight = capsules[i];
            if (flight.transform == null)
            {
                capsules.RemoveAt(i);
                continue;
            }

            flight.transform.position = Vector3.MoveTowards(flight.transform.position,
                flight.destination, flight.speed * Time.deltaTime);
            if (flight.trail != null)
                flight.trail.transform.position = flight.transform.position;

            if ((flight.transform.position - flight.destination).sqrMagnitude > 0.25f) continue;

            capsuleArrived = true;
            if (flight.trail != null) Destroy(flight.trail.gameObject);
            Destroy(flight.transform.gameObject);
            capsules.RemoveAt(i);
        }
    }

    void CreateCaptureRing(CaptureZone zone, int index)
    {
        GameObject ringObject = new GameObject("VoyagerCaptureZone_" + (index + 1).ToString("00"));
        ringObject.layer = unitRoot.gameObject.layer;
        ringObject.transform.SetParent(unitRoot, true);
        zone.ring = ringObject.AddComponent<LineRenderer>();
        zone.ring.useWorldSpace = true;
        zone.ring.loop = true;
        zone.ring.positionCount = 72;
        zone.material = new Material(Shader.Find("Sprites/Default"));
        zone.ring.material = zone.material;
        zone.ring.sortingOrder = 38;
        UpdateCaptureRing(zone);
    }

    void UpdateCaptureRing(CaptureZone zone)
    {
        if (zone.ring == null || zone.center == null) return;

        Vector3 center = zone.center.position;
        center.z = player != null ? player.transform.position.z - 0.08f : center.z;
        for (int i = 0; i < zone.ring.positionCount; i++)
        {
            float angle = i * Mathf.PI * 2f / zone.ring.positionCount;
            zone.ring.SetPosition(i, center + new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f) * zone.radius);
        }

        Color baseColor = zone.playerInside ? GameUITheme.Accent : GameUITheme.Blue;
        float pulse = Mathf.Sin(Time.unscaledTime * 0.78f + zone.pulsePhase);
        float visibility = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(-0.5f, 0.88f, pulse));
        baseColor.a = (zone.playerInside ? 0.48f : 0.22f) * visibility * RingOpacity;
        zone.ring.enabled = visibility > 0.02f;
        zone.ring.startColor = baseColor;
        zone.ring.endColor = baseColor;
        zone.ring.startWidth = arenaHeight * 0.0007f;
        zone.ring.endWidth = zone.ring.startWidth;
    }

    void OnDestroy()
    {
        foreach (CaptureZone zone in captureZones)
        {
            if (zone.ring != null) Destroy(zone.ring.gameObject);
            if (zone.material != null) Destroy(zone.material);
        }
        if (capsuleTrailMaterial != null) Destroy(capsuleTrailMaterial);
    }
}
