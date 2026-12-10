using System;
using UnityEngine;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-09-51-312Z-0fdcd855", Notes = 0)]
[Serializable]
public class AudioClipsGroup
{
	public enum SequenceMode
	{
		Random,
		RandomNoImmediateRepeat,
		Sequential
	}

	public SequenceMode sequenceMode = SequenceMode.RandomNoImmediateRepeat;

	public AudioClip[] audioClips;

	private int _nextClipToPlay = -1;

	private int _lastClipPlayed = -1;

	public AudioClip GetNextClip()
	{
		AudioClip[] clips = audioClips;
		if (clips.Length == 1)
		{
			return clips[0];
		}
		int num;
		if (_nextClipToPlay != -1)
		{
			if (sequenceMode == SequenceMode.Random)
			{
				num = (_nextClipToPlay = UnityEngine.Random.Range(0, clips.Length));
			}
			else if (sequenceMode == SequenceMode.RandomNoImmediateRepeat)
			{
				do
				{
					num = (_nextClipToPlay = UnityEngine.Random.Range(0, audioClips.Length));
				}
				while (num == _lastClipPlayed);
			}
			else if (sequenceMode == SequenceMode.Sequential)
			{
				_nextClipToPlay++;
				num = (int)Mathf.Repeat(_nextClipToPlay, clips.Length);
				_nextClipToPlay = num;
			}
			else
			{
				num = _nextClipToPlay;
			}
		}
		else if (sequenceMode == SequenceMode.Sequential)
		{
			num = 0;
			_nextClipToPlay = num;
		}
		else
		{
			num = UnityEngine.Random.Range(0, clips.Length);
			_nextClipToPlay = num;
		}
		_lastClipPlayed = num;
		return audioClips[num];
	}
}
