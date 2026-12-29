using UnityEngine;
using System.Collections.Generic;

public class EnemyUnit : MonoBehaviour
{
    private static readonly List<EnemyUnit> ActiveUnits = new List<EnemyUnit>();
    private int registryIndex = -1;
    [Header("Patrol")]
    public float patrolRadius = 3f;
    public Transform stimulus;

    [Header("Optional test target")]
    public Transform attackTarget;
    public float attackRange = 0.7f;
    public float attackDamage = 1f;
    public float attackInterval = 0.8f;

    [Header("Movement")]
    public float maxSpeed = 3f;
    public float attractionStrength = 1f;
    public float jitterStrength = 0.5f;
    public float chaosResistance;

    private PrecisePosition2D position;
    private PrecisePosition2D previousTarget;
    private Vector2 velocity;
    private Vector2 approachOffset;
    private Vector2 departureDirection;
    private float patrolPhase;
    private float nextSpasmTime;
    private float nextSeparationTime;
    private float nextAttackTime;
    private float departureUntil;
    private bool departing;
    private bool hasPreviousTarget;
    private bool kamikazeMode;
    private bool kamikazeActive = true;
    private PlayerShipController playerTarget;
    private EnemyCombatTarget combatTarget;
    private float detectionRange;
    private float contactRange;
    private float contactDamage;
    private int contactsToDestroy;
    private int contactsMade;

    private SpriteRenderer visualRenderer;
    private Camera visualCamera;
    private Sprite closeRangeSprite;
    private Sprite distantSprite;
    private float baseVisualDiameter;
    private float detailedSpriteMinPixels = 18f;
    private float dotDiameterPixels = 4f;
    private float nextVisualRefresh;
    private bool visualLodEnabled;
    private bool spriteFacesRight;
    private Color closeRangeColor = Color.white;
    private Color distantColor = Color.white;

    void OnEnable()
    {
        position = new PrecisePosition2D(transform.position);
        registryIndex = ActiveUnits.Count;
        ActiveUnits.Add(this);
    }

    void OnDisable()
    {
        if (registryIndex < 0 || registryIndex >= ActiveUnits.Count) return;
        int last = ActiveUnits.Count - 1;
        EnemyUnit moved = ActiveUnits[last];
        ActiveUnits[registryIndex] = moved;
        moved.registryIndex = registryIndex;
        ActiveUnits.RemoveAt(last);
        registryIndex = -1;
    }

    void Start()
    {
        chaosResistance = Random.Range(0.8f, 1.2f);
        patrolPhase = Random.Range(0f, Mathf.PI * 2f);
        float angle = Random.Range(0f, Mathf.PI * 2f);
        approachOffset = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
        velocity = approachOffset * maxSpeed * Random.Range(0.05f, 0.2f);
        nextSpasmTime = Time.time + Random.Range(0.5f, 1.5f);
        nextSeparationTime = Time.time + Random.Range(15f, 25f) / 60f;
        CacheCombatTarget();
    }

    public void SetKamikazeActive(bool active)
    {
        kamikazeActive = active;
    }

    public void ConfigureTargets(Transform stimulusTarget, Transform targetToAttack)
    {
        stimulus = stimulusTarget;
        attackTarget = targetToAttack;
        CacheCombatTarget();
    }

    public void ConfigureKamikaze(PlayerShipController target, Transform nest, float awarenessRange,
        float collisionRange, float movementSpeed, int hitsToDestroy = 2, float damagePerContact = 10f)
    {
        playerTarget = target;
        stimulus = nest;
        attackTarget = target != null ? target.transform : null;
        detectionRange = Mathf.Max(collisionRange, awarenessRange);
        contactRange = Mathf.Max(0.1f, collisionRange);
        maxSpeed = Mathf.Max(0.1f, movementSpeed);
        contactsToDestroy = Mathf.Max(1, hitsToDestroy);
        contactDamage = Mathf.Max(0f, damagePerContact);
        kamikazeMode = true;
        CacheCombatTarget();
    }

    public void ConfigureVisualLod(Camera viewCamera, Sprite detailedSprite, Sprite dotSprite,
        float unitDiameter, Color detailedTint, Color dotTint,
        bool spriteForwardIsRight, float detailedSpriteMinPixels, float dotPixelDiameter)
    {
        visualCamera = viewCamera;
        closeRangeSprite = detailedSprite;
        distantSprite = dotSprite;
        baseVisualDiameter = Mathf.Max(0.01f, unitDiameter);
        this.detailedSpriteMinPixels = Mathf.Max(1f, detailedSpriteMinPixels);
        dotDiameterPixels = Mathf.Max(1f, dotPixelDiameter);
        closeRangeColor = detailedTint;
        distantColor = dotTint;
        spriteFacesRight = spriteForwardIsRight;
        visualRenderer = GetComponent<SpriteRenderer>();
        visualLodEnabled = visualRenderer != null && visualCamera != null &&
            closeRangeSprite != null && distantSprite != null;
    }

    void CacheCombatTarget()
    {
        combatTarget = attackTarget != null ? attackTarget.GetComponent<EnemyCombatTarget>() : null;
    }

    void Update()
    {
        float deltaTime = Time.deltaTime;
        if (deltaTime <= 0f || (kamikazeMode && !kamikazeActive)) return;

        bool hasTarget = attackTarget != null &&
            (kamikazeMode ? playerTarget != null && playerTarget.IsOperational :
                combatTarget == null || combatTarget.currentHealth > 0f);
        PrecisePosition2D targetPosition = hasTarget
            ? (kamikazeMode ? playerTarget.Position : new PrecisePosition2D(attackTarget.position))
            : position;
        Vector2 toTarget = position.DeltaTo(targetPosition);
        float range = kamikazeMode ? contactRange : Mathf.Max(0.01f, attackRange);
        float distance = toTarget.magnitude;
        bool hunting = hasTarget && (!kamikazeMode || distance <= detectionRange);

        if (!hunting)
        {
            departing = false;
            hasPreviousTarget = false;
        }

        Vector2 direction;
        if (hunting && departing)
        {
            float exitDistance = Mathf.Max(range * 3f, maxSpeed * 0.6f);
            if (distance >= exitDistance || Time.time >= departureUntil)
                departing = false;
        }

        if (hunting && departing)
        {
            // Continue through the target before turning back for another pass.
            direction = departureDirection;
        }
        else if (hunting)
        {
            // Each worker aims at its own point near the target, as in GameMaker.
            direction = (toTarget + approachOffset * range * 0.35f).normalized;
        }
        else if (stimulus != null)
        {
            // The reference uses a moving point around the spawner while roaming.
            float angle = patrolPhase + Time.time * 0.8f;
            Vector2 orbitPoint = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * patrolRadius;
            direction = (position.DeltaTo(new PrecisePosition2D(stimulus.position)) + orbitPoint).normalized;
        }
        else
        {
            direction = approachOffset;
        }

        if (Time.time >= nextSpasmTime)
        {
            // Discrete changes in heading and speed produce individual, uneven paths.
            float turn = Random.Range(-60f, 60f) * Mathf.Clamp01(jitterStrength * 2f);
            velocity = (Vector2)(Quaternion.Euler(0f, 0f, turn) * velocity);
            velocity += velocity.sqrMagnitude > 0.0001f
                ? velocity.normalized * maxSpeed * Random.Range(0.05f, 0.11f)
                : direction * maxSpeed * 0.05f;
            nextSpasmTime = Time.time + Random.Range(0.5f, 1.5f);
        }

        // Guide the velocity toward the moving aim point. Stronger steering near
        // the target allows a pass instead of an endless orbit outside contact.
        float proximity = hunting && !departing
            ? 1f - Mathf.Clamp01(distance / Mathf.Max(range * 4f, maxSpeed))
            : 0f;
        float acceleration = maxSpeed * (1.2f + 4f * proximity) *
            Mathf.Max(0.01f, attractionStrength) * chaosResistance;
        Vector2 desiredVelocity = direction * maxSpeed * 0.75f;
        velocity = Vector2.MoveTowards(velocity, desiredVelocity, acceleration * deltaTime);
        ApplySampledSeparation();
        velocity = Vector2.ClampMagnitude(velocity, maxSpeed);
        PrecisePosition2D previousPosition = position;
        position.Move(velocity, deltaTime);
        position.ApplyTo(transform);

        if (velocity.sqrMagnitude > 0.0001f)
        {
            if (spriteFacesRight) transform.right = velocity.normalized;
            else transform.up = velocity.normalized;
        }

        if (hunting && !departing)
        {
            // Check the swept relative segment so a fast unit cannot skip contact.
            Vector2 end = targetPosition.DeltaTo(position);
            Vector2 start = (hasPreviousTarget ? previousTarget : targetPosition).DeltaTo(previousPosition);
            Vector2 segment = end - start;
            float t = segment.sqrMagnitude > 0.000001f
                ? Mathf.Clamp01(-Vector2.Dot(start, segment) / segment.sqrMagnitude) : 0f;
            if ((start + segment * t).sqrMagnitude <= range * range)
            {
                departing = true;
                departureDirection = velocity.sqrMagnitude > 0.0001f ? velocity.normalized : -toTarget.normalized;
                departureUntil = Time.time + Mathf.Max(1f, range * 6f / Mathf.Max(0.1f, maxSpeed));
                if (kamikazeMode)
                {
                    contactsMade++;
                    playerTarget.ReceiveEnemyContactDamage(contactDamage);
                    if (contactsMade >= contactsToDestroy)
                    {
                        Destroy(gameObject);
                        return;
                    }
                }
                else if (combatTarget != null && Time.time >= nextAttackTime)
                {
                    combatTarget.TakeDamage(attackDamage);
                    nextAttackTime = Time.time + Mathf.Max(0.1f, attackInterval);
                }
            }
        }

        previousTarget = targetPosition;
        hasPreviousTarget = hunting;
    }

    void ApplySampledSeparation()
    {
        if (Time.time < nextSeparationTime) return;
        nextSeparationTime = Time.time + 10f / 60f;
        int count = ActiveUnits.Count;
        if (count < 2) return;

        // Sample one worker periodically, following the GameMaker swarm rule.
        // The registry keeps this check independent of the total swarm size.
        EnemyUnit other = ActiveUnits[Random.Range(0, count)];
        if (other == null || other == this) return;
        Vector2 away = other.position.DeltaTo(position);
        float worldUnitsPerReferencePixel = maxSpeed / 600f;
        float separationRadius = Mathf.Min(80f + count * 0.1f, 600f) * worldUnitsPerReferencePixel;
        if (away.sqrMagnitude < 0.000001f || away.sqrMagnitude >= separationRadius * separationRadius) return;

        float angle = Random.Range(-45f, 45f) * Mathf.Deg2Rad;
        Vector2 rotated = new Vector2(
            away.x * Mathf.Cos(angle) - away.y * Mathf.Sin(angle),
            away.x * Mathf.Sin(angle) + away.y * Mathf.Cos(angle)).normalized;
        float impulse = (0.9f + count * 0.0005f) * chaosResistance * maxSpeed / 10f;
        velocity += rotated * impulse;
    }

    void LateUpdate()
    {
        if (!visualLodEnabled || visualRenderer == null || visualCamera == null) return;
        if (Time.unscaledTime < nextVisualRefresh) return;
        nextVisualRefresh = Time.unscaledTime + 0.12f;

        float projectedPixels = baseVisualDiameter * closeRangeSprite.bounds.size.x * visualCamera.pixelHeight /
            (2f * Mathf.Max(0.01f, visualCamera.orthographicSize));
        bool detailed = projectedPixels >= detailedSpriteMinPixels;
        visualRenderer.enabled = true;
        visualRenderer.sprite = detailed ? closeRangeSprite : distantSprite;
        if (detailed)
        {
            visualRenderer.transform.localScale = Vector3.one * baseVisualDiameter;
            visualRenderer.color = closeRangeColor;
            return;
        }

        float worldUnitsPerPixel = 2f * visualCamera.orthographicSize / Mathf.Max(1, visualCamera.pixelHeight);
        float dotSpriteDiameter = Mathf.Max(0.001f, distantSprite.bounds.size.x);
        visualRenderer.transform.localScale = Vector3.one * (dotDiameterPixels * worldUnitsPerPixel / dotSpriteDiameter);
        visualRenderer.color = distantColor;
    }
}
