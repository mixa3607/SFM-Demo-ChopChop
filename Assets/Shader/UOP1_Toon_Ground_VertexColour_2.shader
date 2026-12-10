Shader "UOP1/Toon_Ground_VertexColour" {
	Properties {
		[NoScaleOffset] _NoiseTexture ("Noise Texture", 2D) = "white" {}
		_NoiseScale ("Noise Scale", Float) = 0
		[NoScaleOffset] _MainTexture ("Main Texture (Black)", 2D) = "white" {}
		_MainTextureScale ("Main Texture Scale", Float) = 0.2
		[NoScaleOffset] _SecondTexture ("Second Texture (R)", 2D) = "white" {}
		_SecondTextureScale ("Second Texture Scale", Float) = 1
		[NoScaleOffset] _ThirdTexture ("Third Texture (G)", 2D) = "white" {}
		_ThirdTextureScale ("Third Texture Scale", Float) = 0
		[NoScaleOffset] _FourthTexture ("Fourth Texture (B)", 2D) = "white" {}
		_FourthTextureScale ("Fourth Texture Scale", Float) = 0
		_VertexColor_ChannelMixer ("Vertex Color Channel Mixer", Vector) = (0,0,0,0)
		[HideInInspector] [NoScaleOffset] unity_Lightmaps ("unity_Lightmaps", 2DArray) = "" {}
		[HideInInspector] [NoScaleOffset] unity_LightmapsInd ("unity_LightmapsInd", 2DArray) = "" {}
		[HideInInspector] [NoScaleOffset] unity_ShadowMasks ("unity_ShadowMasks", 2DArray) = "" {}
		[Toggle] _DEBUG_VERTEX_COLOR ("Debug Vertex Color", Float) = 0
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