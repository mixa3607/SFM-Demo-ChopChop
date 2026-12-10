Shader "UOP1/Toon_Slime" {
	Properties {
		_MainColor ("Tint", Vector) = (1,1,1,0)
		[NoScaleOffset] _MainTexture ("Color Texture", 2D) = "white" {}
		_Smoothness ("Smoothness", Range(0, 1)) = 0.9
		_SpecularColor ("Specular Color", Vector) = (1,1,1,0)
		[NoScaleOffset] _SpecularMap ("Specular Map", 2D) = "white" {}
		_Tiling ("Tiling", Vector) = (1,1,0,0)
		_Offset ("Offset", Vector) = (0,0,0,0)
		Vector1_6B55B4E ("Fresnel Power", Float) = 2
		Color_4818C45D ("Fresnel Color", Vector) = (0,0,0,0)
		Vector1_A4EAD20D ("Blobby Effect Speed", Float) = 0.1
		Vector1_EA388E7D ("Blobby Effect Scale", Float) = 10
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