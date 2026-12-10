using UnityEngine;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-17-51-359Z-9d683ed3", Notes = 0)]
[CreateAssetMenu]
public class InventoryTabSO : ScriptableObject
{
	[SerializeField]
	private Sprite _tabIcon;

	[SerializeField]
	private InventoryTabType _tabType;

	public Sprite TabIcon => _tabIcon;

	public InventoryTabType TabType => _tabType;
}
