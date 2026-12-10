using UnityEngine;

/// <summary>Edit-mode gizmo that previews a spawn position as a green cube and snaps the transform there when targeting ends.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-54-34-164Z-fa590f7a", Notes = 0)]
[ExecuteInEditMode]
public class ClickToPlaceHelper : MonoBehaviour
{
	/// <summary>Height added above the supplied spawn position so the preview floats above the placement surface.</summary>
	[SerializeField]
	private float _verticalOffset = 0.1f;

	private Vector3 _targetPosition;

	public bool IsTargeting { get; private set; }

	private void OnDrawGizmos()
	{
		if (IsTargeting)
		{
			Gizmos.color = Color.green;
			Gizmos.DrawCube(_targetPosition, Vector3.one * 0.3f);
		}
	}

	public void BeginTargeting()
	{
		IsTargeting = true;
		_targetPosition = transform.position;
	}

	public void UpdateTargeting(Vector3 spawnPosition)
	{
		_targetPosition = spawnPosition + Vector3.up * _verticalOffset;
	}

	/// <summary>Stops the preview and commits by moving the transform to the last targeted position.</summary>
	public void EndTargeting()
	{
		IsTargeting = false;
		transform.position = _targetPosition;
	}
}
