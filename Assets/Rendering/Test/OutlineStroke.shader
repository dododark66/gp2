Shader "Hidden/Scanning/OutlinerStroke"
{
    Properties
    {
        _Color            ("Color", Color)                = (0, 0.5, 1, 1)
        _Push             ("Push (screen pixels)", Float) = 8.0
        _EmissionMultiplier ("Emission Multiplier", Float) = 2.5
    }

    SubShader
    {
        Tags
        {
            "RenderType"     = "HDUnlitShader"
            "Queue"          = "Geometry"
            "RenderPipeline" = "HDRenderPipeline"
        }

        // Pass 0 - Outline visible (in front of geometry)
        Pass
        {
            Name "OutlineVisible"
            Tags { "LightMode" = "ForwardOnly" }

            ZWrite Off
            ZTest  LEqual
            Blend  SrcAlpha OneMinusSrcAlpha
            Cull   Front

            Stencil
            {
                Ref       64
                WriteMask 64
                Comp      Always
                Pass      Replace
            }

            HLSLPROGRAM
            #pragma vertex   Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.high-definition/Runtime/RenderPipeline/RenderPass/CustomPass/CustomPassCommon.hlsl"

            float4 _Color;
            float  _Push;
            float  _EmissionMultiplier;

            struct VertexInput
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
            };

            struct VertexOutput
            {
                float4 positionCS : SV_POSITION;
            };

            VertexOutput Vert( VertexInput IN )
            {
                VertexOutput OUT;
                float3 posWS    = TransformObjectToWorld( IN.positionOS.xyz );
                float3 normalWS = TransformObjectToWorldNormal( IN.normalOS );
                float4 clipPos  = TransformWorldToHClip( posWS );

                // clip space extrusion - uniform screen-space thickness, no gaps
                float2 clipNormal  = normalize( mul( (float3x3)UNITY_MATRIX_VP, normalWS ).xy );
                float  aspectRatio = _ScreenSize.x / _ScreenSize.y;
                clipNormal.x      /= aspectRatio;
                clipPos.xy        += clipNormal * (_Push / _ScreenSize.y) * clipPos.w;

                OUT.positionCS = clipPos;
                return OUT;
            }

            float4 Frag() : SV_Target
            {
                return float4( _Color.rgb * _EmissionMultiplier, _Color.a );
            }
            ENDHLSL
        }

        // Pass 1 - Outline occluded (behind geometry)
        Pass
        {
            Name "OutlineOccluded"
            Tags { "LightMode" = "ForwardOnly" }

            ZWrite Off
            ZTest  Greater
            Blend  SrcAlpha OneMinusSrcAlpha
            Cull   Front

            Stencil
            {
                Ref       64
                WriteMask 64
                Comp      Always
                Pass      Replace
            }

            HLSLPROGRAM
            #pragma vertex   Vert
            #pragma fragment FragOccluded
            #include "Packages/com.unity.render-pipelines.high-definition/Runtime/RenderPipeline/RenderPass/CustomPass/CustomPassCommon.hlsl"

            float4 _Color;
            float  _Push;

            struct VertexInput
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
            };

            struct VertexOutput
            {
                float4 positionCS : SV_POSITION;
            };

            VertexOutput Vert( VertexInput IN )
            {
                VertexOutput OUT;
                float3 posWS    = TransformObjectToWorld( IN.positionOS.xyz );
                float3 normalWS = TransformObjectToWorldNormal( IN.normalOS );
                float4 clipPos  = TransformWorldToHClip( posWS );

                float2 clipNormal  = normalize( mul( (float3x3)UNITY_MATRIX_VP, normalWS ).xy );
                float  aspectRatio = _ScreenSize.x / _ScreenSize.y;
                clipNormal.x      /= aspectRatio;
                clipPos.xy        += clipNormal * (_Push / _ScreenSize.y) * clipPos.w;

                OUT.positionCS = clipPos;
                return OUT;
            }

            float4 FragOccluded() : SV_Target
            {
                return float4( _Color.rgb, _Color.a * 0.15 );
            }
            ENDHLSL
        }
    }
}
