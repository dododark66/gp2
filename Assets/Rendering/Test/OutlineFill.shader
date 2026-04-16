Shader "Hidden/Scanning/OutlinerFill"
{
    Properties
    {
        _Color                 ("Color", Color)                    = (0, 0.5, 1, 1)
        _FalloffExponent       ("Falloff Exponent", Float)         = 3.0
        _BehindDepthColorScale ("Behind Depth Color Scale", Float) = 0.1
        _EmissionMultiplier    ("Emission Multiplier", Float)      = 2.5
        [NoScaleOffset]
        _BayerTexture          ("Bayer Texture", 2D)               = "white" {}
    }

    SubShader
    {
        Tags
        {
            "RenderType"     = "HDUnlitShader"
            "Queue"          = "Geometry"
            "RenderPipeline" = "HDRenderPipeline"
        }

        // Pass 0 - Visible fresnel fill
        Pass
        {
            Name "FillVisible"
            Tags { "LightMode" = "ForwardOnly" }

            ZWrite Off
            ZTest  LEqual
            Blend  SrcAlpha OneMinusSrcAlpha
            Cull   Back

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
            float  _FalloffExponent;
            float  _EmissionMultiplier;

            struct VertexInput
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
            };

            struct VertexOutput
            {
                float4 positionCS : SV_POSITION;
                float3 normalWS   : TEXCOORD0;
                float3 viewDirWS  : TEXCOORD1;
            };

            VertexOutput Vert( VertexInput IN )
            {
                VertexOutput OUT;
                float3 posWS   = TransformObjectToWorld( IN.positionOS.xyz );
                OUT.positionCS = TransformWorldToHClip( posWS );
                OUT.normalWS   = TransformObjectToWorldNormal( IN.normalOS );
                OUT.viewDirWS  = normalize( _WorldSpaceCameraPos.xyz - posWS );
                return OUT;
            }

            float4 Frag( VertexOutput IN ) : SV_Target
            {
                float3 normal  = normalize( IN.normalWS );
                float3 viewDir = normalize( IN.viewDirWS );

                float NdotV   = saturate( dot( viewDir, normal ) );
                float fresnel = pow( 1.0 - NdotV, _FalloffExponent );

                return float4( _Color.rgb * _EmissionMultiplier, fresnel * _Color.a );
            }
            ENDHLSL
        }

        // Pass 1 - Occluded fresnel fill with Bayer texture dithering
        Pass
        {
            Name "FillOccluded"
            Tags { "LightMode" = "ForwardOnly" }

            ZWrite Off
            ZTest  Greater
            Blend  SrcAlpha OneMinusSrcAlpha
            Cull   Back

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

            float4    _Color;
            float     _FalloffExponent;
            float     _BehindDepthColorScale;
            float     _EmissionMultiplier;
            Texture2D _BayerTexture;

            struct VertexInput
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
            };

            struct VertexOutput
            {
                float4 positionCS : SV_POSITION;
                float3 normalWS   : TEXCOORD0;
                float3 viewDirWS  : TEXCOORD1;
            };

            VertexOutput Vert( VertexInput IN )
            {
                VertexOutput OUT;
                float3 posWS   = TransformObjectToWorld( IN.positionOS.xyz );
                OUT.positionCS = TransformWorldToHClip( posWS );
                OUT.normalWS   = TransformObjectToWorldNormal( IN.normalOS );
                OUT.viewDirWS  = normalize( _WorldSpaceCameraPos.xyz - posWS );
                return OUT;
            }

            float4 FragOccluded( VertexOutput IN ) : SV_Target
            {
                float3 normal  = normalize( IN.normalWS );
                float3 viewDir = normalize( IN.viewDirWS );

                float NdotV   = saturate( dot( viewDir, normal ) );
                float fresnel = pow( 1.0 - NdotV, _FalloffExponent );

                // load Bayer value directly at pixel coordinate, tile at texture size
                uint2 pixelCoord = uint2( IN.positionCS.xy );
                int2  bayerCoord = int2( pixelCoord.x % 8, pixelCoord.y % 8 );
                float dither     = _BayerTexture.Load( int3( bayerCoord, 0 ) ).r;

                // fresnel drives density - edges render more dots than center
                clip( fresnel - dither );

                return float4( _Color.rgb * _BehindDepthColorScale * _EmissionMultiplier,
                               _Color.a   * _BehindDepthColorScale );
            }
            ENDHLSL
        }
    }
}
