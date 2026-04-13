Shader "Hidden/Scanning/GhostScan"
{
    Properties
    {
        _ScanColor          ("Scan Color", Color)                  = (0, 1, 1, 1)
        _FresnelPower       ("Fresnel Power", Float)               = 3.0
        _FresnelIntensity   ("Fresnel Intensity", Float)           = 1.0
        _ChromaticAberration("Chromatic Aberration", Float)        = 0.02
        _Fade               ("Fade", Range(0, 1))                  = 1.0
        _EdgeBrightness     ("Edge Brightness", Float)             = 2.0
        _OutlineWidth       ("Outline Width (screen px)", Float)   = 4.0
        _OutlineBrightness  ("Outline Brightness", Float)          = 3.0
    }

    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent+1" }

        // ---------------------------------------------------------------
        // Pass 1 — Outline
        // Extruded back faces in clip space for uniform screen-space thickness.
        // ZTest Always so the outline shows through walls.
        // ---------------------------------------------------------------
        Pass
        {
            Name "GhostOutline"
            ZWrite Off
            ZTest Always
            Blend SrcAlpha OneMinusSrcAlpha
            Cull Front

            Stencil
            {
                Ref       64
                WriteMask 64
                Comp      Always
                Pass      Replace
            }

            HLSLPROGRAM
            #pragma vertex   VertOutline
            #pragma fragment FragOutline
            #include "Packages/com.unity.render-pipelines.high-definition/Runtime/RenderPipeline/RenderPass/CustomPass/CustomPassCommon.hlsl"

            float4 _ScanColor;
            float  _Fade;
            float  _OutlineWidth;
            float  _OutlineBrightness;

            struct VertexInput
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
            };

            struct VertexOutput
            {
                float4 positionCS : SV_POSITION;
            };

            VertexOutput VertOutline(VertexInput IN)
            {
                VertexOutput OUT;

                float3 posWS    = TransformObjectToWorld(IN.positionOS.xyz);
                float3 normalWS = TransformObjectToWorldNormal(IN.normalOS);
                float4 clipPos  = TransformWorldToHClip(posWS);

                // clip space extrusion — uniform thickness regardless of distance
                // project normal into clip space, normalize in XY only
                // multiply by clipPos.w for perspective correctness
                float2 clipNormalXY = mul((float3x3)UNITY_MATRIX_VP, normalWS).xy;
                float2 normalizedClipNormal = normalize(clipNormalXY);

                // _ScreenSize.xy is screen width/height in pixels
                // divide width by height to correct for aspect ratio
                float aspectRatio = _ScreenSize.x / _ScreenSize.y;
                normalizedClipNormal.x /= aspectRatio;

                clipPos.xy += normalizedClipNormal
                    * (_OutlineWidth / _ScreenSize.y)
                    * clipPos.w;

                OUT.positionCS = clipPos;
                return OUT;
            }

            float4 FragOutline() : SV_Target
            {
                return float4(_ScanColor.rgb * _OutlineBrightness, _Fade);
            }
            ENDHLSL
        }

        // ---------------------------------------------------------------
        // Pass 2 — Fresnel occluded (behind walls)
        // ZTest Greater — only renders where object is behind geometry.
        // Dimmed to suggest presence without being distracting.
        // ---------------------------------------------------------------
        Pass
        {
            Name "GhostFresnelOccluded"
            ZWrite Off
            ZTest Greater
            Blend SrcAlpha OneMinusSrcAlpha
            Cull Back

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

            float4 _ScanColor;
            float  _FresnelPower;
            float  _FresnelIntensity;
            float  _ChromaticAberration;
            float  _Fade;
            float  _EdgeBrightness;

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

            VertexOutput Vert(VertexInput IN)
            {
                VertexOutput OUT;
                float3 posWS   = TransformObjectToWorld(IN.positionOS.xyz);
                OUT.positionCS = TransformWorldToHClip(posWS);
                OUT.normalWS   = TransformObjectToWorldNormal(IN.normalOS);
                // _WorldSpaceCameraPos is a macro in HDRP ShaderVariables.hlsl
                // that correctly handles camera-relative rendering
                OUT.viewDirWS  = normalize(_WorldSpaceCameraPos.xyz - posWS);
                return OUT;
            }

            float4 FragOccluded(VertexOutput IN) : SV_Target
            {
                float3 normal  = normalize(IN.normalWS);
                float3 viewDir = normalize(IN.viewDirWS);

                float NdotV   = abs(dot(viewDir, normal));
                float fresnel = pow(1.0 - NdotV, _FresnelPower) * _FresnelIntensity;

                // chromatic aberration via per-channel normal offset
                float3 normalR = normalize(normal + float3( _ChromaticAberration, 0, 0));
                float3 normalB = normalize(normal - float3( _ChromaticAberration, 0, 0));

                float3 color = float3(
                    _ScanColor.r * pow(1.0 - abs(dot(viewDir, normalR)), _FresnelPower),
                    _ScanColor.g * fresnel,
                    _ScanColor.b * pow(1.0 - abs(dot(viewDir, normalB)), _FresnelPower))
                    * _EdgeBrightness;

                // significantly dimmed behind walls
                return float4(color * 0.3, fresnel * _Fade * 0.4);
            }
            ENDHLSL
        }

        // ---------------------------------------------------------------
        // Pass 3 — Fresnel visible (in front of geometry)
        // ZTest LEqual — only renders where object is visible.
        // Full brightness hologram effect.
        // ---------------------------------------------------------------
        Pass
        {
            Name "GhostFresnelVisible"
            ZWrite Off
            ZTest LEqual
            Blend SrcAlpha OneMinusSrcAlpha
            Cull Back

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

            float4 _ScanColor;
            float  _FresnelPower;
            float  _FresnelIntensity;
            float  _ChromaticAberration;
            float  _Fade;
            float  _EdgeBrightness;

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

            VertexOutput Vert(VertexInput IN)
            {
                VertexOutput OUT;
                float3 posWS   = TransformObjectToWorld(IN.positionOS.xyz);
                OUT.positionCS = TransformWorldToHClip(posWS);
                OUT.normalWS   = TransformObjectToWorldNormal(IN.normalOS);
                OUT.viewDirWS  = normalize(_WorldSpaceCameraPos.xyz - posWS);
                return OUT;
            }

            float4 Frag(VertexOutput IN) : SV_Target
            {
                float3 normal  = normalize(IN.normalWS);
                float3 viewDir = normalize(IN.viewDirWS);

                float NdotV   = abs(dot(viewDir, normal));
                float fresnel = pow(1.0 - NdotV, _FresnelPower) * _FresnelIntensity;

                float3 normalR = normalize(normal + float3( _ChromaticAberration, 0, 0));
                float3 normalB = normalize(normal - float3( _ChromaticAberration, 0, 0));

                float3 color = float3(
                    _ScanColor.r * pow(1.0 - abs(dot(viewDir, normalR)), _FresnelPower),
                    _ScanColor.g * fresnel,
                    _ScanColor.b * pow(1.0 - abs(dot(viewDir, normalB)), _FresnelPower))
                    * _EdgeBrightness;

                return float4(color, fresnel * _Fade);
            }
            ENDHLSL
        }
    }
}