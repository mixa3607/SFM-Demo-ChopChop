Shader "UOP1/Toon_RandomPositionTint"
{
    Properties
    {
        [NoScaleOffset] _MainTexture ("Color Texture", 2D) = "white" {}
        _MainTint ("Tint", Color) = (1, 1, 1, 0)
        _MainTint_VariationIntensity ("Tint Variation Intensity", Float) = 0
        _SpecularColor ("Specular Color", Color) = (0, 0, 0, 0)
        _Smoothness ("Smoothness", Range(0, 1)) = 0.5
        [NoScaleOffset] _SpecularMap ("Specular Map", 2D) = "white" {}
        _Tiling ("Tiling", Vector) = (1, 1, 0, 0)
        _Offset ("Offset", Vector) = (0, 0, 0, 0)
        _Wind_Speed ("Wind Speed", Float) = 0
        _Wind_Density ("Wind Density", Float) = 0
        _Wind_Strength ("Wind Strength", Float) = 0
        _Wind_Direction ("Wind Direction", Range(0, 180)) = 0
        [HideInInspector][NoScaleOffset] unity_Lightmaps ("unity_Lightmaps", 2DArray) = "" {}
        [HideInInspector][NoScaleOffset] unity_LightmapsInd ("unity_LightmapsInd", 2DArray) = "" {}
        [HideInInspector][NoScaleOffset] unity_ShadowMasks ("unity_ShadowMasks", 2DArray) = "" {}
        [Toggle(HAS_WIND_ON)] HAS_WIND ("Has Wind", Float) = 0
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline" = "UniversalPipeline"
            "RenderType" = "Opaque"
            "Queue" = "Geometry"
            "UniversalMaterialType" = "Unlit"
        }

        HLSLINCLUDE
        #include "UOP1_ToonCore.hlsl"

        TEXTURE2D(_MainTexture);
        SAMPLER(sampler_MainTexture);
        TEXTURE2D(_SpecularMap);
        SAMPLER(sampler_SpecularMap);

        CBUFFER_START(UnityPerMaterial)
            float4 _MainTint;
            float _MainTint_VariationIntensity;
            float4 _SpecularColor;
            float _Smoothness;
            float2 _Tiling;
            float2 _Offset;
            float _Wind_Speed;
            float _Wind_Density;
            float _Wind_Strength;
            float _Wind_Direction;
        CBUFFER_END

        float3 UOP1_ApplyRandomPositionTintWind(float3 positionWS, float4 vertexColor)
        {
            #if defined(HAS_WIND_ON)
                float2 objPosXZ = UNITY_MATRIX_M._m03_m23;
                float2 windUV = objPosXZ * 20.0 + positionWS.xz + (_TimeParameters.x * _Wind_Speed);
                float windNoise = UOP1_GradientNoise(windUV, _Wind_Density) - 0.5;
                float windAmount = windNoise * _Wind_Strength * vertexColor.g;
                float s, c;
                sincos(radians(_Wind_Direction), s, c);
                positionWS += float3(c, 0.0, s) * windAmount;
            #endif
            return positionWS;
        }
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

            #pragma multi_compile_local _ HAS_WIND_ON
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
                float4 color : COLOR;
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
                positionWS = UOP1_ApplyRandomPositionTintWind(positionWS, IN.color);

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

                float2 fracObjXZ = frac(UNITY_MATRIX_M._m03_m23);
                float tintFactor = (1.0 - (fracObjXZ.x + fracObjXZ.y)) * _MainTint_VariationIntensity;
                float3 randomTint = lerp(float3(1.0, 1.0, 1.0), _MainTint.rgb, tintFactor);

                float2 tiledUV = IN.uv * _Tiling.xy + _Offset.xy;
                float3 mainTex = SAMPLE_TEXTURE2D(_MainTexture, sampler_MainTexture, tiledUV).rgb;
                float3 albedo = mainTex * randomTint;

                float3 addDiffuse;
                float addSpecMask;
                UOP1_AdditionalLightsToon(IN.positionWS, normalWS, viewDirWS, _Smoothness, addDiffuse, addSpecMask);

                float3 mainAndGI = UOP1_MainLightAndGI(IN.positionWS, normalWS, IN.lightmapUV);
                float mainSpecMask = UOP1_MainLightSpecularMask(normalWS, viewDirWS, _Smoothness);

                float3 specMap = SAMPLE_TEXTURE2D(_SpecularMap, sampler_SpecularMap, IN.uv).rgb;
                float specMask = min(1.0, addSpecMask + mainSpecMask);
                float3 specular = specMap * specMask * (_SpecularColor.rgb * _SpecularColor.a);

                float3 litColor = (addDiffuse + mainAndGI) * albedo + specular;
                float3 finalColor = UOP1_ApplyShaderGraphFog(litColor, TransformWorldToHClip(IN.positionWS).z);

                return float4(finalColor, 1.0);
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
            #pragma multi_compile_local _ HAS_WIND_ON
            #pragma multi_compile_instancing

            float3 _LightDirection;

            struct Attributes
            {
                float3 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float4 color : COLOR;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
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
                positionWS = UOP1_ApplyRandomPositionTintWind(positionWS, IN.color);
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

            float4 ShadowPassFragment(Varyings IN) : SV_Target
            {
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
            #pragma multi_compile_local _ HAS_WIND_ON
            #pragma multi_compile_instancing

            struct Attributes
            {
                float3 positionOS : POSITION;
                float4 color : COLOR;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                UNITY_VERTEX_INPUT_INSTANCE_ID
                UNITY_VERTEX_OUTPUT_STEREO
            };

            Varyings DepthOnlyVertex(Attributes IN)
            {
                Varyings OUT;
                UNITY_SETUP_INSTANCE_ID(IN);
                UNITY_TRANSFER_INSTANCE_ID(IN, OUT);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(OUT);

                float3 positionWS = TransformObjectToWorld(IN.positionOS);
                positionWS = UOP1_ApplyRandomPositionTintWind(positionWS, IN.color);

                OUT.positionCS = TransformWorldToHClip(positionWS);
                return OUT;
            }

            float4 DepthOnlyFragment(Varyings IN) : SV_Target
            {
                return 0;
            }
            ENDHLSL
        }
    }

    FallBack "Hidden/Shader Graph/FallbackError"
}
