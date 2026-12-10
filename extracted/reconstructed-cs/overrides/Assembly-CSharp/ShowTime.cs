using UnityEngine;
using UnityEngine.UI;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-09-51-312Z-0fdcd855", Notes = 0)]
public class ShowTime : MonoBehaviour
{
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
