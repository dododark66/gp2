Shader "Shader/WaterDrops"
{
    Properties
    {
        // This property is necessary to make the CommandBuffer.Blit bind the source texture to _MainTex
    }

    HLSLINCLUDE

    #pragma target 4.5
    #pragma only_renderers d3d11 playstation xboxone xboxseries vulkan metal switch switch2

    #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Common.hlsl"
    #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
    #include "Packages/com.unity.render-pipelines.high-definition/Runtime/ShaderLibrary/ShaderVariables.hlsl"
    #include "Packages/com.unity.render-pipelines.high-definition/Runtime/RenderPipeline/ShaderPass/ShaderPass.cs.hlsl"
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
        float3 NDCtexcoord : TEXCOORD1;
        PositionInputs positions : TEXCOORD2;
        UNITY_VERTEX_OUTPUT_STEREO
    };

    float3 TransformWorldToScreen( float3 worldPos )
    {
        float4 hclipPosition = TransformWorldToHClip( GetCameraRelativePositionWS( worldPos ) );
        float3 screenPos = hclipPosition.xyz / hclipPosition.w;
        return float3(screenPos.xy * 0.5 + 0.5, screenPos.z);
    }

    Varyings Vert(Attributes input)
    {
        Varyings output;
        UNITY_SETUP_INSTANCE_ID(input);
        UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
        output.positionCS = GetFullScreenTriangleVertexPosition(input.vertexID);
        output.texcoord = GetFullScreenTriangleTexCoord(input.vertexID);
        output.NDCtexcoord = TransformWorldToScreen(output.positionCS);
        output.positions = GetPositionInput(output.positionCS, 1 / _ScreenSize, GetAbsolutePositionWS(TransformObjectToWorld(input.vertexID)));
        return output;
    }

    float randomRange(float2 seed, float min, float max)
    {
        float rand = frac(sin(dot(seed, float2(12.9898, 78.233)))*43758.5453); //taken from unitys randomRange node implementation
        return lerp(min, max, rand);
    }

    float3 normalStrength(float3 input, float strength) //also from unity
    {
        return float3(input.rg * strength, lerp(1, input.b, saturate(strength)));
    }

    float2 gradientNoiseDir(float2 p) //also from unity
    {
        p = p % 289;
        float x = (34 * p.x + 1) * p.x % 289 + p.y;
        x = (34 * x + 1) * x % 289;
        x = frac(x / 41) * 2 - 1;
        return normalize(float2(x - floor(x + 0.5), abs(x) - 0.5));
    }

    float gradientNoise(float2 p) //you guessed it, also from unity
    {
        float2 ip = floor(p);
        float2 fp = frac(p);
        float d00 = dot(gradientNoiseDir(ip), fp);
        float d01 = dot(gradientNoiseDir(ip + float2(0, 1)), fp - float2(0, 1));
        float d10 = dot(gradientNoiseDir(ip + float2(1, 0)), fp - float2(1, 0));
        float d11 = dot(gradientNoiseDir(ip + float2(1, 1)), fp - float2(1, 1));
        fp = fp * fp * fp * (fp *( fp * 6 - 15) + 10);
        return lerp(lerp(d00, d01, fp.y), lerp(d10, d11, fp.y), fp.x);
    }

    float3 normalBlend(float3 a, float3 b)
    {
        return normalize(float3(a.rg + b.rg, a.b * b.b));
    }

    // List of properties to control your post process effect
    float _Intensity;
    TEXTURE2D(_MainTex);
    SAMPLER(sampler_MainTex);
    TEXTURE2D_X(_InputTex);
    SAMPLER(sampler_InputTex);

    float4 CustomPostProcess(Varyings input) : SV_Target
    {
        UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

        float2 ssuv = input.positions.positionSS;

        // single droplets
        float noise = gradientNoise(input.texcoord * 30) + 0.5f;
        float dropletoffset = (noise - 0.5f) * 0.7f;
        float2 dropletoffsetTex = (input.texcoord * 60 + dropletoffset);
        float2 floored = floor(dropletoffsetTex);
        float rand = randomRange(floored, 0, 1);
        float timed = frac(rand + (_Time * 0.2));
        float saturated = 1 - saturate(timed * 60);

        //sliding droplets
        float slidingnoise = gradientNoise(input.texcoord * 20) + 0.5f;
        float slidingoffset = slidingnoise * 0.5f;
        float slidinguvx = (input.texcoord.r * 60) + slidingoffset;
        float lines = randomRange(floor(slidinguvx), 0, 1);
        float slidingtimed = frac((_Time * lerp(1, 10.0, lines) + input.texcoord.g) * 0.3 + lines);
        float scaled = lerp(8,9, lines) * slidingtimed;
        float slidinguvy = saturate(1 - pow(1 - scaled, 5));
        float2 slidinguv = float2(slidinguvx, slidinguvy);
        

        float4 packedSliding = SAMPLE_TEXTURE2D(_MainTex, sampler_TrilinearRepeat, slidinguv);
        float3 unpackedsliding = UnpackNormal(packedSliding);
        float3 slidingNormal = normalStrength(unpackedsliding, _Intensity * 0.05);

        float4 packed = SAMPLE_TEXTURE2D(_MainTex, sampler_TrilinearRepeat, dropletoffsetTex);
        float3 unpacked = UnpackNormal(packed);
        float3 dropletnormal = normalStrength(unpacked, (saturated * 0.5f) * _Intensity);

        float3 normalCombined = normalBlend(slidingNormal, dropletnormal);//if whole slidingnormal, it warps the entire screen
        
        float2 offsetTexss = input.texcoord * float2(1,1) + normalCombined.rrr; 
        float3 sceneColor = SAMPLE_TEXTURE2D_X(_InputTex, sampler_InputTex, offsetTexss );
        
        

        return float4(sceneColor, 1);
    }

    ENDHLSL

    SubShader
    {
        Tags{ "RenderPipeline" = "HDRenderPipeline" "RenderType"="Transparent" "Queue"="Transparent" } 
        Pass
        {
            Name "WaterDrops"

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
