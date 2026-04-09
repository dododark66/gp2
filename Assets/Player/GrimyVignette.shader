Shader "Shader/GrimyVignette"
{
    Properties
    {
        // This property is necessary to make the CommandBuffer.Blit bind the source texture to _MainTex
        [HDR] _EmissionColor("Glow Color", Color) = (1,1,1,1)
    }

    HLSLINCLUDE

    #pragma target 4.5
    #pragma only_renderers d3d11 playstation xboxone xboxseries vulkan metal switch switch2

    #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Common.hlsl"
    #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
    #include "Packages/com.unity.render-pipelines.high-definition/Runtime/ShaderLibrary/ShaderVariables.hlsl"
    #include "Packages/com.unity.render-pipelines.high-definition/Runtime/PostProcessing/Shaders/FXAA.hlsl"
    #include "Packages/com.unity.render-pipelines.high-definition/Runtime/PostProcessing/Shaders/RTUpscale.hlsl"

    struct Attributes
    {
        uint vertexID : SV_VertexID;
        UNITY_VERTEX_INPUT_INSTANCE_ID
    };

    struct Varyings
    {
        float4 positionCS : SV_POSITION;
        float2 texcoord   : TEXCOORD0;
        UNITY_VERTEX_OUTPUT_STEREO
    };

    Varyings Vert(Attributes input)
    {
        Varyings output;
        UNITY_SETUP_INSTANCE_ID(input);
        UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
        output.positionCS = GetFullScreenTriangleVertexPosition(input.vertexID);
        output.texcoord = GetFullScreenTriangleTexCoord(input.vertexID);
        return output;
    }

    float _Intensity;
    TEXTURE2D(_MainTex);
    SAMPLER(sampler_MainTex);
    float4 _EmissionColor;
    TEXTURE2D_X(_InputTex);
    float _Brightness;
    

    float4 CustomPostProcess(Varyings input) : SV_Target
    {
        UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
        float2 uv = input.texcoord.xy;
        float2 ssuv = uv * _ScreenSize.xy;
        float3 sourceColor = LOAD_TEXTURE2D_X(_InputTex, ssuv).rgb;
        float3 noise = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv).rgb;
        uv *= 1.0 - uv.yx;
        float vignette = uv.x * uv.y * 15.0f;
        vignette = pow(vignette, 0.15);
        float mask = smoothstep(0.4, 0.9, length(uv - float2(0.5,0.5)));
        float3 vignetteColor = (noise * mask);
        //vignetteColor *= mask;
        


        float3 color = lerp(sourceColor, Luminance(sourceColor), _Intensity);
        float3 leakage = pow(Luminance(color), 3.0);
        float3 finalcolor = color + (vignetteColor * leakage  * _Brightness);

        return float4((finalcolor) , 1);
    }

    ENDHLSL

    SubShader
    {
        Tags{ "RenderPipeline" = "HDRenderPipeline" }
        Pass
        {
            Name "GrimyVignette"

            ZWrite Off
            ZTest Always
            Blend Off
            Cull Off

            HLSLPROGRAM
                #pragma fragment CustomPostProcess
                #pragma vertex Vert
            ENDHLSL
        }
    }
    Fallback Off
}
