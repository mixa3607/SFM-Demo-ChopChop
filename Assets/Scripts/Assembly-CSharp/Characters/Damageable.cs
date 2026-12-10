using UnityEngine;
using UnityEngine.Events;

/// <summary>Central health component for an entity: Attack calls ReceiveAnAttack, state-machine actions read GetHit/IsDead and DroppableRewardConfig, and it raises health-UI and death event channels.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-44-37-689Z-66639b42", Notes = 0)]
public class Damageable : MonoBehaviour
{
	[SerializeField]
	private HealthConfigSO _healthConfigSO;

	/// <summary>Per-entity runtime health container; Awake creates a private instance from the config's InitialHealth when none is assigned in the inspector.</summary>
	[SerializeField]
	private HealthSO _currentHealthSO;

	[SerializeField]
	private GetHitEffectConfigSO _getHitEffectSO;

	[SerializeField]
	private Renderer _mainMeshRenderer;

	[SerializeField]
	private DroppableRewardConfigSO _droppableRewardSO;

	[SerializeField]
	private VoidEventChannelSO _updateHealthUI;

	[SerializeField]
	private VoidEventChannelSO _deathEvent;

	/// <summary>Integer event channel whose payload is the amount to heal; Cure is subscribed only while this component is enabled.</summary>
	[SerializeField]
	private IntEventChannelSO _restoreHealth;

	public DroppableRewardConfigSO DroppableRewardConfig => _droppableRewardSO;

	/// <summary>Set when an attack lands and cleared externally by ResetGetHitState when the hit-reaction state exits.</summary>
	public bool GetHit { get; set; }

	/// <summary>Blocks further damage and healing until Revive resets it.</summary>
	public bool IsDead { get; set; }

	public GetHitEffectConfigSO GetHitEffectConfig => _getHitEffectSO;

	public Renderer MainMeshRenderer => _mainMeshRenderer;

	public event UnityAction OnDie;

	private void Awake()
	{
		if (_currentHealthSO == null)
		{
			_currentHealthSO = ScriptableObject.CreateInstance<HealthSO>();
			_currentHealthSO.SetMaxHealth(_healthConfigSO.InitialHealth);
			_currentHealthSO.SetCurrentHealth(_healthConfigSO.InitialHealth);
		}
		if (_updateHealthUI != null)
		{
			_updateHealthUI.RaiseEvent();
		}
	}

	private void OnEnable()
	{
		if (_restoreHealth != null)
		{
			_restoreHealth.OnEventRaised += Cure;
		}
	}

	private void OnDisable()
	{
		if (_restoreHealth != null)
		{
			_restoreHealth.OnEventRaised -= Cure;
		}
	}

	/// <summary>Applies damage, flags the hit, refreshes the health UI, and on death raises OnDie and the death channel before resetting health to InitialHealth for reuse.</summary>
	public void ReceiveAnAttack(int damage)
	{
		if (IsDead)
		{
			return;
		}
		_currentHealthSO.InflictDamage(damage);
		if (_updateHealthUI != null)
		{
			_updateHealthUI.RaiseEvent();
		}
		GetHit = true;
		if (_currentHealthSO.CurrentHealth > 0)
		{
			return;
		}
		IsDead = true;
		OnDie?.Invoke();
		if (_deathEvent != null)
		{
			_deathEvent.RaiseEvent();
		}
		_currentHealthSO.SetCurrentHealth(_healthConfigSO.InitialHealth);
	}

	/// <summary>Deals exactly the current health as damage, guaranteeing a lethal hit (used by FallCatcher).</summary>
	public void Kill()
	{
		ReceiveAnAttack(_currentHealthSO.CurrentHealth);
	}

	public void Revive()
	{
		_currentHealthSO.SetCurrentHealth(_healthConfigSO.InitialHealth);
		if (_updateHealthUI != null)
		{
			_updateHealthUI.RaiseEvent();
		}
		IsDead = false;
	}

	/// <summary>Heals by the channel payload and refreshes the UI, but ignores the request while dead.</summary>
	private void Cure(int healthToAdd)
	{
		if (IsDead)
		{
			return;
		}
		_currentHealthSO.RestoreHealth(healthToAdd);
		if (_updateHealthUI != null)
		{
			_updateHealthUI.RaiseEvent();
		}
	}
}
