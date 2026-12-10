Shader "UOP1/Toon"
{
    Properties
    {
        _MainColor ("Tint", Color) = (1, 1, 1, 0)
        [NoScaleOffset] _MainTexture ("Color Texture", 2D) = "white" {}
        _Smoothness ("Smoothness", Range(0, 1)) = 0.5
        _SpecularColor ("Specular Color", Color) = (0, 0, 0, 0)
        [NoScaleOffset] _SpecularMap ("Specular Map", 2D) = "white" {}
        _Tiling ("Tiling", Vector) = (1, 1, 0, 0)
        _Offset ("Offset", Vector) = (0, 0, 0, 0)
        Vector1_8606F96E ("Emission Intensity", Float) = 0
        [NoScaleOffset] Texture2D_300EB541 ("Emission Map", 2D) = "white" {}
        [HideInInspector][NoScaleOffset] unity_Lightmaps ("unity_Lightmaps", 2DArray) = "" {}
        [HideInInspector][NoScaleOffset] unity_LightmapsInd ("unity_LightmapsInd", 2DArray) = "" {}
        [HideInInspector][NoScaleOffset] unity_ShadowMasks ("unity_ShadowMasks", 2DArray) = "" {}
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
        SAMPLER(sampler_Texture2D_300EB541);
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

            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex vert
            #pragma fragment frag

            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX _ADDITIONAL_LIGHTS
            #pragma multi_compile _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile _ _SHADOWS_SOFT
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

            float ToonSRGBToLinearChannel(float c)
            {
                return (c <= 0.04045) ? (c * 0.0773993808) : pow(abs((c + 0.055) * 0.9478672986), 2.4);
            }

            float3 ToonSRGBToLinear3(float3 c)
            {
                return float3(
                    ToonSRGBToLinearChannel(c.x),
                    ToonSRGBToLinearChannel(c.y),
                    ToonSRGBToLinearChannel(c.z)
                );
            }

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

            // 5-stop grayscale toon ramp for additional light HSV Value (in sRGB, then converted to linear)
            float SampleAdditionalToonGradient(float t)
            {
                const float t1 = 0.01681544;
                const float t2 = 0.23723201;
                const float t3 = 0.25093462;

                float v = lerp(0.0, 0.514918, saturate(t / t1));
                v = lerp(v, 0.745283, saturate((t - t1) / (t2 - t1)));
                v = lerp(v, 0.984246, saturate((t - t2) / (t3 - t2)));
                v = lerp(v, 1.0, saturate((t - t3) / (1.0 - t3)));
                return ToonSRGBToLinearChannel(v);
            }

            // Main light cool-shadow-to-white toon ramp (in sRGB, then converted to linear)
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

                float3 positionWS = TransformObjectToWorld(input.positionOS);
                float4 positionCS = TransformWorldToHClip(positionWS);

                output.positionCS = positionCS;
                output.positionWS = positionWS;
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                output.uv0 = input.uv0;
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

                float3 normalWS = normalize(input.normalWS);
                float3 viewDirWS = SafeNormalize(input.viewDirWS);

                float2 tiledUV = input.uv0.xy * _Tiling + _Offset;
                float3 emissionTex = SAMPLE_TEXTURE2D(Texture2D_300EB541, sampler_Texture2D_300EB541, tiledUV).rgb;
                float4 mainTex = SAMPLE_TEXTURE2D(_MainTexture, sampler_MainTexture, tiledUV);
                float3 albedo = mainTex.rgb * _MainColor.rgb;
                float alpha = mainTex.a;

                float smoothness = exp2(10.0 * _Smoothness + 1.0);

                // Shadow coordinates and shadow mask
            #if defined(REQUIRES_VERTEX_SHADOW_COORD_INTERPOLATOR)
                float4 shadowCoord = input.shadowCoord;
            #elif defined(MAIN_LIGHT_CALCULATE_SHADOWS)
                float4 shadowCoord = TransformWorldToShadowCoord(input.positionWS);
            #else
                float4 shadowCoord = float4(0.0, 0.0, 0.0, 0.0);
            #endif

            #ifdef LIGHTMAP_ON
                float2 lightmapUV = input.uv1.xy * unity_LightmapST.xy + unity_LightmapST.zw;
            #else
                float2 lightmapUV = input.uv1.xy;
            #endif
                half4 shadowMask = SAMPLE_SHADOWMASK(lightmapUV);

                // Additional lights diffuse & specular accumulation
                float3 additionalDiffuse = float3(0.0, 0.0, 0.0);
                float additionalSpecRaw = 0.0;

                int pixelLightCount = GetAdditionalLightsCount();
                for (int i = 0; i < pixelLightCount; ++i)
                {
                    Light addLight = GetAdditionalLight(i, input.positionWS, shadowMask);
                    float3 attenuatedColor = addLight.color * (addLight.distanceAttenuation * addLight.shadowAttenuation);

                    float addNdotL = saturate(dot(normalWS, addLight.direction));
                    additionalDiffuse += attenuatedColor * addNdotL;

                    float3 addHalfVec = SafeNormalize(addLight.direction + viewDirWS);
                    float addNdotH = saturate(dot(normalWS, addHalfVec));
                    additionalSpecRaw += attenuatedColor.r * pow(addNdotH, smoothness);
                }

                // Remap additional lights diffuse Value through toon gradient in HSV space
                float3 addHSV = RGBToHSV(additionalDiffuse);
                addHSV.z = SampleAdditionalToonGradient(addHSV.z);
                float3 additionalDiffuseToon = HSVToRGB(addHSV);
                float additionalSpec = step(0.5, additionalSpecRaw);

                // Main light toon diffuse
                Light mainLight = GetMainLight(shadowCoord, input.positionWS, shadowMask);
                float mainNdotL = saturate(dot(mainLight.direction, normalWS)) * mainLight.shadowAttenuation;
                float3 mainLightToon = SampleMainToonGradient(mainNdotL) * mainLight.color;

                // Baked GI (lightmap or SH) boosted 3x with 1.0 fallback when GI is zero
            #ifdef LIGHTMAP_ON
                float3 bakedGI = SampleLightmap(lightmapUV, normalWS);
            #else
                float3 bakedGI = SampleSH(normalWS);
            #endif
                float3 gi3 = bakedGI * 3.0;
                float3 giBoosted = gi3 + step(1.0, 1.0 - gi3);

                float3 mainAndGI = saturate(mainLightToon * 0.3 + giBoosted);

                // Main light stepped specular
                float3 mainHalfVec = SafeNormalize(viewDirWS + mainLight.direction);
                float mainSpecRaw = pow(saturate(dot(normalWS, mainHalfVec)), smoothness) * mainLight.shadowAttenuation;
                float mainSpec = step(0.5, mainSpecRaw);

                // Combine diffuse, specular, and emission
                float3 totalDiffuse = mainAndGI + additionalDiffuseToon;
                float3 specColor = _SpecularColor.rgb * _SpecularColor.a;
                float3 specMap = SAMPLE_TEXTURE2D(_SpecularMap, sampler_SpecularMap, input.uv0.xy).rgb;
                float totalSpecMask = min(mainSpec + additionalSpec, 1.0);
                float3 finalSpec = specColor * (specMap * totalSpecMask);

                float3 color = totalDiffuse * albedo + finalSpec + emissionTex * Vector1_8606F96E;
                color = MixFog(color, input.fogFactor);

                clip(alpha - 0.5);
                return half4(color, alpha);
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

    Fallback "Hidden/Shader Graph/FallbackError"
}
