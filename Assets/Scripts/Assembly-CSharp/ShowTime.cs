using UnityEngine;
using UnityEngine.UI;

/// <summary>Per-frame display driver that mirrors the level's elapsed time into the UI Text on the same GameObject as "Time:&lt;seconds&gt;".</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-09-51-312Z-0fdcd855", Notes = 0)]
public class ShowTime : MonoBehaviour
{
	/// <summary>Elapsed seconds since level load, refreshed from Time.timeSinceLevelLoad each Update and rendered into the label.</summary>
	public float currentTime;

	private void Start()
	{
	}

	private void Update()
	{
		currentTime = Time.timeSinceLevelLoad;
		Text component = base.gameObject.GetComponent<Text>();
		component.text = "Time:" + currentTime.ToString();
	}
}
