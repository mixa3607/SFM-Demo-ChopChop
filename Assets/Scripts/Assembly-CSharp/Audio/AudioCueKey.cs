using System;

/// <summary>Value-type identity for a playing AudioCue instance, pairing a per-cue unique counter with the originating AudioCueSO so SoundEmitterVault and AudioManager can look up the matching emitters.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-44-37-689Z-66639b42", Notes = 0)]
public struct AudioCueKey
{
	/// <summary>Sentinel key (Value -1, null cue) used to represent no active audio cue.</summary>
	public static AudioCueKey Invalid = new AudioCueKey(-1, null);

	/// <summary>Per-cue instance counter assigned from SoundEmitterVault's running unique-key sequence.</summary>
	internal int Value;

	/// <summary>ScriptableObject cue that produced the emitters this key refers to.</summary>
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
