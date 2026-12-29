using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class QueenSpawner : MonoBehaviour
{
    private const int WaveSize = 3;
    private const int ActiveLimit = 21;
    private const float WaveInterval = 6f;
    private static readonly float[] FlankAngles = { -100f, 100f, -125f, 125f };
    private readonly List<EnemyUnit> activeUnits = new List<EnemyUnit>(ActiveLimit);

    private Transform unitRoot;
    private PlayerShipController player;
    private Transform queenNest;
    private Sprite detailSprite;
    private Sprite dotSprite;
    private Camera viewCamera;
    private float arenaHeight;
    private float workerCollisionDiameterArenaFraction = 0.008f;
    private float workerVisualScaleMultiplier = 2f;
    private float workerMaxSpeedArenaHeightsPerSecond = 0.36f;
    private float workerDetailedSpriteMinPixels = 18f;
    private float workerDotDiameterPixels = 4f;
    private bool producing;
    private int spawnSequence;

    public int ActiveEnemyCount
    {
        get
        {
            activeUnits.RemoveAll(unit => unit == null);
            return activeUnits.Count;
        }
    }

    public int ActiveLimitCount => ActiveLimit;
    public float SecondsBetweenWaves => WaveInterval;

    public void Configure(Transform unitParent, PlayerShipController target, Transform nest,
        Sprite detailedEnemySprite, Sprite smallDotSprite, Camera tacticalCamera,
        float localArenaHeight, float collisionDiameterFraction = 0.008f,
        float visualScaleMultiplier = 2f, float speedArenaHeightsPerSecond = 0.36f,
        float detailedSpriteMinPixels = 18f, float dotDiameterPixels = 4f)
    {
        unitRoot = unitParent;
        player = target;
        queenNest = nest;
        detailSprite = detailedEnemySprite;
        dotSprite = smallDotSprite;
        viewCamera = tacticalCamera;
        arenaHeight = Mathf.Max(1f, localArenaHeight);
        workerCollisionDiameterArenaFraction = Mathf.Max(0.001f, collisionDiameterFraction);
        workerVisualScaleMultiplier = Mathf.Max(0.1f, visualScaleMultiplier);
        workerMaxSpeedArenaHeightsPerSecond = Mathf.Max(0.01f, speedArenaHeightsPerSecond);
        workerDetailedSpriteMinPixels = Mathf.Max(1f, detailedSpriteMinPixels);
        workerDotDiameterPixels = Mathf.Max(1f, dotDiameterPixels);
    }

    public void BeginProduction()
    {
        if (producing || unitRoot == null || player == null) return;
        producing = true;
        SpawnWave();
        StartCoroutine(ProduceWaves());
    }

    IEnumerator ProduceWaves()
    {
        while (producing)
        {
            yield return new WaitForSeconds(WaveInterval);
            SpawnWave();
        }
    }

    void SpawnWave()
    {
        if (unitRoot == null || player == null || !player.IsOperational) return;

        int availableSlots = ActiveLimit - ActiveEnemyCount;
        int spawnCount = Mathf.Min(WaveSize, availableSlots);
        for (int i = 0; i < spawnCount; i++)
            SpawnEnemy();
    }

    void SpawnEnemy()
    {
        float collisionDiameter = arenaHeight * workerCollisionDiameterArenaFraction;
        float visualDiameter = collisionDiameter * workerVisualScaleMultiplier;
        float queenRadius = queenNest != null ? queenNest.lossyScale.x * 0.5f : arenaHeight * 0.036f;
        float spawnRadius = queenRadius + visualDiameter * 0.5f + arenaHeight * 0.02f;
        float spreadAngle = FlankAngles[spawnSequence % FlankAngles.Length] + Random.Range(-8f, 8f);
        spawnSequence++;
        Vector3 queenForward = queenNest != null ? queenNest.up : Vector3.up;
        Vector3 rotatedSpawnDirection = Quaternion.Euler(0f, 0f, spreadAngle) * queenForward;
        Vector2 spawnDirection = new Vector2(rotatedSpawnDirection.x, rotatedSpawnDirection.y);
        Vector2 spawnOffset = spawnDirection * (spawnRadius + Random.Range(0f, arenaHeight * 0.012f));
        Vector3 spawnPosition = transform.position + (Vector3)spawnOffset;
        spawnPosition.z = player.transform.position.z;

        GameObject enemyObject = new GameObject("QueenBrood_" + (activeUnits.Count + 1).ToString("00"));
        enemyObject.layer = unitRoot.gameObject.layer;
        enemyObject.transform.SetParent(unitRoot, true);
        enemyObject.transform.position = spawnPosition;
        enemyObject.transform.localScale = Vector3.one * visualDiameter;

        SpriteRenderer renderer = enemyObject.AddComponent<SpriteRenderer>();
        renderer.sprite = dotSprite;
        renderer.color = new Color32(235, 88, 54, 255);
        renderer.sortingOrder = 41;

        EnemyUnit enemy = enemyObject.AddComponent<EnemyUnit>();
        enemy.patrolRadius = arenaHeight * 0.11f;
        enemy.jitterStrength = 0.5f;
        enemy.ConfigureKamikaze(player, queenNest, arenaHeight * 4.4f,
            player.CollisionRadius + collisionDiameter * 0.5f,
            arenaHeight * workerMaxSpeedArenaHeightsPerSecond, 2, 5f);
        enemy.ConfigureVisualLod(viewCamera, detailSprite, dotSprite, visualDiameter,
            Color.white, new Color32(235, 88, 54, 255), true,
            workerDetailedSpriteMinPixels, workerDotDiameterPixels);
        enemy.SetKamikazeActive(true);
        activeUnits.Add(enemy);
    }

}
