using UnityEngine;

/// <summary>ScriptableObject holding the max and current health values shared by Damageable (mutates them) and UIHealthBarManager (reads them).</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-17-51-359Z-9d683ed3", Notes = 0)]
[CreateAssetMenu]
public class HealthSO : ScriptableObject
{
	[SerializeField]
	[ReadOnly]
	private int _maxHealth;

	[ReadOnly]
	[SerializeField]
	private int _currentHealth;

	public int MaxHealth => _maxHealth;

	public int CurrentHealth => _currentHealth;

	public void SetMaxHealth(int newValue)
	{
		_maxHealth = newValue;
	}

	public void SetCurrentHealth(int newValue)
	{
		_currentHealth = newValue;
	}

	public void InflictDamage(int DamageValue)
	{
		int currentHealth = _currentHealth - DamageValue;
		_currentHealth = currentHealth;
	}

	/// <summary>Adds the given amount to current health and clamps the result to max health.</summary>
	public void RestoreHealth(int HealthValue)
	{
		int restoredHealth = HealthValue + _currentHealth;
		int maxHealth = _maxHealth;
		_currentHealth = restoredHealth;
		if (restoredHealth > maxHealth)
		{
			_currentHealth = maxHealth;
		}
	}
}
