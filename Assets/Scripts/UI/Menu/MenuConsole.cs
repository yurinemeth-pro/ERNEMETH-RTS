using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class MenuPalette
{
    public Color space = new Color32(8,17,28,255);
    public Color panel = new Color32(14,26,40,255);
    public Color line = new Color32(42,58,77,255);
    public Color text = new Color32(216,222,230,255);
    public Color human = new Color32(126,156,181,255);
    public Color active = new Color32(169,194,214,255);
    public Color cyan = new Color32(59,217,255,255);
    public Color unknown = new Color32(255,138,31,255);
    public Color neutral = new Color32(242,246,250,255);
    [Range(0,1)] public float selectionTint = .15f;
    [Range(0,1)] public float buttonOpacity = .88f;
}

[Serializable]
public class MenuConsole
{
    public string network = "SYS://HUMAN_DEFENSE_NET";
    public string location = "SISTEMA SOLAR  /  NETUNO";
    public string status = "ÚLTIMA TRANSMISSÃO: INTERROMPIDA";
    public string connection = "REDE ATIVA";
    public string version = "HDN  /  V 0.1.0";
    public string transmission = "ÚLTIMO SINAL — VOYAGER";
    public string strength = "-63 dBm";
    public string recovery = "TRECHO ILEGÍVEL — CAIXA-PRETA NECESSÁRIA";
    [Min(.1f)] public float pulseSeconds = 3.6f;
    [Range(0, .5f)] public float pulseAmount = .09f;
    [Min(1)] public float labelSize = 15;
    RectTransform[] bars;
    float[] heights;

    public static Image Box(Transform parent, string name, float x, float y, float w, float h, Color color)
    {
        var rect = MainMenuController.Place(name, parent, x,y,w,h,typeof(Image));
        var image = rect.GetComponent<Image>();
        image.color = color;
        image.raycastTarget = false;
        return image;
    }

    public static TextMeshProUGUI Label(Transform parent, string text, float x,float y,float w,float size,Color color,
        TextAlignmentOptions align = TextAlignmentOptions.MidlineLeft)
    {
        var label = MainMenuController.AddText(parent,text,x,y,w,28,size,color);
        label.characterSpacing = 8;
        label.alignment = align;
        label.textWrappingMode = TextWrappingModes.NoWrap;
        return label;
    }

    public void Build(RectTransform root, MenuPalette p, TextMeshProUGUI hint)
    {
        Box(root,"Header",0,0,1920,60,p.panel);
        Box(root,"Header line",0,59,1920,1,p.line);
        Label(root,network,64,16,490,labelSize,p.human);
        Label(root,location,660,16,600,labelSize,p.text,TextAlignmentOptions.Midline);
        Label(root,status,1280,16,576,labelSize,p.unknown,TextAlignmentOptions.MidlineRight);
        Box(root,"Footer",0,1020,1920,60,p.panel);
        Box(root,"Footer line",0,1020,1920,1,p.line);
        hint.rectTransform.anchoredPosition = new Vector2(64,-1020);
        hint.color = p.active;
        hint.transform.SetAsLastSibling();
        Label(root,"●",1488,1036,22,labelSize,p.cyan);
        Label(root,connection,1514,1036,165,labelSize,p.active);
        Label(root,version,1680,1036,176,labelSize,p.human,TextAlignmentOptions.MidlineRight);

        var frame = Box(root,"Voyager signal",1436,816,420,170,p.line).transform;
        Box(frame,"Panel",1,1,418,168,p.panel);
        Label(frame,transmission,20,12,296,labelSize,p.text);
        Label(frame,strength,306,12,94,labelSize,p.active,TextAlignmentOptions.MidlineRight);
        Box(frame,"Baseline",20,119,380,1,p.line);
        Label(frame,recovery,20,130,386,labelSize*.84f,p.active);
        bars = new RectTransform[63];
        heights = new float[bars.Length];
        for(int i=0;i<bars.Length;i++)
        {
            float t = i/(bars.Length-1f);
            heights[i] = 4 + (1-t)*65*Mathf.PerlinNoise(i*.37f, 8.1f)
                + 18*(1-t)*Mathf.Abs(Mathf.Sin(i*1.93f));
            var bar = Box(frame,"Sample",21+i*6,115,4,1,t>.76f ? p.unknown : p.human).rectTransform;
            bar.pivot = new Vector2(0,0);
            bars[i] = bar;
        }
        Pulse(0);
    }

    public void Pulse(float time)
    {
        float phase = time * 2*Mathf.PI/pulseSeconds;
        for(int i=0;i<bars.Length;i++)
            bars[i].localScale = new Vector3(1,heights[i]*(1+pulseAmount*Mathf.Sin(phase+i*.53f)),1);
    }
}
