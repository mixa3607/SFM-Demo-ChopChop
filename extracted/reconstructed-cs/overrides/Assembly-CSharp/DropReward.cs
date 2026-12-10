using UOP1.StateMachine;
using UnityEngine;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-44-37-689Z-66639b42", Notes = 0)]
public class DropReward : StateAction
{
	private DroppableRewardConfigSO _dropRewardConfig;

	private Transform _currentTransform;

	public override void Awake(StateMachine stateMachine)
	{
		Damageable damageable = stateMachine.GetComponent<Damageable>();
		_dropRewardConfig = damageable.DroppableRewardConfig;
		_currentTransform = stateMachine.transform;
	}

	public override void OnUpdate()
	{
	}

	public override void OnStateEnter()
	{
		DropAllRewards(_currentTransform.position);
	}

	private void DropAllRewards(Vector3 position)
	{
		DropGroup specialItem = _dropRewardConfig.DropSpecialItem();
		if (specialItem != null)
		{
			DropOneReward(specialItem, position);
		}
		foreach (DropGroup dropGroup in _dropRewardConfig.DropGroups)
		{
			if (dropGroup.DropRate < Random.value)
			{
				break;
			}
			DropOneReward(dropGroup, position);
		}
	}

	private void DropOneReward(DropGroup dropGroup, Vector3 position)
	{
		float randomValue = Random.value;
		GameObject itemPrefab = null;
		float accumulatedDropRate = 0f;
		foreach (DropItem dropItem in dropGroup.Drops)
		{
			accumulatedDropRate += dropItem.ItemDropRate;
			if (accumulatedDropRate >= randomValue)
			{
				itemPrefab = dropItem.Item.Prefab;
				break;
			}
		}
		float angle = Random.value * (float)System.Math.PI * 2f;
		Vector3 scatterOffset = (Vector3.forward * Mathf.Cos(angle) + Vector3.right * Mathf.Sin(angle)) * _dropRewardConfig.ScatteringDistance;
		Vector3 spawnPosition = position + itemPrefab.transform.localPosition + scatterOffset;
		GameObject instance = Object.Instantiate(itemPrefab, spawnPosition, Quaternion.identity);
		instance.GetComponent<CollectableItem>().AnimateItem();
	}
}
