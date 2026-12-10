Shader "UOP1/Toon"
{
    Properties
    {
        _MainColor("Tint", Color) = (1, 1, 1, 0)
        [NoScaleOffset] _MainTexture("Color Texture", 2D) = "white" {}
        _Smoothness("Smoothness", Range(0, 1)) = 0.5
        _SpecularColor("Specular Color", Color) = (0, 0, 0, 0)
        [NoScaleOffset] _SpecularMap("Specular Map", 2D) = "white" {}
        _Tiling("Tiling", Vector) = (1, 1, 0, 0)
        _Offset("Offset", Vector) = (0, 0, 0, 0)
        Vector1_8606F96E("Emission Intensity", Float) = 0
        [NoScaleOffset] Texture2D_300EB541("Emission Map", 2D) = "white" {}
        [HideInInspector][NoScaleOffset] unity_Lightmaps("unity_Lightmaps", 2DArray) = "" {}
        [HideInInspector][NoScaleOffset] unity_LightmapsInd("unity_LightmapsInd", 2DArray) = "" {}
        [HideInInspector][NoScaleOffset] unity_ShadowMasks("unity_ShadowMasks", 2DArray) = "" {}
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline" = "UniversalPipeline"
            "RenderType" = "Opaque"
            "Queue" = "AlphaTest"
            "UniversalMaterialType" = "Unlit"
        }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

        CBUFFER_START(UnityPerMaterial)
            float4 _MainColor;
            float4 _MainTexture_TexelSize;
            float _Smoothness;
            float4 _SpecularColor;
            float4 _SpecularMap_TexelSize;
            float2 _Tiling;
            float2 _Offset;
            float Vector1_8606F96E;
            float4 Texture2D_300EB541_TexelSize;
        CBUFFER_END

        TEXTURE2D(_MainTexture);
        SAMPLER(sampler_MainTexture);
        TEXTURE2D(_SpecularMap);
        SAMPLER(sampler_SpecularMap);
        TEXTURE2D(Texture2D_300EB541);
        SAMPLER(samplerTexture2D_300EB541);
        ENDHLSL

        Pass
        {
            Name "Pass"
            Tags
            {
                "LightMode" = "UniversalForward"
            }

            Cull Back
            Blend One Zero
            ZTest LEqual
            ZWrite On
            ColorMask RGBA

            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag

            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #pragma multi_compile _ LIGHTMAP_SHADOW_MIXING
            #pragma multi_compile _ SHADOWS_SHADOWMASK
            #pragma multi_compile _ DIRLIGHTMAP_COMBINED
            #pragma multi_compile _ LIGHTMAP_ON
            #pragma multi_compile_fog
            #pragma multi_compile_instancing

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            struct Attributes
            {
                float3 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float4 tangentOS : TANGENT;
                float4 uv0 : TEXCOORD0;
                float4 uv1 : TEXCOORD1;
                float4 uv2 : TEXCOORD2;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float4 uv0 : TEXCOORD2;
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

            float3 RGBToHSV(float3 rgb)
            {
                float4 K = float4(0.0, -1.0 / 3.0, 2.0 / 3.0, -1.0);
                float4 P = lerp(float4(rgb.bg, K.wz), float4(rgb.gb, K.xy), step(rgb.b, rgb.g));
                float4 Q = lerp(float4(P.xyw, rgb.r), float4(rgb.r, P.yzx), step(P.x, rgb.r));
                float D = Q.x - min(Q.w, Q.y);
                float E = 1e-10;
                return float3(abs(Q.z + (Q.w - Q.y) / (6.0 * D + E)), D / (Q.x + E), Q.x);
            }

            float3 HSVToRGB(float3 hsv)
            {
                float4 K = float4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
                float3 P = abs(frac(hsv.xxx + K.xyz) * 6.0 - K.www);
                return hsv.z * lerp(K.xxx, saturate(P - K.xxx), hsv.y);
            }

            float SRGBToLinearScalar(float srgb)
            {
                return (srgb <= 0.04045) ? (srgb * 0.0773993805) : pow(abs((srgb + 0.055) * 0.947867334), 2.4);
            }

            float3 SRGBToLinearExact(float3 srgb)
            {
                return float3(
                    SRGBToLinearScalar(srgb.r),
                    SRGBToLinearScalar(srgb.g),
                    SRGBToLinearScalar(srgb.b)
                );
            }

            float SampleAdditionalLightToonRamp(float value)
            {
                float srgb = 0.0;
                srgb = lerp(srgb, 0.514917791, saturate(59.4691505 * value));
                srgb = lerp(srgb, 0.745283008, saturate(4.53686428 * (value - 0.0168154407)));
                srgb = lerp(srgb, 0.984245598, saturate(72.9788437 * (value - 0.237232)));
                srgb = lerp(srgb, 1.0,         saturate(1.33499694 * (value - 0.250934601)));
                return SRGBToLinearScalar(srgb);
            }

            float3 SampleMainLightToonRamp(float ndotl)
            {
                const float3 shadowTintSRGB = float3(0.564130604, 0.705652177, 0.801886797);
                float t = saturate(37.3631973 * (ndotl - 0.179293498));
                float3 rampSRGB = lerp(shadowTintSRGB, float3(1.0, 1.0, 1.0), t);
                return SRGBToLinearExact(rampSRGB);
            }

            Varyings vert(Attributes input)
            {
                Varyings output = (Varyings)0;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_TRANSFER_INSTANCE_ID(input, output);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);

                float3 positionWS = TransformObjectToWorld(input.positionOS);
                output.positionCS = TransformWorldToHClip(positionWS);
                output.positionWS = positionWS;
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                output.uv0 = input.uv0;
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

                float3 normalWS = normalize(input.normalWS);
                float3 viewDirWS = SafeNormalize(input.viewDirWS);

                float2 tiledUV = input.uv0.xy * _Tiling + _Offset;
                float4 mainTex = SAMPLE_TEXTURE2D(_MainTexture, sampler_MainTexture, tiledUV);
                float3 emissionTex = SAMPLE_TEXTURE2D(Texture2D_300EB541, samplerTexture2D_300EB541, tiledUV).rgb;
                float3 specularMap = SAMPLE_TEXTURE2D(_SpecularMap, sampler_SpecularMap, input.uv0.xy).rgb;

                clip(mainTex.a - 0.5);

                float3 albedo = _MainColor.rgb * mainTex.rgb;
                float smoothnessExp = exp2(_Smoothness * 10.0 + 1.0);

                // Lightmap UV and ShadowMask
                float2 lightmapUV = input.uv1.xy * unity_LightmapST.xy + unity_LightmapST.zw;
                half4 shadowMask = SAMPLE_SHADOWMASK(lightmapUV);

                // Additional lights diffuse & specular accumulation
                float3 addDiffuseAccum = float3(0.0, 0.0, 0.0);
                float addSpecAccum = 0.0;

                int pixelLightCount = GetAdditionalLightsCount();
                for (int i = 0; i < pixelLightCount; ++i)
                {
                    Light light = GetAdditionalLight(i, input.positionWS, shadowMask);
                    float3 attenuatedColor = light.color * (light.distanceAttenuation * light.shadowAttenuation);
                    addDiffuseAccum += LightingLambert(attenuatedColor, light.direction, normalWS);
                    addSpecAccum += LightingSpecular(attenuatedColor, light.direction, normalWS, viewDirWS, half4(1.0, 1.0, 1.0, 1.0), smoothnessExp).r;
                }

                float3 addHSV = RGBToHSV(addDiffuseAccum);
                float addSteppedV = SampleAdditionalLightToonRamp(addHSV.z);
                float3 addLightToon = HSVToRGB(float3(addHSV.x, addHSV.y, addSteppedV));
                float addSpecMask = step(0.5, addSpecAccum);

                // Main light toon diffuse & specular
                #if defined(REQUIRES_VERTEX_SHADOW_COORD_INTERPOLATOR)
                    float4 shadowCoord = input.shadowCoord;
                #elif defined(MAIN_LIGHT_CALCULATE_SHADOWS)
                    float4 shadowCoord = TransformWorldToShadowCoord(input.positionWS);
                #else
                    float4 shadowCoord = float4(0.0, 0.0, 0.0, 0.0);
                #endif

                Light mainLight = GetMainLight(shadowCoord, input.positionWS, shadowMask);
                float mainNdotL = saturate(dot(mainLight.direction, normalWS)) * mainLight.shadowAttenuation;
                float3 mainLightToon = mainLight.color * SampleMainLightToonRamp(mainNdotL);

                // Baked GI (lightmap or SH) with fallback when zero
                #if defined(LIGHTMAP_ON)
                    float3 bakedGI = SampleLightmap(lightmapUV, normalWS);
                #else
                    float3 bakedGI = SampleSH(normalWS);
                #endif
                float3 ambientBoosted = bakedGI * 3.0 + step(1.0, 1.0 - bakedGI * 3.0);

                float3 mainAndAmbient = saturate(mainLightToon * 0.3 + ambientBoosted);

                float3 mainHalfVec = SafeNormalize(viewDirWS + mainLight.direction);
                float mainSpec = pow(saturate(dot(normalWS, mainHalfVec)), smoothnessExp) * mainLight.shadowAttenuation;
                float mainSpecMask = step(0.5, mainSpec);

                // Combine diffuse, specular, and emission
                float3 totalDiffuse = addLightToon + mainAndAmbient;
                float totalSpecMask = min(1.0, addSpecMask + mainSpecMask);
                float3 specularTint = _SpecularColor.rgb * _SpecularColor.a;
                float3 specularFinal = specularMap * totalSpecMask * specularTint;

                float3 finalColor = totalDiffuse * albedo + specularFinal + emissionTex * Vector1_8606F96E;
                finalColor = MixFog(finalColor, input.fogFactor);

                return half4(finalColor, mainTex.a);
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

            Cull Back
            Blend One Zero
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
                float4 uv0 : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float4 uv0 : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
                UNITY_VERTEX_OUTPUT_STEREO
            };

            Varyings ShadowPassVertex(Attributes input)
            {
                Varyings output = (Varyings)0;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_TRANSFER_INSTANCE_ID(input, output);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);

                float3 positionWS = TransformObjectToWorld(input.positionOS);
                float3 normalWS = TransformObjectToWorldNormal(input.normalOS);
                float4 positionCS = TransformWorldToHClip(ApplyShadowBias(positionWS, normalWS, _LightDirection));

                #if UNITY_REVERSED_Z
                    positionCS.z = min(positionCS.z, positionCS.w * UNITY_NEAR_CLIP_VALUE);
                #else
                    positionCS.z = max(positionCS.z, positionCS.w * UNITY_NEAR_CLIP_VALUE);
                #endif

                output.positionCS = positionCS;
                output.uv0 = input.uv0;
                return output;
            }

            half4 ShadowPassFragment(Varyings input) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

                float2 tiledUV = input.uv0.xy * _Tiling + _Offset;
                float alpha = SAMPLE_TEXTURE2D(_MainTexture, sampler_MainTexture, tiledUV).a;
                clip(alpha - 0.5);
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

            Cull Back
            Blend One Zero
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
                float4 uv0 : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float4 uv0 : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
                UNITY_VERTEX_OUTPUT_STEREO
            };

            Varyings DepthOnlyVertex(Attributes input)
            {
                Varyings output = (Varyings)0;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_TRANSFER_INSTANCE_ID(input, output);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);

                output.positionCS = TransformObjectToHClip(input.positionOS);
                output.uv0 = input.uv0;
                return output;
            }

            half4 DepthOnlyFragment(Varyings input) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

                float2 tiledUV = input.uv0.xy * _Tiling + _Offset;
                float alpha = SAMPLE_TEXTURE2D(_MainTexture, sampler_MainTexture, tiledUV).a;
                clip(alpha - 0.5);
                return 0;
            }
            ENDHLSL
        }
    }

    FallBack "Hidden/Shader Graph/FallbackError"
}
