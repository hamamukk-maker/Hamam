using UnityEngine;

public class SoundButton : MonoBehaviour
{
	[SerializeField]
	private UISprite iconOff;

	[SerializeField]
	private UILabel soundLabel;

	private string _labelOff = "دەنگ: کوژراو";

	private string _labelOn = "دەنگ: کراوە";

	private void Awake()
	{
		_SetupButton();
	}

	public void Click()
	{
		Settings.optionSound = !Settings.optionSound;
		_SetupButton();
	}

	private void _SetupButton()
	{
		if (Settings.optionSound)
		{
			soundLabel.text = _labelOn;
			iconOff.enabled = false;
		}
		else
		{
			soundLabel.text = _labelOff;
			iconOff.enabled = true;
		}
	}
}
