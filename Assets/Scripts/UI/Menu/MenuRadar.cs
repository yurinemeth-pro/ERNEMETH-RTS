using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static MenuConsole;

public sealed class MenuRadar : MonoBehaviour
{
    [Header("Scan and echoes")]
    [Min(.1f)] public float revolutionSeconds = 8;
    [Range(1,120)] public float sweepDegrees = 48;
    [Range(0,1)] public float sweepOpacity = .13f, echoFloor = .22f, ringOpacity = .38f;
    [Min(.01f)] public float attackSeconds = .18f;
    [Min(.1f)] public float decaySeconds = 2.8f, sectorSeconds = 4;
    [Range(0,.2f)] public float sectorOpacity = .056f;
    public float initialDegrees = -15;
    [Header("Depth in reference pixels")]
    public float skyShift = 4, ringShift = 8, planetShift = 13, response = 5;
    [Range(0,2)] public float nebula = .68f, stars = .82f;
    [Range(0,1)] public float skyTint = .18f;
    [Range(80,220)] public float planetRadius = 165;
    public Color day = new Color32(106,167,205,255), night = new Color32(16,33,52,255);
    [Range(0,1)] public float rim = .65f;
    [Header("Chart labels")]
    public string planet = "NETUNO", designation = "SOL / VIII", triton = "TRITÃO", nereid = "NEREIDA";
    public string unknown = "OBJETO", unidentified = "NÃO IDENTIFICADO";
    public string debris = "DESTROÇOS", voyager = "VOYAGER";
    public string ship = "NAVE 01", interceptor = "INTERCEPTADORA";
    public float headingSize = 18, detailSize = 14;
    [SerializeField] RectTransform objectTarget, debrisTarget, shipTarget;
    Material sky, radar;
    RectTransform chart;
    CanvasGroup objectEcho, debrisEcho;
    Vector2 pan;
    float elapsed;
    static readonly Vector2 Center = new Vector2(1300,540);
    static readonly Vector2 ObjectPoint = new Vector2(1531,244), DebrisPoint = new Vector2(1585,450);
    static readonly int Scan = Shader.PropertyToID("_Scan"), Planet = Shader.PropertyToID("_Planet"), Sky = Shader.PropertyToID("_Sky");

    public void Build(RectTransform root, MenuPalette p)
    {
        var background = new GameObject("Menu sky",typeof(MeshFilter),typeof(MeshRenderer));
        background.transform.SetParent(transform,false);
        background.transform.position = Camera.main.transform.position + Camera.main.transform.forward*5;
        background.GetComponent<MeshFilter>().sharedMesh = Resources.GetBuiltinResource<Mesh>("Quad.fbx");
        sky = new Material(Resources.Load<Shader>("OrbitalSky"));
        background.GetComponent<MeshRenderer>().sharedMaterial = sky;
        Camera.main.backgroundColor = p.space;
        chart = MainMenuController.Place("Orbital chart",root,0,0,1920,1080);
        chart.SetAsFirstSibling();
        Color tint = p.space;
        tint.a = skyTint;
        Box(root,"Space tint",0,0,1920,1080,tint).transform.SetAsFirstSibling();
        var rect = MainMenuController.Place("Neptune radar",chart,Center.x-450,Center.y-450,900,900,typeof(RawImage));
        var image = rect.GetComponent<RawImage>();
        image.raycastTarget = false;
        radar = new Material(Resources.Load<Shader>("MenuRadar"));
        image.material = radar;
        radar.SetColor("_Human",p.human.linear);
        radar.SetColor("_Cyan",p.cyan.linear);
        radar.SetColor("_Rim",p.active.linear);
        radar.SetColor("_Day",day.linear);
        radar.SetColor("_Night",night.linear);
        radar.SetVector("_Style",new Vector4(ringOpacity,rim,0,0));
        Moon(1114,373,12,triton,p.active);
        Moon(1150,840,8,nereid,p.active);
        Line(chart,1405,667,1472,742,p.human);
        Line(chart,1472,742,1558,742,p.human);
        Caption(chart,planet,designation,1590,725,p.text,p.human);

        objectEcho = Target(objectTarget);
        debrisEcho = Target(debrisTarget);
        Target(shipTarget);
        var o = objectTarget;
        Line(o,69,72,111,32,p.unknown);
        Line(o,111,32,150,32,p.unknown);
        Caption(o,unknown,unidentified,160,14,p.unknown,p.active);
        for(int i=0;i<4;i++)
        {
            float x=43+(i%2==0?-22:22), y=94+(i<2?-22:22);
            Line(o,x,y,x+(i%2==0?10:-10),y,p.unknown,2);
            Line(o,x,y,x,y+(i<2?10:-10),p.unknown,2);
        }
        Line(o,43,82,55,94,p.unknown,2);
        Line(o,55,94,43,106,p.unknown,2);
        Line(o,43,106,31,94,p.unknown,2);
        Line(o,31,94,43,82,p.unknown,2);
        Box(o,"Core",40,91,6,6,p.unknown);
        Line(debrisTarget,73,38,115,80,p.neutral);
        Line(debrisTarget,115,80,155,80,p.neutral);
        Caption(debrisTarget,debris,voyager,165,63,p.neutral,p.active);
        for(int i=0;i<6;i++)
        {
            var bit=Box(debrisTarget,"Fragment",25+(i*17)%41,21+(i*23)%30,7,4,p.neutral);
            bit.rectTransform.localRotation=Quaternion.Euler(0,0,34*i);
        }
        Caption(shipTarget,ship,interceptor,0,52,p.cyan,p.active,true);
        Line(shipTarget,162,69,197,69,p.cyan);
        Line(shipTarget,197,69,234,34,p.cyan);
        Line(shipTarget,240,21,263,17,p.cyan,3);
        Line(shipTarget,263,17,250,35,p.cyan,3);
        Line(shipTarget,250,35,249,26,p.cyan,3);
        Line(shipTarget,249,26,240,21,p.cyan,3);
        for(int i=0;i<15;i++) Line(chart,1006-i*3,746+i*14,1005-i*3,750+i*14,p.human);
        Animate();
    }

    CanvasGroup Target(RectTransform target)
    {
        target.SetParent(chart,false);
        var button=target.GetComponent<Button>();
        button.transition=Selectable.Transition.None;
        button.navigation=new Navigation {mode=Navigation.Mode.None};
        target.GetComponent<Image>().color=Color.clear;
        return target.gameObject.AddComponent<CanvasGroup>();
    }

    void Caption(Transform parent,string title,string detail,float x,float y,Color a,Color b,bool right=false)
    {
        var align=right?TextAlignmentOptions.MidlineRight:TextAlignmentOptions.MidlineLeft;
        Label(parent,title,x,y,right?152:205,headingSize,a,align).characterSpacing=15;
        Label(parent,detail,x,y+24,right?152:205,detailSize,b,align);
    }

    void Moon(float x,float y,float size,string name,Color c)
    {
        Label(chart,"●",x-size,y-14,size*2,size*1.25f,c,TextAlignmentOptions.Midline);
        Label(chart,name,x+16,y-14,140,detailSize,c);
    }

    static void Line(Transform parent,float x,float y,float x2,float y2,Color color,float width=1)
    {
        var delta=new Vector2(x2-x,y-y2);
        var rect=Box(parent,"Line",x,y,delta.magnitude,width,color).rectTransform;
        rect.pivot=new Vector2(0,.5f);
        rect.localRotation=Quaternion.Euler(0,0,Mathf.Atan2(delta.y,delta.x)*Mathf.Rad2Deg);
    }

    float Echo(float angle,Vector2 point)
    {
        Vector2 d=point-Center;
        float age=Mathf.Repeat((angle-Mathf.Atan2(d.y,d.x))/(2*Mathf.PI),1)*revolutionSeconds;
        float level=Mathf.Max(Mathf.Exp(-age/decaySeconds),Mathf.SmoothStep(0,1,1-(revolutionSeconds-age)/attackSeconds));
        return Mathf.Lerp(echoFloor,1,level);
    }

    void Update()
    {
        elapsed+=Time.unscaledDeltaTime;
        Vector2 target=new Vector2(Input.mousePosition.x/Screen.width,Input.mousePosition.y/Screen.height)*2-Vector2.one;
        pan=Vector2.Lerp(pan,Vector2.ClampMagnitude(target,1),1-Mathf.Exp(-response*Time.unscaledDeltaTime));
        Animate();
    }

    void Animate()
    {
        float angle=initialDegrees*Mathf.Deg2Rad+Mathf.Repeat(elapsed/revolutionSeconds,1)*Mathf.PI*2;
        float pulse=.65f+.35f*Mathf.Sin(elapsed*2*Mathf.PI/sectorSeconds);
        radar.SetVector(Scan,new Vector4(angle,sweepDegrees/360,sectorOpacity*pulse,sweepOpacity));
        Vector2 shift=pan*(planetShift-ringShift);
        radar.SetVector(Planet,new Vector4(shift.x,shift.y,planetRadius,0));
        chart.anchoredPosition=pan*ringShift;
        objectEcho.alpha=Echo(angle,ObjectPoint);
        debrisEcho.alpha=Echo(angle,DebrisPoint);
        sky.SetVector(Sky,new Vector4(-pan.x*skyShift/1080,-pan.y*skyShift/1080,16f/9,381));
        sky.SetVector("_Intensity",new Vector4(nebula,stars,0,0));
    }

    void OnDestroy()
    {
        if (sky) Destroy(sky);
        if (radar) Destroy(radar);
    }
}
