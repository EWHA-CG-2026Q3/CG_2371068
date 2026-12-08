#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
TEXTURE2D(_BumpMap); SAMPLER(sampler_BumpMap);
TEXTURE2D(_OcclusionMap); SAMPLER(sampler_OcclusionMap);
TEXTURE2D(_RoughnessMap); SAMPLER(sampler_RoughnessMap);
TEXTURE2D(_MossMap); SAMPLER(sampler_MossMap);
CBUFFER_START(UnityPerMaterial)
float4 _BaseMap_ST;
half4 _BaseColor;
half _Relief;
half _RimStrength;
half _SpecStrength;
half _MossAmount;
half _TextureRotate;
CBUFFER_END
struct Attributes { float4 positionOS:POSITION; float3 normalOS:NORMAL; float4 tangentOS:TANGENT; float2 uv:TEXCOORD0; };
struct Varyings {
    float4 positionCS:SV_POSITION;
    float3 world:TEXCOORD0;
    float3 normal:TEXCOORD1;
    float4 tangent:TEXCOORD2;
    float2 uv:TEXCOORD3;
    half fog:TEXCOORD4;
};
Varyings Vert(Attributes v)
{
    Varyings o;
    VertexPositionInputs p = GetVertexPositionInputs(v.positionOS.xyz);
    VertexNormalInputs n = GetVertexNormalInputs(v.normalOS, v.tangentOS);
    o.positionCS = p.positionCS;
    o.world = p.positionWS;
    o.normal = n.normalWS;
    o.tangent = float4(n.tangentWS, v.tangentOS.w * GetOddNegativeScale());
    float2 uv = lerp(v.uv, float2(-v.uv.y, v.uv.x), _TextureRotate);
    o.uv = TRANSFORM_TEX(uv, _BaseMap);
    o.fog = ComputeFogFactor(p.positionCS.z);
    return o;
}
half3 SurfaceNormal(Varyings i, float2 ridge)
{
    float3 n = normalize(i.normal);
    float3 t = normalize(i.tangent.xyz + .00001);
    float3 b = cross(n, t) * i.tangent.w;
    half3 detail = UnpackNormalScale(SAMPLE_TEXTURE2D(_BumpMap, sampler_BumpMap, i.uv), _Relief);
    detail.xy += ridge;
    detail.xy = lerp(detail.xy, float2(detail.y, -detail.x), _TextureRotate);
    return normalize(n * detail.z + t * detail.x + b * detail.y);
}
float Hash(float2 p) { return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5453); }
float Noise(float2 p)
{
    float2 a = floor(p), f = frac(p);
    f = f * f * (3 - 2 * f);
    return lerp(lerp(Hash(a), Hash(a + float2(1,0)),f.x), lerp(Hash(a + float2(0,1)), Hash(a+1),f.x),f.y);
}
