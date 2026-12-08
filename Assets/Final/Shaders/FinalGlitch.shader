Shader "Final/Screen Glitch"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Name "Fracture image"
            ZWrite Off ZTest Always Cull Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"
            float4 _PavilionGlitch;

            float Hash(float2 p) { return frac(sin(dot(p,float2(127.1,311.7)))*43758.5453); }
            half4 Frag(Varyings input):SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                float2 uv = input.texcoord;
                float level = _PavilionGlitch.x;
                float burst = _PavilionGlitch.y;
                float tick = floor(_PavilionGlitch.z * 19);
                float2 center = uv * 2 - 1;
                float edge = saturate(dot(center,center)*.58);
                float band = Hash(float2(floor(uv.y * 49),tick));
                float tear = step(.87,band) * (band-.87) * burst;
                uv += center * edge * (.012 * level + .018 * burst);
                uv.x += tear * .33 + (band-.5) * .004 * level;
                float2 split = float2((level * .004 + burst * .011) * (.43+edge),0);
                half3 rgb = SAMPLE_TEXTURE2D_X(_BlitTexture,sampler_LinearClamp,uv).rgb;
                rgb.r = SAMPLE_TEXTURE2D_X(_BlitTexture,sampler_LinearClamp,uv+split).r;
                rgb.b = SAMPLE_TEXTURE2D_X(_BlitTexture,sampler_LinearClamp,uv-split).b;
                float grain = Hash(floor(input.positionCS.xy) + tick) - .5;
                rgb = rgb * (1 - edge*(.16*level + .17*burst)) + grain * (.025*level + .024*burst);
                return half4(max(0,rgb),1);
            }
            ENDHLSL
        }
    }
}
