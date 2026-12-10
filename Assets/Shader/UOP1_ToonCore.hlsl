#ifndef UOP1_TOON_CORE_INCLUDED
#define UOP1_TOON_CORE_INCLUDED

#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/CommonMaterial.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

// Exact IEC 61966-2-1 sRGB -> Linear matching Unity Shader Graph Gradient / Colorspace nodes
float UOP1_SRGBToLinear(float c)
{
    return (c <= 0.0404499993) ? (c * 0.0773993805) : pow(abs((c + 0.0549999997) * 0.947867334), 2.4000001);
}

float3 UOP1_SRGBToLinear(float3 c)
{
    return float3(
        UOP1_SRGBToLinear(c.x),
        UOP1_SRGBToLinear(c.y),
        UOP1_SRGBToLinear(c.z));
}

// Unity Shader Graph RGB <-> HSV helpers
float3 UOP1_RGBToHSV(float3 c)
{
    float4 K = float4(0.0, -1.0 / 3.0, 2.0 / 3.0, -1.0);
    float4 p = lerp(float4(c.bg, K.wz), float4(c.gb, K.xy), step(c.b, c.g));
    float4 q = lerp(float4(p.xyw, c.r), float4(c.r, p.yzx), step(p.x, c.r));
    float d = q.x - min(q.w, q.y);
    float e = 1.0e-10;
    return float3(abs(q.z + (q.w - q.y) / (6.0 * d + e)), d / (q.x + e), q.x);
}

float3 UOP1_HSVToRGB(float3 c)
{
    float4 K = float4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    float3 p = abs(frac(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * lerp(K.xxx, saturate(p - K.xxx), c.y);
}

// Real-time main light shadow sampling (matches MainLight custom function: no shadowmask/fade blending)
half UOP1_SampleMainLightShadow(float3 positionWS)
{
    #if defined(_MAIN_LIGHT_SHADOWS) && !defined(_RECEIVE_SHADOWS_OFF)
        float4 shadowCoord = TransformWorldToShadowCoord(positionWS);
        return MainLightRealtimeShadow(shadowCoord);
    #else
        return 1.0h;
    #endif
}

// Additional lights toon ramp + scalar specular mask (exact 5-stop sRGB gradient from DXBC)
void UOP1_AdditionalLightsToon(
    float3 positionWS,
    float3 normalWS,
    float3 viewDirWS,
    float smoothness,
    out float3 outDiffuse,
    out float outSpecMask)
{
    float shininess = exp2(smoothness * 10.0 + 1.0);
    float3 diffuseAccum = float3(0.0, 0.0, 0.0);
    float specAccum = 0.0;

    int pixelLightCount = GetAdditionalLightsCount();
    for (int i = 0; i < pixelLightCount; ++i)
    {
        Light light = GetAdditionalLight(i, positionWS);
        float3 attenColor = light.color * (light.distanceAttenuation * light.shadowAttenuation);
        diffuseAccum += attenColor * saturate(dot(normalWS, light.direction));
        float3 halfVec = SafeNormalize(light.direction + viewDirWS);
        specAccum += attenColor.r * pow(saturate(dot(normalWS, halfVec)), shininess);
    }

    float3 hsv = UOP1_RGBToHSV(diffuseAccum);
    float v = hsv.z;

    // 5-stop sRGB gradient:
    // (0.0 -> 0.0), (0.0168154407 -> 0.514917791), (0.237232 -> 0.745283008),
    // (0.250934601 -> 0.984245598), (1.0 -> 1.0)
    float s = 0.0;
    s = lerp(s, 0.514917791, saturate(v * 59.4691505));
    s = lerp(s, 0.745283008, saturate((v - 0.0168154407) * 4.53686428));
    s = lerp(s, 0.984245598, saturate((v - 0.237232) * 72.9788437));
    s = lerp(s, 1.0,         saturate((v - 0.250934601) * 1.33499694));

    hsv.z = UOP1_SRGBToLinear(s);
    outDiffuse = UOP1_HSVToRGB(hsv);
    outSpecMask = step(0.5, specAccum);
}

// Main light + Baked GI toon lighting model (both LIGHTMAP_ON and dynamic SH branches from DXBC)
float3 UOP1_MainLightAndGI(float3 positionWS, float3 normalWS, float2 lightmapUV)
{
    half shadowAtten = UOP1_SampleMainLightShadow(positionWS);

    #if defined(LIGHTMAP_ON)
        float3 bakedGI = SampleLightmap(lightmapUV, normalWS);
        float3 lmHSV = UOP1_RGBToHSV(bakedGI);
        float lv = lmHSV.z;

        // 4-stop sRGB gradient on lightmap HSV Value (DXBC kw_LIGHTMAP_ON):
        // (0.00117494504 -> 0.179245293), (0.0408941805 -> 0.349056601),
        // (0.629678786 -> 0.934984028), (0.765194684 -> 1.0)
        float lmRamp = 0.179245293;
        lmRamp = lerp(lmRamp, 0.349056601, saturate((lv - 0.00117494504) * 25.1767178));
        lmRamp = lerp(lmRamp, 0.934984028, saturate((lv - 0.0408941805)  * 1.69841409));
        lmRamp = lerp(lmRamp, 1.0,         saturate((lv - 0.629678786)   * 7.37923574));

        lmHSV.z = UOP1_SRGBToLinear(lmRamp);
        float3 giToon = UOP1_HSVToRGB(lmHSV);

        // 2-stop sRGB shadow ramp + 20..40m camera distance fade (DXBC LIGHTMAP_ON + _MAIN_LIGHT_SHADOWS):
        float shT = saturate((shadowAtten - 0.411764711) * 24.2812176);
        float3 shSRGB = lerp(float3(0.247698702, 0.327278293, 0.481132097), float3(1.0, 1.0, 1.0), shT);
        float3 shadowRamp = UOP1_SRGBToLinear(shSRGB);
        float distFade = saturate((distance(_WorldSpaceCameraPos, positionWS) - 20.0) * 0.05);
        return giToon * saturate(distFade + shadowRamp);
    #else
        float mainNdotL = saturate(dot(_MainLightPosition.xyz, normalWS)) * shadowAtten;
        float t = saturate((mainNdotL - 0.179293498) * 37.3631973);
        float3 rampSRGB = lerp(float3(0.564130604, 0.705652177, 0.801886797), float3(1.0, 1.0, 1.0), t);
        float3 mainDiffuse = _MainLightColor.rgb * UOP1_SRGBToLinear(rampSRGB);

        float3 sh = max(float3(0.0, 0.0, 0.0), SampleSH(normalWS));
        float3 gi3 = sh * 3.0;
        float3 giTerm = gi3 + step(1.0, 1.0 - gi3);
        return saturate(mainDiffuse * 0.3 + giTerm);
    #endif
}

// Main directional light stepped specular (unmasked by shadowAttenuation per DXBC)
float UOP1_MainLightSpecularMask(float3 normalWS, float3 viewDirWS, float smoothness)
{
    float shininess = exp2(smoothness * 10.0 + 1.0);
    float3 halfVec = SafeNormalize(_MainLightPosition.xyz + viewDirWS);
    return step(0.5, pow(saturate(dot(normalWS, halfVec)), shininess));
}

// Shader Graph Fog subgraph (linear blend with ComputeFogFactor(positionCS.z), applied BEFORE emission)
float3 UOP1_ApplyShaderGraphFog(float3 color, float positionCSz)
{
    #if defined(FOG_LINEAR) || defined(FOG_EXP) || defined(FOG_EXP2)
        float fogDensity = saturate(ComputeFogFactor(positionCSz));
        return lerp(color, unity_FogColor.rgb, fogDensity);
    #else
        return color;
    #endif
}

// Standard Unity Shader Graph 2D Gradient Noise
float2 UOP1_GradientNoiseDir(float2 p)
{
    p = p % 289.0;
    float x = (34.0 * p.x + 1.0) * p.x % 289.0 + p.y;
    x = (34.0 * x + 1.0) * x % 289.0;
    x = frac(x / 41.0) * 2.0 - 1.0;
    return normalize(float2(x - floor(x + 0.5), abs(x) - 0.5));
}

float UOP1_GradientNoise(float2 uv, float scale)
{
    float2 p = uv * scale;
    float2 ip = floor(p);
    float2 fp = frac(p);
    float d00 = dot(UOP1_GradientNoiseDir(ip), fp);
    float d01 = dot(UOP1_GradientNoiseDir(ip + float2(0.0, 1.0)), fp - float2(0.0, 1.0));
    float d10 = dot(UOP1_GradientNoiseDir(ip + float2(1.0, 0.0)), fp - float2(1.0, 0.0));
    float d11 = dot(UOP1_GradientNoiseDir(ip + float2(1.0, 1.0)), fp - float2(1.0, 1.0));
    fp = fp * fp * fp * (fp * (fp * 6.0 - 15.0) + 10.0);
    return lerp(lerp(d00, d01, fp.y), lerp(d10, d11, fp.y), fp.x) + 0.5;
}

// Standard Unity Shader Graph 3-octave Simple Noise
float UOP1_NoiseRandomValue(float2 uv)
{
    return frac(sin(dot(uv, float2(12.9898, 78.233))) * 43758.5453);
}

float UOP1_ValueNoise(float2 uv)
{
    float2 i = floor(uv);
    float2 f = frac(uv);
    f = f * f * (3.0 - 2.0 * f);
    float r0 = lerp(UOP1_NoiseRandomValue(i + float2(0.0, 0.0)), UOP1_NoiseRandomValue(i + float2(1.0, 0.0)), f.x);
    float r1 = lerp(UOP1_NoiseRandomValue(i + float2(0.0, 1.0)), UOP1_NoiseRandomValue(i + float2(1.0, 1.0)), f.x);
    return lerp(r0, r1, f.y);
}

float UOP1_SimpleNoise(float2 uv, float scale)
{
    float t = 0.0;
    float freq = pow(2.0, 0.0);
    float amp = pow(0.5, 3.0);
    t += UOP1_ValueNoise(uv * (scale / freq)) * amp;

    freq = pow(2.0, 1.0);
    amp = pow(0.5, 2.0);
    t += UOP1_ValueNoise(uv * (scale / freq)) * amp;

    freq = pow(2.0, 2.0);
    amp = pow(0.5, 1.0);
    t += UOP1_ValueNoise(uv * (scale / freq)) * amp;

    return t;
}

#endif
