using UnityEngine;

public class TutorialCollectFromFriendsPopup : CharacterPopup
{
	[SerializeField]
	private UILabel topTitle;

	[SerializeField]
	private UILabel bottomTitle;

	[SerializeField]
	private UILabel subTitle;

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
		SetCharacter(Characters.CharacterType.slick);
		topTitle.text = "Friends";
		bottomTitle.text = "زێڕینن!";
		subTitle.text = "Get COINS when\nyour friends play !";
		line1Big.text = "چۆن کار دەکات؟";
		line1Small.text = "Friend does 50 runs = COIN BAG";
		line2Big.text = "لە ناو کیسەکەدا چی هەیە؟";
		line2Small.text = "تا 350 دراو لە هەر یەکێکیاندا!";
		line3Big.text = "ئێستا دراو وەربگرە!";
		line3Small.text = "خەڵاتێک چاوەڕوانتە!";
		buttonText.text = "دراوەکان کۆبکەرەوە!";
	}

	private void OkClicked()
	{
		Flurry.LogEventWithAParameter("POPUP Screen GuidelineCollectPopup", "Result", "Ok");
		UIScreenController.Instance.ClosePopup();
	}

	private void CloseClicked()
	{
		Flurry.LogEventWithAParameter("POPUP Screen GuidelineCollectPopup", "Result", "Cancel");
		UIScreenController.Instance.ClosePopup();
	}
}
