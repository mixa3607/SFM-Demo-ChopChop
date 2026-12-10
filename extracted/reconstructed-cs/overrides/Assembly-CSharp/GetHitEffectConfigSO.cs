using UnityEngine;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-17-51-359Z-9d683ed3", Notes = 0)]
[CreateAssetMenu]
public class GetHitEffectConfigSO : ScriptableObject
{
	[SerializeField]
	private Color _getHitFlashingColor;

	[SerializeField]
	private float _getHitFlashingDuration = 0.5f;

	[SerializeField]
	private float _getHitFlashingSpeed = 3f;

	public Color GetHitFlashingColor => _getHitFlashingColor;

	public float GetHitFlashingDuration => _getHitFlashingDuration;

	public float GetHitFlashingSpeed => _getHitFlashingSpeed;
}
