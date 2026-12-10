[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-28-30-685Z-e0d9e489", Notes = 0)]
public class VFXUtil
{
	public static float RemapValue(float value, float low1, float high1, float low2, float high2)
	{
		float num = value - low1;
		float num2 = high2 - low2;
		float num3 = high1 - low1;
		float num4 = num * num2;
		float num5 = num4 / num3;
		return num5 + low2;
	}
}
