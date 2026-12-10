Shader "UOP1/Water_Sea"
{
    Properties
    {
        Shallow_Water_Color("Shallow Water Color", Color) = (0.4431373, 0.8750768, 0.8980392, 0.3176471)
        Trough_Color("Trough Color", Color) = (0, 0.03410326, 0.7215686, 0.4627451)
        Foam_Color("Foam Color", Color) = (1, 1, 1, 0.5450981)
        Water_Depth("Water Depth", Range(0, 70)) = 5
        Refaction_Scale("Refaction Scale", Range(0, 10)) = 1
        Refraction_Height("Refraction Height", Range(0, 1)) = 0.2
        Refraction_Evolution_Speed("Refraction Evolution Speed", Range(0, 5)) = 1.5
        Foam_Scale("Foam Scale", Range(0, 10)) = 5
        Foam_Amount("Foam Amount", Range(0, 10)) = 5
        Foam_Cutoff("Foam Cutoff", Range(0, 10)) = 3.5
        Foam_Evolution_Speed("Foam Evolution Speed", Range(0, 3)) = 1.25
        Global_Fading("Global Fading Distance", Float) = 30
        Vector1_77A997E("Shadow Intensity", Range(0, 1)) = 0.5
        Vector1_25aa78d5cd65435697c3191e93a6343a("Wave Period", Float) = 10
        Vector1_707bdef874cb42eb8b6d49e6e1b05c44("WaveSpeed", Float) = 2
        Vector1_e9c25d97b3c945c396e5f78c4ad28a04("WaveAmplitude", Float) = 0.5
        Vector1_e447c4cc8b7d4aa1bb50df149727dbaf("WaveControl", Float) = 1
        [NonModifiableTextureData][NoScaleOffset] _SampleTexture2D_8be6625426a343f09fa1a27e16ec1d13_Texture_1("Texture2D", 2D) = "white" {}
        [HideInInspector][NoScaleOffset] unity_Lightmaps("unity_Lightmaps", 2DArray) = "" {}
        [HideInInspector][NoScaleOffset] unity_LightmapsInd("unity_LightmapsInd", 2DArray) = "" {}
        [HideInInspector][NoScaleOffset] unity_ShadowMasks("unity_ShadowMasks", 2DArray) = "" {}
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline" = "UniversalPipeline"
            "RenderType" = "Transparent"
            "Queue" = "Transparent"
            "UniversalMaterialType" = "Unlit"
        }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

        CBUFFER_START(UnityPerMaterial)
            float4 _SampleTexture2D_8be6625426a343f09fa1a27e16ec1d13_Texture_1_TexelSize;
            float4 Shallow_Water_Color;
            float4 Trough_Color;
            float4 Foam_Color;
            float Water_Depth;
            float Refaction_Scale;
            float Refraction_Height;
            float Refraction_Evolution_Speed;
            float Foam_Scale;
            float Foam_Amount;
            float Foam_Cutoff;
            float Foam_Evolution_Speed;
            float Global_Fading;
            float Vector1_77A997E;
            float Vector1_25aa78d5cd65435697c3191e93a6343a;
            float Vector1_707bdef874cb42eb8b6d49e6e1b05c44;
            float Vector1_e9c25d97b3c945c396e5f78c4ad28a04;
            float Vector1_e447c4cc8b7d4aa1bb50df149727dbaf;
        CBUFFER_END

        TEXTURE2D(_SampleTexture2D_8be6625426a343f09fa1a27e16ec1d13_Texture_1);
        SAMPLER(sampler_SampleTexture2D_8be6625426a343f09fa1a27e16ec1d13_Texture_1);

        float3 ApplySeaWaveDisplacement(float3 positionOS)
        {
            float waveTime = Vector1_e447c4cc8b7d4aa1bb50df149727dbaf * _TimeParameters.x;
            float phase = (6.28318596 / Vector1_25aa78d5cd65435697c3191e93a6343a) *
                          (positionOS.x - Vector1_707bdef874cb42eb8b6d49e6e1b05c44 * waveTime);
            float ampRaw = Vector1_e9c25d97b3c945c396e5f78c4ad28a04;
            float amp = length(float3(ampRaw, ampRaw, ampRaw)) - ampRaw;
            return float3(positionOS.x, sin(phase) * amp, positionOS.z);
        }
        ENDHLSL

        Pass
        {
            Name "Pass"
            Tags
            {
                "LightMode" = "UniversalForward"
            }

            Cull Off
            Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha
            ZTest LEqual
            ZWrite Off
            ColorMask RGBA

            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag

            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #pragma multi_compile _ LIGHTMAP_SHADOW_MIXING
            #pragma multi_compile _ SHADOWS_SHADOWMASK
            #pragma multi_compile _ DIRLIGHTMAP_COMBINED
            #pragma multi_compile _ LIGHTMAP_ON
            #pragma multi_compile_fog
            #pragma multi_compile_instancing

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareOpaqueTexture.hlsl"

            struct Attributes
            {
                float3 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float4 tangentOS : TANGENT;
                float4 uv1 : TEXCOORD1;
                float4 uv2 : TEXCOORD2;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float4 tangentWS : TEXCOORD2;
                float4 uv1 : TEXCOORD3;
                float4 uv2 : TEXCOORD4;
                float3 viewDirWS : TEXCOORD5;
                float fogFactor : TEXCOORD6;
                #if defined(REQUIRES_VERTEX_SHADOW_COORD_INTERPOLATOR)
                    float4 shadowCoord : TEXCOORD7;
                #endif
                UNITY_VERTEX_INPUT_INSTANCE_ID
                UNITY_VERTEX_OUTPUT_STEREO
            };

            float2 GradientNoiseDir(float2 p)
            {
                p = fmod(p, 289.0);
                float x = fmod((34.0 * p.x + 1.0) * p.x, 289.0) + p.y;
                x = fmod((34.0 * x + 1.0) * x, 289.0);
                x = frac(x * 0.024390243) * 2.0 - 1.0;
                return normalize(float2(x - floor(x + 0.5), abs(x) - 0.5));
            }

            float GradientNoise(float2 uv, float scale)
            {
                float2 p = uv * scale;
                float2 ip = floor(p);
                float2 fp = frac(p);
                float d00 = dot(GradientNoiseDir(ip), fp);
                float d01 = dot(GradientNoiseDir(ip + float2(0.0, 1.0)), fp - float2(0.0, 1.0));
                float d10 = dot(GradientNoiseDir(ip + float2(1.0, 0.0)), fp - float2(1.0, 0.0));
                float d11 = dot(GradientNoiseDir(ip + float2(1.0, 1.0)), fp - float2(1.0, 1.0));
                fp = fp * fp * fp * (fp * (fp * 6.0 - 15.0) + 10.0);
                return lerp(lerp(d00, d01, fp.y), lerp(d10, d11, fp.y), fp.x) + 0.5;
            }

            float SimpleNoiseRandomValue(float2 uv)
            {
                return frac(sin(dot(uv, float2(12.9898005, 78.2330017))) * 43758.5469);
            }

            float ValueNoise(float2 uv)
            {
                float2 i = floor(uv);
                float2 f = frac(uv);
                f = f * f * (3.0 - 2.0 * f);

                float r0 = SimpleNoiseRandomValue(i + float2(0.0, 0.0));
                float r1 = SimpleNoiseRandomValue(i + float2(1.0, 0.0));
                float r2 = SimpleNoiseRandomValue(i + float2(0.0, 1.0));
                float r3 = SimpleNoiseRandomValue(i + float2(1.0, 1.0));

                float bottom = lerp(r0, r1, f.x);
                float top = lerp(r2, r3, f.x);
                return lerp(bottom, top, f.y);
            }

            float SimpleNoise3Octaves(float2 uv, float scale)
            {
                float t = 0.0;
                t += ValueNoise(uv * (scale * 1.0))  * 0.125;
                t += ValueNoise(uv * (scale * 0.5))  * 0.25;
                t += ValueNoise(uv * (scale * 0.25)) * 0.5;
                return t;
            }

            float3 NormalFromHeightTangent(float height, float strength, float3 positionWS, float3 unnormalizedNormalWS, float4 tangentWS)
            {
                float renormFactor = 1.0 / length(unnormalizedNormalWS);
                float3 N = unnormalizedNormalWS * renormFactor;

                float3 worldDerivativeX = ddx(positionWS);
                float3 worldDerivativeY = ddy(positionWS);

                float3 crossX = cross(N, worldDerivativeX);
                float3 crossY = cross(worldDerivativeY, N);
                float d = dot(worldDerivativeX, crossY);
                float sgn = d < 0.0 ? -1.0 : 1.0;
                float surface = sgn / max(1.19209299e-15, abs(d));

                float dHdx = ddx(height);
                float dHdy = ddy(height);
                float3 surfGrad = surface * (dHdx * crossY + dHdy * crossX);
                float3 perturbedNormalWS = SafeNormalize(N - strength * surfGrad);

                float handedness = (tangentWS.w > 0.0 ? 1.0 : -1.0) * (unity_WorldTransformParams.w >= 0.0 ? 1.0 : -1.0);
                float3 T = tangentWS.xyz * renormFactor;
                float3 B = cross(unnormalizedNormalWS, tangentWS.xyz) * handedness * renormFactor;

                float3 row0 = cross(B, N);
                float3 row1 = cross(N, T);
                float3 row2 = cross(T, B);
                float detSign = dot(T, row0) < 0.0 ? -1.0 : 1.0;

                float3 tangentNormal = float3(
                    dot(row0, perturbedNormalWS),
                    dot(row1, perturbedNormalWS),
                    dot(row2, perturbedNormalWS)
                ) * detSign;

                return SafeNormalize(tangentNormal);
            }

            float3 SampleMainLightToonRamp(float ndotl)
            {
                const float3 shadowTintSRGB = float3(0.564130604, 0.705652177, 0.801886797);
                float t = saturate(37.3631973 * (ndotl - 0.179293498));
                float3 rampSRGB = lerp(shadowTintSRGB, float3(1.0, 1.0, 1.0), t);
                return pow(abs((rampSRGB + 0.055) * 0.947867334), 2.4);
            }

            Varyings vert(Attributes input)
            {
                Varyings output = (Varyings)0;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_TRANSFER_INSTANCE_ID(input, output);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);

                float3 displacedOS = ApplySeaWaveDisplacement(input.positionOS);
                float3 positionWS = TransformObjectToWorld(displacedOS);
                output.positionCS = TransformWorldToHClip(positionWS);
                output.positionWS = positionWS;
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                output.tangentWS = float4(SafeNormalize(TransformObjectToWorldDir(input.tangentOS.xyz, false)), input.tangentOS.w);
                output.uv1 = input.uv1;
                output.uv2 = input.uv2;
                output.viewDirWS = GetWorldSpaceViewDir(positionWS);
                output.fogFactor = ComputeFogFactor(output.positionCS.z);

                #if defined(REQUIRES_VERTEX_SHADOW_COORD_INTERPOLATOR)
                    output.shadowCoord = TransformWorldToShadowCoord(positionWS);
                #endif

                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

                float3 positionWS = input.positionWS;
                float2 worldXZ = positionWS.xz;

                // Animated foam gradient noise (two offset samples blended by sine of time)
                float foamGradA = GradientNoise(worldXZ, Foam_Scale);
                float foamGradB = GradientNoise(worldXZ + 1.0, Foam_Scale);
                float foamBlendT = (sin(Foam_Evolution_Speed * _TimeParameters.x) + 1.0) * 0.5;
                float foamGradNoise = lerp(foamGradB, foamGradA, foamBlendT);

                // Shared 3-octave simple noise and detail texture
                float simpleNoise2x = SimpleNoise3Octaves(worldXZ, 3.0) * 2.0;
                float detailTexR = SAMPLE_TEXTURE2D(
                    _SampleTexture2D_8be6625426a343f09fa1a27e16ec1d13_Texture_1,
                    sampler_SampleTexture2D_8be6625426a343f09fa1a27e16ec1d13_Texture_1,
                    worldXZ * 0.01
                ).r;

                // Distance-based global fading
                float camDist = length(TransformWorldToView(positionWS));
                float globalFade = saturate(Global_Fading / camDist - 1.0);

                float foamNoiseFaded = foamGradNoise * simpleNoise2x * globalFade;

                // Screen-space UV and eye depth
                float4 screenPos = ComputeScreenPos(TransformWorldToHClip(positionWS));
                float2 screenUV = screenPos.xy / screenPos.w;
                float surfaceEyeDepth = screenPos.w;

                float sceneEyeDepth = LinearEyeDepth(SampleSceneDepth(screenUV), _ZBufferParams);
                float depthDiff = sceneEyeDepth - surfaceEyeDepth;

                // Shoreline foam mask (suppressed when foreground objects are in front of water)
                float foamThreshold = (20.0 * Foam_Cutoff) * saturate(depthDiff / (5.0 * Foam_Amount));
                float foamStep = step(foamThreshold, foamNoiseFaded);
                float foamMask = (1.0 - foamThreshold >= 1.0) ? 0.0 : foamStep;
                foamMask = saturate(detailTexR * 0.015 + foamMask);
                float foamFactor = Foam_Color.a * foamMask;

                // Animated refraction gradient noise -> tangent-space normal from height
                float refractGradA = GradientNoise(worldXZ, Refaction_Scale);
                float refractGradB = GradientNoise(worldXZ + 1.0, Refaction_Scale);
                float refractBlendT = (sin(Refraction_Evolution_Speed * _TimeParameters.x) + 1.0) * 0.5;
                float refractGradNoise = lerp(refractGradB, refractGradA, refractBlendT);

                float heightField = simpleNoise2x * refractGradNoise * globalFade;
                float3 tangentNormal = NormalFromHeightTangent(heightField, 0.01, positionWS, input.normalWS, input.tangentWS);

                // Refracted depth and scene color with foreground bleed rejection
                float2 refractedUV = screenUV + Refraction_Height * tangentNormal.xy;
                float refractedEyeDepth = LinearEyeDepth(SampleSceneDepth(refractedUV), _ZBufferParams);
                float rawDepthRatio = (refractedEyeDepth - surfaceEyeDepth) / Water_Depth;

                bool hitForeground = rawDepthRatio < 0.0;
                float depthT = hitForeground ? 1.0 : saturate(rawDepthRatio);
                float2 opaqueUV = hitForeground ? screenUV : refractedUV;

                float3 sceneColor = SampleSceneColor(opaqueUV);

                // Water depth gradient, foam overlay, and refraction compositing
                float4 waterColor = lerp(Shallow_Water_Color, Trough_Color, depthT);
                float4 surfaceColor = lerp(waterColor, Foam_Color, foamFactor);
                float3 waterCombined = lerp(sceneColor, surfaceColor.rgb, surfaceColor.a);

                // Main light toon ramp + ambient GI + shadow intensity modulation
                float3 normalWS = normalize(input.normalWS);
                float2 lightmapUV = input.uv1.xy * unity_LightmapST.xy + unity_LightmapST.zw;
                half4 shadowMask = SAMPLE_SHADOWMASK(lightmapUV);

                #if defined(REQUIRES_VERTEX_SHADOW_COORD_INTERPOLATOR)
                    float4 shadowCoord = input.shadowCoord;
                #elif defined(MAIN_LIGHT_CALCULATE_SHADOWS)
                    float4 shadowCoord = TransformWorldToShadowCoord(positionWS);
                #else
                    float4 shadowCoord = float4(0.0, 0.0, 0.0, 0.0);
                #endif

                Light mainLight = GetMainLight(shadowCoord, positionWS, shadowMask);
                float mainNdotL = saturate(dot(mainLight.direction, normalWS)) * mainLight.shadowAttenuation;
                float3 mainLightToon = mainLight.color * SampleMainLightToonRamp(mainNdotL);

                #if defined(LIGHTMAP_ON)
                    float3 bakedGI = SampleLightmap(lightmapUV, normalWS);
                #else
                    float3 bakedGI = SampleSH(normalWS);
                #endif
                float3 ambientBoosted = bakedGI * 3.0 + step(1.0, 1.0 - bakedGI * 3.0);

                float3 lighting = saturate(mainLightToon * 0.3 + ambientBoosted);
                float3 shadowMod = lerp(float3(1.0, 1.0, 1.0), lighting, Vector1_77A997E);

                float3 finalColor = shadowMod * waterCombined;
                finalColor = MixFog(finalColor, input.fogFactor);

                return half4(finalColor, 1.0);
            }
            ENDHLSL
        }

        Pass
        {
            Name "ShadowCaster"
            Tags
            {
                "LightMode" = "ShadowCaster"
            }

            Cull Off
            Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha
            ZTest LEqual
            ZWrite On
            ColorMask 0

            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex ShadowPassVertex
            #pragma fragment ShadowPassFragment
            #pragma multi_compile_instancing

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"

            float3 _LightDirection;

            struct Attributes
            {
                float3 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float4 tangentOS : TANGENT;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                UNITY_VERTEX_INPUT_INSTANCE_ID
                UNITY_VERTEX_OUTPUT_STEREO
            };

            Varyings ShadowPassVertex(Attributes input)
            {
                Varyings output = (Varyings)0;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_TRANSFER_INSTANCE_ID(input, output);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);

                float3 displacedOS = ApplySeaWaveDisplacement(input.positionOS);
                float3 positionWS = TransformObjectToWorld(displacedOS);
                float3 normalWS = TransformObjectToWorldNormal(input.normalOS);
                float4 positionCS = TransformWorldToHClip(ApplyShadowBias(positionWS, normalWS, _LightDirection));

                #if UNITY_REVERSED_Z
                    positionCS.z = min(positionCS.z, positionCS.w * UNITY_NEAR_CLIP_VALUE);
                #else
                    positionCS.z = max(positionCS.z, positionCS.w * UNITY_NEAR_CLIP_VALUE);
                #endif

                output.positionCS = positionCS;
                return output;
            }

            half4 ShadowPassFragment(Varyings input) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                return 0;
            }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags
            {
                "LightMode" = "DepthOnly"
            }

            Cull Off
            Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha
            ZTest LEqual
            ZWrite On
            ColorMask 0

            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex DepthOnlyVertex
            #pragma fragment DepthOnlyFragment
            #pragma multi_compile_instancing

            struct Attributes
            {
                float3 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float4 tangentOS : TANGENT;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                UNITY_VERTEX_INPUT_INSTANCE_ID
                UNITY_VERTEX_OUTPUT_STEREO
            };

            Varyings DepthOnlyVertex(Attributes input)
            {
                Varyings output = (Varyings)0;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_TRANSFER_INSTANCE_ID(input, output);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);

                float3 displacedOS = ApplySeaWaveDisplacement(input.positionOS);
                output.positionCS = TransformObjectToHClip(displacedOS);
                return output;
            }

            half4 DepthOnlyFragment(Varyings input) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                return 0;
            }
            ENDHLSL
        }
    }

    FallBack "Hidden/Shader Graph/FallbackError"
}
