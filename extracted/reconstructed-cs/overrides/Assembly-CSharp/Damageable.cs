using UnityEngine;
using UnityEngine.Events;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-44-37-689Z-66639b42", Notes = 0)]
public class Damageable : MonoBehaviour
{
	[SerializeField]
	private HealthConfigSO _healthConfigSO;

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

	[SerializeField]
	private IntEventChannelSO _restoreHealth;

	public DroppableRewardConfigSO DroppableRewardConfig => _droppableRewardSO;

	public bool GetHit { get; set; }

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
