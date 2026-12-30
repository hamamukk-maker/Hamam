using UnityEngine;

public class GameCenterButton : MonoBehaviour
{
	private void OnClick()
	{
		if (!Social.localUser.authenticated)
		{
			DeviceUtility.showNativePopup("Game Center ناچالاکە", "بۆ چالاککردن لە ئەپی Game Center چوونەژوورەوە بکە", "Ok");
		}
	}
}
