Shader "Rendering/Shaders/GhostScan"
{
    Properties
    {
        _ScanColor ("Scan Color", Color) = (0, 1, 1, 1)
        _GridScale ("Grid Scale", Float) = 10
        _GridThickness ("Grid Thickness", Float) = 0.05
        _NoiseScale ("Noise Scale", Float) = 3
        _NoiseStrength ("Noise Strength", Float) = 0.3
        _Fade ("Fade", Range(0,1)) = 1
        _FillOpacity ("Fill Opacity", Range(0,1)) = 0.15
    }

    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent+1" }

        Pass
        {
            Name "GhostScan"
            ZWrite Off
            ZTest Always
            Blend SrcAlpha OneMinusSrcAlpha
            Cull Off

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.high-definition/Runtime/RenderPipeline/RenderPass/CustomPass/CustomPassCommon.hlsl"

            float4 _ScanColor;
            float _GridScale;
            float _GridThickness;
            float _NoiseScale;
            float _NoiseStrength;
            float _Fade;
            float _FillOpacity;

            struct VertexInput
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
            };

            struct VertexOutput
            {
                float4 positionCS : SV_POSITION;
                float3 positionOS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
            };

            float Hash(float2 p)
            {
                p = frac(p * float2(234.34, 435.345));
                p += dot(p, p + 34.23);
                return frac(p.x * p.y);
            }

            float ValueNoise(float2 p)
            {
                float2 i = floor(p);
                float2 f = frac(p);
                float2 u = f * f * (3.0 - 2.0 * f);
                return lerp(
                    lerp(Hash(i), Hash(i + float2(1, 0)), u.x),
                    lerp(Hash(i + float2(0, 1)), Hash(i + float2(1, 1)), u.x),
                    u.y
                );
            }

            VertexOutput Vert(VertexInput IN)
            {
                VertexOutput OUT;
                OUT.positionCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.positionOS = IN.positionOS.xyz;
                OUT.normalWS = TransformObjectToWorldNormal(IN.normalOS);
                return OUT;
            }

            float4 Frag(VertexOutput IN) : SV_Target
            {
                float3 pos = IN.positionOS * _GridScale;

                float3 absNormal = abs(IN.normalWS);
                float2 gridUV;
                if (absNormal.y > absNormal.x && absNormal.y > absNormal.z)
                    gridUV = pos.xz;
                else if (absNormal.x > absNormal.z)
                    gridUV = pos.yz;
                else
                    gridUV = pos.xy;

                float2 grid = abs(frac(gridUV) - 0.5);
                float gridLine = max(
                    step(0.5 - _GridThickness, grid.x),
                    step(0.5 - _GridThickness, grid.y)
                );

                float noise = ValueNoise(IN.positionOS.xz * _NoiseScale)
                            + ValueNoise(IN.positionOS.xy * _NoiseScale * 0.7);
                noise = saturate(noise * 0.5);
                noise = lerp(1.0, noise, _NoiseStrength);

                float alpha = lerp(_FillOpacity, 1.0, gridLine) * _Fade * noise;

                return float4(_ScanColor.rgb, alpha);
            }
            ENDHLSL
        }
    }
}