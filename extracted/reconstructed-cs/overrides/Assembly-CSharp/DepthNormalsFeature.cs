using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-28-44-546Z-968753fd", Notes = 0)]
public class DepthNormalsFeature : ScriptableRendererFeature
{
	private class DepthNormalsPass : ScriptableRenderPass
	{
		private int kDepthBufferBits = 32;

		private RenderTargetHandle depthAttachmentHandle { get; set; }

		internal RenderTextureDescriptor descriptor { get; private set; }

		private Material depthNormalsMaterial;

		private FilteringSettings m_FilteringSettings;

		private string m_ProfilerTag = "DepthNormals Prepass";

		private ShaderTagId m_ShaderTagId = new ShaderTagId("DepthOnly");

		public DepthNormalsPass(RenderQueueRange renderQueueRange, LayerMask layerMask, Material material)
		{
			m_FilteringSettings = new FilteringSettings(renderQueueRange, layerMask);
			depthNormalsMaterial = material;
		}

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
