using UnityEngine;

public class TutorialMissionPopup : CharacterPopup
{
	[SerializeField]
	private UILabel topTitle;

	[SerializeField]
	private UILabel middleTitle;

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
		SetCharacter(Characters.CharacterType.king);
		topTitle.text = "Get";
		middleTitle.text = "Higher";
		bottomTitle.text = "Scores!";
		line1Big.text = "کۆمەڵەیەکی ئەرکەکان تەواو بکە";
		line1Small.text = "3 ئەرک تەواو بکە بۆ زیادکردنی زۆرکەر";
		line2Big.text = "زۆرکەری خاڵی بەرزتر وەربگرە!";
		line2Small.text = "هەموو ڕێگاکە بۆ خاڵی x30!";
		line3Big.text = "بەسەر لیستی پێشەنگاندا زاڵبە";
		line3Small.text = "Score x Multiplier = HIGHSCORE";
		buttonText.text = "ئەرکەکان پیشان بدە";
	}

	private void OkClicked()
	{
		UIScreenController.Instance.QueuePopup("Mission_popup");
		Flurry.LogEventWithAParameter("POPUP Screen GuidelineMissionPopup", "Result", "Ok");
		UIScreenController.Instance.ClosePopup();
	}

	private void CloseClicked()
	{
		Flurry.LogEventWithAParameter("POPUP Screen GuidelineMissionPopup", "Result", "Cancel");
		UIScreenController.Instance.ClosePopup();
	}
}
