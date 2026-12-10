using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Swaps a prompt's background sprite and key text between the keyboard and controller variants; driven by UIActionButton.FillInventoryButton.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-28-30-685Z-e0d9e489", Notes = 0)]
public class UIButtonPrompt : MonoBehaviour
{
	[SerializeField]
	private Image _interactionKeyBG;

	[SerializeField]
	private TextMeshProUGUI _interactionKeyText;

	[SerializeField]
	private Sprite _controllerSprite;

	[SerializeField]
	private Sprite _keyboardSprite;

	[SerializeField]
	private string _interactionKeyboardCode;

	[SerializeField]
	private string _interactionJoystickKeyCode;

	/// <summary>Switches the prompt to the keyboard sprite/label when isKeyboard is true, otherwise to the controller sprite/label.</summary>
	public void SetButtonPrompt(bool isKeyboard)
	{
		if (isKeyboard)
		{
			_interactionKeyBG.sprite = _keyboardSprite;
			_interactionKeyText.text = _interactionKeyboardCode;
		}
		else
		{
			_interactionKeyBG.sprite = _controllerSprite;
			_interactionKeyText.text = _interactionJoystickKeyCode;
		}
	}
}
