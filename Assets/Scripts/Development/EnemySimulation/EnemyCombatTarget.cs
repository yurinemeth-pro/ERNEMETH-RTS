using UnityEngine;

public class EnemyCombatTarget : MonoBehaviour
{
    public float maxHealth = 1000f;
    public float currentHealth;
    private SpriteRenderer shipRenderer;
    private Sprite shipSprite;
    private Texture2D shipTexture;

    void Awake()
    {
        currentHealth = maxHealth;
        shipRenderer = gameObject.AddComponent<SpriteRenderer>();
        shipSprite = CreateShipSprite();
        shipRenderer.sprite = shipSprite;
        shipRenderer.color = new Color(0.35f, 0.9f, 1f, 1f);
        shipRenderer.sortingOrder = 5;
        transform.localScale = Vector3.one * 1.5f;
    }

    public void TakeDamage(float amount)
    {
        if (currentHealth <= 0f) return;
        currentHealth = Mathf.Max(0f, currentHealth - amount);
        if (currentHealth <= 0f && shipRenderer != null)
            shipRenderer.color = new Color(1f, 0.3f, 0.25f, 1f);
    }

    Sprite CreateShipSprite()
    {
        const int size = 32;
        shipTexture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        shipTexture.name = "EnemyTestShipTexture";
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float normalizedX = (float)x / (size - 1);
                float halfHeight = (1f - normalizedX) * 0.42f;
                float normalizedY = Mathf.Abs((float)y / (size - 1) - 0.5f);
                shipTexture.SetPixel(x, y, normalizedX > 0.08f && normalizedY <= halfHeight ? Color.white : Color.clear);
            }
        }
        shipTexture.Apply();
        return Sprite.Create(shipTexture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }

    void OnGUI()
    {
        const float boxWidth = 340f;
        const float boxHeight = 96f;
        Rect panel = new Rect(16f, 16f, boxWidth, boxHeight);
        GameUITheme.DrawPanel(panel);
        GUI.Label(new Rect(panel.x + 12f, panel.y + 7f, boxWidth - 24f, 22f), "CONTATO HOSTIL // TESTE", GameUITheme.HeadingStyle);

        string status = currentHealth > 0f
            ? $"Nave-alvo: {currentHealth:0} / {maxHealth:0}"
            : "Nave-alvo destruída";
        GUI.Label(new Rect(panel.x + 12f, panel.y + 30f, boxWidth - 24f, 22f), status, GameUITheme.BodyStyle);

        float healthRatio = maxHealth > 0f ? currentHealth / maxHealth : 0f;
        GameUITheme.DrawHealthBar(new Rect(panel.x + 12f, panel.y + 65f, boxWidth - 24f, 9f), healthRatio);
    }

    void OnDestroy()
    {
        if (shipSprite != null) Destroy(shipSprite);
        if (shipTexture != null) Destroy(shipTexture);
    }
}
