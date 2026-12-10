Shader "UOP1/Toon_DetailMaskTint" {
	Properties {
		[NoScaleOffset] _MainTexture ("Color Texture", 2D) = "white" {}
		[NoScaleOffset] Texture2D_4036A321 ("Detail Mask", 2D) = "white" {}
		Color_5678DAF5 ("Detail R Tint", Vector) = (0,0,0,0)
		Color_BD765EA0 ("Detail G Tint", Vector) = (0,0,0,0)
		Color_551FE3E8 ("Detail B Tint", Vector) = (0,0,0,0)
		_SpecularColor ("Specular Color", Vector) = (1,1,1,0)
		_Smoothness ("Smoothness", Range(0, 1)) = 0.9
		[NoScaleOffset] _SpecularMap ("Specular Map", 2D) = "white" {}
		_Tiling ("Tiling", Vector) = (1,1,0,0)
		_Offset ("Offset", Vector) = (0,0,0,0)
		[HideInInspector] [NoScaleOffset] unity_Lightmaps ("unity_Lightmaps", 2DArray) = "" {}
		[HideInInspector] [NoScaleOffset] unity_LightmapsInd ("unity_LightmapsInd", 2DArray) = "" {}
		[HideInInspector] [NoScaleOffset] unity_ShadowMasks ("unity_ShadowMasks", 2DArray) = "" {}
	}
	//DummyShaderTextExporter
	SubShader{
		Tags { "RenderType" = "Opaque" }
		LOD 200

		Pass
		{
			HLSLPROGRAM
			#pragma vertex vert
			#pragma fragment frag

			float4x4 unity_ObjectToWorld;
			float4x4 unity_MatrixVP;

			struct Vertex_Stage_Input
			{
				float4 pos : POSITION;
			};

			struct Vertex_Stage_Output
			{
				float4 pos : SV_POSITION;
			};

			Vertex_Stage_Output vert(Vertex_Stage_Input input)
			{
				Vertex_Stage_Output output;
				output.pos = mul(unity_MatrixVP, mul(unity_ObjectToWorld, input.pos));
				return output;
			}

			float4 frag(Vertex_Stage_Output input) : SV_TARGET
			{
				return float4(1.0, 1.0, 1.0, 1.0); // RGBA
			}

			ENDHLSL
		}
	}
	Fallback "Hidden/Shader Graph/FallbackError"
}