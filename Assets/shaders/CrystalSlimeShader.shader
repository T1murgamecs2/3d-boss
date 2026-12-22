Shader "Custom/CrystalMagicShader"
{
    Properties
    {
        [Header(Crystal Colors)]
        _DeepColor ("Deep Violet Base", Color) = (0.16, 0.02, 0.30, 1.0)
        _MagicColor ("Violet-Pink Swirl", Color) = (0.85, 0.14, 0.68, 1.0)
        _EdgeColor ("Edge Glow", Color) = (1.35, 0.25, 1.15, 1.0)
        _SpecColor ("Glass Highlight", Color) = (1.8, 1.3, 2.0, 1.0)

        [Header(Crystal Surface And Flow)]
        _RimPower ("Edge Glow Sharpness", Range(1.0, 8.0)) = 3.0
        _RimIntensity ("Edge Glow Intensity", Range(0.0, 3.0)) = 1.1
        _SpecPower ("Specular Sharpness", Range(16.0, 256.0)) = 96.0
        _SpecIntensity ("Specular Intensity", Range(0.0, 2.5)) = 1.1
        _FlowScale ("Swirl Scale", Range(1.0, 20.0)) = 6.0
        _FlowSpeed ("Swirl Speed", Range(0.0, 4.0)) = 1.0
        _Distortion ("Swirl Distortion", Range(0.0, 2.0)) = 0.65
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" }
        LOD 100

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float3 worldNormal : TEXCOORD0;
                float3 worldPos : TEXCOORD1;
            };

            fixed4 _DeepColor;
            fixed4 _MagicColor;
            fixed4 _EdgeColor;
            fixed4 _SpecColor;

            float _RimPower;
            float _RimIntensity;
            float _SpecPower;
            float _SpecIntensity;
            float _FlowScale;
            float _FlowSpeed;
            float _Distortion;

            float hash21(float2 p)
            {
                p = frac(p * float2(123.34, 456.21));
                p += dot(p, p + 45.32);
                return frac(p.x * p.y);
            }

            float noise2D(float2 p)
            {
                float2 i = floor(p);
                float2 f = frac(p);
                float2 u = f * f * (3.0 - 2.0 * f);

                float a = hash21(i);
                float b = hash21(i + float2(1.0, 0.0));
                float c = hash21(i + float2(0.0, 1.0));
                float d = hash21(i + float2(1.0, 1.0));

                return lerp(lerp(a, b, u.x), lerp(c, d, u.x), u.y);
            }

            float fbm(float2 p)
            {
                float value = 0.0;
                float amp = 0.5;
                for (int i = 0; i < 4; i++)
                {
                    value += amp * noise2D(p);
                    p *= 2.02;
                    amp *= 0.5;
                }
                return value;
            }

            v2f vert (appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.worldNormal = UnityObjectToWorldNormal(v.normal);
                o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float3 n = normalize(i.worldNormal);
                float3 v = normalize(_WorldSpaceCameraPos - i.worldPos);
                float t = _Time.y * _FlowSpeed;

                float3 refr = refract(-v, n, 0.72);
                float2 p = (i.worldPos.xy + i.worldPos.z * 0.65 + refr.xy * 0.5) * _FlowScale;

                float q = fbm(p + float2(t * 0.3, -t * 0.2));
                float r = fbm(p + _Distortion * float2(q, q * 0.7) + float2(-t * 0.2, t * 0.4));
                float pattern = fbm(p + _Distortion * 1.3 * float2(r, q) + t * 0.2);

                float3 col = lerp(_DeepColor.rgb, _MagicColor.rgb, smoothstep(0.2, 0.8, pattern));

                float fresnel = pow(1.0 - saturate(dot(n, v)), _RimPower);
                col += _EdgeColor.rgb * fresnel * _RimIntensity;

                float3 lightDir = normalize(_WorldSpaceLightPos0.xyz);
                float3 h = normalize(lightDir + v);
                float spec = pow(saturate(dot(n, h)), _SpecPower);
                col += _SpecColor.rgb * spec * _SpecIntensity;

                return fixed4(col, 1.0);
            }
            ENDCG
        }
    }
}


