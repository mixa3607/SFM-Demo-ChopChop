using UnityEngine;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-54-34-164Z-fa590f7a", Notes = 0)]
[ExecuteInEditMode]
public class ClickToPlaceHelper : MonoBehaviour
{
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

	public void EndTargeting()
	{
		IsTargeting = false;
		transform.position = _targetPosition;
	}
}
