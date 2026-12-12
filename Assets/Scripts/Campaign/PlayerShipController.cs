using UnityEngine;

public class PlayerShipController : MonoBehaviour
{
    private const float GameMakerReferenceFramesPerSecond = 60f;
    private const float GameMakerAccelerationPerFrame = 0.2f;
    private const float GameMakerTopSpeedPerFrame = 7f;
    private const float GameMakerTurnDegreesPerFrame = 3.5f;
    private static Sprite[] sharedBankFrames;

    [Header("Hull")]
    public float maxHealth = 100f;
    public float currentHealth;

    private SpriteRenderer shipRenderer;
    private TrailRenderer propulsionTrail;
    private Material propulsionMaterial;
    private float forwardSpeed;
    private float arenaHeight;
    private float shipDiameter;
    private float acceleration;
    private float maxSpeed;
    private float brakeDeceleration;
    private float turnDegreesPerSecond;
    private float boostUntil;
    private float nextBoostTime;
    private float nextDamageTime;
    private Color shipColor = Color.white;
    private float bankAmount;
    private bool controlsEnabled = true;
    private bool damageEnabled = true;

    public bool IsOperational => currentHealth > 0f;
    public float HealthRatio => maxHealth <= 0f ? 0f : currentHealth / maxHealth;
    public float CollisionRadius => shipDiameter * 0.32f;
    public bool HasTakenDamage { get; private set; }

    public void Initialize(float localArenaHeight, float diameterArenaFraction = 0.018f)
    {
        arenaHeight = Mathf.Max(1f, localArenaHeight);
        shipDiameter = arenaHeight * Mathf.Max(0.001f, diameterArenaFraction);
        maxSpeed = arenaHeight * 0.22f;

        // Match the GameMaker manual branch's acceleration-to-top-speed ratio.
        acceleration = maxSpeed * (GameMakerAccelerationPerFrame / GameMakerTopSpeedPerFrame) *
            GameMakerReferenceFramesPerSecond;
        brakeDeceleration = acceleration * 1.1f;
        turnDegreesPerSecond = GameMakerTurnDegreesPerFrame * GameMakerReferenceFramesPerSecond;
        currentHealth = Mathf.Max(0f, maxHealth);

        shipRenderer = GetComponentInChildren<SpriteRenderer>();
        if (shipRenderer != null)
        {
            shipRenderer.color = shipColor;
            shipRenderer.sortingOrder = 40;
            LoadBankFrames();
            bool hasGameMakerSprite = sharedBankFrames != null && sharedBankFrames.Length >= 5 &&
                sharedBankFrames[0] != null;
            shipRenderer.transform.localRotation = hasGameMakerSprite
                ? Quaternion.Euler(0f, 0f, 90f)
                : Quaternion.identity;
            if (hasGameMakerSprite)
                shipRenderer.sprite = sharedBankFrames[0];
        }
        transform.localScale = Vector3.one * shipDiameter;

        GameObject trailObject = new GameObject("PlayerPropulsionTrail");
        trailObject.transform.SetParent(transform.parent, true);
        trailObject.transform.position = transform.position;
        propulsionTrail = trailObject.AddComponent<TrailRenderer>();
        propulsionTrail.time = 0.72f;
        propulsionTrail.minVertexDistance = shipDiameter * 0.04f;
        propulsionTrail.widthMultiplier = arenaHeight * 0.0011f;
        propulsionTrail.widthCurve = new AnimationCurve(
            new Keyframe(0f, 0.56f),
            new Keyframe(0.2f, 0.34f),
            new Keyframe(1f, 0f));

        Gradient tailGradient = new Gradient();
        tailGradient.SetKeys(
            new[]
            {
                new GradientColorKey(new Color(0.85f, 0.95f, 1f), 0f),
                new GradientColorKey(Color.white, 1f)
            },
            new[]
            {
                new GradientAlphaKey(0.55f, 0f),
                new GradientAlphaKey(0.26f, 0.45f),
                new GradientAlphaKey(0f, 1f)
            });
        propulsionTrail.colorGradient = tailGradient;
        propulsionMaterial = new Material(Shader.Find("Sprites/Default"));
        propulsionTrail.material = propulsionMaterial;
        propulsionTrail.sortingOrder = 39;
        propulsionTrail.emitting = false;
    }

    public void SetControlsEnabled(bool enabled)
    {
        controlsEnabled = enabled;
        if (!enabled)
        {
            forwardSpeed = 0f;
            if (propulsionTrail != null) propulsionTrail.emitting = false;
        }
    }

    public void SetDamageEnabled(bool enabled)
    {
        damageEnabled = enabled;
    }

    void Update()
    {
        if (!IsOperational || !controlsEnabled)
        {
            if (propulsionTrail != null) propulsionTrail.emitting = false;
            return;
        }

        UpdateManualFlight(Time.deltaTime);
        UpdatePropulsionTrail();

        if (shipRenderer != null)
            shipRenderer.color = Color.Lerp(shipRenderer.color, shipColor, Time.deltaTime * 5f);
    }

    void UpdateManualFlight(float deltaTime)
    {
        float turnInput = 0f;
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) turnInput -= 1f;
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) turnInput += 1f;
        transform.Rotate(0f, 0f, -turnInput * turnDegreesPerSecond * deltaTime);

        bool thrust = Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow);
        bool brake = Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow);
        if (Input.GetKeyDown(KeyCode.Space) && Time.time >= nextBoostTime)
        {
            boostUntil = Time.time + 0.55f;
            nextBoostTime = Time.time + 3.8f;
            forwardSpeed = Mathf.Min(maxSpeed * 1.15f, forwardSpeed + maxSpeed * 0.18f);
        }

        float speedLimit = maxSpeed * (Time.time < boostUntil ? 1.15f : 1f);
        if (thrust)
            forwardSpeed = Mathf.MoveTowards(forwardSpeed, speedLimit, acceleration * deltaTime);
        else
            forwardSpeed = Mathf.MoveTowards(forwardSpeed, 0f, acceleration * deltaTime);

        if (brake)
            forwardSpeed = Mathf.MoveTowards(forwardSpeed, 0f, brakeDeceleration * deltaTime);

        transform.position += transform.up * (forwardSpeed * deltaTime);
        UpdateBankAnimation(turnInput, deltaTime);
    }

    void LoadBankFrames()
    {
        if (sharedBankFrames != null) return;
        sharedBankFrames = new Sprite[5];
        for (int i = 0; i < sharedBankFrames.Length; i++)
            sharedBankFrames[i] = Resources.Load<Sprite>("FormicReference/PlayerShip/PlayerShip_" + i);
    }

    void UpdateBankAnimation(float turnInput, float deltaTime)
    {
        if (shipRenderer == null || sharedBankFrames == null || sharedBankFrames.Length < 5) return;

        float targetBank = turnInput < 0f ? 2f : turnInput > 0f ? -2f : 0f;
        bankAmount = Mathf.MoveTowards(bankAmount, targetBank, 12f * deltaTime);
        int bankFrame = Mathf.RoundToInt(bankAmount);
        int spriteIndex = bankFrame > 0 ? bankFrame : bankFrame < 0 ? 2 - bankFrame : 0;
        spriteIndex = Mathf.Clamp(spriteIndex, 0, sharedBankFrames.Length - 1);
        shipRenderer.sprite = sharedBankFrames[spriteIndex];
    }

    void UpdatePropulsionTrail()
    {
        if (propulsionTrail == null) return;

        propulsionTrail.transform.position = transform.position;
        propulsionTrail.emitting = forwardSpeed > maxSpeed * 0.08f;
    }

    public void ReceiveEnemyContactDamage(float amount)
    {
        if (!damageEnabled || !IsOperational || Time.time < nextDamageTime) return;

        currentHealth = Mathf.Max(0f, currentHealth - amount);
        HasTakenDamage = true;
        nextDamageTime = Time.time + 0.42f;
        if (shipRenderer != null)
            shipRenderer.color = new Color(1f, 0.52f, 0.44f, 1f);
    }

    void OnDestroy()
    {
        if (propulsionMaterial != null) Destroy(propulsionMaterial);
        if (propulsionTrail != null) Destroy(propulsionTrail.gameObject);
    }
}
