Shader "ERNEMETH/Orbital Sky"
{
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Opaque" "DisableBatching"="True" }
        Pass
        {
            Cull Off
            ZWrite Off
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.5
            #include "UnityCG.cginc"

            float4 _Sky; // pan in viewport heights, aspect, seed
            float2 _Intensity;

            struct VertexOutput
            {
                float4 position : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            VertexOutput vert(appdata_base v)
            {
                VertexOutput o;
                // Keep the quad stable even at planetary coordinates.
                o.position = float4(v.vertex.xy * 2.0, 0.5, 1);
                o.uv = v.vertex.xy * float2(_Sky.z, _ProjectionParams.x);
                return o;
            }

            float3 hashCell(float2 cell)
            {
                float3 p = frac(cell.xyx * float3(0.1031, 0.1030, 0.0973));
                p += dot(p, p.yxz + 33.33);
                return frac((p.xxy + p.yxx) * p.zyx);
            }

            float noise(float2 p)
            {
                float2 cell = floor(p);
                float2 f = smoothstep(0, 1, frac(p));
                float a = lerp(hashCell(cell).x, hashCell(cell + float2(1,0)).x, f.x);
                float b = lerp(hashCell(cell + float2(0,1)).x, hashCell(cell + 1).x, f.x);
                return lerp(a, b, f.y);
            }

            float stars(float2 p, float density, float radius)
            {
                float2 grid = p * density;
                float3 sampleData = hashCell(floor(grid));
                float2 delta = (frac(grid) - (0.12 + sampleData.xy * 0.76)) / density;
                float pixels = length(delta) * _ScreenParams.y;
                float size = radius * (0.55 + sampleData.z * 0.55);
                return exp2(-2.0 * pixels * pixels / (size * size)) * pow(sampleData.z, 4.0);
            }

            float4 frag(VertexOutput i) : SV_Target
            {
                float2 p = i.uv;
                float2 pan = _Sky.xy;
                float2 seed = float2(_Sky.w, 13.7);
                float distant = stars(p + pan * 0.18 + seed, 66, 1.05);
                float nearby = stars(p + pan - seed, 22, 1.65);

                float2 q = p + pan * 0.42;
                float2 cloud = float2(q.x, q.y + 0.35 * q.x) * float2(1.9, 4.2);
                float dust = noise(cloud) * 0.52 + noise(cloud * 2.2 + 6) * 0.28
                           + noise(cloud * 5.1) * 0.14 + noise(cloud * 13) * 0.06;
                float veil = smoothstep(0.30, 0.78, dust) * _Intensity.x;
                float3 space = float3(8, 17, 28) / 255.0;
                float3 color = space + distant * float3(0.35, 0.40, 0.46) * _Intensity.y;
                color += veil * float3(0.032, 0.067, 0.099);
                color += nearby * float3(0.54, 0.63, 0.69) * _Intensity.y;
                #ifndef UNITY_COLORSPACE_GAMMA
                    color = float3(GammaToLinearSpaceExact(color.r),
                                   GammaToLinearSpaceExact(color.g),
                                   GammaToLinearSpaceExact(color.b));
                #endif
                return float4(color, 1);
            }
            ENDCG
        }
    }
}
