Shader "Final/Watcher Eyes"
{
    Properties
    {
        [HDR] _EyeColor ("Ember", Color) = (3,.05,.014,1)
        _EyeVisibility ("Visibility", Range(0,1)) = 1
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+20" "RenderType"="Transparent" }
        Pass
        {
            Cull Off ZWrite Off
            Blend One OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
            half4 _EyeColor;
            float _EyeVisibility;
            CBUFFER_END
            struct A { float4 positionOS:POSITION; float2 uv:TEXCOORD0; };
            struct V { float4 positionCS:SV_POSITION; float2 uv:TEXCOORD0; };
            V Vert(A input)
            {
                V o; o.positionCS = TransformObjectToHClip(input.positionOS.xyz); o.uv = input.uv; return o;
            }
            half4 Frag(V i):SV_Target
            {
                float2 p = (i.uv * 2 - 1) * float2(1,1.42);
                float r = length(p);
                float halo = exp(-r*r*16) * saturate(1-r) * .12;
                float iris = (1-smoothstep(.16,.42,r)) * (1 - .28 * exp(-abs(p.x)*60));
                float core = exp(-dot(p*float2(1,1.18),p*float2(1,1.18))*49) * .44;
                float opacity = saturate(iris*.84 + halo*.31)*_EyeVisibility;
                return half4((_EyeColor.rgb * (iris+halo) + half3(.22,.005,.011)*core)*_EyeVisibility,opacity);
            }
            ENDHLSL
        }
    }
}
