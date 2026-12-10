using UnityEngine;

/// <summary>Animates a Light component's intensity by sampling an AnimationCurve scaled by its initial intensity.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-17-51-359Z-9d683ed3", Notes = 0)]
public class FireLight : MonoBehaviour
{
	/// <summary>Curve sampled over time; its value multiplies the light's initial intensity.</summary>
	public AnimationCurve lightCurve;

	/// <summary>Multiplier on Time.time when sampling lightCurve; higher values make the flicker faster.</summary>
	public float fireSpeed = 1f;

	private Light _lightComp;

	private float _initialIntensity;

	private void Awake()
	{
		Light component = GetComponent<Light>();
		_lightComp = component;
		float intensity = _lightComp.intensity;
		_initialIntensity = intensity;
	}

	private void Update()
	{
		Light lightComp = _lightComp;
		AnimationCurve animationCurve = lightCurve;
		float initialIntensity = _initialIntensity;
		float time = Time.time;
		float curveTime = fireSpeed * time;
		float curveValue = animationCurve.Evaluate(curveTime);
		float intensity = curveValue * initialIntensity;
		lightComp.intensity = intensity;
	}
}
