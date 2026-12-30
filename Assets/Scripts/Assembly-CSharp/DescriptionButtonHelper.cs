public class DescriptionButtonHelper : UIBasicButton
{
	protected override void Send()
	{
		if (UIScreenController.Instance.GetCurrentPopupName() == "UpgradesUI_quick")
		{
			UIScreenController.Instance.ClosePopup();
			UIScreenController.Instance.QueuePopup("PrizeMBPopup");
			Flurry.LogEventWithAParameter("بینینی نرخەکانی سندووقی نهێنی", "Screen Name", "QuickBoost");
		}
		else
		{
			UIScreenController.Instance.QueuePopup("PrizeMBPopup");
			Flurry.LogEventWithAParameter("بینینی نرخەکانی سندووقی نهێنی", "Screen Name", "Boost");
		}
	}
}
