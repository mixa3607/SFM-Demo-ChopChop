/// <summary>Static helper for remapping numeric ranges used by visual-effect math.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-28-30-685Z-e0d9e489", Notes = 0)]
public class VFXUtil
{
	/// <summary>Linearly maps value from the [low1, high1] range into the [low2, high2] range without clamping.</summary>
	public static float RemapValue(float value, float low1, float high1, float low2, float high2)
	{
		float offsetFromLow1 = value - low1;
		float targetRange = high2 - low2;
		float sourceRange = high1 - low1;
		float scaledOffset = offsetFromLow1 * targetRange;
		float normalizedOffset = scaledOffset / sourceRange;
		return normalizedOffset + low2;
	}
}
