Shader "Final/Bark"
{
    Properties
    {
        _BaseMap("Base Map", 2D) = "white" {}
        [Normal] _BumpMap("Normal Map", 2D) = "bump" {}
        _OcclusionMap("Occlusion Map", 2D) = "white" {}
        _RoughnessMap("Roughness Map", 2D) = "gray" {}
        _MossMap("Moss Overlay", 2D) = "gray" {}
        _MossAmount("Moss Amount", Range(0,1)) = .45
        _TextureRotate("Rotate Grain", Range(0,1)) = 0
        _BaseColor("Surface Tint", Color) = (1,1,1,1)
        _Relief("Normal Strength", Range(0,2)) = 1
        _RimStrength("Rim Strength", Range(0,1)) = 1
        _SpecStrength("Highlight Strength", Range(0,1)) = 1
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Pass
        {
            Name "DirectLighting"
            Tags { "LightMode"="UniversalForwardOnly" }
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_fog
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile _ _ADDITIONAL_LIGHTS
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #include "FinalWoodCommon.hlsl"
            half3 Shade(half3 albedo, float3 n, float3 v, float wet, Light light)
            {
                float wrapped = saturate(dot(n, light.direction) * .52 + .48);
    float rim = pow(1 - saturate(dot(n,v)), 3.4) * saturate(dot(light.direction,-v)*.6+.4);
    float spec = pow(saturate(dot(reflect(-light.direction,n),v)), 22) * wet * .26;
    return (albedo * wrapped * wrapped + rim * half3(.12,.23,.21) * _RimStrength + spec * _SpecStrength) * light.color * light.distanceAttenuation * light.shadowAttenuation;
            }
            half4 Frag(Varyings i):SV_Target
            {
                float fracture = sin(i.uv.x * 102 + 3.2 * Noise(i.uv * float2(7,18)));
                float cracks = pow(saturate(1 - abs(fracture)), 7);
                float moss = smoothstep(.51,.74, Noise(i.world.xz*7+i.world.y*3) * .77 + Noise(i.uv*58)*.23);
                float3 n = SurfaceNormal(i,float2(fracture*.068, (Noise(i.uv*71)-.5)*.09));
                float rough = SAMPLE_TEXTURE2D(_RoughnessMap,sampler_RoughnessMap,i.uv).r;
                float wet = saturate((1-rough)*.86 + cracks*.32);
                half3 color = SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,i.uv).rgb * _BaseColor.rgb;
                color = lerp(color * lerp(1,.63,cracks), color * half3(.59,.91,.49),moss*_MossAmount);
                half ao = SAMPLE_TEXTURE2D(_OcclusionMap,sampler_OcclusionMap,i.uv).g;
                float3 v = GetWorldSpaceNormalizeViewDir(i.world);
                half3 result = color * (max(0,SampleSH(n))*.74 + half3(.038,.042,.039)) * ao;
                result += Shade(color,n,v,wet,GetMainLight(TransformWorldToShadowCoord(i.world)));
                #if defined(_ADDITIONAL_LIGHTS)
                InputData inputData = (InputData)0;
                inputData.positionWS = i.world;
                inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(i.positionCS);
                #if USE_CLUSTER_LIGHT_LOOP
                [loop] for (uint lightIndex = 0; lightIndex < min(URP_FP_DIRECTIONAL_LIGHTS_COUNT, MAX_VISIBLE_LIGHTS); ++lightIndex)
                    result += Shade(color,n,v,wet,GetAdditionalLight(lightIndex,i.world,half4(1,1,1,1)));
                #endif
                uint count = GetAdditionalLightsCount();
                LIGHT_LOOP_BEGIN(count)
                    result += Shade(color,n,v,wet,GetAdditionalLight(lightIndex,i.world,half4(1,1,1,1)));
                LIGHT_LOOP_END
                #endif
                return half4(MixFog(result,i.fog),1);
            }
            ENDHLSL
        }
        UsePass "Mid/Mid_CreatureBark/BarkShadow"
        UsePass "Mid/Mid_CreatureBark/BarkDepth"
        UsePass "Mid/Mid_CreatureBark/BarkNormals"
    }
}
