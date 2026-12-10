Shader "UOP1/Toon_Glow"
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
        Vector1_3e3b6395fabf49c3b4ec6a4211e480d5 ("Fresnel influence", Float) = 0.2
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
        #include "UOP1_ToonCore.hlsl"

        TEXTURE2D(_MainTexture);
        SAMPLER(sampler_MainTexture);
        TEXTURE2D(_SpecularMap);
        SAMPLER(sampler_SpecularMap);
        TEXTURE2D(Texture2D_300EB541);
        SAMPLER(samplerTexture2D_300EB541);

        CBUFFER_START(UnityPerMaterial)
            float4 _MainColor;
            float _Smoothness;
            float4 _SpecularColor;
            float2 _Tiling;
            float2 _Offset;
            float Vector1_8606F96E;
            float Vector1_3e3b6395fabf49c3b4ec6a4211e480d5;
        CBUFFER_END
        ENDHLSL

        Pass
        {
            Name "Pass"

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
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #pragma multi_compile _ LIGHTMAP_ON
            #pragma multi_compile _ DIRLIGHTMAP_COMBINED
            #pragma multi_compile _ _ADDITIONAL_LIGHTS
            #pragma multi_compile_fog
            #pragma multi_compile_instancing

            struct Attributes
            {
                float3 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float2 uv : TEXCOORD0;
                float2 uv1 : TEXCOORD1;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float2 uv : TEXCOORD2;
                float2 lightmapUV : TEXCOORD3;
                float3 viewDirWS : TEXCOORD4;
                UNITY_VERTEX_INPUT_INSTANCE_ID
                UNITY_VERTEX_OUTPUT_STEREO
            };

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                UNITY_SETUP_INSTANCE_ID(IN);
                UNITY_TRANSFER_INSTANCE_ID(IN, OUT);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(OUT);

                float3 positionWS = TransformObjectToWorld(IN.positionOS);
                OUT.positionCS = TransformWorldToHClip(positionWS);
                OUT.positionWS = positionWS;
                OUT.normalWS = TransformObjectToWorldNormal(IN.normalOS);
                OUT.uv = IN.uv;
                OUT.lightmapUV = IN.uv1 * unity_LightmapST.xy + unity_LightmapST.zw;
                OUT.viewDirWS = GetWorldSpaceViewDir(positionWS);
                return OUT;
            }

            float4 frag(Varyings IN) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(IN);

                float3 normalWS = normalize(IN.normalWS);
                float3 viewDirWS = SafeNormalize(IN.viewDirWS);

                float invNdotV = 1.0 - saturate(dot(normalWS, viewDirWS));
                float fresnelFactor = saturate(invNdotV * invNdotV + (1.0 - Vector1_3e3b6395fabf49c3b4ec6a4211e480d5));

                float2 tiledUV = IN.uv * _Tiling.xy + _Offset.xy;
                float3 emission = SAMPLE_TEXTURE2D(Texture2D_300EB541, samplerTexture2D_300EB541, tiledUV).rgb * Vector1_8606F96E;
                float4 mainTex = SAMPLE_TEXTURE2D(_MainTexture, sampler_MainTexture, tiledUV);
                float3 albedo = _MainColor.rgb * mainTex.rgb;

                float3 addDiffuse;
                float addSpecMask;
                UOP1_AdditionalLightsToon(IN.positionWS, normalWS, viewDirWS, _Smoothness, addDiffuse, addSpecMask);

                float3 mainAndGI = UOP1_MainLightAndGI(IN.positionWS, normalWS, IN.lightmapUV);
                float mainSpecMask = UOP1_MainLightSpecularMask(normalWS, viewDirWS, _Smoothness);

                float3 specMap = SAMPLE_TEXTURE2D(_SpecularMap, sampler_SpecularMap, IN.uv).rgb;
                float specMask = min(1.0, addSpecMask + mainSpecMask);
                float3 specular = specMap * specMask * (_SpecularColor.rgb * _SpecularColor.a);

                float3 litColor = (addDiffuse + mainAndGI) * albedo + specular;
                float3 fogged = UOP1_ApplyShaderGraphFog(litColor, TransformWorldToHClip(IN.positionWS).z);
                float3 finalColor = fogged + emission * fresnelFactor;

                clip(mainTex.a - 0.5);
                return float4(finalColor, mainTex.a);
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

            float3 _LightDirection;

            struct Attributes
            {
                float3 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
                UNITY_VERTEX_OUTPUT_STEREO
            };

            Varyings ShadowPassVertex(Attributes IN)
            {
                Varyings OUT;
                UNITY_SETUP_INSTANCE_ID(IN);
                UNITY_TRANSFER_INSTANCE_ID(IN, OUT);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(OUT);

                float3 positionWS = TransformObjectToWorld(IN.positionOS);
                float3 normalWS = TransformObjectToWorldNormal(IN.normalOS);
                float4 positionCS = TransformWorldToHClip(ApplyShadowBias(positionWS, normalWS, _LightDirection));
                #if UNITY_REVERSED_Z
                    positionCS.z = min(positionCS.z, positionCS.w * UNITY_NEAR_CLIP_VALUE);
                #else
                    positionCS.z = max(positionCS.z, positionCS.w * UNITY_NEAR_CLIP_VALUE);
                #endif

                OUT.positionCS = positionCS;
                OUT.uv = IN.uv;
                return OUT;
            }

            float4 ShadowPassFragment(Varyings IN) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(IN);
                float2 tiledUV = IN.uv * _Tiling.xy + _Offset.xy;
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
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
                UNITY_VERTEX_OUTPUT_STEREO
            };

            Varyings DepthOnlyVertex(Attributes IN)
            {
                Varyings OUT;
                UNITY_SETUP_INSTANCE_ID(IN);
                UNITY_TRANSFER_INSTANCE_ID(IN, OUT);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(OUT);

                OUT.positionCS = TransformObjectToHClip(IN.positionOS);
                OUT.uv = IN.uv;
                return OUT;
            }

            float4 DepthOnlyFragment(Varyings IN) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(IN);
                float2 tiledUV = IN.uv * _Tiling.xy + _Offset.xy;
                float alpha = SAMPLE_TEXTURE2D(_MainTexture, sampler_MainTexture, tiledUV).a;
                clip(alpha - 0.5);
                return 0;
            }
            ENDHLSL
        }
    }

    FallBack "Hidden/Shader Graph/FallbackError"
}
