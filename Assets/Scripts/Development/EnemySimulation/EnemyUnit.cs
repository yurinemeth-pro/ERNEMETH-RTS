using UnityEngine;

public class EnemyUnit : MonoBehaviour
{
    private float nextDecisionTime;
    private Vector2 erraticOffset;
    
    [Header("Patrulha")]
    public float patrolRadius = 3f;

    [Header("Estímulo (por enquanto, um alvo fixo)")]
    public Transform stimulus; // depois vira o campo de feromônio; por ora, um ponto fixo

    [Header("Interação de combate (opcional no teste)")]
    public Transform attackTarget;
    public float attackRange = 0.7f;
    public float attackDamage = 1f;
    public float attackInterval = 0.8f;

    [Header("Movimento")]
    public float maxSpeed = 3f;
    public float attractionStrength = 1f; // quão forte é puxado pelo estímulo

    [Header("Caos individual")]
    public float jitterStrength = 0.5f;
    public float chaosResistance;

    private Vector2 velocity;
    private EnemyCombatTarget combatTarget;
    private float nextAttackTime;
    private bool kamikazeMode;
    private PlayerShipController playerTarget;
    private float detectionRange;
    private float contactRange;
    private float contactDamage;
    private int contactsToDestroy;
    private int contactsMade;
    private bool contactArmed = true;
    private bool kamikazeActive = true;
    private float nextContactArmTime;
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

    void Start()
    {
        nextDecisionTime = Time.time + Random.Range(0.5f, 1.5f);
        erraticOffset = Random.insideUnitCircle.normalized;
        chaosResistance = Random.Range(0.8f, 1.2f);
        CacheCombatTarget();
    }

    void LateUpdate()
    {
        if (!visualLodEnabled || visualRenderer == null || visualCamera == null) return;
        if (Time.unscaledTime < nextVisualRefresh) return;

        nextVisualRefresh = Time.unscaledTime + 0.12f;
        float detailedWorldDiameter = baseVisualDiameter * closeRangeSprite.bounds.size.x;
        float projectedPixels = detailedWorldDiameter * visualCamera.pixelHeight /
            (2f * Mathf.Max(0.01f, visualCamera.orthographicSize));
        visualRenderer.enabled = true;
        bool useDetailedSprite = projectedPixels >= detailedSpriteMinPixels;
        visualRenderer.sprite = useDetailedSprite ? closeRangeSprite : distantSprite;
        if (useDetailedSprite)
        {
            visualRenderer.transform.localScale = Vector3.one * baseVisualDiameter;
            visualRenderer.color = closeRangeColor;
            return;
        }

        float worldUnitsPerPixel = 2f * visualCamera.orthographicSize /
            Mathf.Max(1, visualCamera.pixelHeight);
        float dotWorldDiameter = dotDiameterPixels * worldUnitsPerPixel;
        float dotSpriteDiameter = Mathf.Max(0.001f, distantSprite.bounds.size.x);
        visualRenderer.transform.localScale = Vector3.one * (dotWorldDiameter / dotSpriteDiameter);
        visualRenderer.color = distantColor;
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
        visualLodEnabled = visualRenderer != null && visualCamera != null && closeRangeSprite != null && distantSprite != null;
    }

    void CacheCombatTarget()
    {
        combatTarget = attackTarget != null ? attackTarget.GetComponent<EnemyCombatTarget>() : null;
    }

    void Update()
    {
        if (kamikazeMode)
        {
            UpdateKamikazeBehaviour();
            return;
        }

        if (attackTarget != null && UpdateAttackTarget()) return;
        if (stimulus == null) return;

        Vector2 toStimulus = (Vector2)stimulus.position - (Vector2)transform.position;
        float distance = toStimulus.magnitude;

        Vector2 desiredDirection;

        if (distance > patrolRadius)
        {
            // Longe: vai direto na direção do estímulo
            desiredDirection = toStimulus.normalized;
        }
        else
        {
            // Perto: mira num ponto tangente (perpendicular à linha até o estímulo)
            // Isso faz a unidade "circular" em vez de tentar pousar no centro
            Vector2 tangent = new Vector2(-toStimulus.y, toStimulus.x).normalized;
            desiredDirection = tangent;
        }

        UpdateErraticDecision();
        Vector2 wander = erraticOffset * jitterStrength * 0.42f;
        Vector2 finalDirection = (desiredDirection + wander).normalized;
        MoveWithMomentum(finalDirection, Time.deltaTime);
    }

    void UpdateKamikazeBehaviour()
    {
        if (!kamikazeActive) return;
        if (playerTarget == null || !playerTarget.IsOperational) return;

        Vector2 position = transform.position;
        Vector2 toPlayer = (Vector2)playerTarget.transform.position - position;
        float distance = toPlayer.magnitude;

        if (!contactArmed && (distance > contactRange * 1.6f || Time.time >= nextContactArmTime))
            contactArmed = true;

        if (contactArmed && distance <= contactRange)
        {
            RegisterKamikazeContact();
            return;
        }

        UpdateErraticDecision();

        Vector2 desiredDirection;
        if (distance <= detectionRange)
        {
            // O bote é direto, mas o ponto de aproximação muda a cada decisão,
            // como o enxame errático do protótipo GameMaker.
            Vector2 aimPoint = (Vector2)playerTarget.transform.position + erraticOffset * contactRange * 0.8f;
            desiredDirection = (aimPoint - position).normalized;
        }
        else if (stimulus != null)
        {
            Vector2 toNest = (Vector2)stimulus.position - position;
            if (toNest.magnitude > patrolRadius)
                desiredDirection = toNest.normalized;
            else
                desiredDirection = new Vector2(-toNest.y, toNest.x).normalized;
        }
        else
        {
            desiredDirection = erraticOffset.normalized;
        }

        Vector2 wander = erraticOffset * jitterStrength * 0.24f;
        MoveWithMomentum((desiredDirection + wander).normalized, Time.deltaTime);
        if (velocity.sqrMagnitude > 0.01f)
        {
            if (spriteFacesRight) transform.right = velocity.normalized;
            else transform.up = velocity.normalized;
        }
    }

    void RegisterKamikazeContact()
    {
        contactArmed = false;
        contactsMade++;
        playerTarget.ReceiveEnemyContactDamage(contactDamage);

        if (contactsMade >= contactsToDestroy)
        {
            Destroy(gameObject);
            return;
        }

        nextContactArmTime = Time.time + 0.82f;
    }

    void UpdateErraticDecision()
    {
        if (Time.time < nextDecisionTime) return;

        if (erraticOffset.sqrMagnitude < 0.001f)
            erraticOffset = Random.insideUnitCircle.normalized;
        float angle = Random.Range(-60f, 60f);
        erraticOffset = (Quaternion.Euler(0f, 0f, angle) * erraticOffset).normalized;
        nextDecisionTime = Time.time + Random.Range(0.5f, 1.5f);
    }

    bool UpdateAttackTarget()
    {
        if (attackTarget == null) return false;

        Vector2 toTarget = (Vector2)attackTarget.position - (Vector2)transform.position;
        float distance = toTarget.magnitude;

        if (distance <= attackRange)
        {
            velocity = Vector2.zero;
            if (combatTarget != null && Time.time >= nextAttackTime)
            {
                combatTarget.TakeDamage(attackDamage);
                nextAttackTime = Time.time + Mathf.Max(0.1f, attackInterval);
            }
            return true;
        }

        MoveWithMomentum(toTarget.normalized, Time.deltaTime);
        return true;
    }

    void MoveWithMomentum(Vector2 desiredDirection, float deltaTime)
    {
        if (desiredDirection.sqrMagnitude < 0.001f || deltaTime <= 0f) return;

        // GameMaker's worker adds a small acceleration each Step and loses 2% speed to drag.
        float acceleration = Mathf.Max(0.01f, maxSpeed * 1.2f) * chaosResistance;
        velocity += desiredDirection.normalized * acceleration * deltaTime;
        velocity *= Mathf.Pow(0.98f, deltaTime * 60f);
        velocity = Vector2.ClampMagnitude(velocity, maxSpeed);
        transform.position += (Vector3)(velocity * deltaTime);
    }
}
