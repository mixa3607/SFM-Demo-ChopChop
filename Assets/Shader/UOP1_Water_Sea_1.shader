Shader "UOP1/Water_Sea" {
	Properties {
		Shallow_Water_Color ("Shallow Water Color", Vector) = (0.4431373,0.8750768,0.8980392,0.3176471)
		Trough_Color ("Trough Color", Vector) = (0,0.03410326,0.7215686,0.4627451)
		Foam_Color ("Foam Color", Vector) = (1,1,1,0.5450981)
		Water_Depth ("Water Depth", Range(0, 70)) = 5
		Refaction_Scale ("Refaction Scale", Range(0, 10)) = 1
		Refraction_Height ("Refraction Height", Range(0, 1)) = 0.2
		Refraction_Evolution_Speed ("Refraction Evolution Speed", Range(0, 5)) = 1.5
		Foam_Scale ("Foam Scale", Range(0, 10)) = 5
		Foam_Amount ("Foam Amount", Range(0, 10)) = 5
		Foam_Cutoff ("Foam Cutoff", Range(0, 10)) = 3.5
		Foam_Evolution_Speed ("Foam Evolution Speed", Range(0, 3)) = 1.25
		Global_Fading ("Global Fading Distance", Float) = 30
		Vector1_77A997E ("Shadow Intensity", Range(0, 1)) = 0.5
		Vector1_25aa78d5cd65435697c3191e93a6343a ("Wave Period", Float) = 10
		Vector1_707bdef874cb42eb8b6d49e6e1b05c44 ("WaveSpeed", Float) = 2
		Vector1_e9c25d97b3c945c396e5f78c4ad28a04 ("WaveAmplitude", Float) = 0.5
		Vector1_e447c4cc8b7d4aa1bb50df149727dbaf ("WaveControl", Float) = 1
		[NoScaleOffset] _SampleTexture2D_8be6625426a343f09fa1a27e16ec1d13_Texture_1 ("Texture2D", 2D) = "white" {}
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