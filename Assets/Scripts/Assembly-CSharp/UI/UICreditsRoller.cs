using System.Collections;
using UnityEngine;
using UnityEngine.Events;

/// <summary>Scrolls the credits text vertically inside a masked viewport and raises OnRollingEnded when the roll completes, consumed by UICredits to close the screen or loop.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-44-37-689Z-66639b42", Notes = 0)]
public class UICreditsRoller : MonoBehaviour
{
	/// <summary>Base scroll speed in pixels per second, restored when vertical input is neutral.</summary>
	[SerializeField]
	private float _speedPreset = 100f;

	[SerializeField]
	private float _speed = 100f;

	/// <summary>When true, the roller restarts from the bottom instead of raising OnRollingEnded on completion.</summary>
	[SerializeField]
	private bool _rollAgain;

	[SerializeField]
	private InputReader _inputReader;

	[SerializeField]
	private RectTransform _textCredits;

	[SerializeField]
	private RectTransform _mask;

	/// <summary>Y position at which the text has fully scrolled past the mask, derived as half the combined text and mask heights.</summary>
	private float _expectedFinishingPoint;

	public event UnityAction OnRollingEnded;

	public void StartRolling()
	{
		_speed = _speedPreset;
		StartCoroutine(InitialOffset());
	}

	private void OnEnable()
	{
		_inputReader.MoveEvent += OnMove;
	}

	private void OnDisable()
	{
		_inputReader.MoveEvent -= OnMove;
	}

	private void Update()
	{
		Vector2 anchoredPosition = _textCredits.anchoredPosition;
		if (_expectedFinishingPoint <= anchoredPosition.y)
		{
			if (_expectedFinishingPoint != 0f)
			{
				RollingEnd();
			}
			return;
		}
		_textCredits.anchoredPosition = new Vector2(anchoredPosition.x, _textCredits.anchoredPosition.y + Time.deltaTime * _speed);
	}

	private IEnumerator InitialOffset()
	{
		yield return new WaitForSecondsRealtime(0.02f);
		_inputReader.EnableGameplayInput();
		_expectedFinishingPoint = (_textCredits.rect.height + _mask.rect.height) * 0.5f;
		_textCredits.anchoredPosition = new Vector2(_textCredits.anchoredPosition.x, -((_textCredits.rect.height + _mask.rect.height) * 0.5f));
	}

	/// <summary>Maps vertical input to scroll speed: neutral resets to the preset, upward doubles it, downward reverses to negative preset.</summary>
	private void OnMove(Vector2 direction)
	{
		if (direction.y == 0f)
		{
			_speed = _speedPreset;
		}
		else if (direction.y > 0f)
		{
			_speed += _speed;
		}
		else
		{
			_speed = 0f - _speedPreset;
		}
	}

	private void RollingEnd()
	{
		if (!_rollAgain)
		{
			OnRollingEnded?.Invoke();
			return;
		}
		_textCredits.anchoredPosition = new Vector2(_textCredits.anchoredPosition.x, -((_textCredits.rect.height + _mask.rect.height) * 0.5f));
	}
}
