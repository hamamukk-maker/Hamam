using UnityEngine;

public class TutorialEndGameMissionPopup : CharacterPopup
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
		SetCharacter(Characters.CharacterType.lucy);
		topTitle.text = "یەەی! تۆ";
		bottomTitle.text = "گەیشت بە x30!";
		subTitle.text = "Get ready for NEW\nmission challenges!";
		line1Big.text = "ئەرکی نوێ کرانەوە!";
		line1Small.text = "ئاستەنگی سەخت بۆ تێپەڕاندن";
		line2Big.text = "ئەوەت پێ دەکرێت؟";
		line2Small.text = "3 ئەرک تەواو بکە بۆ وەرگرتنی خەڵات";
		line3Big.text = "سندووقی نهێنیی سوپەر وەربگرە!";
		line3Small.text = "More ITEMS = bigger COIN WINS!";
		buttonText.text = "ئەرکەکان پیشان بدە";
	}

	private void OkClicked()
	{
		UIScreenController.Instance.QueuePopup("Mission_popup");
		Flurry.LogEventWithAParameter("POPUP Screen GuidelineEndGameMissionPopup", "Result", "Ok");
		UIScreenController.Instance.ClosePopup();
	}

	private void CloseClicked()
	{
		Flurry.LogEventWithAParameter("POPUP Screen GuidelineEndGameMissionPopup", "Result", "Cancel");
		UIScreenController.Instance.ClosePopup();
	}
}
