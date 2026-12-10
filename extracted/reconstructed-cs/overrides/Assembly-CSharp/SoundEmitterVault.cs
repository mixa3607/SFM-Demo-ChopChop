using System.Collections.Generic;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-28-44-546Z-968753fd", Notes = 0)]
public class SoundEmitterVault
{
	private int _nextUniqueKey;

	private List<AudioCueKey> _emittersKey;

	private List<SoundEmitter[]> _emittersList;

	public SoundEmitterVault()
	{
		_emittersKey = new List<AudioCueKey>();
		_emittersList = new List<SoundEmitter[]>();
	}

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
