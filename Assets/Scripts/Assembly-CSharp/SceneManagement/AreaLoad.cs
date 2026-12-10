using UnityEngine;

/// <summary>Trigger volume that swaps one set of GameObjects for another while the player is inside it, hiding the area-to-show group on Awake.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-17-51-359Z-9d683ed3", Notes = 0)]
public class AreaLoad : MonoBehaviour
{
	/// <summary>GameObjects hidden while the trigger is occupied and restored on exit.</summary>
	public GameObject[] areaToHide;

	/// <summary>GameObjects revealed while the trigger is occupied and hidden again on exit.</summary>
	public GameObject[] areaToShow;

	/// <summary>State flag set while the hide-area objects are deactivated by the trigger.</summary>
	public bool area1Hidden;

	/// <summary>State flag set while the show-area objects are activated by the trigger.</summary>
	public bool area2Shown;

	private void Awake()
	{
		for (int i = 0; i < areaToShow.Length; i++)
		{
			areaToShow[i].SetActive(false);
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		for (int i = 0; i < areaToHide.Length; i++)
		{
			areaToHide[i].SetActive(false);
		}
		for (int j = 0; j < areaToShow.Length; j++)
		{
			areaToShow[j].SetActive(true);
		}
		area1Hidden = true;
		area2Shown = true;
	}

	private void OnTriggerExit(Collider other)
	{
		for (int i = 0; i < areaToHide.Length; i++)
		{
			areaToHide[i].SetActive(true);
		}
		for (int j = 0; j < areaToShow.Length; j++)
		{
			areaToShow[j].SetActive(false);
		}
		area1Hidden = false;
		area2Shown = false;
	}
}
