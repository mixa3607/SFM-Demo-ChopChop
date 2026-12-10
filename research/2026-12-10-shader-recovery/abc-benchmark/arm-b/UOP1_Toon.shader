Shader "UOP1/Toon"
{
    Properties
    {
        _MainColor("Tint", Color) = (1, 1, 1, 0)
        [NoScaleOffset]_MainTexture("Color Texture", 2D) = "white" {}
        _Smoothness("Smoothness", Range(0, 1)) = 0.5
        _SpecularColor("Specular Color", Color) = (0, 0, 0, 0)
        [NoScaleOffset]_SpecularMap("Specular Map", 2D) = "white" {}
        _Tiling("Tiling", Vector) = (1, 1, 0, 0)
        _Offset("Offset", Vector) = (0, 0, 0, 0)
        Vector1_8606F96E("Emission Intensity", Float) = 0
        [NoScaleOffset]Texture2D_300EB541("Emission Map", 2D) = "white" {}
        [HideInInspector][NoScaleOffset]unity_Lightmaps("unity_Lightmaps", 2DArray) = "" {}
        [HideInInspector][NoScaleOffset]unity_LightmapsInd("unity_LightmapsInd", 2DArray) = "" {}
        [HideInInspector][NoScaleOffset]unity_ShadowMasks("unity_ShadowMasks", 2DArray) = "" {}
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
                UNITY_VERTEX_INPUT_INSTANCE_ID
                UNITY_VERTEX_OUTPUT_STEREO
            };

            float ToonSRGBToLinear(float c)
            {
                return (c <= 0.04045) ? (c / 12.92) : pow(abs((c + 0.055) / 1.055), 2.4);
            }

            float3 ToonSRGBToLinear(float3 c)
            {
                float3 lo = c / 12.92;
                float3 hi = pow(abs((c + 0.055) / 1.055), 2.4);
                return (c <= 0.04045) ? lo : hi;
            }

            float3 RGBToHSV(float3 c)
            {
                float4 K = float4(0.0, -1.0 / 3.0, 2.0 / 3.0, -1.0);
                float4 P = lerp(float4(c.bg, K.wz), float4(c.gb, K.xy), step(c.b, c.g));
                float4 Q = lerp(float4(P.xyw, c.r), float4(c.r, P.yzx), step(P.x, c.r));
                float D = Q.x - min(Q.w, Q.y);
                float E = 1e-10;
                return float3(abs(Q.z + (Q.w - Q.y) / (6.0 * D + E)), D / (Q.x + E), Q.x);
            }

            float3 HSVToRGB(float3 c)
            {
                float4 K = float4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
                float3 P = abs(frac(c.xxx + K.xyz) * 6.0 - K.www);
                return c.z * lerp(K.xxx, saturate(P - K.xxx), c.y);
            }

            // 5-stop toon value gradient for additional lights (evaluated in sRGB then converted to linear)
            float SampleAdditionalToonGradient(float t)
            {
                float v = 0.0;
                v = lerp(v, 0.514917791, saturate((t - 0.0) / (0.0168154407 - 0.0)));
                v = lerp(v, 0.745283008, saturate((t - 0.0168154407) / (0.237232 - 0.0168154407)));
                v = lerp(v, 0.984245598, saturate((t - 0.237232) / (0.250934601 - 0.237232)));
                v = lerp(v, 1.0,         saturate((t - 0.250934601) / (1.0 - 0.250934601)));
                return ToonSRGBToLinear(v);
            }

            // 3-stop toon color gradient for main directional light (cool shadow tint -> white)
            float3 SampleMainLightToonGradient(float t)
            {
                float3 c0 = float3(0.564130604, 0.705652177, 0.801886797);
                float3 c1 = float3(1.0, 1.0, 1.0);
                float3 col = lerp(c0, c1, saturate((t - 0.179293498) / (0.206057802 - 0.179293498)));
                col = lerp(col, c1, saturate((t - 0.206057802) / (1.0 - 0.206057802)));
                return ToonSRGBToLinear(col);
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
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

                float3 normalWS = normalize(input.normalWS);
                float3 viewDirWS = SafeNormalize(input.viewDirWS);

                float2 tiledUV = input.uv0.xy * _Tiling + _Offset;
                float3 emissionTex = SAMPLE_TEXTURE2D(Texture2D_300EB541, samplerTexture2D_300EB541, tiledUV).rgb;
                float4 mainTex = SAMPLE_TEXTURE2D(_MainTexture, sampler_MainTexture, tiledUV);
                float3 baseColor = _MainColor.rgb * mainTex.rgb;
                float alpha = mainTex.a;

                float shininess = exp2(_Smoothness * 10.0 + 1.0);

                // Shadow mask & main light shadow coordinates
                #if defined(SHADOWS_SHADOWMASK) && defined(LIGHTMAP_ON)
                    float2 shadowMaskUV = input.uv1.xy * unity_LightmapST.xy + unity_LightmapST.zw;
                    half4 shadowMask = SAMPLE_SHADOWMASK(shadowMaskUV);
                #elif !defined(LIGHTMAP_ON)
                    half4 shadowMask = unity_ProbesOcclusion;
                #else
                    half4 shadowMask = half4(1, 1, 1, 1);
                #endif

                // Additional lights diffuse & specular
                int additionalLightCount = GetAdditionalLightsCount();
                float3 additionalDiffuse = float3(0.0, 0.0, 0.0);
                float additionalSpecular = 0.0;

                for (int i = 0; i < additionalLightCount; ++i)
                {
                    Light light = GetAdditionalLight(i, input.positionWS, shadowMask);
                    float3 attenuatedLightColor = light.color * (light.distanceAttenuation * light.shadowAttenuation);

                    float NdotL = saturate(dot(normalWS, light.direction));
                    additionalDiffuse += attenuatedLightColor * NdotL;

                    float3 halfVec = SafeNormalize(light.direction + viewDirWS);
                    float NdotH = saturate(dot(normalWS, halfVec));
                    float spec = pow(NdotH, shininess);
                    additionalSpecular += attenuatedLightColor.r * spec;
                }

                // Remap additional light intensity (HSV Value) through toon gradient
                float3 addHSV = RGBToHSV(additionalDiffuse);
                float remappedAddV = SampleAdditionalToonGradient(addHSV.z);
                float3 additionalToon = HSVToRGB(float3(addHSV.x, addHSV.y, remappedAddV));
                float addSpecMask = step(0.5, additionalSpecular);

                // Main directional light toon ramp
                float4 shadowCoord = TransformWorldToShadowCoord(input.positionWS);
                Light mainLight = GetMainLight(shadowCoord, input.positionWS, shadowMask);
                float mainNdotL = saturate(dot(mainLight.direction, normalWS)) * mainLight.shadowAttenuation;
                float3 mainDiffuse = mainLight.color * SampleMainLightToonGradient(mainNdotL);

                // Baked GI (Lightmap or SH) with fallback to 1.0 when GI is zero
                #ifdef LIGHTMAP_ON
                    float2 lightmapUV = input.uv1.xy * unity_LightmapST.xy + unity_LightmapST.zw;
                    float3 bakedGI = SampleLightmap(lightmapUV, normalWS);
                #else
                    float3 bakedGI = SampleSH(normalWS);
                #endif
                float3 gi3 = max(float3(0.0, 0.0, 0.0), bakedGI) * 3.0;
                float3 giTerm = gi3 + step(float3(1.0, 1.0, 1.0), float3(1.0, 1.0, 1.0) - gi3);

                float3 mainAndAmbient = saturate(mainDiffuse * 0.3 + giTerm);

                // Main light toon specular
                float3 mainHalfVec = SafeNormalize(viewDirWS + mainLight.direction);
                float mainNdotH = saturate(dot(normalWS, mainHalfVec));
                float mainSpec = pow(mainNdotH, shininess) * mainLight.shadowAttenuation;
                float mainSpecMask = step(0.5, mainSpec);

                // Combine diffuse, specular, and emission
                float3 totalDiffuse = additionalToon + mainAndAmbient;
                float totalSpecMask = min(1.0, addSpecMask + mainSpecMask);
                // Specular map uses raw UV0 (without _Tiling/_Offset)
                float3 specMap = SAMPLE_TEXTURE2D(_SpecularMap, sampler_SpecularMap, input.uv0.xy).rgb;
                float3 specular = specMap * totalSpecMask * (_SpecularColor.rgb * _SpecularColor.a);

                float3 finalColor = totalDiffuse * baseColor + specular + emissionTex * Vector1_8606F96E;
                finalColor = MixFog(finalColor, input.fogFactor);

                clip(alpha - 0.5);
                return half4(finalColor, alpha);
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
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag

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

            Varyings vert(Attributes input)
            {
                Varyings output = (Varyings)0;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_TRANSFER_INSTANCE_ID(input, output);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);

                float3 positionWS = TransformObjectToWorld(input.positionOS);
                float3 normalWS = TransformObjectToWorldNormal(input.normalOS);
                positionWS = ApplyShadowBias(positionWS, normalWS, _LightDirection);

                float4 positionCS = TransformWorldToHClip(positionWS);
                #if UNITY_REVERSED_Z
                    positionCS.z = min(positionCS.z, positionCS.w * UNITY_NEAR_CLIP_VALUE);
                #else
                    positionCS.z = max(positionCS.z, positionCS.w * UNITY_NEAR_CLIP_VALUE);
                #endif

                output.positionCS = positionCS;
                output.uv0 = input.uv0;
                return output;
            }

            half4 frag(Varyings input) : SV_Target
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
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag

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

            Varyings vert(Attributes input)
            {
                Varyings output = (Varyings)0;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_TRANSFER_INSTANCE_ID(input, output);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);

                output.positionCS = TransformObjectToHClip(input.positionOS);
                output.uv0 = input.uv0;
                return output;
            }

            half4 frag(Varyings input) : SV_Target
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
