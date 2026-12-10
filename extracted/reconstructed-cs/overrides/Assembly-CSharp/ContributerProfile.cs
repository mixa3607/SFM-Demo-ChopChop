using System;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-17-51-359Z-9d683ed3", Notes = 0)]
[Serializable]
public class ContributerProfile
{
	public string Name;

	public string Contribution;

	public override string ToString()
	{
		return Name + " - " + Contribution;
	}
}
