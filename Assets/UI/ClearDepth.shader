Shader "FullScreen/ClearDepth"
{
    SubShader
    {
        Tags{ "RenderPipeline" = "HDRenderPipeline" }
        Pass
        {
            Name "ClearDepth"

            ZWrite Off
            ZTest Always
            ColorMask 0
            Cull Off

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            #include "Packages/com.unity.render-pipelines.high-definition/Runtime/RenderPipeline/RenderPass/CustomPass/CustomPassCommon.hlsl"

            float4 Frag(Varyings _) : SV_Target
            {
                return float4(0, 0, 0, 0);
            }

            float FragDepth(Varyings _) : SV_Depth
            {
                return 0.0;
            }

            ENDHLSL
        }
    }
    Fallback Off
}
