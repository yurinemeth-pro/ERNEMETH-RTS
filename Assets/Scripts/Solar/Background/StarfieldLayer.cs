using UnityEngine;

[RequireComponent(typeof(MeshRenderer), typeof(MeshFilter))]
[DefaultExecutionOrder(100)]
public class StarfieldLayer : MonoBehaviour
{
    [Tooltip("Semente da distribuição das estrelas e nuvens.")]
    public int randomSeed = 12345;
    [Tooltip("Fração do deslocamento da câmera aplicada às estrelas próximas no mapa.")]
    [Range(0f, 0.3f)] public float maxParallaxAtFullZoomOut = 0.08f;
    [Tooltip("Tamanho ortográfico de referência para a paralaxe do mapa.")]
    [Min(1f)] public float referenceOrthoSizeForParallax = 4000f;
    [Tooltip("Intensidade das nuvens de poeira no fundo.")]
    [Range(0f, 2f)] public float nebulaStrength = 1f;
    [Tooltip("Brilho das duas camadas de estrelas.")]
    [Range(0f, 2f)] public float starBrightness = 1f;

    private Camera view;
    private Material sky;
    private Vector2 lastPosition;
    private Vector2 offset;
    private int lastLayer;

    void Start()
    {
        view = Camera.main;
        lastPosition = view.transform.position;
        lastLayer = gameObject.layer;
        GetComponent<MeshFilter>().sharedMesh = Resources.GetBuiltinResource<Mesh>("Quad.fbx");
        sky = new Material(Resources.Load<Shader>("OrbitalSky"));
        GetComponent<MeshRenderer>().sharedMaterial = sky;
    }

    void LateUpdate()
    {
        if (!view) return;

        float height = 2f * view.orthographicSize;
        Vector2 position = view.transform.position;
        // A layer switch rebases the encounter to local space. It is not a pan.
        if (lastLayer == gameObject.layer)
        {
            float ratio = Mathf.Clamp01(view.orthographicSize / referenceOrthoSizeForParallax);
            float parallax = maxParallaxAtFullZoomOut * Mathf.Lerp(0.2f, 1f, ratio);
            offset += (position - lastPosition) * (parallax / height);
        }
        lastLayer = gameObject.layer;
        lastPosition = position;

        // Cover the orthographic viewport with a small margin at every zoom.
        transform.position = view.transform.position + view.transform.forward * (view.farClipPlane * 0.9f);
        transform.localScale = new Vector3(height * view.aspect * 1.02f, height * 1.02f, 1f);
        sky.SetVector("_Sky", new Vector4(offset.x, offset.y, view.aspect, randomSeed % 997));
        sky.SetVector("_Intensity", new Vector4(nebulaStrength, starBrightness, 0f, 0f));
    }

    void OnDestroy()
    {
        if (sky) Destroy(sky);
    }
}
