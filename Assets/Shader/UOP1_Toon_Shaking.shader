Shader "UOP1/Toon_Shaking"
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
        Vector1_2feeead29503421aa307731c7b41ca8c("Displace Multiplier", Float) = 0.8
        Vector1_ce143bf86cc84122abc592324cb9417c("Displace Speed", Float) = 1
        [HideInInspector][NoScaleOffset] unity_Lightmaps("unity_Lightmaps", 2DArray) = "" {}
        [HideInInspector][NoScaleOffset] unity_LightmapsInd("unity_LightmapsInd", 2DArray) = "" {}
        [HideInInspector][NoScaleOffset] unity_ShadowMasks("unity_ShadowMasks", 2DArray) = "" {}
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline"="UniversalPipeline"
            "RenderType"="Opaque"
            "Queue"="AlphaTest"
            "UniversalMaterialType"="Unlit"
        }

        HLSLINCLUDE
        #include "UOP1_ToonCore.hlsl"

        CBUFFER_START(UnityPerMaterial)
            float4 _MainColor;
            float _Smoothness;
            float4 _SpecularColor;
            float2 _Tiling;
            float2 _Offset;
            float Vector1_8606F96E;
            float Vector1_2feeead29503421aa307731c7b41ca8c;
            float Vector1_ce143bf86cc84122abc592324cb9417c;
        CBUFFER_END

        TEXTURE2D(_MainTexture);
        SAMPLER(sampler_MainTexture);
        TEXTURE2D(_SpecularMap);
        SAMPLER(sampler_SpecularMap);
        TEXTURE2D(Texture2D_300EB541);
        SAMPLER(samplerTexture2D_300EB541);

        float3 UOP1_ShakingDisplaceWS(float3 positionOS, float3 normalOS, out float3 normalWS)
        {
            float noise = UOP1_SimpleNoise(positionOS.xy, 300.0);
            float3 posWS = TransformObjectToWorld(positionOS);
            float2 fxy = frac(posWS.xy * 2.0);
            float wave = (sin(Vector1_ce143bf86cc84122abc592324cb9417c * (_TimeParameters.x + fxy.x + fxy.y)) + 1.0) * 0.5;
            float disp = wave * (Vector1_2feeead29503421aa307731c7b41ca8c * noise);
            normalWS = TransformObjectToWorldNormal(normalOS);
            return posWS + normalWS * disp;
        }
        ENDHLSL

        Pass
        {
            Name "Pass"

            Cull Back
            Blend One Zero, One Zero
            ZTest LEqual
            ZWrite On

            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag

            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS

            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile _ LIGHTMAP_ON
            #pragma multi_compile _ DIRLIGHTMAP_COMBINED
            #pragma multi_compile _ LIGHTMAP_SHADOW_MIXING
            #pragma multi_compile _ SHADOWS_SHADOWMASK
            #pragma multi_compile_fog
            #pragma multi_compile_instancing

            struct Attributes
            {
                float3 positionOS : POSITION;
                float3 normalOS   : NORMAL;
                float2 uv0        : TEXCOORD0;
                float2 uv1        : TEXCOORD1;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS   : TEXCOORD1;
                float2 uv         : TEXCOORD2;
                float2 lightmapUV : TEXCOORD3;
                float3 viewDirWS  : TEXCOORD4;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                UNITY_SETUP_INSTANCE_ID(IN);
                UNITY_TRANSFER_INSTANCE_ID(IN, OUT);

                float3 normalWS;
                OUT.positionWS = UOP1_ShakingDisplaceWS(IN.positionOS, IN.normalOS, normalWS);
                OUT.positionCS = TransformWorldToHClip(OUT.positionWS);
                OUT.normalWS = normalWS;
                OUT.uv = IN.uv0;
                OUT.lightmapUV = IN.uv1 * unity_LightmapST.xy + unity_LightmapST.zw;
                OUT.viewDirWS = GetWorldSpaceViewDir(OUT.positionWS);
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(IN);

                float3 normalWS = normalize(IN.normalWS);
                float3 viewDirWS = SafeNormalize(IN.viewDirWS);

                float2 uvTiled = IN.uv * _Tiling + _Offset;
                float4 mainTex = SAMPLE_TEXTURE2D(_MainTexture, sampler_MainTexture, uvTiled);
                clip(mainTex.a - 0.5);

                float3 albedo = mainTex.rgb * _MainColor.rgb;
                float3 mainAndGI = UOP1_MainLightAndGI(IN.positionWS, normalWS, IN.lightmapUV);

                float3 addDiffuse;
                float addSpecMask;
                UOP1_AdditionalLightsToon(IN.positionWS, normalWS, viewDirWS, _Smoothness, addDiffuse, addSpecMask);

                float mainSpecMask = UOP1_MainLightSpecularMask(normalWS, viewDirWS, _Smoothness);
                float specMask = min(1.0, mainSpecMask + addSpecMask);
                float3 specMap = SAMPLE_TEXTURE2D(_SpecularMap, sampler_SpecularMap, IN.uv).rgb;
                float3 specular = specMap * specMask * (_SpecularColor.rgb * _SpecularColor.a);

                float3 color = (mainAndGI + addDiffuse) * albedo + specular;
                color = UOP1_ApplyShaderGraphFog(color, TransformWorldToHClip(IN.positionWS).z);

                float3 emissionTex = SAMPLE_TEXTURE2D(Texture2D_300EB541, samplerTexture2D_300EB541, IN.uv).rgb;
                color += emissionTex * Vector1_8606F96E;

                return half4(color, mainTex.a);
            }
            ENDHLSL
        }

        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode"="ShadowCaster" }

            Cull Back
            Blend One Zero, One Zero
            ZTest LEqual
            ZWrite On
            ColorMask 0

            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex ShadowVert
            #pragma fragment ShadowFrag
            #pragma multi_compile_instancing

            float3 _LightDirection;

            struct Attributes
            {
                float3 positionOS : POSITION;
                float3 normalOS   : NORMAL;
                float2 uv0        : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv         : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            Varyings ShadowVert(Attributes IN)
            {
                Varyings OUT;
                UNITY_SETUP_INSTANCE_ID(IN);
                UNITY_TRANSFER_INSTANCE_ID(IN, OUT);

                float3 normalWS;
                float3 positionWS = UOP1_ShakingDisplaceWS(IN.positionOS, IN.normalOS, normalWS);
                float4 positionCS = TransformWorldToHClip(ApplyShadowBias(positionWS, normalWS, _LightDirection));
                #if UNITY_REVERSED_Z
                    positionCS.z = min(positionCS.z, positionCS.w * UNITY_NEAR_CLIP_VALUE);
                #else
                    positionCS.z = max(positionCS.z, positionCS.w * UNITY_NEAR_CLIP_VALUE);
                #endif
                OUT.positionCS = positionCS;
                OUT.uv = IN.uv0;
                return OUT;
            }

            half4 ShadowFrag(Varyings IN) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(IN);
                float alpha = SAMPLE_TEXTURE2D(_MainTexture, sampler_MainTexture, IN.uv * _Tiling + _Offset).a;
                clip(alpha - 0.5);
                return 0;
            }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode"="DepthOnly" }

            Cull Back
            Blend One Zero, One Zero
            ZTest LEqual
            ZWrite On
            ColorMask 0

            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex DepthVert
            #pragma fragment DepthFrag
            #pragma multi_compile_instancing

            struct Attributes
            {
                float3 positionOS : POSITION;
                float3 normalOS   : NORMAL;
                float2 uv0        : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv         : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            Varyings DepthVert(Attributes IN)
            {
                Varyings OUT;
                UNITY_SETUP_INSTANCE_ID(IN);
                UNITY_TRANSFER_INSTANCE_ID(IN, OUT);

                float3 normalWS;
                float3 positionWS = UOP1_ShakingDisplaceWS(IN.positionOS, IN.normalOS, normalWS);
                OUT.positionCS = TransformWorldToHClip(positionWS);
                OUT.uv = IN.uv0;
                return OUT;
            }

            half4 DepthFrag(Varyings IN) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(IN);
                float alpha = SAMPLE_TEXTURE2D(_MainTexture, sampler_MainTexture, IN.uv * _Tiling + _Offset).a;
                clip(alpha - 0.5);
                return 0;
            }
            ENDHLSL
        }
    }

    FallBack "Hidden/Shader Graph/FallbackError"
}
