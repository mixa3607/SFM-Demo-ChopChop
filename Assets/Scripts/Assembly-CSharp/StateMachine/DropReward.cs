using UOP1.StateMachine;
using UnityEngine;

/// <summary>State action that spawns the owner's configured rewards when the state machine enters the state, reading the config from its Damageable.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-44-37-689Z-66639b42", Notes = 0)]
public class DropReward : StateAction
{
	/// <summary>Reward configuration resolved from the owner's Damageable during Awake.</summary>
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

	/// <summary>Drops the config's special item (if any), then walks the drop groups and stops at the first group whose DropRate falls below a random roll.</summary>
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

	/// <summary>Picks a drop via cumulative drop-rate roulette, then instantiates its prefab at the position with a random circular scatter offset.</summary>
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
