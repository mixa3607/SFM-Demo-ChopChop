using UnityEngine;

/// <summary>ScriptableObject holding the tint color, duration, and pulse speed consumed by GetHitFlashingEffectAction to flash a damageable's material when it is hit.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-17-51-359Z-9d683ed3", Notes = 0)]
[CreateAssetMenu]
public class GetHitEffectConfigSO : ScriptableObject
{
	/// <summary>Color blended into the material's _MainColor while the get-hit flash is active.</summary>
	[SerializeField]
	private Color _getHitFlashingColor;

	/// <summary>Length in seconds of the get-hit flash, also used as the pulse period for the tint oscillation.</summary>
	[SerializeField]
	private float _getHitFlashingDuration = 0.5f;

	/// <summary>Number of tint pulses per flash duration; higher values make the flash blink faster.</summary>
	[SerializeField]
	private float _getHitFlashingSpeed = 3f;

	public Color GetHitFlashingColor => _getHitFlashingColor;

	public float GetHitFlashingDuration => _getHitFlashingDuration;

	public float GetHitFlashingSpeed => _getHitFlashingSpeed;
}
