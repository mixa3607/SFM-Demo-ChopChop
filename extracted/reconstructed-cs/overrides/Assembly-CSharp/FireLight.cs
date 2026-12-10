using UnityEngine;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-17-51-359Z-9d683ed3", Notes = 0)]
public class FireLight : MonoBehaviour
{
	public AnimationCurve lightCurve;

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
		float time2 = fireSpeed * time;
		float num = animationCurve.Evaluate(time2);
		float intensity = num * initialIntensity;
		lightComp.intensity = intensity;
	}
}
