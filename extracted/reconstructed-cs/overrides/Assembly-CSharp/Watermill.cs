using UnityEngine;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-28-30-685Z-e0d9e489", Notes = 0)]
public class Watermill : MonoBehaviour
{
	public AnimationCurve rotationRhythm;

	public Transform wheel;

	public float speed;

	private void Update()
	{
		Transform transform = wheel;
		AnimationCurve animationCurve = rotationRhythm;
		float time = Time.time;
		float num = animationCurve.Evaluate(time);
		float num2 = speed;
		float deltaTime = Time.deltaTime;
		float num3 = num2 * num;
		Vector3 eulers = default;
		float z = num3 * deltaTime;
		eulers.z = z;
		transform.Rotate(eulers, Space.Self);
	}
}
