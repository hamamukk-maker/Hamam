using UnityEngine;

public class HalloweenThemePopup : CharacterPopup
{
	[SerializeField]
	private UILabel topTitle;

	[SerializeField]
	private UILabel centerTitle;

	[SerializeField]
	private UILabel bottomTitle;

	[SerializeField]
	private UILabel line1Big;

	[SerializeField]
	private UILabel line1Small;

	[SerializeField]
	private UILabel line2Big;

	[SerializeField]
	private UILabel line2Small;

	[SerializeField]
	private UILabel line3Big;

	[SerializeField]
	private UILabel line3Small;

	[SerializeField]
	private UILabel buttonText;

	private void OnEnable()
	{
		SetCharacter(Characters.CharacterType.zombiejake);
		topTitle.text = "Happy";
		centerTitle.text = "Halloween";
		bottomTitle.text = "هەمووان!";
		line1Big.text = "جەیکی زۆمبی تایبەت بەدەستبهێنە!";
		line1Small.text = "تەنیا بۆ ماوەیەکی سنووردار لە فرۆشگا";
		line2Big.text = "دیمەنی نوێی ترسناک!";
		line2Small.text = "خۆت بۆ جەژن ئامادە بکە!";
		line3Big.text = "دیمەنی کلاسیکت دەوێت؟";
		line3Small.text = "دەتوانیت لە ڕێکخستنەکاندا بگەڕێیتەوە!";
		buttonText.text = "OK";
	}

	private void OkClicked()
	{
		Flurry.LogEventWithAParameter("POPUP Screen HalloweenThemePopup", "Result", "Ok");
		UIScreenController.Instance.ClosePopup();
	}

	private void CloseClicked()
	{
		Flurry.LogEventWithAParameter("POPUP Screen HalloweenThemePopup", "Result", "Cancel");
		UIScreenController.Instance.ClosePopup();
	}
}
