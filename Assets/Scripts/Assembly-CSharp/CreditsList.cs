using System;
using System.Collections.Generic;

/// <summary>Serializable root of the credits JSON asset that UICredits deserializes to render the scrolling contributor roll.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-30-42-289Z-0cbaa9f6", Notes = 0)]
[Serializable]
public class CreditsList
{
	public List<ContributerProfile> Contributors;

	public CreditsList()
	{
		List<ContributerProfile> contributors = new List<ContributerProfile>();
		Contributors = contributors;
	}
}
