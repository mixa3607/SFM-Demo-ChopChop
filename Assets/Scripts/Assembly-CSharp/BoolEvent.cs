using System;
using UnityEngine;
using UnityEngine.Events;

/// <summary>Serializable UnityEvent dispatched by ZoneTriggerController with (isInside, triggering GameObject) on layer-filtered trigger enter/exit.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-04-53-262Z-4edf4a89", Notes = 0)]
[Serializable]
public class BoolEvent : UnityEvent<bool, GameObject>
{
}
