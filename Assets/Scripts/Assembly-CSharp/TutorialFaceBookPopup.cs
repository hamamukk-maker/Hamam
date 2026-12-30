using UnityEngine;

public class TutorialFaceBookPopup : CharacterPopup
{
	private const float Y_LINE1_NO_REWARD = 0.5f;

	private const float Y_LINE1_WITH_REWARD = 9.5f;

	[SerializeField]
	private UILabel topTitle;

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
	private UILabel topLabel;

	[SerializeField]
	private UILabel line2Label1;

	[SerializeField]
	private UILabel line2Label2;

	[SerializeField]
	private UISprite line2CoinSprite;

	private void OnEnable()
	{
		SetCharacter(Characters.CharacterType.tricky);
		topTitle.text = "لەگەڵ هاوڕێیان یاری بکە!";
		subTitle.text = "مەهێڵە لە دواوە بمێنیتەوە!";
		line1Big.text = "بدۆزەوە کێی تر یاری دەکات";
		line1Small.text = "بەشداری ئاهەنگی Subway Surfers بە!";
		line2Big.text = "لەگەڵ هاوڕێیانت خۆش بگوزەرێنە";
		line2Small.text = "هاوڕێ سەرفەرەکان دێنە لیستی هاوڕێیانتەوە";
		line3Big.text = "لەگەڵ هاوڕێیان ڕکابەری بکە";
		line3Small.text = "کێ بەرزترین خاڵ بەدەست دەهێنێت؟";
		if (PlayerInfo.Instance.hasPayedOutFacebook)
		{
			topLabel.cachedTransform.localPosition = new Vector3(topLabel.cachedTransform.localPosition.x, 0.5f, topLabel.cachedTransform.localPosition.z);
			line2Label1.enabled = false;
			line2Label2.enabled = false;
			line2CoinSprite.enabled = false;
		}
		else
		{
			topLabel.cachedTransform.localPosition = new Vector3(topLabel.cachedTransform.localPosition.x, 9.5f, topLabel.cachedTransform.localPosition.z);
			line2Label1.enabled = true;
			line2Label2.enabled = true;
			line2CoinSprite.enabled = true;
		}
	}

	private void OkClicked()
	{
		SocialManager.instance.FacebookLogin(UIScreenController.Instance.FacebookLogIn);
		Flurry.LogEventWithAParameter("POPUP Screen GuidelineFacebook", "Result", "Ok");
		UIScreenController.Instance.ClosePopup();
	}

	private void CloseClicked()
	{
		Flurry.LogEventWithAParameter("POPUP Screen GuidelineFacebook", "Result", "Cancel");
		UIScreenController.Instance.ClosePopup();
	}
}
