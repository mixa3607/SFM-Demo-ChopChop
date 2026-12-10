using System;
using UnityEngine;

/// <summary>Selects the next AudioClip from a shared array according to its sequenceMode, tracking the last played clip to optionally avoid immediate repeats.</summary>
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

	/// <summary>Selection strategy for GetNextClip; defaults to avoiding immediate repeats.</summary>
	public SequenceMode sequenceMode = SequenceMode.RandomNoImmediateRepeat;

	public AudioClip[] audioClips;

	/// <summary>Cached index of the upcoming clip, or -1 when no selection has been made yet.</summary>
	private int _nextClipToPlay = -1;

	/// <summary>Index returned by the previous GetNextClip call, used to suppress immediate repeats.</summary>
	private int _lastClipPlayed = -1;

	public AudioClip GetNextClip()
	{
		AudioClip[] clips = audioClips;
		if (clips.Length == 1)
		{
			return clips[0];
		}
		int clipIndex;
		if (_nextClipToPlay != -1)
		{
			if (sequenceMode == SequenceMode.Random)
			{
				clipIndex = (_nextClipToPlay = UnityEngine.Random.Range(0, clips.Length));
			}
			else if (sequenceMode == SequenceMode.RandomNoImmediateRepeat)
			{
				do
				{
					clipIndex = (_nextClipToPlay = UnityEngine.Random.Range(0, audioClips.Length));
				}
				while (clipIndex == _lastClipPlayed);
			}
			else if (sequenceMode == SequenceMode.Sequential)
			{
				_nextClipToPlay++;
				clipIndex = (int)Mathf.Repeat(_nextClipToPlay, clips.Length);
				_nextClipToPlay = clipIndex;
			}
			else
			{
				clipIndex = _nextClipToPlay;
			}
		}
		else if (sequenceMode == SequenceMode.Sequential)
		{
			clipIndex = 0;
			_nextClipToPlay = clipIndex;
		}
		else
		{
			clipIndex = UnityEngine.Random.Range(0, clips.Length);
			_nextClipToPlay = clipIndex;
		}
		_lastClipPlayed = clipIndex;
		return audioClips[clipIndex];
	}
}
