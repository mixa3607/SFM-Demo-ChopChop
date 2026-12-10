using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Serializable waypoint entry stored in PathwayConfigSO.Waypoints and consumed by PathwayMovementAction to drive NPC patrol destinations.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-30-42-289Z-0cbaa9f6", Notes = 0)]
[Serializable]
public class WaypointData
{
	/// <summary>Primary destination position the NavMeshAgent is sent to for this patrol stop.</summary>
	public Vector3 waypoint;

	/// <summary>Intermediate corner points that shape the path toward the waypoint.</summary>
	public List<Vector3> corners;
}
