using System;
using UOP1.StateMachine;
using UnityEngine;

/// <summary>State action that pulses the damageable's material _MainColor toward the configured get-hit flashing color for the duration/speed set in GetHitEffectConfigSO, then restores the original tint on state exit.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-54-34-164Z-fa590f7a", Notes = 0)]
public class GetHitFlashingEffectAction : StateAction
{
	private float _getHitFlashingDuration;

	private float _getHitFlashingSpeed;

	private Color _flashingColor;

	private Material _material;

	/// <summary>Material's original _MainColor captured in Awake, used as the pulse baseline and restored on state exit.</summary>
	private Color _baseTintColor;

	/// <summary>Remaining flashing time in seconds, counted down each frame until the effect stops.</summary>
	private float _innerFlashingTime;

	public override void Awake(StateMachine stateMachine)
	{
		Damageable damageable = stateMachine.GetComponent<Damageable>();
		GetHitEffectConfigSO getHitEffectConfig = damageable.GetHitEffectConfig;
		Material[] materials = damageable.MainMeshRenderer.materials;
		int index = damageable.MainMeshRenderer.materials.Length - 1;
		if ((uint)index < (uint)materials.Length)
		{
			_material = materials[index];
			_getHitFlashingDuration = getHitEffectConfig.GetHitFlashingDuration;
			_getHitFlashingSpeed = getHitEffectConfig.GetHitFlashingSpeed;
			_baseTintColor = _material.GetColor("_MainColor");
			_innerFlashingTime = getHitEffectConfig.GetHitFlashingDuration;
			_flashingColor = getHitEffectConfig.GetHitFlashingColor;
			return;
		}
		throw new IndexOutOfRangeException();
	}

	public override void OnUpdate()
	{
		if (_innerFlashingTime > 0f)
		{
			_material.SetColor("_MainColor", computeGetHitTintingColor());
			_innerFlashingTime -= Time.deltaTime;
		}
	}

	public override void OnStateEnter()
	{
		_innerFlashingTime = _getHitFlashingDuration;
	}

	public override void OnStateExit()
	{
		_material.SetColor("_MainColor", _baseTintColor);
	}

	public void ApplyHitEffect()
	{
		if (_innerFlashingTime > 0f)
		{
			_material.SetColor("_MainColor", computeGetHitTintingColor());
			_innerFlashingTime -= Time.deltaTime;
		}
	}

	/// <summary>Blends the flashing color into the base tint by a 0..1 cosine pulse driven by elapsed time and GetHitFlashingSpeed.</summary>
	private Color computeGetHitTintingColor()
	{
		float flashingAlpha = _flashingColor.a;
		if (flashingAlpha < 0f)
		{
			flashingAlpha = 0f;
		}
		else if (flashingAlpha > 1f)
		{
			flashingAlpha = 1f;
		}

		Color baseTint = _baseTintColor;
		float targetR = (_flashingColor.r - baseTint.r) * flashingAlpha + baseTint.r;
		float targetG = (_flashingColor.g - baseTint.g) * flashingAlpha + baseTint.g;
		float targetB = (_flashingColor.b - baseTint.b) * flashingAlpha + baseTint.b;
		float targetA = (_flashingColor.a - baseTint.a) * flashingAlpha + baseTint.a;

		float elapsed = _getHitFlashingDuration - _innerFlashingTime;
		float phase = elapsed * _getHitFlashingSpeed / _getHitFlashingDuration;
		float pulse = (1f - Mathf.Cos(phase * ((float)Math.PI * 2f))) * 0.5f;
		if (pulse < 0f)
		{
			pulse = 0f;
		}
		else if (pulse > 1f)
		{
			pulse = 1f;
		}

		Color result;
		result.r = (targetR - baseTint.r) * pulse + baseTint.r;
		result.g = (targetG - baseTint.g) * pulse + baseTint.g;
		result.b = (targetB - baseTint.b) * pulse + baseTint.b;
		result.a = (targetA - baseTint.a) * pulse + baseTint.a;
		return result;
	}
}
