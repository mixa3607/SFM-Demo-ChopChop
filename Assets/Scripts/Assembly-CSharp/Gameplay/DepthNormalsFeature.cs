using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

/// <summary>ScriptableRendererFeature that enqueues a depth+normals prepass writing to the global _CameraDepthNormalsTexture right after URP's prepass stage.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-28-44-546Z-968753fd", Notes = 0)]
public class DepthNormalsFeature : ScriptableRendererFeature
{
	/// <summary>Render pass that draws opaque geometry with the Hidden/Internal-DepthNormalsTexture override material using the "DepthOnly" shader tag into a temporary 32-bit depth target.</summary>
	private class DepthNormalsPass : ScriptableRenderPass
	{
		/// <summary>Fixed depth-attachment bit depth; 32 matches the precision expected by the internal depth-normals shader.</summary>
		private int kDepthBufferBits = 32;

		private RenderTargetHandle depthAttachmentHandle { get; set; }

		internal RenderTextureDescriptor descriptor { get; private set; }

		private Material depthNormalsMaterial;

		private FilteringSettings m_FilteringSettings;

		private string m_ProfilerTag = "DepthNormals Prepass";

		/// <summary>Shader tag limiting the prepass to renderers whose "DepthOnly" pass is used with the override material.</summary>
		private ShaderTagId m_ShaderTagId = new ShaderTagId("DepthOnly");

		public DepthNormalsPass(RenderQueueRange renderQueueRange, LayerMask layerMask, Material material)
		{
			m_FilteringSettings = new FilteringSettings(renderQueueRange, layerMask);
			depthNormalsMaterial = material;
		}

		/// <summary>Stores the per-frame depth target and forces an ARGB32 color format with the fixed depth bits in the descriptor.</summary>
		public void Setup(RenderTextureDescriptor baseDescriptor, RenderTargetHandle depthAttachmentHandle)
		{
			this.depthAttachmentHandle = depthAttachmentHandle;
			baseDescriptor.colorFormat = RenderTextureFormat.ARGB32;
			baseDescriptor.depthBufferBits = kDepthBufferBits;
			descriptor = baseDescriptor;
		}

		public override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
		{
			cmd.GetTemporaryRT(depthAttachmentHandle.id, descriptor, FilterMode.Point);
			ConfigureTarget(depthAttachmentHandle.Identifier());
			ConfigureClear(ClearFlag.All, Color.black);
		}

		public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			CommandBuffer cmd = CommandBufferPool.Get(m_ProfilerTag);

			using (new ProfilingScope(cmd, new ProfilingSampler(m_ProfilerTag)))
			{
				context.ExecuteCommandBuffer(cmd);
				cmd.Clear();

				SortingCriteria sortFlags = renderingData.cameraData.defaultOpaqueSortFlags;
				DrawingSettings drawSettings = CreateDrawingSettings(m_ShaderTagId, ref renderingData, sortFlags);
				drawSettings.perObjectData = PerObjectData.None;
				drawSettings.overrideMaterial = depthNormalsMaterial;

				context.DrawRenderers(renderingData.cullResults, ref drawSettings, ref m_FilteringSettings);

				cmd.SetGlobalTexture("_CameraDepthNormalsTexture", depthAttachmentHandle.id);
			}

			context.ExecuteCommandBuffer(cmd);
			CommandBufferPool.Release(cmd);
		}

		public override void FrameCleanup(CommandBuffer cmd)
		{
			if (depthAttachmentHandle != RenderTargetHandle.CameraTarget)
			{
				cmd.ReleaseTemporaryRT(depthAttachmentHandle.id);
				depthAttachmentHandle = RenderTargetHandle.CameraTarget;
			}
		}
	}

	private DepthNormalsPass depthNormalsPass;

	private RenderTargetHandle depthNormalsTexture;

	private Material depthNormalsMaterial;

	/// <summary>Builds the engine depth-normals material and an opaque-queue pass for all layers, then initializes the global texture handle.</summary>
	public override void Create()
	{
		depthNormalsMaterial = CoreUtils.CreateEngineMaterial("Hidden/Internal-DepthNormalsTexture");
		depthNormalsPass = new DepthNormalsPass(RenderQueueRange.opaque, -1, depthNormalsMaterial);
		depthNormalsPass.renderPassEvent = RenderPassEvent.AfterRenderingPrePasses;
		depthNormalsTexture.Init("_CameraDepthNormalsTexture");
	}

	public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
	{
		depthNormalsPass.Setup(renderingData.cameraData.cameraTargetDescriptor, depthNormalsTexture);
		renderer.EnqueuePass(depthNormalsPass);
	}
}
