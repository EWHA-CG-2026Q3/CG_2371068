Shader "Final/RottenWood"
{
    Properties
    {
        _BaseMap("Base Map", 2D) = "white" {}
        [Normal] _BumpMap("Normal Map", 2D) = "bump" {}
        _OcclusionMap("Occlusion Map", 2D) = "white" {}
        _RoughnessMap("Roughness Map", 2D) = "gray" {}
        _MossMap("Moss Overlay", 2D) = "gray" {}
        _MossAmount("Moss Amount", Range(0,1)) = .42
        _TextureRotate("Rotate Grain", Range(0,1)) = 0
        _BaseColor("Surface Tint", Color) = (1,1,1,1)
        _Relief("Normal Strength", Range(0,2)) = 1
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
                float nl = saturate(dot(n,light.direction));
    float3 h = normalize(light.direction+v);
    float ph = pow(saturate(dot(n,h)), lerp(12,85,wet));
    float fresnel = .045 + .55 * pow(1-saturate(dot(v,h)),5);
    half3 diffuse = albedo * (nl * half3(1.12,.94,.78) + .18 * saturate(-dot(n,light.direction)) * half3(.30,.49,.46));
    return (diffuse + ph * fresnel * wet * nl * 4.1) * light.color * light.distanceAttenuation * light.shadowAttenuation;
            }
            half4 Frag(Varyings i):SV_Target
            {
                float grain = sin(i.uv.x * 143 + 8*Noise(i.uv * float2(7,32)));
                float split = pow(saturate(1-abs(grain)),8) * smoothstep(.37,.62,Noise(i.uv*float2(18,12)));
                float contact = saturate(1 - i.world.y*.28);
                float growth = smoothstep(.47,.76, .71*Noise(i.world.xz*3 + i.world.y) + .29*contact);
                float rough = SAMPLE_TEXTURE2D(_RoughnessMap,sampler_RoughnessMap,i.uv).r;
                float wet = saturate((1-rough)*.81 + .24*Noise(i.world.xz*5 + i.world.y*2.8)+.21*split);
                float3 n = SurfaceNormal(i,float2(grain*.046, split*.09));
                half3 color = SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,i.uv).rgb * _BaseColor.rgb;
                half3 moss = SAMPLE_TEXTURE2D(_MossMap,sampler_MossMap,i.world.xz*.44 + i.world.xy*.13).rgb;
                color = lerp(color * (1-.30*split) * lerp(1,.75,wet), moss, growth*_MossAmount);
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
