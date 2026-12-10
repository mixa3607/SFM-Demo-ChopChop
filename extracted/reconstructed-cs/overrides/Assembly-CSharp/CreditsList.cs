using System;
using System.Collections.Generic;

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
