using UnityEngine;

/// <summary>Spins the wheel transform around its local Z axis each frame, modulating speed by a rhythm curve.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-28-30-685Z-e0d9e489", Notes = 0)]
public class Watermill : MonoBehaviour
{
	/// <summary>Curve sampled at the current time to modulate rotation speed over the mill cycle.</summary>
	public AnimationCurve rotationRhythm;

	public Transform wheel;

	/// <summary>Base angular speed in degrees per second before the rhythm curve is applied.</summary>
	public float speed;

	private void Update()
	{
		Transform transform = wheel;
		AnimationCurve animationCurve = rotationRhythm;
		float time = Time.time;
		float rhythmMultiplier = animationCurve.Evaluate(time);
		float rotationSpeed = speed;
		float deltaTime = Time.deltaTime;
		float angularSpeed = rotationSpeed * rhythmMultiplier;
		Vector3 eulers = default;
		float z = angularSpeed * deltaTime;
		eulers.z = z;
		transform.Rotate(eulers, Space.Self);
	}
}
