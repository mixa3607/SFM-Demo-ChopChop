Shader "UOP1/Toon_Ground_VertexColour"
{
    Properties
    {
        [NoScaleOffset] _NoiseTexture("Noise Texture", 2D) = "white" {}
        _NoiseScale("Noise Scale", Float) = 0
        [NoScaleOffset] _MainTexture("Main Texture (Black)", 2D) = "white" {}
        _MainTextureScale("Main Texture Scale", Float) = 0.2
        [NoScaleOffset] _SecondTexture("Second Texture (R)", 2D) = "white" {}
        _SecondTextureScale("Second Texture Scale", Float) = 1
        [NoScaleOffset] _ThirdTexture("Third Texture (G)", 2D) = "white" {}
        _ThirdTextureScale("Third Texture Scale", Float) = 0
        [NoScaleOffset] _FourthTexture("Fourth Texture (B)", 2D) = "white" {}
        _FourthTextureScale("Fourth Texture Scale", Float) = 0
        _VertexColor_ChannelMixer("Vertex Color Channel Mixer", Vector) = (0, 0, 0, 0)
        [HideInInspector][NoScaleOffset] unity_Lightmaps("unity_Lightmaps", 2DArray) = "" {}
        [HideInInspector][NoScaleOffset] unity_LightmapsInd("unity_LightmapsInd", 2DArray) = "" {}
        [HideInInspector][NoScaleOffset] unity_ShadowMasks("unity_ShadowMasks", 2DArray) = "" {}
        [Toggle(_DEBUG_VERTEX_COLOR_ON)] _DEBUG_VERTEX_COLOR("Debug Vertex Color", Float) = 0
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline"="UniversalPipeline"
            "RenderType"="Opaque"
            "Queue"="Geometry"
            "UniversalMaterialType"="Unlit"
        }

        HLSLINCLUDE
        #include "UOP1_ToonCore.hlsl"

        CBUFFER_START(UnityPerMaterial)
            float _NoiseScale;
            float _MainTextureScale;
            float _SecondTextureScale;
            float _ThirdTextureScale;
            float _FourthTextureScale;
            float4 _VertexColor_ChannelMixer;
            float _DEBUG_VERTEX_COLOR;
        CBUFFER_END

        TEXTURE2D(_NoiseTexture);
        SAMPLER(sampler_NoiseTexture);
        TEXTURE2D(_MainTexture);
        SAMPLER(sampler_MainTexture);
        TEXTURE2D(_SecondTexture);
        SAMPLER(sampler_SecondTexture);
        TEXTURE2D(_ThirdTexture);
        SAMPLER(sampler_ThirdTexture);
        TEXTURE2D(_FourthTexture);
        SAMPLER(sampler_FourthTexture);

        float2 UOP1_RotateGroundXZ(float2 worldXZ, float scale)
        {
            float2 uv = worldXZ * scale - 0.5;
            return float2(
                dot(uv, float2(0.819152117, 0.57357645)),
                dot(uv, float2(-0.57357645, 0.819152117))) + 0.5;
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

            #pragma shader_feature_local _DEBUG_VERTEX_COLOR_ON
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
                float2 uv1        : TEXCOORD1;
                float4 color      : COLOR;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS   : TEXCOORD1;
                float2 lightmapUV : TEXCOORD2;
                float4 color      : TEXCOORD3;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                UNITY_SETUP_INSTANCE_ID(IN);
                UNITY_TRANSFER_INSTANCE_ID(IN, OUT);

                OUT.positionWS = TransformObjectToWorld(IN.positionOS);
                OUT.positionCS = TransformWorldToHClip(OUT.positionWS);
                OUT.normalWS = TransformObjectToWorldNormal(IN.normalOS);
                OUT.lightmapUV = IN.uv1 * unity_LightmapST.xy + unity_LightmapST.zw;
                OUT.color = IN.color;
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(IN);

                float3 normalWS = normalize(IN.normalWS);

                float noise = SAMPLE_TEXTURE2D(_NoiseTexture, sampler_NoiseTexture,
                    IN.positionWS.xz * _NoiseScale).r;

                float3 mask = step(noise, saturate(IN.color.rgb * 2.0));
                float mainWeight = 1.0 - min(1.0, mask.r + mask.g + mask.b);

                #if defined(_DEBUG_VERTEX_COLOR_ON)
                    float3 mainTex   = float3(0.0, 0.0, 0.0);
                    float3 secondTex = lerp(float3(0.0, 0.0, 0.0), float3(1.0, 0.0, 0.0), _VertexColor_ChannelMixer.x);
                    float3 thirdTex  = lerp(float3(0.0, 0.0, 0.0), float3(0.0, 1.0, 0.0), _VertexColor_ChannelMixer.y);
                    float3 fourthTex = lerp(float3(0.0, 0.0, 0.0), float3(0.0, 0.0, 1.0), _VertexColor_ChannelMixer.z);
                #else
                    float3 mainTex = SAMPLE_TEXTURE2D(_MainTexture, sampler_MainTexture,
                        UOP1_RotateGroundXZ(IN.positionWS.xz, _MainTextureScale)).rgb;
                    float3 secondTex = SAMPLE_TEXTURE2D(_SecondTexture, sampler_SecondTexture,
                        UOP1_RotateGroundXZ(IN.positionWS.xz, _SecondTextureScale)).rgb;
                    float3 thirdTex = SAMPLE_TEXTURE2D(_ThirdTexture, sampler_ThirdTexture,
                        UOP1_RotateGroundXZ(IN.positionWS.xz, _ThirdTextureScale)).rgb;
                    float3 fourthTex = SAMPLE_TEXTURE2D(_FourthTexture, sampler_FourthTexture,
                        UOP1_RotateGroundXZ(IN.positionWS.xz, _FourthTextureScale)).rgb;
                #endif

                float3 albedo = mainTex * mainWeight;
                albedo = max(secondTex * mask.r, albedo);
                albedo = max(thirdTex * mask.g, albedo);
                albedo = max(fourthTex * mask.b, albedo);

                float3 mainAndGI = UOP1_MainLightAndGI(IN.positionWS, normalWS, IN.lightmapUV);

                float3 addDiffuse;
                float addSpecMask;
                UOP1_AdditionalLightsToon(IN.positionWS, normalWS, float3(0.0, 0.0, 1.0), 0.5, addDiffuse, addSpecMask);

                float3 color = (mainAndGI + addDiffuse) * albedo;
                color = UOP1_ApplyShaderGraphFog(color, TransformWorldToHClip(IN.positionWS).z);
                return half4(color, 1.0);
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
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
            };

            Varyings ShadowVert(Attributes IN)
            {
                Varyings OUT;
                UNITY_SETUP_INSTANCE_ID(IN);

                float3 positionWS = TransformObjectToWorld(IN.positionOS);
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

            half4 ShadowFrag(Varyings IN) : SV_Target
            {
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
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
            };

            Varyings DepthVert(Attributes IN)
            {
                Varyings OUT;
                UNITY_SETUP_INSTANCE_ID(IN);

                OUT.positionCS = TransformObjectToHClip(IN.positionOS);
                return OUT;
            }

            half4 DepthFrag(Varyings IN) : SV_Target
            {
                return 0;
            }
            ENDHLSL
        }
    }

    FallBack "Hidden/Shader Graph/FallbackError"
}
