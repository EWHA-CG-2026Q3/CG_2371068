Shader "Final/Pavilion Puddle"
{
    Properties
    {
        _PavilionCube ("Pavilion probe capture", Cube) = "black" {}
        _ProbeCenter ("Capture origin", Vector) = (0,0,0,1)
        _ProbeMin ("Probe box minimum", Vector) = (-8,0,-10,0)
        _ProbeMax ("Probe box maximum", Vector) = (8,4,10,0)
        _WaterTint ("Tint", Color) = (.025,.045,.049,1)
        _ReflectionGain ("Reflection", Range(0,2)) = 1
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry+2" }
        Pass
        {
            Name "Box projection from pavilion probe"
            Tags { "LightMode"="UniversalForwardOnly" }
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            TEXTURECUBE(_PavilionCube); SAMPLER(sampler_PavilionCube);
            CBUFFER_START(UnityPerMaterial)
            float4 _ProbeCenter, _ProbeMin, _ProbeMax;
            half4 _WaterTint;
            half _ReflectionGain;
            CBUFFER_END
            struct A { float4 positionOS:POSITION; };
            struct V { float4 positionCS:SV_POSITION; float3 world:TEXCOORD0; half fog:TEXCOORD1; };
            V Vert(A input)
            {
                V o;
                o.world=TransformObjectToWorld(input.positionOS.xyz);
                o.positionCS=TransformWorldToHClip(o.world);
                o.fog=ComputeFogFactor(o.positionCS.z);
                return o;
            }
            half4 Frag(V i):SV_Target
            {
                float3 v=GetWorldSpaceNormalizeViewDir(i.world);
                float rip=sin(i.world.x*25+i.world.z*18+_Time.y*.43);
                float3 n=normalize(float3(rip*.012,1,cos(i.world.z*37-i.world.x*13)*.010));
                float3 reflected=reflect(-v,n);
                float3 chosen=lerp(_ProbeMin.xyz,_ProbeMax.xyz,step(0,reflected));
                float3 safe=lerp(-1,1,step(0,reflected))*max(abs(reflected),.0001);
                float3 ends=(chosen-i.world)/safe;
                float travel=max(0,min(ends.x,min(ends.y,ends.z)));
                float3 dir=i.world+reflected*travel-_ProbeCenter.xyz;
                float3 gaps=min(i.world-_ProbeMin.xyz,_ProbeMax.xyz-i.world);
                float weight=smoothstep(0,.67,min(gaps.x,min(gaps.y,gaps.z)));
                half3 reflection=SAMPLE_TEXTURECUBE_LOD(_PavilionCube,sampler_PavilionCube,normalize(dir),.55).rgb;
                float fresnel=.13+.74*pow(1-saturate(dot(n,v)),3.4);
                half3 color=_WaterTint.rgb*(.33+.49*max(0,SampleSH(n)))+
                    min(reflection,4)*fresnel*weight*_ReflectionGain;
                return half4(MixFog(color,i.fog),1);
            }
            ENDHLSL
        }
        UsePass "Mid/Mid_CreatureBark/BarkDepth"
        UsePass "Mid/Mid_CreatureBark/BarkNormals"
    }
}
