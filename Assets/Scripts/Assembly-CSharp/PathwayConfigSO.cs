using System.Collections.Generic;
using UnityEngine;

/// <summary>ScriptableObject asset describing a looping NPC patrol route, consumed by PathwayMovementAction to drive a NavMeshAgent between waypoints.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-30-42-289Z-0cbaa9f6", Notes = 0)]
[CreateAssetMenu]
public class PathwayConfigSO : NPCMovementConfigSO
{
	/// <summary>Ordered patrol waypoints; PathwayMovementAction cycles through them wrap-around, using each waypoint (and its corners) as a destination.</summary>
	[HideInInspector]
	public List<WaypointData> Waypoints;
}
