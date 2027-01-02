Shader "ERNEMETH/Menu Radar"
{
    Properties { [PerRendererData] _MainTex ("UI", 2D) = "white" {} }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Cull Off ZWrite Off ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            struct Output { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; };
            Output vert(appdata_base v)
            {
                Output o;
                o.pos=UnityObjectToClipPos(v.vertex);
                o.uv=(v.texcoord.xy-.5)*900;
                return o;
            }
            float4 _Human, _Cyan, _Day, _Night, _Rim, _Scan, _Planet, _Style;
            float stroke(float d, float w) {return 1-smoothstep(0,w,abs(d));}
            float4 frag(Output i):SV_Target
            {
                float2 q=i.uv;
                float r=length(q);
                float a=atan2(-q.y,q.x);
                float aa=max(.95,fwidth(r));
                float orbit=stroke(r-250,aa)+stroke(r-335,aa)+stroke(r-430,aa);
                float tick=stroke((frac(a*60/6.2831853+.5)-.5)*45,aa)*step(431,r)*step(r,437);
                float sector=abs(a+.30);
                float edge=stroke((sector-.205)*r,aa);
                float delta=frac((_Scan.x-a)/6.2831853);
                float sweep=saturate(1-delta/_Scan.y);
                float beam=stroke(min(delta,1-delta)*6.2831853*r,aa*1.3);
                float mask=step(r,430);
                float alpha=(orbit+tick)*_Style.x + (edge*.5+step(sector,.205)*_Scan.z)*mask;
                float glow=(sweep*sweep*_Scan.w+beam*.85)*mask;
                float4 result=float4(lerp(_Human.rgb,_Cyan.rgb,saturate(glow*5)),saturate(alpha+glow));

                float2 xy=(q-_Planet.xy)/_Planet.z;
                float d=length(xy);
                if(d<1.045)
                {
                    float z=sqrt(saturate(1-dot(xy,xy)));
                    float light=dot(float3(xy,z),normalize(float3(-.86,.53,.27)));
                    float v=xy.y-xy.x*.095+xy.x*xy.x*.058;
                    float bands=sin(v*20)*.028+sin(v*44+.65)*.016+sin(v*9)*.043;
                    float3 disk=lerp(_Night.rgb,_Day.rgb,smoothstep(-.34,.97,light)*(.74+.26*z+bands));
                    disk+=_Rim.rgb*pow(1-z,3)*saturate(.28+light)*_Style.y;
                    float rim=1-smoothstep(.997,1.003,d);
                    result=float4(lerp(_Human.rgb,disk,rim),max(rim,.14*(1-smoothstep(1,1.045,d))));
                }
                return result;
            }
            ENDCG
        }
    }
}
