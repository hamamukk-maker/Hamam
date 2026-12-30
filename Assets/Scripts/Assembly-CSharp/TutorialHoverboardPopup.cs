using UnityEngine;

public class TutorialHoverboardPopup : CharacterPopup
{
	private const int NUMBER_OF_FREE_HOVERBOARDS = 3;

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

	private string hoverboardScreenType = string.Empty;

	private void OnEnable()
	{
		SetCharacter(Characters.CharacterType.slick);
		if (Achievements.Instance.GetNumberOfHoverboardsUsed() == 0)
		{
			topTitle.text = "Need";
			bottomTitle.text = "یارمەتی؟";
			subTitle.text = "Use the\nHOVERBOARDS!";
			line1Big.text = "SURF AWAY from trouble!";
			line1Small.text = "تەختەکان لە پێکدادان دەتپارێزن";
			line2Big.text = "چۆن چالاک بکرێت؟";
			line2Small.text = "لە کاتی ڕاکردندا دوو جار لێبدە";
			line3Big.text = "لە کوێ دەتوانم زیاتر بەدەست بهێنم؟";
			line3Small.text = "هۆڤەربۆرد لە فرۆشگا بەدەستبهێنە";
			buttonText.text = "3 دانەی خۆڕایی وەربگرە!";
			hoverboardScreenType = "GuidelineHoverboardNeverUsed";
		}
		else
		{
			topTitle.text = "لە";
			bottomTitle.text = "تەختە؟";
			subTitle.text = "Here's 3 to\nget you going!";
			line1Big.text = "SURF AWAY from trouble!";
			line1Small.text = "تەختەکان لە پێکدادان دەتپارێزن";
			line2Big.text = "جارێکی تریش هەوڵبدەرەوە!";
			line2Small.text = "بە 3 تەختەی خۆڕایی دەستپێکێکی فڕیوت بۆ دەستەبەر بکە";
			line3Big.text = "لە کوێ دەتوانم زیاتر بەدەست بهێنم؟";
			line3Small.text = "هۆڤەربۆرد لە فرۆشگا بەدەستبهێنە";
			buttonText.text = "3 دانەی خۆڕایی وەربگرە!";
			hoverboardScreenType = "GuidelineHoverboardNeverBought";
		}
	}

	private void OkClicked()
	{
		PlayerInfo.Instance.IncreaseUpgradeAmount(PowerupType.hoverboard, 3);
		UIScreenController.Instance.QueuePopup("HoverboardPopup");
		Flurry.LogEventWithAParameter("POPUP Screen " + hoverboardScreenType, "Result", "Ok");
		UIScreenController.Instance.ClosePopup();
	}

	private void CloseClicked()
	{
		PlayerInfo.Instance.IncreaseUpgradeAmount(PowerupType.hoverboard, 3);
		UIScreenController.Instance.QueuePopup("HoverboardPopup");
		Flurry.LogEventWithAParameter("POPUP Screen " + hoverboardScreenType, "Result", "Cancel");
		UIScreenController.Instance.ClosePopup();
	}
}
