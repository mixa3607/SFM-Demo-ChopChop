using System;
using UnityEngine.Events;

/// <summary>Serializable single-int UnityEvent payload relayed by IntEventChannelSO and IntEventListener.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-04-53-262Z-4edf4a89", Notes = 0)]
[Serializable]
public class IntEvent : UnityEvent<int>
{
}
