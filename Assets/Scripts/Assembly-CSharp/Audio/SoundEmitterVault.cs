using System.Collections.Generic;

/// <summary>Tracks the SoundEmitter arrays currently playing for each AudioCueKey, letting AudioManager look up and release them by handle.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-28-44-546Z-968753fd", Notes = 0)]
public class SoundEmitterVault
{
	/// <summary>Monotonic counter that supplies the Value of each new AudioCueKey; never reused within a vault.</summary>
	private int _nextUniqueKey;

	/// <summary>Lookup keys parallel to _emittersList; both lists mutate together in Add and RemoveAt.</summary>
	private List<AudioCueKey> _emittersKey;

	/// <summary>Emitter arrays indexed identically to _emittersKey, one array per active audio cue.</summary>
	private List<SoundEmitter[]> _emittersList;

	public SoundEmitterVault()
	{
		_emittersKey = new List<AudioCueKey>();
		_emittersList = new List<SoundEmitter[]>();
	}

	/// <summary>Allocates a fresh unique key for the cue without registering any emitters.</summary>
	public AudioCueKey GetKey(AudioCueSO cue)
	{
		int value = _nextUniqueKey;
		_nextUniqueKey = value + 1;
		return new AudioCueKey
		{
			Value = value,
			AudioCue = cue
		};
	}

	public void Add(AudioCueKey key, SoundEmitter[] emitter)
	{
		_emittersKey.Add(key);
		_emittersList.Add(emitter);
	}

	/// <summary>Issues a new key for the cue, registers the playing emitters, and returns the key used by AudioManager to stop or finish the cue.</summary>
	public AudioCueKey Add(AudioCueSO cue, SoundEmitter[] emitter)
	{
		AudioCueKey key = new AudioCueKey
		{
			Value = _nextUniqueKey,
			AudioCue = cue
		};
		_nextUniqueKey++;
		_emittersKey.Add(key);
		_emittersList.Add(emitter);
		return key;
	}

	/// <summary>Resolves a cue key to its emitter array, returning false (and a null array) when the key is unknown.</summary>
	public bool Get(AudioCueKey key, out SoundEmitter[] emitter)
	{
		int index = _emittersKey.FindIndex((AudioCueKey x) => x == key);
		if (index >= 0)
		{
			emitter = _emittersList[index];
			return true;
		}
		emitter = null;
		return false;
	}

	public bool Remove(AudioCueKey key)
	{
		int index = _emittersKey.FindIndex((AudioCueKey x) => x == key);
		if (index >= 0)
		{
			return RemoveAt(index);
		}
		return false;
	}

	/// <summary>Removes the key and emitter entries at a shared index, guarding against negative indices.</summary>
	private bool RemoveAt(int index)
	{
		if (index < 0)
		{
			return false;
		}
		_emittersKey.RemoveAt(index);
		_emittersList.RemoveAt(index);
		return true;
	}
}
