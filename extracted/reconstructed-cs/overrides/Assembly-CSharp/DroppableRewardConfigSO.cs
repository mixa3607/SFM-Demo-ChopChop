using System.Collections.Generic;
using UnityEngine;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-09-51-312Z-0fdcd855", Notes = 0)]
[CreateAssetMenu]
public class DroppableRewardConfigSO : ScriptableObject
{
	[SerializeField]
	private float _scatteringDistance;

	[SerializeField]
	private List<DropGroup> _dropGroups;

	public float ScatteringDistance => _scatteringDistance;

	public List<DropGroup> DropGroups => _dropGroups;

	public virtual DropGroup DropSpecialItem()
	{
		return null;
	}

	public DroppableRewardConfigSO()
	{
		_dropGroups = new List<DropGroup>();
	}
}
