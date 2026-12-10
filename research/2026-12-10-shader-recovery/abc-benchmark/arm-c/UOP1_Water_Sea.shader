Shader "UOP1/Water_Sea"
{
    Properties
    {
        Shallow_Water_Color ("Shallow Water Color", Color) = (0.4431373, 0.8750768, 0.8980392, 0.3176471)
        Trough_Color ("Trough Color", Color) = (0, 0.03410326, 0.7215686, 0.4627451)
        Foam_Color ("Foam Color", Color) = (1, 1, 1, 0.5450981)
        Water_Depth ("Water Depth", Range(0, 70)) = 5
        Refaction_Scale ("Refaction Scale", Range(0, 10)) = 1
        Refraction_Height ("Refraction Height", Range(0, 1)) = 0.2
        Refraction_Evolution_Speed ("Refraction Evolution Speed", Range(0, 5)) = 1.5
        Foam_Scale ("Foam Scale", Range(0, 10)) = 5
        Foam_Amount ("Foam Amount", Range(0, 10)) = 5
        Foam_Cutoff ("Foam Cutoff", Range(0, 10)) = 3.5
        Foam_Evolution_Speed ("Foam Evolution Speed", Range(0, 3)) = 1.25
        Global_Fading ("Global Fading Distance", Float) = 30
        Vector1_77A997E ("Shadow Intensity", Range(0, 1)) = 0.5
        Vector1_25aa78d5cd65435697c3191e93a6343a ("Wave Period", Float) = 10
        Vector1_707bdef874cb42eb8b6d49e6e1b05c44 ("WaveSpeed", Float) = 2
        Vector1_e9c25d97b3c945c396e5f78c4ad28a04 ("WaveAmplitude", Float) = 0.5
        Vector1_e447c4cc8b7d4aa1bb50df149727dbaf ("WaveControl", Float) = 1
        [NonModifiableTextureData][NoScaleOffset] _SampleTexture2D_8be6625426a343f09fa1a27e16ec1d13_Texture_1 ("Texture2D", 2D) = "white" {}
        [HideInInspector][NoScaleOffset] unity_Lightmaps ("unity_Lightmaps", 2DArray) = "" {}
        [HideInInspector][NoScaleOffset] unity_LightmapsInd ("unity_LightmapsInd", 2DArray) = "" {}
        [HideInInspector][NoScaleOffset] unity_ShadowMasks ("unity_ShadowMasks", 2DArray) = "" {}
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
            float scaledTime = _TimeParameters.x * Vector1_e447c4cc8b7d4aa1bb50df149727dbaf;
            float phase = (positionOS.x - Vector1_707bdef874cb42eb8b6d49e6e1b05c44 * scaledTime) * (TWO_PI / Vector1_25aa78d5cd65435697c3191e93a6343a);
            float amp = Vector1_e9c25d97b3c945c396e5f78c4ad28a04;
            float ampScale = length(float3(amp, amp, amp)) - amp;
            float waveY = sin(phase) * ampScale;
            return float3(positionOS.x, waveY, positionOS.z);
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

            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex vert
            #pragma fragment frag

            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile _ _SHADOWS_SOFT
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
                p = p % 289.0;
                float x = (34.0 * p.x + 1.0) * p.x % 289.0 + p.y;
                x = (34.0 * x + 1.0) * x % 289.0;
                x = frac(x / 41.0) * 2.0 - 1.0;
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

            float SimpleNoiseRandom(float2 uv)
            {
                return frac(sin(dot(uv, float2(12.9898, 78.233))) * 43758.5453);
            }

            float SimpleNoiseValue(float2 uv)
            {
                float2 i = floor(uv);
                float2 f = frac(uv);
                f = f * f * (3.0 - 2.0 * f);

                float r0 = SimpleNoiseRandom(i + float2(0.0, 0.0));
                float r1 = SimpleNoiseRandom(i + float2(1.0, 0.0));
                float r2 = SimpleNoiseRandom(i + float2(0.0, 1.0));
                float r3 = SimpleNoiseRandom(i + float2(1.0, 1.0));

                float bottom = lerp(r0, r1, f.x);
                float top = lerp(r2, r3, f.x);
                return lerp(bottom, top, f.y);
            }

            float SimpleNoise(float2 uv, float scale)
            {
                float t = 0.0;
                t += SimpleNoiseValue(uv * (scale / 1.0)) * 0.125;
                t += SimpleNoiseValue(uv * (scale / 2.0)) * 0.25;
                t += SimpleNoiseValue(uv * (scale / 4.0)) * 0.5;
                return t;
            }

            float3 ToonSRGBToLinear3(float3 c)
            {
                return pow(abs((c + 0.055) * 0.9478672986), 2.4);
            }

            float3 SampleMainToonGradient(float t)
            {
                const float t0 = 0.1792935;
                const float t1 = 0.2060578;
                const float3 shadowColor = float3(0.564131, 0.705652, 0.801887);

                float3 color = lerp(shadowColor, float3(1.0, 1.0, 1.0), saturate((t - t0) / (t1 - t0)));
                color = lerp(color, float3(1.0, 1.0, 1.0), saturate((t - t1) / (1.0 - t1)));
                return ToonSRGBToLinear3(color);
            }

            Varyings vert(Attributes input)
            {
                Varyings output = (Varyings)0;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_TRANSFER_INSTANCE_ID(input, output);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);

                float3 displacedOS = ApplySeaWaveDisplacement(input.positionOS);
                float3 positionWS = TransformObjectToWorld(displacedOS);
                float4 positionCS = TransformWorldToHClip(positionWS);

                output.positionCS = positionCS;
                output.positionWS = positionWS;
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                output.tangentWS = float4(normalize(TransformObjectToWorldDir(input.tangentOS.xyz)), input.tangentOS.w);
                output.uv1 = input.uv1;
                output.uv2 = input.uv2;
                output.viewDirWS = GetWorldSpaceViewDir(positionWS);
                output.fogFactor = ComputeFogFactor(positionCS.z);

            #if defined(REQUIRES_VERTEX_SHADOW_COORD_INTERPOLATOR)
                output.shadowCoord = TransformWorldToShadowCoord(positionWS);
            #endif

                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

                float2 worldXZ = input.positionWS.xz;

                // Animated foam gradient noise blended with 3-octave simple noise
                float foamNoiseA = GradientNoise(worldXZ, Foam_Scale);
                float foamNoiseB = GradientNoise(worldXZ + float2(1.0, 1.0), Foam_Scale);
                float foamTimeBlend = sin(_TimeParameters.x * Foam_Evolution_Speed) * 0.5 + 0.5;
                float foamNoise = lerp(foamNoiseB, foamNoiseA, foamTimeBlend);

                float simpleNoise2 = SimpleNoise(worldXZ, 3.0) * 2.0;
                float detailTexR = SAMPLE_TEXTURE2D(
                    _SampleTexture2D_8be6625426a343f09fa1a27e16ec1d13_Texture_1,
                    sampler_SampleTexture2D_8be6625426a343f09fa1a27e16ec1d13_Texture_1,
                    worldXZ * 0.01
                ).r;

                // Distance fading factor based on view-space distance from camera
                float3 positionVS = TransformWorldToView(input.positionWS);
                float fadeFactor = saturate(Global_Fading / length(positionVS) - 1.0);

                float foamValue = foamNoise * simpleNoise2 * fadeFactor;

                // Screen position and unrefracted scene depth for shoreline foam
                float4 clipPos = TransformWorldToHClip(input.positionWS);
                float4 screenPos = ComputeScreenPos(clipPos);
                float2 screenUV = screenPos.xy / screenPos.w;
                float eyeDepth = screenPos.w;

                float sceneRawDepth = SampleSceneDepth(screenUV);
                float sceneEyeDepth = LinearEyeDepth(sceneRawDepth, _ZBufferParams);
                float depthDiff = sceneEyeDepth - eyeDepth;

                float foamDepthNorm = saturate(depthDiff / (Foam_Amount * 5.0));
                float foamThreshold = foamDepthNorm * (Foam_Cutoff * 20.0);
                float foamStep = ((1.0 - foamThreshold) >= 1.0) ? 0.0 : step(foamThreshold, foamValue);
                float foamMask = saturate(detailTexR * 0.015 + foamStep);
                float foamBlend = foamMask * Foam_Color.a;

                // Animated refraction gradient noise -> height -> world normal -> tangent normal
                float refractNoiseA = GradientNoise(worldXZ, Refaction_Scale);
                float refractNoiseB = GradientNoise(worldXZ + float2(1.0, 1.0), Refaction_Scale);
                float refractTimeBlend = sin(_TimeParameters.x * Refraction_Evolution_Speed) * 0.5 + 0.5;
                float refractNoise = lerp(refractNoiseB, refractNoiseA, refractTimeBlend);
                float refractHeight = refractNoise * simpleNoise2 * fadeFactor;

                // Normal From Height (world space, strength = 0.01)
                float renormFactor = 1.0 / length(input.normalWS);
                float3 N = input.normalWS * renormFactor;

                float3 worldDerivativeX = ddx(input.positionWS);
                float3 worldDerivativeY = ddy(input.positionWS);
                float3 crossX = cross(N, worldDerivativeX);
                float3 crossY = cross(worldDerivativeY, N);
                float d = dot(worldDerivativeX, crossY);
                float sgn = d < 0.0 ? -1.0 : 1.0;
                float surface = sgn / max(1.192093e-15, abs(d));

                float dHdx = ddx(refractHeight);
                float dHdy = ddy(refractHeight);
                float3 surfGrad = surface * (dHdx * crossY + dHdy * crossX);
                float3 perturbedNormalWS = SafeNormalize(N - 0.01 * surfGrad);

                // Transform perturbed normal from world space to tangent space (MikkTSpace TBN cofactor)
                float tangentSign = (input.tangentWS.w > 0.0 ? 1.0 : -1.0) * (unity_WorldTransformParams.w >= 0.0 ? 1.0 : -1.0);
                float3 T = input.tangentWS.xyz * renormFactor;
                float3 B = cross(input.normalWS, input.tangentWS.xyz) * tangentSign * renormFactor;

                float3 c0 = cross(B, N);
                float3 c1 = cross(N, T);
                float3 c2 = cross(T, B);
                float detSign = dot(T, c0) < 0.0 ? -1.0 : 1.0;
                float3 normalTS = SafeNormalize(detSign * float3(
                    dot(c0, perturbedNormalWS),
                    dot(c1, perturbedNormalWS),
                    dot(c2, perturbedNormalWS)
                ));

                // Refracted UV with foreground occlusion rejection
                float2 refractedUV = screenUV + normalTS.xy * Refraction_Height;
                float refractedRawDepth = SampleSceneDepth(refractedUV);
                float refractedEyeDepth = LinearEyeDepth(refractedRawDepth, _ZBufferParams);
                float depthRatio = (refractedEyeDepth - eyeDepth) / Water_Depth;

                float waterDepthFactor = (depthRatio < 0.0) ? 1.0 : saturate(depthRatio);
                float2 finalSampleUV = (depthRatio < 0.0) ? screenUV : refractedUV;
                float3 sceneColor = SampleSceneColor(finalSampleUV);

                // Shallow/Trough water color + Foam + Opaque scene refraction blend
                float4 waterColor = lerp(Shallow_Water_Color, Trough_Color, waterDepthFactor);
                waterColor = lerp(waterColor, Foam_Color, foamBlend);
                float3 baseColor = lerp(sceneColor, waterColor.rgb, waterColor.a);

                // Toon main light + baked GI lighting modulated by Shadow Intensity
            #if defined(REQUIRES_VERTEX_SHADOW_COORD_INTERPOLATOR)
                float4 shadowCoord = input.shadowCoord;
            #elif defined(MAIN_LIGHT_CALCULATE_SHADOWS)
                float4 shadowCoord = TransformWorldToShadowCoord(input.positionWS);
            #else
                float4 shadowCoord = float4(0.0, 0.0, 0.0, 0.0);
            #endif

            #ifdef LIGHTMAP_ON
                float2 lightmapUV = input.uv1.xy * unity_LightmapST.xy + unity_LightmapST.zw;
                float3 bakedGI = SampleLightmap(lightmapUV, N);
            #else
                float2 lightmapUV = input.uv1.xy;
                float3 bakedGI = SampleSH(N);
            #endif
                half4 shadowMask = SAMPLE_SHADOWMASK(lightmapUV);

                Light mainLight = GetMainLight(shadowCoord, input.positionWS, shadowMask);
                float mainNdotL = saturate(dot(mainLight.direction, N)) * mainLight.shadowAttenuation;
                float3 mainLightToon = SampleMainToonGradient(mainNdotL) * mainLight.color;

                float3 gi3 = bakedGI * 3.0;
                float3 giBoosted = gi3 + step(1.0, 1.0 - gi3);
                float3 lighting = saturate(mainLightToon * 0.3 + giBoosted);

                float3 shadowMod = lerp(1.0, lighting, Vector1_77A997E);
                float3 finalColor = baseColor * shadowMod;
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
            ZTest LEqual
            ZWrite On
            ColorMask 0

            HLSLPROGRAM
            #pragma target 4.5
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
            ZTest LEqual
            ZWrite On
            ColorMask 0

            HLSLPROGRAM
            #pragma target 4.5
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

    Fallback "Hidden/Shader Graph/FallbackError"
}
