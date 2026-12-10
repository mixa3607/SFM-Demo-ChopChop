using System;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-44-37-689Z-66639b42", Notes = 0)]
public struct AudioCueKey
{
	public static AudioCueKey Invalid = new AudioCueKey(-1, null);

	internal int Value;

	internal AudioCueSO AudioCue;

	internal AudioCueKey(int value, AudioCueSO audioCue)
	{
		Value = value;
		AudioCue = audioCue;
	}

	public override bool Equals(object obj)
	{
		if (obj is AudioCueKey other)
		{
			return Value == other.Value && AudioCue == other.AudioCue;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return Value ^ AudioCue.GetHashCode();
	}

	public static bool operator ==(AudioCueKey x, AudioCueKey y)
	{
		return x.Value == y.Value && x.AudioCue == y.AudioCue;
	}

	public static bool operator !=(AudioCueKey x, AudioCueKey y)
	{
		return !(x == y);
	}

	static AudioCueKey()
	{
	}
}
