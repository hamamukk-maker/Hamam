using UnityEngine;

public class TutorialDoubleCoinsPopup : CharacterPopup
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
	private GameObject doubleCoinsPrefab;

	private GameObject doubleCoins;

	private void OnEnable()
	{
		SetCharacter(Characters.CharacterType.frizzy);
		topTitle.text = "Double";
		centerTitle.text = "Your";
		bottomTitle.text = "Coins";
		line1Big.text = "بەهێزکەری دراوی دوو هێندە وەربگرە!";
		line1Small.text = "Every Coin = 2 COINS";
		line2Big.text = "یەک جار بکڕە، هەمیشە هی تۆیە!";
		line2Small.text = "بەرزکردنەوە و شتی نوێ خێراتر بەدەستبهێنە";
		line3Big.text = "یارییەکەت بەهێز بکە!";
		line3Small.text = "دراوە کۆکراوەکان دوو هێندە دەبن";
		if (doubleCoins == null)
		{
			doubleCoins = NGUITools.AddChild(base.gameObject, doubleCoinsPrefab);
			doubleCoins.GetComponent<DoubleCoinUpgradeHelper>().Init();
			doubleCoins.transform.localPosition = new Vector3(0f, 60f, 0f);
			NGUITools.AddWidgetCollider(doubleCoins);
		}
	}

	private void CloseClicked()
	{
		UIScreenController.Instance.ClosePopup();
	}
}
