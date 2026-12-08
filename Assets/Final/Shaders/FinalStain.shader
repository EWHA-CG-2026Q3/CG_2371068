Shader "Final/Drag Stain Decal"
{
    Properties { _Stain("Stain texture", 2D) = "black" {} }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent-35" "RenderType"="Transparent" }
        Pass
        {
            Name "Project stain onto floor from scene depth"
            Cull Front ZWrite Off ZTest Always
            Blend SrcAlpha OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
            TEXTURE2D(_Stain); SAMPLER(sampler_Stain);
            struct Attributes { float4 positionOS:POSITION; };
            struct Varyings { float4 positionCS:SV_POSITION; };
            Varyings Vert(Attributes v)
            {
                Varyings o; o.positionCS = TransformObjectToHClip(v.positionOS.xyz); return o;
            }
            half4 Frag(Varyings i):SV_Target
            {
                float2 screen = GetNormalizedScreenSpaceUV(i.positionCS);
                float depth = SampleSceneDepth(screen);
                #if !UNITY_REVERSED_Z
                    depth = lerp(UNITY_NEAR_CLIP_VALUE, 1, depth);
                #endif
                float3 world = ComputeWorldSpacePosition(screen,depth,UNITY_MATRIX_I_VP);
                float3 box = TransformWorldToObject(world);
                clip(.499 - max(max(abs(box.x),abs(box.y)),abs(box.z)));
                float3 n = normalize(cross(ddy(world),ddx(world)));
                float floorMask = smoothstep(.55,.85,abs(n.y));
                half4 c = SAMPLE_TEXTURE2D(_Stain,sampler_Stain,box.xz+.5);
                return half4(c.rgb,c.a*floorMask);
            }
            ENDHLSL
        }
    }
}
