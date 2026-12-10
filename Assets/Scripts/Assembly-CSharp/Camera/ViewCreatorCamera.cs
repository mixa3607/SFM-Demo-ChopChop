using System.IO;
using UnityEngine;

/// <summary>Renders its Camera's targetTexture to a PNG under Application.dataPath for the creator/screenshot tooling.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-54-34-164Z-fa590f7a", Notes = 0)]
public class ViewCreatorCamera : MonoBehaviour
{
	/// <summary>Path fragment appended after Application.dataPath; the captured PNG is written to this path plus ".png".</summary>
	public string targetTexturePath;

	/// <summary>Renders the attached Camera into its targetTexture, reads the pixels back, and saves them as a PNG file.</summary>
	public void captureView()
	{
		Camera camera = gameObject.GetComponent<Camera>();
		RenderTexture renderTexture = camera.targetTexture;
		Texture2D texture2D = new Texture2D(renderTexture.width, renderTexture.height, TextureFormat.RGBA32, true);
		camera.Render();
		RenderTexture.active = renderTexture;
		Rect source = new Rect(0f, 0f, renderTexture.width, renderTexture.height);
		texture2D.ReadPixels(source, 0, 0, true);
		byte[] bytes = texture2D.EncodeToPNG();
		File.WriteAllBytes(Application.dataPath + targetTexturePath + ".png", bytes);
	}
}
