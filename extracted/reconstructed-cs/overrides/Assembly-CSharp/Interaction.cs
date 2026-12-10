using UnityEngine;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-30-42-289Z-0cbaa9f6", Notes = 0)]
public class Interaction
{
	public InteractionType type;

	public GameObject interactableObject;

	public Interaction(InteractionType t, GameObject obj)
	{
		type = t;
		interactableObject = obj;
	}
}
