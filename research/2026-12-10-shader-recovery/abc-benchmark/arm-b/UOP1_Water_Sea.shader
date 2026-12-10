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
        [NoScaleOffset]_SampleTexture2D_8be6625426a343f09fa1a27e16ec1d13_Texture_1("Texture2D", 2D) = "white" {}
        [HideInInspector][NoScaleOffset]unity_Lightmaps("unity_Lightmaps", 2DArray) = "" {}
        [HideInInspector][NoScaleOffset]unity_LightmapsInd("unity_LightmapsInd", 2DArray) = "" {}
        [HideInInspector][NoScaleOffset]unity_ShadowMasks("unity_ShadowMasks", 2DArray) = "" {}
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

        // Object-space sine wave displacement shared identically across all passes
        float3 ComputeWavePositionOS(float3 positionOS)
        {
            float wavePeriod = Vector1_25aa78d5cd65435697c3191e93a6343a;
            float waveSpeed = Vector1_707bdef874cb42eb8b6d49e6e1b05c44;
            float waveAmplitude = Vector1_e9c25d97b3c945c396e5f78c4ad28a04;
            float waveControl = Vector1_e447c4cc8b7d4aa1bb50df149727dbaf;

            float phase = (6.28318596 / wavePeriod) * (positionOS.x - waveSpeed * (waveControl * _TimeParameters.x));
            float amp = length(float3(waveAmplitude, waveAmplitude, waveAmplitude)) - waveAmplitude;
            float displacedY = amp * sin(phase);
            return float3(positionOS.x, displacedY, positionOS.z);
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
                UNITY_VERTEX_INPUT_INSTANCE_ID
                UNITY_VERTEX_OUTPUT_STEREO
            };

            // Unity Shader Graph Gradient Noise
            float2 WaterGradientNoiseDir(float2 p)
            {
                p = p % 289.0;
                float x = (34.0 * p.x + 1.0) * p.x % 289.0 + p.y;
                x = (34.0 * x + 1.0) * x % 289.0;
                x = frac(x / 41.0) * 2.0 - 1.0;
                return normalize(float2(x - floor(x + 0.5), abs(x) - 0.5));
            }

            float WaterGradientNoise(float2 uv, float scale)
            {
                float2 p = uv * scale;
                float2 ip = floor(p);
                float2 fp = frac(p);

                float d00 = dot(WaterGradientNoiseDir(ip), fp);
                float d01 = dot(WaterGradientNoiseDir(ip + float2(0.0, 1.0)), fp - float2(0.0, 1.0));
                float d10 = dot(WaterGradientNoiseDir(ip + float2(1.0, 0.0)), fp - float2(1.0, 0.0));
                float d11 = dot(WaterGradientNoiseDir(ip + float2(1.0, 1.0)), fp - float2(1.0, 1.0));

                fp = fp * fp * fp * (fp * (fp * 6.0 - 15.0) + 10.0);
                return lerp(lerp(d00, d01, fp.y), lerp(d10, d11, fp.y), fp.x) + 0.5;
            }

            float EvolvingGradientNoise(float2 uv, float scale, float evolutionSpeed)
            {
                float n1 = WaterGradientNoise(uv, scale);
                float n2 = WaterGradientNoise(uv + float2(1.0, 1.0), scale);
                float t = (sin(evolutionSpeed * _TimeParameters.x) + 1.0) * 0.5;
                return lerp(n2, n1, t);
            }

            // Unity Shader Graph Simple Noise (3-octave value noise)
            float WaterNoiseRandomValue(float2 uv)
            {
                return frac(sin(dot(uv, float2(12.9898, 78.233))) * 43758.5453);
            }

            float WaterValueNoise(float2 uv)
            {
                float2 i = floor(uv);
                float2 f = frac(uv);
                f = f * f * (3.0 - 2.0 * f);

                float r0 = WaterNoiseRandomValue(i + float2(0.0, 0.0));
                float r1 = WaterNoiseRandomValue(i + float2(1.0, 0.0));
                float r2 = WaterNoiseRandomValue(i + float2(0.0, 1.0));
                float r3 = WaterNoiseRandomValue(i + float2(1.0, 1.0));

                float bottom = lerp(r0, r1, f.x);
                float top = lerp(r2, r3, f.x);
                return lerp(bottom, top, f.y);
            }

            float WaterSimpleNoise(float2 uv, float scale)
            {
                float t = 0.0;
                t += WaterValueNoise(uv * (scale / 1.0)) * 0.125;
                t += WaterValueNoise(uv * (scale / 2.0)) * 0.25;
                t += WaterValueNoise(uv * (scale / 4.0)) * 0.5;
                return t;
            }

            // Unity Shader Graph Normal From Height (World Space)
            float3 NormalFromHeightWorld(float height, float strength, float3 positionWS, float3 normalWS)
            {
                float3 worldDerivativeX = ddx(positionWS);
                float3 worldDerivativeY = ddy(positionWS);

                float3 crossX = cross(normalWS, worldDerivativeX);
                float3 crossY = cross(worldDerivativeY, normalWS);
                float d = dot(worldDerivativeX, crossY);
                float sgn = d < 0.0 ? -1.0 : 1.0;
                float surface = sgn / max(1.19209299e-15, abs(d));

                float dHdx = ddx(height);
                float dHdy = ddy(height);
                float3 surfGrad = surface * (dHdx * crossY + dHdy * crossX);
                return SafeNormalize(normalWS - strength * surfGrad);
            }

            // Exact World -> Tangent normal transform matching MikkTSpace + Shader Graph Transform node
            float3 TransformWorldNormalToTangent(float3 perturbedNormalWS, float3 unnormalizedNormalWS, float4 tangentWS)
            {
                float renormFactor = 1.0 / length(unnormalizedNormalWS);
                float bitangentSign = (tangentWS.w > 0.0 ? 1.0 : -1.0) * (unity_WorldTransformParams.w >= 0.0 ? 1.0 : -1.0);

                float3 N = unnormalizedNormalWS * renormFactor;
                float3 T = tangentWS.xyz * renormFactor;
                float3 B = cross(unnormalizedNormalWS, tangentWS.xyz) * (bitangentSign * renormFactor);

                float3 c0 = cross(B, N);
                float3 c1 = cross(N, T);
                float3 c2 = cross(T, B);
                float detSign = dot(T, c0) < 0.0 ? -1.0 : 1.0;

                float3 normalTS = float3(
                    dot(c0, perturbedNormalWS),
                    dot(c1, perturbedNormalWS),
                    dot(c2, perturbedNormalWS)) * detSign;
                return SafeNormalize(normalTS);
            }

            float3 WaterSRGBToLinear(float3 c)
            {
                float3 lo = c / 12.92;
                float3 hi = pow(abs((c + 0.055) / 1.055), 2.4);
                return (c <= 0.04045) ? lo : hi;
            }

            // Shared 3-stop main directional light toon ramp
            float3 SampleMainLightToonGradient(float t)
            {
                float3 c0 = float3(0.564130604, 0.705652177, 0.801886797);
                float3 c1 = float3(1.0, 1.0, 1.0);
                float3 col = lerp(c0, c1, saturate((t - 0.179293498) / (0.206057802 - 0.179293498)));
                col = lerp(col, c1, saturate((t - 0.206057802) / (1.0 - 0.206057802)));
                return WaterSRGBToLinear(col);
            }

            Varyings vert(Attributes input)
            {
                Varyings output = (Varyings)0;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_TRANSFER_INSTANCE_ID(input, output);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);

                float3 displacedOS = ComputeWavePositionOS(input.positionOS);
                float3 positionWS = TransformObjectToWorld(displacedOS);
                float4 positionCS = TransformWorldToHClip(positionWS);

                output.positionCS = positionCS;
                output.positionWS = positionWS;
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                output.tangentWS = float4(TransformObjectToWorldDir(input.tangentOS.xyz), input.tangentOS.w);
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

                float3 positionWS = input.positionWS;
                float3 normalWS = normalize(input.normalWS);

                // World-space procedural noise shared by foam & refraction
                float foamGradNoise = EvolvingGradientNoise(positionWS.xz, Foam_Scale, Foam_Evolution_Speed);
                float simpleNoise2 = WaterSimpleNoise(positionWS.xz, 3.0) * 2.0;

                // Camera distance fade: saturate(Global_Fading / viewDist - 1)
                float3 positionVS = TransformWorldToView(positionWS);
                float globalFade = saturate(Global_Fading / length(positionVS) - 1.0);

                float foamPattern = foamGradNoise * simpleNoise2 * globalFade;

                // Screen-space UV & water eye depth
                float4 clipPos = TransformWorldToHClip(positionWS);
                float4 screenPos = ComputeScreenPos(clipPos);
                float2 screenUV = screenPos.xy / screenPos.w;
                float eyeDepthSelf = screenPos.w;

                // Shoreline / intersection foam from scene depth difference
                float rawDepth = SampleSceneDepth(screenUV);
                float sceneEyeDepth = LinearEyeDepth(rawDepth, _ZBufferParams);
                float depthDiff = sceneEyeDepth - eyeDepthSelf;

                float foamDepth01 = saturate(depthDiff / (5.0 * Foam_Amount));
                float foamThreshold = (20.0 * Foam_Cutoff) * foamDepth01;
                float edgeFoam = ((1.0 - foamThreshold) >= 1.0) ? 0.0 : step(foamThreshold, foamPattern);

                float foamTexR = SAMPLE_TEXTURE2D(
                    _SampleTexture2D_8be6625426a343f09fa1a27e16ec1d13_Texture_1,
                    sampler_SampleTexture2D_8be6625426a343f09fa1a27e16ec1d13_Texture_1,
                    positionWS.xz * 0.01).r;
                float foamMask = Foam_Color.a * saturate(foamTexR * 0.015 + edgeFoam);

                // Refraction height -> world-space perturbed normal -> tangent-space UV offset
                float refrGradNoise = EvolvingGradientNoise(positionWS.xz, Refaction_Scale, Refraction_Evolution_Speed);
                float refrHeight = refrGradNoise * simpleNoise2 * globalFade;

                float3 perturbedNormalWS = NormalFromHeightWorld(refrHeight, 0.01, positionWS, normalWS);
                float3 normalTS = TransformWorldNormalToTangent(perturbedNormalWS, input.normalWS, input.tangentWS);

                float2 refractedUV = normalTS.xy * Refraction_Height + screenUV;
                float refrRawDepth = SampleSceneDepth(refractedUV);
                float refrSceneEyeDepth = LinearEyeDepth(refrRawDepth, _ZBufferParams);
                float refrDepthNorm = (refrSceneEyeDepth - eyeDepthSelf) / Water_Depth;

                // Prevent foreground objects from leaking into refracted water sample
                bool invalidRefraction = refrDepthNorm < 0.0;
                float waterDepthFactor = invalidRefraction ? 1.0 : saturate(refrDepthNorm);
                float2 finalOpaqueUV = invalidRefraction ? screenUV : refractedUV;

                float3 sceneColor = SampleSceneColor(finalOpaqueUV);

                // Composite water depth gradient, foam, and refracted scene color
                float4 waterColor = lerp(Shallow_Water_Color, Trough_Color, waterDepthFactor);
                float4 surfaceColor = lerp(waterColor, Foam_Color, foamMask);
                float3 refractedColor = lerp(sceneColor, surfaceColor.rgb, surfaceColor.a);

                // Stylized toon lighting / shadow modulation using vertex normalWS
                #if defined(SHADOWS_SHADOWMASK) && defined(LIGHTMAP_ON)
                    float2 shadowMaskUV = input.uv1.xy * unity_LightmapST.xy + unity_LightmapST.zw;
                    half4 shadowMask = SAMPLE_SHADOWMASK(shadowMaskUV);
                #elif !defined(LIGHTMAP_ON)
                    half4 shadowMask = unity_ProbesOcclusion;
                #else
                    half4 shadowMask = half4(1, 1, 1, 1);
                #endif

                float4 shadowCoord = TransformWorldToShadowCoord(positionWS);
                Light mainLight = GetMainLight(shadowCoord, positionWS, shadowMask);
                float mainNdotL = saturate(dot(mainLight.direction, normalWS)) * mainLight.shadowAttenuation;
                float3 mainDiffuse = mainLight.color * SampleMainLightToonGradient(mainNdotL);

                #ifdef LIGHTMAP_ON
                    float2 lightmapUV = input.uv1.xy * unity_LightmapST.xy + unity_LightmapST.zw;
                    float3 bakedGI = SampleLightmap(lightmapUV, normalWS);
                #else
                    float3 bakedGI = SampleSH(normalWS);
                #endif
                float3 gi3 = max(float3(0.0, 0.0, 0.0), bakedGI) * 3.0;
                float3 giTerm = gi3 + step(float3(1.0, 1.0, 1.0), float3(1.0, 1.0, 1.0) - gi3);

                float3 lighting = saturate(mainDiffuse * 0.3 + giTerm);
                float3 shadowMod = lerp(float3(1.0, 1.0, 1.0), lighting, Vector1_77A997E);

                float3 finalColor = refractedColor * shadowMod;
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
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                UNITY_VERTEX_INPUT_INSTANCE_ID
                UNITY_VERTEX_OUTPUT_STEREO
            };

            Varyings vert(Attributes input)
            {
                Varyings output = (Varyings)0;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_TRANSFER_INSTANCE_ID(input, output);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);

                float3 displacedOS = ComputeWavePositionOS(input.positionOS);
                float3 positionWS = TransformObjectToWorld(displacedOS);
                float3 normalWS = TransformObjectToWorldNormal(input.normalOS);
                positionWS = ApplyShadowBias(positionWS, normalWS, _LightDirection);

                float4 positionCS = TransformWorldToHClip(positionWS);
                #if UNITY_REVERSED_Z
                    positionCS.z = min(positionCS.z, positionCS.w * UNITY_NEAR_CLIP_VALUE);
                #else
                    positionCS.z = max(positionCS.z, positionCS.w * UNITY_NEAR_CLIP_VALUE);
                #endif

                output.positionCS = positionCS;
                return output;
            }

            half4 frag(Varyings input) : SV_Target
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
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag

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

            Varyings vert(Attributes input)
            {
                Varyings output = (Varyings)0;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_TRANSFER_INSTANCE_ID(input, output);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);

                float3 displacedOS = ComputeWavePositionOS(input.positionOS);
                output.positionCS = TransformObjectToHClip(displacedOS);
                return output;
            }

            half4 frag(Varyings input) : SV_Target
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
