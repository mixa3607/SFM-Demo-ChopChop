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
        [NonModifiableTextureData][NoScaleOffset]_SampleTexture2D_8be6625426a343f09fa1a27e16ec1d13_Texture_1("Texture2D", 2D) = "white" {}
        [HideInInspector][NoScaleOffset]unity_Lightmaps("unity_Lightmaps", 2DArray) = "" {}
        [HideInInspector][NoScaleOffset]unity_LightmapsInd("unity_LightmapsInd", 2DArray) = "" {}
        [HideInInspector][NoScaleOffset]unity_ShadowMasks("unity_ShadowMasks", 2DArray) = "" {}
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline"="UniversalPipeline"
            "RenderType"="Transparent"
            "UniversalMaterialType"="Unlit"
            "Queue"="Transparent"
        }

        HLSLINCLUDE
        #include "UOP1_ToonCore.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareOpaqueTexture.hlsl"

        TEXTURE2D(_SampleTexture2D_8be6625426a343f09fa1a27e16ec1d13_Texture_1);
        SAMPLER(sampler_SampleTexture2D_8be6625426a343f09fa1a27e16ec1d13_Texture_1);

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

        // Object-space sine wave displacement (replaces positionOS.y)
        float3 WaterSeaDisplaceOS(float3 positionOS)
        {
            float t = Vector1_e447c4cc8b7d4aa1bb50df149727dbaf * _TimeParameters.x;
            float phase = (6.28318596 / Vector1_25aa78d5cd65435697c3191e93a6343a) *
                          (positionOS.x - Vector1_707bdef874cb42eb8b6d49e6e1b05c44 * t);
            float amp = length(Vector1_e9c25d97b3c945c396e5f78c4ad28a04.xxx) - Vector1_e9c25d97b3c945c396e5f78c4ad28a04;
            return float3(positionOS.x, sin(phase) * amp, positionOS.z);
        }
        ENDHLSL

        Pass
        {
            Name "Pass"

            Cull Off
            Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha
            ZTest LEqual
            ZWrite Off

            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag

            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS

            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #pragma multi_compile _ LIGHTMAP_ON
            #pragma multi_compile _ DIRLIGHTMAP_COMBINED
            #pragma multi_compile_fog
            #pragma multi_compile_instancing

            struct Attributes
            {
                float3 positionOS : POSITION;
                float3 normalOS   : NORMAL;
                float4 tangentOS  : TANGENT;
                float2 lightmapUV : TEXCOORD1;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS   : TEXCOORD1;
                float4 tangentWS  : TEXCOORD2;
                float2 lightmapUV : TEXCOORD3;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                UNITY_SETUP_INSTANCE_ID(IN);
                UNITY_TRANSFER_INSTANCE_ID(IN, OUT);

                float3 displacedOS = WaterSeaDisplaceOS(IN.positionOS);
                float3 positionWS = TransformObjectToWorld(displacedOS);

                OUT.positionCS = TransformWorldToHClip(positionWS);
                OUT.positionWS = positionWS;
                OUT.normalWS = TransformObjectToWorldNormal(IN.normalOS);
                OUT.tangentWS = float4(TransformObjectToWorldDir(IN.tangentOS.xyz), IN.tangentOS.w);
                OUT.lightmapUV = IN.lightmapUV * unity_LightmapST.xy + unity_LightmapST.zw;
                return OUT;
            }

            // Shader Graph NormalFromHeight (world-space -> tangent-space, strength 0.01)
            float3 WaterNormalFromHeightTS(float height, float3 positionWS, float3 normalWS, float4 tangentWS)
            {
                float dHdx = ddx(height);
                float dHdy = ddy(height);
                float3 dPdx = ddx(positionWS);
                float3 dPdy = ddy(positionWS);

                float invNLen = rcp(length(normalWS));
                float3 N = normalWS * invNLen;

                float3 r1 = cross(dPdy, N);
                float3 r2 = cross(N, dPdx);
                float det = dot(dPdx, r1);
                float signDet = (det < 0.0) ? -1.0 : 1.0;
                float3 surfGrad = (signDet / max(1.19209299e-15, abs(det))) * (dHdx * r1 + dHdy * r2);
                float3 perturbedN = SafeNormalize(N - 0.01 * surfGrad);

                float crossSign = ((tangentWS.w > 0.0) ? 1.0 : -1.0) * ((unity_WorldTransformParams.w >= 0.0) ? 1.0 : -1.0);
                float3 T = tangentWS.xyz * invNLen;
                float3 B = cross(N, tangentWS.xyz) * crossSign;

                float3 cBN = cross(B, N);
                float3 cNT = cross(N, T);
                float3 cTB = cross(T, B);
                float tbnSign = (dot(T, cBN) < 0.0) ? -1.0 : 1.0;
                float3 normalTS = float3(dot(cBN, perturbedN), dot(cNT, perturbedN), dot(cTB, perturbedN)) * tbnSign;
                return SafeNormalize(normalTS);
            }

            half4 frag(Varyings IN) : SV_TARGET
            {
                UNITY_SETUP_INSTANCE_ID(IN);

                float3 posWS = IN.positionWS;
                float2 worldXZ = posWS.xz;

                // Animated foam gradient noise blended by sin(Foam_Evolution_Speed * time)
                float foamGradA = UOP1_GradientNoise(worldXZ, Foam_Scale);
                float foamGradB = UOP1_GradientNoise(worldXZ + float2(1.0, 1.0), Foam_Scale);
                float foamTimeT = sin(Foam_Evolution_Speed * _TimeParameters.x) * 0.5 + 0.5;
                float foamGrad = lerp(foamGradB, foamGradA, foamTimeT);

                // 3-octave Simple Noise (scale 3.0) multiplied by 2
                float simpleNoise2 = UOP1_SimpleNoise(worldXZ, 3.0) * 2.0;

                // Global distance fade in view space
                float3 posVS = TransformWorldToView(posWS);
                float globalFade = saturate(Global_Fading / length(posVS) - 1.0);

                float foamNoise = foamGrad * simpleNoise2 * globalFade;

                // Screen position and scene depth at unrefracted UV
                float4 clipPos = TransformWorldToHClip(posWS);
                float4 screenPos = ComputeScreenPos(clipPos);
                float2 screenUV = screenPos.xy / screenPos.w;
                float surfaceEyeDepth = screenPos.w;

                float sceneEyeDepth = LinearEyeDepth(SampleSceneDepth(screenUV), _ZBufferParams);
                float depthDiff = sceneEyeDepth - surfaceEyeDepth;

                // Foam shoreline mask + SeaFoam texture overlay
                float foamDepth01 = saturate(depthDiff / (Foam_Amount * 5.0));
                float foamThreshold = (Foam_Cutoff * 20.0) * foamDepth01;
                float foamMask = ((1.0 - foamThreshold) >= 1.0) ? 0.0 : step(foamThreshold, foamNoise);

                float seaFoamTex = SAMPLE_TEXTURE2D(
                    _SampleTexture2D_8be6625426a343f09fa1a27e16ec1d13_Texture_1,
                    sampler_SampleTexture2D_8be6625426a343f09fa1a27e16ec1d13_Texture_1,
                    worldXZ * 0.01).r;
                foamMask = saturate(seaFoamTex * 0.015 + foamMask);
                float foamBlend = Foam_Color.a * foamMask;

                // Animated refraction height -> tangent-space normal -> UV offset
                float refrGradA = UOP1_GradientNoise(worldXZ, Refaction_Scale);
                float refrGradB = UOP1_GradientNoise(worldXZ + float2(1.0, 1.0), Refaction_Scale);
                float refrTimeT = sin(Refraction_Evolution_Speed * _TimeParameters.x) * 0.5 + 0.5;
                float refrHeight = lerp(refrGradB, refrGradA, refrTimeT) * simpleNoise2 * globalFade;

                float3 refrNormalTS = WaterNormalFromHeightTS(refrHeight, posWS, IN.normalWS, IN.tangentWS);
                float2 refractedUV = screenUV + refrNormalTS.xy * Refraction_Height;

                // Refracted depth and opaque scene color (fallback to unrefracted UV if occluded)
                float refrSceneEyeDepth = LinearEyeDepth(SampleSceneDepth(refractedUV), _ZBufferParams);
                float waterDepthRaw = (refrSceneEyeDepth - surfaceEyeDepth) / Water_Depth;
                bool isForeground = (waterDepthRaw < 0.0);
                float depthT = isForeground ? 1.0 : saturate(waterDepthRaw);
                float2 sceneColorUV = isForeground ? screenUV : refractedUV;
                float3 sceneColor = SampleSceneColor(sceneColorUV);

                // Water color + foam + refraction composite
                float4 waterColor = lerp(Shallow_Water_Color, Trough_Color, depthT);
                waterColor = lerp(waterColor, Foam_Color, foamBlend);
                float3 baseColor = lerp(sceneColor, waterColor.rgb, waterColor.a);

                // Main light + GI toon lighting modulated by Shadow Intensity
                float3 normalWS = normalize(IN.normalWS);
                float3 lighting = UOP1_MainLightAndGI(posWS, normalWS, IN.lightmapUV);
                float3 shadowMod = lerp(float3(1.0, 1.0, 1.0), lighting, Vector1_77A997E);
                float3 color = baseColor * shadowMod;

                // Shader Graph Fog subgraph
                color = UOP1_ApplyShaderGraphFog(color, clipPos.z);

                return half4(color, 1.0);
            }
            ENDHLSL
        }

        Pass
        {
            Name "ShadowCaster"
            Tags
            {
                "LightMode"="ShadowCaster"
            }

            Cull Off
            ZTest LEqual
            ZWrite On
            ColorMask 0

            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex vertShadowCaster
            #pragma fragment fragShadowCaster
            #pragma multi_compile_instancing

            float3 _LightDirection;

            struct Attributes
            {
                float3 positionOS : POSITION;
                float3 normalOS   : NORMAL;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            Varyings vertShadowCaster(Attributes IN)
            {
                Varyings OUT;
                UNITY_SETUP_INSTANCE_ID(IN);
                UNITY_TRANSFER_INSTANCE_ID(IN, OUT);

                float3 displacedOS = WaterSeaDisplaceOS(IN.positionOS);
                float3 positionWS = TransformObjectToWorld(displacedOS);
                float3 normalWS = TransformObjectToWorldNormal(IN.normalOS);

                float4 positionCS = TransformWorldToHClip(ApplyShadowBias(positionWS, normalWS, _LightDirection));
                #if UNITY_REVERSED_Z
                    positionCS.z = min(positionCS.z, positionCS.w * UNITY_NEAR_CLIP_VALUE);
                #else
                    positionCS.z = max(positionCS.z, positionCS.w * UNITY_NEAR_CLIP_VALUE);
                #endif

                OUT.positionCS = positionCS;
                return OUT;
            }

            half4 fragShadowCaster(Varyings IN) : SV_TARGET
            {
                return half4(0.0, 0.0, 0.0, 0.0);
            }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags
            {
                "LightMode"="DepthOnly"
            }

            Cull Off
            ZTest LEqual
            ZWrite On
            ColorMask 0

            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex vertDepthOnly
            #pragma fragment fragDepthOnly
            #pragma multi_compile_instancing

            struct Attributes
            {
                float3 positionOS : POSITION;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            Varyings vertDepthOnly(Attributes IN)
            {
                Varyings OUT;
                UNITY_SETUP_INSTANCE_ID(IN);
                UNITY_TRANSFER_INSTANCE_ID(IN, OUT);

                float3 displacedOS = WaterSeaDisplaceOS(IN.positionOS);
                OUT.positionCS = TransformObjectToHClip(displacedOS);
                return OUT;
            }

            half4 fragDepthOnly(Varyings IN) : SV_TARGET
            {
                return half4(0.0, 0.0, 0.0, 0.0);
            }
            ENDHLSL
        }
    }

    FallBack "Hidden/Shader Graph/FallbackError"
}
