using System;
using System.Collections.Generic;
using UnityEngine;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-17-51-359Z-9d683ed3", Notes = 0)]
[Serializable]
public class DropGroup
{
	[SerializeField]
	private List<DropItem> _drops;

	[SerializeField]
	private float _dropRate;

	public List<DropItem> Drops => _drops;

	public float DropRate => _dropRate;
}
