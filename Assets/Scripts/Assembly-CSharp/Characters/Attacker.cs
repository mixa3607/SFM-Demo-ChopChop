using UnityEngine;

/// <summary>Toggles the melee attack hitbox GameObject, typically invoked from character attack animation events.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-17-51-359Z-9d683ed3", Notes = 0)]
public class Attacker : MonoBehaviour
{
	[SerializeField]
	private GameObject _attackCollider;

	public void EnableWeapon()
	{
		_attackCollider.SetActive(value: true);
	}

	public void DisableWeapon()
	{
		_attackCollider.SetActive(value: false);
	}
}
