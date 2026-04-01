Shader "Rendering/Shaders/ScanWave"
{
    Properties
    {
        _WaveColor ("Wave Color", Color) = (0, 1, 1, 1)
        _IntersectionColor ("Intersection Color", Color) = (1, 1, 1, 1)
        _IntersectionWidth ("Intersection Width", Float) = 0.3
        _DotScale ("Dot Scale", Float) = 20
        _DotThreshold ("Dot Threshold", Float) = 0.5
        _BodyOpacity ("Body Opacity", Float) = 0.05
        _Fade ("Fade", Range(0,1)) = 1
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Transparent"
            "Queue" = "Transparent+2"
            "DisableBatching" = "True"
        }

        Pass
        {
            Name "ScanWave"
            ZWrite Off
            ZTest LEqual
            Blend SrcAlpha OneMinusSrcAlpha
            Cull Front

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.high-definition/Runtime/RenderPipeline/RenderPass/CustomPass/CustomPassCommon.hlsl"

            float4 _WaveColor;
            float4 _IntersectionColor;
            float  _IntersectionWidth;
            float  _DotScale;
            float  _DotThreshold;
            float  _BodyOpacity;
            float  _Fade;

            struct VertexInput
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
            };

            struct VertexOutput
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
            };

            float DitheredDots( float3 worldPos )
            {
                float2 dotUV = worldPos.xz * _DotScale;
                float2 cell  = floor( dotUV );

                cell.x       += frac( cell.y * 0.5 ) > 0.25 ? 0.5 : 0.0;
                float2 local = frac( dotUV + float2( frac( cell.y * 0.5 ) > 0.25 ? 0.5 : 0.0, 0 ) ) - 0.5;

                return step( length( local ), _DotThreshold * 0.5 );
            }

            VertexOutput Vert( VertexInput IN )
            {
                VertexOutput OUT;
                float3       posWS = TransformObjectToWorld( IN.positionOS.xyz );
                OUT.positionCS     = TransformWorldToHClip( posWS );
                OUT.positionWS     = posWS;
                return OUT;
            }

            float4 Frag( VertexOutput IN ) : SV_Target
            {
                // sample depth buffer bound by the custom pass
                uint2 pixelCoords = uint2( IN.positionCS.xy );
                float rawDepth    = LOAD_TEXTURE2D_X( _CameraDepthTexture, pixelCoords ).r;
                float sceneDepth  = LinearEyeDepth( rawDepth, _ZBufferParams );
                float fragDepth   = LinearEyeDepth( IN.positionCS.z / IN.positionCS.w, _ZBufferParams );

                float depthDiff    = sceneDepth - fragDepth;
                float intersection = 1.0 - saturate( depthDiff / _IntersectionWidth );

                float dots             = DitheredDots( IN.positionWS );
                float intersectionDots = intersection * dots;

                float bodyAlpha         = _BodyOpacity * _Fade;
                float intersectionAlpha = intersectionDots * _Fade;

                float4 color = lerp(
                    float4( _WaveColor.rgb, bodyAlpha ),
                    float4( _IntersectionColor.rgb, intersectionAlpha ),
                    intersection
                );

                return color;
            }
            ENDHLSL
        }
    }
}