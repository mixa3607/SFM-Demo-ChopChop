using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Rollable group of drop candidates consumed by DropReward, gated by a group-level drop rate.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-17-51-359Z-9d683ed3", Notes = 0)]
[Serializable]
public class DropGroup
{
	/// <summary>Candidate items whose item drop rates are accumulated as cumulative weights when selecting one drop.</summary>
	[SerializeField]
	private List<DropItem> _drops;

	/// <summary>Chance (0-1) that this group drops; DropReward stops iterating later groups once a roll exceeds it.</summary>
	[SerializeField]
	private float _dropRate;

	public List<DropItem> Drops => _drops;

	public float DropRate => _dropRate;
}
