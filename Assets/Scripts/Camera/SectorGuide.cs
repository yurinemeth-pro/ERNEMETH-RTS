using TMPro;
using UnityEngine;

// A single annular sector and screen-sized contact labels shared by the map
// and the local view. The mesh is built once, in units of planet diameter.
internal sealed class SectorGuide
{
    readonly Transform root;
    readonly Mesh mesh;
    readonly Material material;
    readonly TextMeshPro[] labels = new TextMeshPro[3];
    readonly float angle;

    public SectorGuide(OrbitalBody body, int quadrant, float radius)
    {
        root = new GameObject("Voyager sector").transform;
        var sector = root.gameObject.AddComponent<MeshRenderer>();
        material = new Material(Shader.Find("Sprites/Default"));
        sector.sharedMaterial = material;
        sector.sortingOrder = 10;
        const int segments = 48;
        var points = new Vector3[(segments + 1) * 2];
        var triangles = new int[segments * 6];
        float slice = 2 * Mathf.PI / Mathf.Clamp(body.data.quadrantCount, 1, 6);
        this.angle = (quadrant + .5f) * slice;
        for (int i = 0; i <= segments; i++)
        {
            float angle = (quadrant + i / (float)segments) * slice;
            Vector3 axis = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0);
            int v = i * 2;
            points[v] = axis * .501f;
            points[v + 1] = axis * radius;
            if (i == segments) break;
            int k = i * 6;
            triangles[k] = v;
            triangles[k+1] = v+2;
            triangles[k+2] = v+1;
            triangles[k+3] = v+1;
            triangles[k+4] = v+2;
            triangles[k+5] = v+3;
        }
        mesh = new Mesh { vertices = points, triangles = triangles };
        root.gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
        AddLabel(0, "VOYAGER", GameUITheme.Foreground);
        AddLabel(1, "NÃO IDENTIFICADO", new Color32(255,138,31,255));
        AddLabel(2, "NAVE 01", new Color32(59,217,255,255));
        material.color = Color.clear;
        foreach (var label in labels) label.alpha = 0;
    }

    void AddLabel(int index, string text, Color color)
    {
        var label = new GameObject(text, typeof(RectTransform)).AddComponent<TextMeshPro>();
        label.transform.SetParent(root, false);
        label.font = TMP_Settings.defaultFontAsset;
        label.text = text;
        label.fontSize = 16;
        label.alignment = TextAlignmentOptions.Center;
        label.color = color;
        label.sortingOrder = 72;
        label.rectTransform.sizeDelta = new Vector2(26,3);
        labels[index] = label;
    }

    public void Draw(Camera camera, Vector3 center, OrbitalBody body, float opacity,
        float contacts, float pulse, float period, bool local, float markerRadius)
    {
        if (opacity == 0 && contacts == 0 && material.color.a == 0 && labels[0].alpha == 0) return;
        int layer = local ? NeptuneMissionController.TacticalLayer : 0;
        if (root.gameObject.layer != layer) root.gameObject.layer = layer;
        float diameter = body.transform.localScale.x;
        center.z = camera.transform.position.z + camera.nearClipPlane + .09f;
        root.position = center;
        root.localScale = Vector3.one * diameter;
        Color color = GameUITheme.Accent;
        color.a = opacity * pulse * (.6f + .4f * Mathf.Sin(Time.unscaledTime * 2*Mathf.PI / period));
        material.color = color;

        Vector3 radial = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle));
        float pixel = 2 * camera.orthographicSize / camera.pixelHeight / diameter;
        Vector3 anchor = radial * markerRadius;
        // Near-vertical sectors need a vertical callout to stay inside the wedge.
        bool vertical = Mathf.Abs(radial.x) < .1f;
        for (int i=0; i<labels.Length; i++)
        {
            var label = labels[i];
            if (label.gameObject.layer != layer) label.gameObject.layer = layer;
            label.alpha = contacts;
            label.transform.localScale = Vector3.one * (10 * pixel);
            float dx = vertical ? 0 : Mathf.Sign(radial.x) * 106;
            float dy = vertical ? Mathf.Sign(radial.y) * 52 : 0;
            label.transform.localPosition = anchor + new Vector3(dx, dy+(1-i)*23, 0)*pixel;
        }
    }

    public void Dispose()
    {
        if (root != null) Object.Destroy(root.gameObject);
        Object.Destroy(mesh);
        Object.Destroy(material);
    }
}
