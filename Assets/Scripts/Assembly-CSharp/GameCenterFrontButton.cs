using UnityEngine;

public class GameCenterFrontButton : MonoBehaviour
{
	private void OnClick()
	{
		Debug.Log("Game Center button clicked");
		if (!Social.localUser.authenticated)
		{
			DeviceUtility.showNativePopup("Game Center ناچالاکە", "بۆ چالاککردن لە ئەپی Game Center چوونەژوورەوە بکە", "Ok");
		}
		else
		{
			Social.ShowLeaderboardUI();
		}
	}
}
