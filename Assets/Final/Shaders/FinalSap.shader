Shader "Final/Sap Cavity"
{
    Properties { _Tint ("Sap", Color) = (.21,.029,.024,1) }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Pass
        {
            Cull Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
            half4 _Tint;
            CBUFFER_END
            struct A { float4 positionOS:POSITION; float3 normalOS:NORMAL; float2 uv:TEXCOORD0; };
            struct V { float4 positionCS:SV_POSITION; float3 world:TEXCOORD0; float3 normal:TEXCOORD1; float2 uv:TEXCOORD2; };
            V Vert(A input)
            {
                V o;
                o.world = TransformObjectToWorld(input.positionOS.xyz);
                o.positionCS = TransformWorldToHClip(o.world);
                o.normal = TransformObjectToWorldNormal(input.normalOS);
                o.uv = input.uv;
                return o;
            }
            half4 Frag(V i):SV_Target
            {
                float edges = pow(abs(2*i.uv.x-1),3.5);
                float fibres = pow(.5+.5*sin(i.uv.x*390+5*sin(i.uv.y*8)),4);
                float wet = pow(saturate(abs(dot(normalize(i.normal),GetWorldSpaceNormalizeViewDir(i.world)))),12);
                half3 rgb = half3(.009,.0022,.0026) + _Tint.rgb * edges * (.38 + .36*fibres + .30*wet);
                return half4(rgb,1);
            }
            ENDHLSL
        }
    }
}
